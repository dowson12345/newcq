using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityWebSocket;

public class NetEngine : IUpdate
{
    private WebSocket client;
    private TaskCompletionSource<bool> connectWait;
    public bool connectted;
    private MemoryStream memoryStream;
    public Action onNetCloseEvent;
    public byte[] msgLenBuffer = BitConverter.GetBytes(0);
    public Encoding encoding;
    private MemoryStream parseStream = new MemoryStream();
    public Dictionary<string, Type> dicMessageTypes = new Dictionary<string, Type>();
    private HashSet<Type> notAutoFree = new HashSet<Type>();
    public Dictionary<Type, IMessageHandle> dicMessageHandlers = new Dictionary<Type, IMessageHandle>();
    public int reconnectCount;
    public HeartBeat HeartBeat { get; private set; }
    public float LastReceiveTime { get; set; } = -1;
    public NetEngine()
    {
    }

    private void OnOpen(object sender, OpenEventArgs e)
    {
        LastReceiveTime = Time.realtimeSinceStartup;
        connectted = true;
        connectWait?.TrySetResult(true);
        connectWait = null;
        HeartBeat = new HeartBeat();
        HeartBeat.StartPing();
        Game.Instance.Log.Info("连接服务器成功");
    }

    private void OnClose(object sender, CloseEventArgs e)
    {
        HeartBeat?.Stop();
        connectted = false;
        connectWait?.TrySetResult(false);
        onNetCloseEvent?.Invoke();
        connectWait = null;
        Close();
    }

    private void OnError(object sender, UnityWebSocket.ErrorEventArgs e)
    {
        connectted = false;
        connectWait?.SetResult(false);
        connectWait = null;
        Debug.LogError("服务器断开连接");
    }

    public void RegisterDll(Assembly assembly)
    {
        Type[] types = assembly.GetTypes();
        foreach (var item in types)
        {
            if (item.IsAbstract || item.IsInterface) continue;
            if (typeof(IMessageHandle).IsAssignableFrom(item))
            {
                Type msgType = item.BaseType.GetGenericArguments()[0];
                RegisterMessageHandler(msgType, Activator.CreateInstance(item) as IMessageHandle);
            }
        }
    }
    private void RegisterMessageHandler(Type type, IMessageHandle messageHandler)
    {
        dicMessageHandlers[type] = messageHandler;
        dicMessageTypes[type.Name] = type;
    }

    // private void OnMessage(object sender, MessageEventArgs e)
    // {
    //     byte[] bytes = e.memoryStream.ToArray();
    //     int headerLen = bytes[1];
    //     string strHeader = encoding.GetString(bytes, 2, headerLen);
    //     try
    //     {
    //         parseStream.SetLength(0);
    //         parseStream.Seek(0, SeekOrigin.Begin);
    //         parseStream.Write(bytes, 2 + headerLen, bytes.Length - 2 - headerLen);
    //         parseStream.Seek(0, SeekOrigin.Begin);
    //         if (dicMessageTypes.TryGetValue(strHeader, out Type t))
    //         {
    //             IMessageHandle messageHandler = dicMessageHandlers[t];
    //             object msg = ProtoBuf.Serializer.Deserialize(t, parseStream);
    //             messageHandler.Run(msg);
    //             if (!notAutoFree.Contains(t))
    //             {
    //                 MsgFactory.Instance.FreeMsg(msg);
    //             }
    //         }
    //     }
    //     catch (Exception exception)
    //     {
    //         Game.Instance.Log.Error(strHeader + "    " + exception.ToString());
    //     }
    // }
    byte[] headerBuff = new byte[64];
    private void OnMessage(object sender, MessageEventArgs e)
    {
        //1+包名长度(byte)+包名+包
        if (!connectted) return;
        LastReceiveTime = Time.realtimeSinceStartup;
        MemoryStream ms = e.memoryStream;
        ms.Seek(0, SeekOrigin.Begin);
        ms.ReadByte();
        // byte[] bytes = e.RawData;
        int headerLen = ms.ReadByte();
        ms.Read(headerBuff, 0, headerLen);
        string strHeader = encoding.GetString(headerBuff, 0, headerLen);
        try
        {
            // parseStream.SetLength(0);
            // parseStream.Seek(0, SeekOrigin.Begin);
            // parseStream.Write(bytes, 2 + headerLen, bytes.Length - 2 - headerLen);
            // parseStream.Seek(0, SeekOrigin.Begin);
            if (dicMessageTypes.TryGetValue(strHeader, out Type t))
            {
                IMessageHandle messageHandler = dicMessageHandlers[t];
                object msg = ProtoBuf.Serializer.Deserialize(t, ms);
                messageHandler.Run(msg);
                if (!notAutoFree.Contains(t))
                {
                    MsgFactory.Instance.FreeMsg(msg);
                }
            }
        }
        catch (Exception exception)
        {
            Game.Instance.Log.Error(strHeader + "    " + exception.ToString());
        }
        finally
        {
            client.Free(e);
        }
    }

