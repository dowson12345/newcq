using System;
using UnityEngine;

namespace NewCq
{
    public sealed class World
    {
        static World current;

        internal static World Current
        {
            get
            {
                if (current == null)
                {
                    throw new InvalidOperationException("No active world.");
                }
                return current;
            }
        }

        internal MapManager Map { get; } = new MapManager();
        internal HudManager Huds { get; private set; }
        internal ActorAppearancePool Appearances { get; private set; }
        internal NetworkPlayerManager Others { get; private set; }
        internal WorldEffects Effects { get; private set; }
        WorldLayer actors;
        WorldLayer effects;
        PlayerActor player;
        Action back;

        public static void Open(Entry.Role role, Entry.EnterMapRsp entry, Action back, Entry.EntrySession session = null)
        {
            if (current != null)
            {
                current.Close();
            }
            World world = new World();
            world.back = back;
            current = world;
            try
            {
                Vector2 spawn = world.Map.Open(entry);
                world.actors = new WorldLayer("Actors", "Content", world.Map.Extent, -98, true);
                world.effects = new WorldLayer("WorldEffects", "Content", world.Map.Extent, -99, true);
                Game.Instance.CameraMgr.Bind(spawn);
                world.Huds = new HudManager(world.actors.Content);
                world.Appearances = new ActorAppearancePool(world.actors.Content);
                world.Effects = new WorldEffects(world.effects.Content);
                LocalSave save = null;
                if (session != null)
                {
                    world.Others = new NetworkPlayerManager(entry);
                }
                else if (Client.Current != null)
                {
                    save = Client.Current.save;
                }
                world.player = new PlayerActor(entry, role, session);
                world.player.Start(save);
                Game.Instance.CameraMgr.SetTarget(world.player);
                UIShowInfo info = new UIShowInfo();
                info.customData = role;
                UIMgr.Instance.ShowDialog(UIRegister.DialogMainCity, info);
            }
            catch
            {
                world.Close();
                throw;
            }
        }

        internal static PlayerActor Player
        {
            get
            {
                if (current == null)
                {
                    return null;
                }
                return current.player;
            }
        }

        internal static void Update()
        {
            if (current != null)
            {
                current.Frame();
            }
        }

        internal void ApplyViewport(Vector2 origin, float scale, RectInt visible)
        {
            Map.ApplyViewport(origin, scale, visible);
            actors.ApplyViewport(origin, scale);
            effects.ApplyViewport(origin, scale);
        }

        void Frame()
        {
            if (!Map.Alive)
            {
                Close();
                return;
            }
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (UIMgr.Instance.IsVisible(UIRegister.DialogPackage))
                {
                    UIMgr.Instance.HideDialog(UIRegister.DialogPackage);
                }
                else
                {
                    Exit();
                }
                return;
            }
            player.Tick(JoystickInputBridge.Direction);
            if (Others != null)
            {
                Others.Tick();
            }
            Map.Tick();
            Effects.Tick();
        }

        public static void Exit()
        {
            World old = current;
            if (old == null)
            {
                return;
            }
            old.Close();
            if (old.back != null)
            {
                old.back.Invoke();
            }
        }

        void Close()
        {
            if (current != this)
            {
                return;
            }
            Game.Instance.CameraMgr.Unbind();
            current = null;
            if (player != null)
            {
                player.Dispose();
            }
            if (Others != null)
            {
                Others.Dispose();
            }
            if (Effects != null)
            {
                Effects.Skills.Dispose();
            }
            if (Huds != null)
            {
                Huds.Dispose();
            }
            if (Appearances != null)
            {
                Appearances.Dispose();
            }
            if (actors != null)
            {
                actors.Dispose();
            }
            if (effects != null)
            {
                effects.Dispose();
            }
            Map.Dispose();
            UIMgr.Instance.HideDialog(UIRegister.DialogPackage);
            UIMgr.Instance.HideDialog(UIRegister.DialogMainCity);
        }
    }
}
