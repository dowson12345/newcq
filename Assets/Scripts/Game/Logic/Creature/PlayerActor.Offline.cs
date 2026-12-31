using System;
using UnityEngine;

namespace NewCq
{
    internal sealed partial class PlayerActor
    {
        LocalSave save;
        float nextSave;
        bool dirty;

        void StartOffline(LocalSave local)
        {
            encounter = new OfflineEncounter(this);
            save = local;
            if (save == null) return;

            var saved = save.Heroes[save.Selected];
            Equipment.Load(saved);
            hp = saved.Hp;
            kills = saved.Kills;
            dirty = true;
            Checkpoint();
            Application.quitting += Checkpoint;
            Application.focusChanged += Focus;
        }

        void TickOffline()
        {
            encounter.Tick();
            if (dirty && Time.unscaledTime >= nextSave) Checkpoint();
        }

        void Checkpoint()
        {
            if (save == null || !dirty) return;
            var hero = save.Heroes[save.Selected];

            hero.X = move.Cell % map.Width; hero.Y = move.Cell / map.Width; hero.Hp = hp; hero.Kills = kills;
            nextSave = Time.unscaledTime + 5;
            try { save.Write(); dirty = false; }
            catch (Exception e) { Debug.LogException(e); }
        }
        void Focus(bool focused) { if (!focused) Checkpoint(); }
    }
}
