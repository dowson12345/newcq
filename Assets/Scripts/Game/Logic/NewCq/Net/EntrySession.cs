using System;
using System.IO;
using System.Text;
using ProtoBuf;
using UnityWebSocket;

namespace NewCq.Entry
{
    public static class EntryWire
    {
        public static byte[] Pack<T>(T request) where T : class
        {
            var name = Encoding.ASCII.GetBytes(typeof(T).Name);
            if (name.Length > 64) throw new InvalidDataException();
            using (var stream = new MemoryStream())
            using (var writer = new BinaryWriter(stream))
            {
                writer.Write(0);
                writer.Write((ushort)0);
                writer.Write((byte)1);
                writer.Write((byte)name.Length);
                writer.Write(name);
                Serializer.Serialize(stream, request);
                if (stream.Length - 6 > 131072) throw new InvalidDataException();
                stream.Position = 0;
                writer.Write((int)stream.Length - 6);
                return stream.ToArray();
            }
        }

        // UnityWebSocket already consumed the downlink length prefix.
        public static string ReadName(MemoryStream body)
        {
            body.Position = 0;
            if (body.Length > 131072 || body.ReadByte() != 1) throw new InvalidDataException("Version or size");
            int count = body.ReadByte();
            if (count < 1 || count > 64 || count > body.Length - 2) throw new InvalidDataException("Name size");
            var name = new byte[count];
            body.Read(name, 0, count);
            return Encoding.ASCII.GetString(name);
        }

        public static object Decode(MemoryStream body)
        {
            switch (ReadName(body))
            {
                case nameof(LoginRsp): return Serializer.Deserialize<LoginRsp>(body);
                case nameof(CreateRoleRsp): return Serializer.Deserialize<CreateRoleRsp>(body);
                case nameof(EnterMapRsp): return Serializer.Deserialize<EnterMapRsp>(body);
                default: throw new InvalidDataException("Unexpected response");
            }
        }
    }

    public sealed class EntrySession
    {
        readonly Action<byte[]> send;
        uint seq;
        ulong selected;
        Type pending;
        readonly System.Collections.Generic.List<Role> roles = new System.Collections.Generic.List<Role>();
        public System.Collections.Generic.IReadOnlyList<Role> Roles => roles;
        public bool LoggedIn { get; private set; }
        public EnterMapRsp Map { get; private set; }
        public event Action<int> Completed;
        public EntrySession(Action<byte[]> send) { this.send = send; }

        void Request<T>(T message, Type reply) where T : class
        {
            if (pending != null || Map != null) throw new InvalidOperationException();
            pending = reply;
            ++seq;
            try { send(EntryWire.Pack(message)); }
            catch { pending = null; throw; }
        }
        public void Login(string ticket, uint server)
        {
            if (LoggedIn || string.IsNullOrWhiteSpace(ticket) || server == 0) throw new InvalidOperationException();
            Request(new LoginReq { Seq=seq+1, Ticket=ticket, Server=server }, typeof(LoginRsp));
        }
        public void Create(string name, uint job, uint sex)
        {
            if (!LoggedIn || string.IsNullOrWhiteSpace(name) || job < 1 || job > 3 || sex < 1 || sex > 2)
                throw new InvalidOperationException();
            Request(new CreateRoleReq { Seq=seq+1, Name=name, Job=job, Sex=sex }, typeof(CreateRoleRsp));
        }
        public void Enter(ulong id)
        {
            if (!LoggedIn || pending != null || id == 0 || !roles.Exists(r => r.Id == id)) throw new InvalidOperationException();
            selected = id;
            Request(new EnterMapReq { Seq=seq+1, RoleId=id }, typeof(EnterMapRsp));
        }
        public event Action<string> Updated;
        public void Command<T>(Func<uint,T> build) where T : class
        {
            if (Map == null) throw new InvalidOperationException("Not in world");
            if (++seq == 0) ++seq;
            send(EntryWire.Pack(build(seq)));
        }
        public bool Receive(MemoryStream body)
        {
            if (Map != null)
            {
                var name = EntryWire.ReadName(body);
                if (!Business.Receive(name, body)) return false;
                Updated?.Invoke(name);
                return true;
            }
            var response = EntryWire.Decode(body);
            if (response.GetType() != pending) return false;
            int code;
            if (response is LoginRsp login)
            {
                if (login.Seq != seq) return false;
                code = login.Code;
                if (code == 0) { roles.AddRange(login.Roles); LoggedIn = true; }
            }
            else if (response is CreateRoleRsp create)
            {
                if (create.Seq != seq) return false;
                code = create.Code;
                if (code == 0)
                {
                    if (create.Role == null || create.Role.Id == 0 || roles.Exists(r => r.Id == create.Role.Id))
                        throw new InvalidDataException("Invalid role");
                    roles.Add(create.Role);
                }
            }
            else
            {
                var enter = (EnterMapRsp)response;
                if (enter.Seq != seq) return false;
                code = enter.Code;
                if (code == 0)
                {
                    if (enter.RoleId != selected || enter.MapId == 0) throw new InvalidDataException("Invalid spawn");
                    Business.Reset();
                    Map = enter;
                    Command(id => new Gameplay.SyncReq { Seq = id });
                }
            }
            pending = null;
            Completed?.Invoke(code);
            return true;
        }
    }

#if !UNITY_WEBGL || UNITY_EDITOR
    public sealed class EntryConnection : IDisposable
    {
        readonly WebSocket socket;
        public EntrySession Session { get; private set; }
        public event Action Opened;
        public event Action Closed;
        public event Action<Exception> Failed;
        public EntryConnection(Uri endpoint)
        {
            if (endpoint.Scheme != "wss" && !(endpoint.IsLoopback && endpoint.Scheme == "ws"))
                throw new ArgumentException("Require wss or loopback ws");
            socket = new WebSocket(endpoint.AbsoluteUri, 131072 + 16384);
            socket.OnOpen += (s,e) => {
                Session = new EntrySession(bytes => {
                    if (socket.ReadyState != WebSocketState.Open) throw new InvalidOperationException();
                    socket.SendAsync(bytes);
                });
                Opened?.Invoke();
            };
            socket.OnMessage += (s,e) => {
                try { Session?.Receive(e.memoryStream); }
                catch (Exception error) { Dispose(); Failed?.Invoke(error); }
            };
            socket.OnError += (s,e) => Failed?.Invoke(new IOException(e.Message));
            socket.OnClose += (s,e) => { Session = null; Closed?.Invoke(); };
        }
        public void Connect() => socket.ConnectAsync();
        public void Dispose() { Session = null; socket.CloseAsync(); }
    }
#endif
}
