using System;
using System.Collections.Generic;
using UnityEngine;

namespace NewCq
{
    internal sealed class NetworkPlayerManager : IDisposable
    {
        readonly MapManager map;
        readonly ActorView.Factory views;
        readonly Entry.EnterMapRsp entry;
        readonly Dictionary<ulong, NetworkPlayer> players = new Dictionary<ulong, NetworkPlayer>();
        readonly HashSet<ulong> stale = new HashSet<ulong>();

        public NetworkPlayerManager(World world, Entry.EnterMapRsp entry)
        {
            map = world.Map;
            views = world.Views;
            this.entry = entry;
        }

        public void Refresh()
        {
            stale.Clear();
            foreach (var id in players.Keys) stale.Add(id);
            foreach (var row in Business.Positions.Rows.Values)
            {
                if (row.Id == entry.RoleId || row.MapId != entry.MapId || !map.Grid.Free(row.X, row.Y))
                    continue;

                stale.Remove(row.Id);
                if (!players.TryGetValue(row.Id, out var player))
                {
                    player = new NetworkPlayer(row.Id, views.Remote(row.Id));
                    players.Add(row.Id, player);
                }
                // Position and vitals can arrive separately. Keep the actor for hit effects.
                Business.Vitals.Rows.TryGetValue(row.Id, out var vitals);
                int cell = row.X + row.Y * map.Width;
                player.Sync(cell, map.Point(cell), (int)row.Direction, vitals);
            }
            foreach (var id in stale)
            {
                players[id].Dispose();
                players.Remove(id);
            }
        }

        public ActorView ViewOf(ulong id) => players.TryGetValue(id, out var actor) ? actor.View : null;

        public void Hit(Gameplay.Hit impact, SkillManager effects, ActorView localView)
        {
            if (players.TryGetValue(impact.TargetId, out var victim))
                effects.Hit(victim.Position, SkillDamage.FromServer(impact));
            if (players.TryGetValue(impact.SourceId, out var attacker))
            {
                attacker.Attack();
                effects.OnSkill(impact.SkillId, attacker.View, impact.TargetId == entry.RoleId ? localView : victim?.View);
            }
        }

        public void Tick()
        {
            foreach (var player in players.Values) player.Tick();
        }

        public NetworkPlayer Nearest(Vector2 pos) => Closest(pos, float.PositiveInfinity);
        public NetworkPlayer Pick(Vector2 point) => Closest(point + Vector2.up * 24f, 36f * 36f);

        NetworkPlayer Closest(Vector2 point, float distanceSquared)
        {
            NetworkPlayer result = null;
            foreach (var player in players.Values)
            {
                if (player.Hp == 0) continue;
                float distance = (player.Position - point).sqrMagnitude;
                if (distance >= distanceSquared) continue;
                distanceSquared = distance;
                result = player;
            }
            return result;
        }

        public void Dispose()
        {
            foreach (var player in players.Values) player.Dispose();
            players.Clear();
            stale.Clear();
        }
    }
}
