using System;
using System.Collections.Generic;
using UnityEngine;

namespace NewCq
{
    internal sealed class NetworkPlayerManager : IDisposable
    {
        readonly MapManager map;
        readonly SkillManager effects;
        readonly Entry.EnterMapRsp entry;
        readonly Dictionary<ulong, NetworkPlayer> players = new Dictionary<ulong, NetworkPlayer>();
        readonly HashSet<ulong> stale = new HashSet<ulong>();

        public NetworkPlayerManager(Entry.EnterMapRsp entry)
        {
            map = World.Current.Map;
            effects = World.Current.Effects.Skills;
            this.entry = entry;
        }

        public void Refresh()
        {
            stale.Clear();
            foreach (ulong id in players.Keys)
            {
                stale.Add(id);
            }
            foreach (Gameplay.PositionState row in Business.Positions.Rows.Values)
            {
                if (row.Id == entry.RoleId || row.MapId != entry.MapId || !map.Grid.Free(row.X, row.Y))
                {
                    continue;
                }

                stale.Remove(row.Id);
                if (!players.TryGetValue(row.Id, out NetworkPlayer player))
                {
                    PlayerView view = ActorViewFactory.Remote(row.Id);
                    player = new NetworkPlayer(row.Id, view);
                    players.Add(row.Id, player);
                }
                // Position and vitals can arrive separately. Keep the actor for hit effects.
                Business.Vitals.Rows.TryGetValue(row.Id, out Gameplay.VitalState vitals);
                int cell = row.X + row.Y * map.Width;
                Vector2 point = map.Point(cell);
                player.Sync(cell, point, (int)row.Direction, vitals);
            }
            foreach (ulong id in stale)
            {
                players[id].Dispose();
                players.Remove(id);
            }
        }

        public ActorView ViewOf(ulong id)
        {
            if (players.TryGetValue(id, out NetworkPlayer actor))
            {
                return actor.View;
            }
            return null;
        }

        public void Hit(Gameplay.Hit impact, ActorView localView)
        {
            if (players.TryGetValue(impact.TargetId, out NetworkPlayer victim))
            {
                SkillDamage damage = SkillDamage.FromServer(impact);
                effects.Hit(victim.Position, damage);
            }
            if (players.TryGetValue(impact.SourceId, out NetworkPlayer attacker))
            {
                attacker.Attack();
                ActorView target = null;
                if (impact.TargetId == entry.RoleId)
                {
                    target = localView;
                }
                else if (victim != null)
                {
                    target = victim.View;
                }
                effects.OnSkill(impact.SkillId, attacker.View, target);
            }
        }

        public void Tick()
        {
            foreach (NetworkPlayer player in players.Values)
            {
                player.Tick();
            }
        }

        public NetworkPlayer Nearest(Vector2 pos)
        {
            return Closest(pos, float.PositiveInfinity);
        }

        public NetworkPlayer Pick(Vector2 point)
        {
            return Closest(point + Vector2.up * 24f, 36f * 36f);
        }

        NetworkPlayer Closest(Vector2 point, float distanceSquared)
        {
            NetworkPlayer result = null;
            foreach (NetworkPlayer player in players.Values)
            {
                if (player.Hp == 0)
                {
                    continue;
                }
                float distance = (player.Position - point).sqrMagnitude;
                if (distance >= distanceSquared)
                {
                    continue;
                }
                distanceSquared = distance;
                result = player;
            }
            return result;
        }

        public void Dispose()
        {
            foreach (NetworkPlayer player in players.Values)
            {
                player.Dispose();
            }
            players.Clear();
            stale.Clear();
        }
    }
}