    //172.16.1.62   8030
    public async Task<bool> ConnectAsync(string ip, int port)
    {
        connectted = false;
        if (null != client)
        {
            client.CloseAsync();
        }
        client = new WebSocket($"ws://{ip}:{port}/v2", 1024 * 64);
        client.OnOpen += OnOpen;
        client.OnMessage += OnMessage;
        client.OnError += OnError;
        client.OnClose += OnClose;
        memoryStream = new MemoryStream();
        encoding = Encoding.UTF8;
        connectWait = new TaskCompletionSource<bool>();
        client.ConnectAsync();
        Task task = await Task.WhenAny(connectWait.Task, Task.Delay(5000));
        if (null == connectWait || null == connectWait.Task || connectWait.Task.IsCanceled)
        {
            return false;
        }
        if (task == connectWait.Task)
        {
            return connectWait.Task.Result;
        }
        else
        {
            connectWait?.SetCanceled();
            return false;
        }
    }
    public void Send<T>(T msg)
    {
        if (null == client || !connectted)
        {
            Game.Instance.TipsMgr.ShowTip("网络重新连接中...");
            return;
        }
        try
        {
            // 包长度(int)+预留(00)+1+包名长度(byte)+包名+包
            memoryStream.SetLength(0);
            memoryStream.Seek(0, SeekOrigin.Begin);
            memoryStream.Write(msgLenBuffer, 0, msgLenBuffer.Length);
            memoryStream.WriteByte(0);
            memoryStream.WriteByte(0);
            memoryStream.WriteByte(1);//预留版本号
            byte[] msgID = encoding.GetBytes(msg.GetType().Name);
            memoryStream.WriteByte((byte)msgID.Length);//包名长度
            memoryStream.Write(msgID, 0, msgID.Length);
            ProtoBuf.Serializer.Serialize(memoryStream, msg);
            memoryStream.Seek(0, SeekOrigin.Begin);
            memoryStream.Write(BitConverter.GetBytes(memoryStream.Length - 6), 0, 4);
            byte[] data = memoryStream.ToArray();
            client.SendAsync(data);
        }
        catch (Exception e)
        {
            Game.Instance.Log.Error(e.ToString());
        }
    }
    public void Send(byte[] buffer)
    {
        if (null == client || !connectted) return;
        client?.SendAsync(buffer);
    }
    public void RegisterNotAutoFreeMsg(Type type)
    {
        notAutoFree.Add(type);
    }
    public void OnUpdate(float deltaTime)
    {

    }
    public void Close()
    {
        LastReceiveTime = -1;
        if (null != HeartBeat)
        {
            HeartBeat?.Stop();
        }
        if (null == client) return;
        connectWait?.TrySetCanceled();
        client.OnOpen -= OnOpen;
        client.OnMessage -= OnMessage;
        client.OnError -= OnError;
        client.OnClose -= OnClose;
        client.CloseAsync();
        client = null;

    }
}