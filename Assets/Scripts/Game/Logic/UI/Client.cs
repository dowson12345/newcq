using System;
using System.Collections.Generic;
using NewCq.Entry;
using UnityEngine;

namespace NewCq
{
    public static class Client
    {
        internal static Lobby Current { get; private set; }
        public static void Start() => Launch(true);
        public static void StartOnline() => Launch(false);

        static void Launch(bool offline)
        {
            Current?.Stop();
            Business.Reset();
            Current = new Lobby(offline);
            Current.Login();
        }

        internal sealed class Lobby
        {
            internal readonly bool offline;
            internal LocalSave save;
            internal readonly List<Role> roles = new List<Role>();
            internal string host = "ws://127.0.0.1";
            internal ushort port = 8080;
            internal uint server = 1;
            internal int selected;
            internal bool creating, busy;
            bool stopped;
            Action<string> notify;
#if !UNITY_WEBGL || UNITY_EDITOR
            EntryConnection link;
            Action success;
            int serial;
#endif
            public Lobby(bool offline) { this.offline = offline; }
            public void Stop()
            {
                stopped = true;
                Disconnect();
                Hide();
            }
            void Hide()
            {
                UIMgr.Instance.HideDialog(UIRegister.DialogLogin);
                UIMgr.Instance.HideDialog(UIRegister.DialogCreateHero);
                notify = null;
            }
            public void Login()
            {
                Hide();
                if (!offline) { UIMgr.Instance.ShowDialog(UIRegister.DialogLogin); return; }
                try { save=LocalSave.Open(Application.persistentDataPath); }
                catch(Exception e) { Debug.LogException(e); save=null; }
                roles.Clear();
                if(save!=null) foreach(var hero in save.Heroes) roles.Add(hero.Role);
                if(roles.Count==0) Create(); else Select(save.Selected);
                if(save==null) Message("本地存档读取失败，已停止写入");
            }
            internal void Bind(Action<string> message) => notify = message;
            internal void Message(string message) => notify?.Invoke(message);
            internal void Reset(string message = "")
            {
                Disconnect();
                busy = false;
                roles.Clear();
                selected = 0;
                Login();
                Message(message);
            }
            internal void SignIn(string ticket)
            {
                if (busy) return;
                if (offline) { Create(); return; }
                if (ticket.Length == 0) { Message("请输入登录票据"); return; }
                Connect(ticket);
            }
            void ShowHero(bool edit)
            {
                creating = edit;
                Hide();
                UIMgr.Instance.ShowDialog(UIRegister.DialogCreateHero);
            }
            internal void Create() => ShowHero(true);
            internal void Select(int index)
            {
                selected = index;
                ShowHero(false);
            }
            internal void Submit(string value, uint job, uint sex)
            {
                if (busy) return;
                if (value.Length == 0) { Message("请输入角色名"); return; }
                if (roles.Exists(r => r.Name == value)) { Message("角色名已存在"); return; }
                if (offline)
                {
                    if(save==null) { Message("本地存档不可用"); return; }
                    try { roles.Add(save.Create(value,job,sex)); }
                    catch(Exception e) { Debug.LogException(e); Message("创建失败，请检查存档目录"); return; }
                    Select(roles.Count-1);
                    return;
                }
#if !UNITY_WEBGL || UNITY_EDITOR
                Request(()=>link.Session.Create(value,job,sex),()=>Select(roles.Count-1));
#endif
            }
            internal void Play()
            {
                if (busy || roles.Count == 0) return;
                var r = roles[selected];
                if (offline) { save.Selected=selected; Enter(r, save.Heroes[selected].Map()); return; }
#if !UNITY_WEBGL || UNITY_EDITOR
                Request(()=>link.Session.Enter(r.Id),()=>Enter(r,link.Session.Map));
#endif
            }
            void Disconnect()
            {
#if !UNITY_WEBGL || UNITY_EDITOR
                ++serial;
                success=null;
                var old=link; link=null;
                old?.Dispose();
#endif
            }
            void Connect(string ticket)
            {
#if !UNITY_WEBGL || UNITY_EDITOR
                try
                {
                    var c=new EntryConnection(new UriBuilder(host) { Port=port, Path="/v2" }.Uri); link=c;
                    c.Opened+=()=>{
                        if(link!=c) return;
                        c.Session.Completed+=code=>{
                            if(link!=c) return;
                            ++serial; busy=false;
                            var next=success; success=null;
                            if(code!=0)
                            {
                                if(!c.Session.LoggedIn) Reset("登录失败，错误码 "+code);
                                else Message("操作失败，错误码 "+code);
                                return;
                            }
                            roles.Clear(); roles.AddRange(c.Session.Roles);
                            next?.Invoke();
                        };
                        Request(()=>c.Session.Login(ticket,server),()=>{ if(roles.Count==0) Create(); else Select(0); });
                    };
                    c.Closed+=()=>{ if(link==c && stopped) World.Exit(); else if(link==c) Reset("服务器已断开"); };
                    c.Failed+=error=>{ if(link==c && stopped) World.Exit(); else if(link==c) Reset("连接失败，请检查地址与网络"); };
                    Request(c.Connect,null);
                }
                catch(Exception) { Reset("请使用 wss 地址或本机 ws 地址"); }
#else
                Message("当前网关仅支持原生客户端");
#endif
            }
#if !UNITY_WEBGL || UNITY_EDITOR
            async void Request(Action send,Action done)
            {
                int token=++serial;
                success=done;
                busy=true; Message("正在请求服务器…");
                try { send(); }
                catch(Exception) { Reset("请求失败，请重新登录"); return; }
                await System.Threading.Tasks.Task.Delay(15000);
                if(token==serial && Current==this && !stopped) Reset("连接超时，请重试");
            }
#endif
            void Enter(Role role,EnterMapRsp map)
            {
                stopped=true;
                try
                {
                    EntrySession session = null;
#if !UNITY_WEBGL || UNITY_EDITOR
                    if (!offline) session = link.Session ?? throw new InvalidOperationException();
#endif
                    World.Open(role, map, () =>
                    {
                        if (Current == this && stopped)
                            Game.Instance.SceneMgr.ChangeScene(new LoginScene(offline));
                    }, session);
                    Hide();
                    Game.Instance.SceneMgr.ChangeScene(new GameScene());
                } catch(Exception e) { Debug.LogException(e); stopped=false; Reset("地图加载失败"); }
            }
        }
    }
}



