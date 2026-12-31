using System;
using UnityEngine;

namespace NewCq
{
    internal sealed class WorldLayer : IDisposable
    {
        readonly Canvas canvas;
        public RectTransform Content { get; }
        public bool Alive => canvas != null;

        public WorldLayer(string name, string contentName, Vector2 extent, int order, bool persistent)
        {
            var root = new GameObject(name, typeof(RectTransform), typeof(Canvas));
            if (persistent) UnityEngine.Object.DontDestroyOnLoad(root);
            canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = Game.Instance.CameraMgr.GameCamera;
            canvas.sortingOrder = order;
            Content = new GameObject(contentName, typeof(RectTransform)).GetComponent<RectTransform>();
            Content.SetParent(root.transform, false);
            Content.anchorMin = Content.anchorMax = Content.pivot = Vector2.up;
            Content.sizeDelta = extent;
        }

        public void ApplyViewport(Vector2 origin, float scale)
        {
            if (canvas.scaleFactor != scale) canvas.scaleFactor = scale;
            Content.anchoredPosition = new Vector2(-origin.x, origin.y);
        }

        public void Dispose()
        {
            if (canvas != null) UnityEngine.Object.Destroy(canvas.gameObject);
        }
    }

    public sealed class World
    {
        static World current;
        internal MapManager Map { get; } = new MapManager();
        internal ActorView.Factory Views { get; private set; }
        internal NetworkPlayerManager Others { get; private set; }
        internal WorldEffects Effects { get; private set; }
        WorldLayer actors, effects;
        PlayerActor player;
        Action back;

        public static void Open(Entry.Role role, Entry.EnterMapRsp entry, Action back, Entry.EntrySession session = null)
        {
            current?.Close();
            var world = current = new World { back = back };
            try
            {
                var spawn = world.Map.Open(entry);
                world.actors = new WorldLayer("Actors", "Content", world.Map.Extent, -98, true);
                world.effects = new WorldLayer("WorldEffects", "Content", world.Map.Extent, -99, true);
                Game.Instance.CameraMgr.Bind(world, spawn);
                world.Views = new ActorView.Factory(world.actors.Content);
                world.Effects = new WorldEffects(world.effects.Content);
                if (session != null) world.Others = new NetworkPlayerManager(world, entry);
                world.player = new PlayerActor(world, entry, role, session);
                world.player.Start(session == null ? Client.Current?.save : null);
                Game.Instance.CameraMgr.SetTarget(world.player);
                UIMgr.Instance.ShowDialog(UIRegister.DialogMainCity, new UIShowInfo { customData = role });
            }
            catch
            {
                world.Close();
                throw;
            }
        }

        internal static PlayerActor Player => current?.player;
        internal static void Update() => current?.Frame();

        internal void ApplyViewport(Vector2 origin, float scale, RectInt visible)
        {
            Map.ApplyViewport(origin, scale, visible);
            actors.ApplyViewport(origin, scale);
            effects.ApplyViewport(origin, scale);
        }

        void Frame()
        {
            if (!Map.Alive) { Close(); return; }
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (UIMgr.Instance.IsVisible(UIRegister.DialogPackage)) UIMgr.Instance.HideDialog(UIRegister.DialogPackage);
                else Exit();
                return;
            }
            player.Tick(JoystickInputBridge.Direction);
            Others?.Tick();
            Map.Tick();
            Effects.Tick();
        }

        public static void Exit()
        {
            var old = current;
            if (old == null) return;
            old.Close();
            old.back?.Invoke();
        }

        void Close()
        {
            current = null;
            player?.Dispose();
            Others?.Dispose();
            Effects?.Skills.Dispose();
            Views?.Dispose();
            actors?.Dispose();
            effects?.Dispose();
            Map.Dispose();
            UIMgr.Instance.HideDialog(UIRegister.DialogPackage);
            UIMgr.Instance.HideDialog(UIRegister.DialogMainCity);
        }
    }
}
