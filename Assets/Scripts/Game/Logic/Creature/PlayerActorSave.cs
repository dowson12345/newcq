using System;
using UnityEngine;

namespace NewCq
{
    internal sealed class PlayerActorSave : IDisposable
    {
        readonly LocalSave save;
        readonly PlayerGridMoveCtrl move;
        readonly int mapWidth;
        readonly PlayerStats stats;
        float nextSave;
        bool dirty;

        public PlayerActorSave(LocalSave save, PlayerGridMoveCtrl move, PlayerStats stats)
        {
            this.save = save;
            this.move = move;
            mapWidth = World.Current.Map.Width;
            this.stats = stats;
        }

        public void Start(ActorEquipment equipment)
        {
            LocalHero hero = save.Heroes[save.Selected];
            equipment.Load(hero);
            stats.Restore(hero.Hp, hero.Kills);
            MarkDirty();
            Checkpoint();
            Application.quitting += Checkpoint;
            Application.focusChanged += Focus;
        }

        public void MarkDirty()
        {
            dirty = true;
        }

        public void Tick()
        {
            if (dirty && Time.unscaledTime >= nextSave)
            {
                Checkpoint();
            }
        }

        public void Checkpoint()
        {
            if (!dirty)
            {
                return;
            }
            LocalHero hero = save.Heroes[save.Selected];
            hero.X = move.Cell % mapWidth;
            hero.Y = move.Cell / mapWidth;
            hero.Hp = stats.Hp;
            hero.Kills = stats.Kills;
            nextSave = Time.unscaledTime + 5;
            try
            {
                save.Write();
                dirty = false;
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

        void Focus(bool focused)
        {
            if (!focused)
            {
                Checkpoint();
            }
        }

        public void Dispose()
        {
            Application.quitting -= Checkpoint;
            Application.focusChanged -= Focus;
            Checkpoint();
        }
    }
}
