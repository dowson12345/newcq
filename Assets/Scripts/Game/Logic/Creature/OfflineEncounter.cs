using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace NewCq
{
    internal sealed partial class OfflineEncounter : IDisposable
    {
        readonly PlayerActor player;
        readonly OfflineSkills skills;
        readonly MapManager map;
        readonly PlayerGridMoveCtrl move;
        readonly WorldEffects effects;
        readonly PlayerMotion motion;
        readonly PlayerBuffs buffs;
        readonly SkillArea area;
        readonly MonsterAI monsterAI;
        readonly Monster[] monsters;
        readonly int gateA;
        readonly int gateB;
        Monster target;
        Monster impactTarget;
        // 离线表没有地面持续时间，火墙每秒结算一次，同点重放刷新。
        readonly Dictionary<int, float> fires = new Dictionary<int, float>();
        int fireSlot;
        float nextFire;
        int impactSlot;
        int origin;
        float nextRegen;
        float respawn;
        float impactTime;

        int Width
        {
            get
            {
                return map.Width;
            }
        }

        public int Life
        {
            get
            {
                if (target == null)
                {
                    return 0;
                }
                return target.Life;
            }
        }

        public OfflineEncounter(PlayerActor player)
        {
            this.player = player;
            skills = (OfflineSkills)player.Skills;
            map = player.Map;
            move = player.Move;
            effects = player.Effects;
            motion = player.Motion;
            buffs = new PlayerBuffs(player, skills);
            area = new SkillArea(map.Grid);
            monsterAI = new MonsterAI(area, buffs);
            gateA = map.Grid.Nearest(96, 100);
            gateB = map.Grid.Nearest(108, 100);
            Vector2 first = map.Point(gateA);
            Vector2 second = map.Point(gateB);
            map.AddPortal(first);
            map.AddPortal(second);
            MonsterConfig stats = SelectMonster();
            int count = Math.Max(1, skills.MaxTargets);
            monsters = new Monster[count];
            for (int i = 0; i < monsters.Length; i++)
            {
                monsters[i] = new Monster(stats);
            }
            Spawn();
            Draw();
        }

        public void Dispose()
        {
            ClearSummon();
            foreach (Monster mob in monsters)
            {
                mob.View.Dispose();
            }
        }

        MonsterConfig SelectMonster()
        {
            MonsterConfig best = null;
            foreach (MonsterConfig candidate in MonsterConfig.All())
            {
                if (candidate.hp <= 0 || candidate.attack <= 0 || candidate.intervalMs <= 0 || candidate.range <= 0)
                {
                    continue;
                }
                if (best == null || Preferred(candidate, best))
                {
                    best = candidate;
                }
            }
            if (best == null)
            {
                throw new InvalidOperationException("Missing combat monster");
            }
            return best;
        }

        bool Preferred(MonsterConfig candidate, MonsterConfig best)
        {
            bool local = candidate.mapName == map.Name;
            bool bestLocal = best.mapName == map.Name;
            if (local != bestLocal)
            {
                return local;
            }
            if (candidate.hp != best.hp)
            {
                return candidate.hp < best.hp;
            }
            if (candidate.required != best.required)
            {
                return candidate.required < best.required;
            }
            return candidate.id < best.id;
        }

        bool Occupied(int cell)
        {
            if (cell == gateA || cell == gateB)
            {
                return true;
            }
            foreach (Monster mob in monsters)
            {
                if (mob.Life > 0 && mob.Cell == cell)
                {
                    return true;
                }
            }
            return false;
        }

        void SelectNearest()
        {
            target = null;
            int nearest = int.MaxValue;
            foreach (Monster mob in monsters)
            {
                if (mob.Life <= 0)
                {
                    continue;
                }
                int distance = area.Distance(move.Cell, mob.Cell);
                if (target == null || distance < nearest)
                {
                    target = mob;
                    nearest = distance;
                }
            }
            if (target == null)
            {
                respawn = Time.time + 2;
            }
        }

        void Spawn()
        {
            foreach (Monster mob in monsters)
            {
                mob.Despawn();
            }
            int center = move.Cell;
            foreach (Monster mob in monsters)
            {
                int radius = center == move.Cell ? 6 : 1;
                for (int i = 0; i < 24; i++)
                {
                    int x = center % Width + Random.Range(-radius, radius + 1);
                    int y = center / Width + Random.Range(-radius, radius + 1);
                    int cell = x + y * Width;
                    if (!map.Grid.Free(x, y))
                    {
                        continue;
                    }
                    if (Occupied(cell))
                    {
                        continue;
                    }
                    if (area.Distance(move.Cell, cell) < 2)
                    {
                        continue;
                    }
                    int steps = map.Grid.Path(move.Cell, cell).Count;
                    if (steps == 0 || steps > 12)
                    {
                        continue;
                    }
                    mob.Spawn(cell);
                    if (center == move.Cell)
                    {
                        center = cell;
                    }
                    break;
                }
            }
            SelectNearest();
        }

        public bool Click(Vector2 p)
        {
            Monster clicked = null;
            float closest = 36 * 36;
            foreach (Monster mob in monsters)
            {
                float d = (p - map.Point(mob.Cell) + Vector2.up * 24).sqrMagnitude;
                if (mob.Life <= 0 || d >= closest)
                {
                    continue;
                }
                closest = d;
                clicked = mob;
            }
            if (clicked != null)
            {
                target = clicked;
                player.Use(0);
            }
            else if ((p - map.Point(gateA) + Vector2.up * 28).magnitude < 40)
            {
                move.Move(gateA);
            }
            else if ((p - map.Point(gateB) + Vector2.up * 28).magnitude < 40)
            {
                move.Move(gateB);
            }
            else
            {
                return false;
            }
            return true;
        }

        public void Travel()
        {
            float first = (move.Position - map.Point(gateA)).sqrMagnitude;
            float second = (move.Position - map.Point(gateB)).sqrMagnitude;
            int goal = first < second ? gateA : gateB;
            if (move.Cell == goal)
            {
                Warp();
            }
            else
            {
                move.Move(goal);
            }
        }

        void Warp()
        {
            impactTarget = null;
            fires.Clear();
            motion.CancelPreparation();
            effects.Skills.Clear(keepShields: true);
            effects.Warp(move.Position);
            move.Warp(move.Cell == gateA ? gateB : gateA);
            player.MarkDirty();
            effects.Warp(move.Position);
            Spawn();
            player.Checkpoint();
            player.Notify("传送完成");
        }

        public void Attack(int slot)
        {
            if (skills.Passive(slot))
            {
                SkillConfig row = skills.Row(slot);
                player.Notify(row.name + "为被动技能");
                return;
            }
            motion.PrepareSkill(slot);
            if (slot == 0)
            {
                Chase(slot);
            }
        }

        public bool Chase(int slot)
        {
            if (!skills.NeedsTarget(slot))
            {
                return true;
            }
            if (target == null)
            {
                return false;
            }
            move.Chase(target.Cell);
            if (!move.Chasing)
            {
                player.Notify("无法到达目标");
            }
            return move.Chasing;
        }

        public bool Valid(int slot)
        {
            return !skills.NeedsTarget(slot) || (move.Chasing && target != null);
        }

        public bool InRange(int slot)
        {
            if (!skills.NeedsTarget(slot))
            {
                return true;
            }
            if (target == null)
            {
                return false;
            }
            int range = skills.Range(slot);
            if (!move.InRange(range))
            {
                return false;
            }
            SkillConfig row = skills.Row(slot);
            if (row.shape >= 4 && row.shape != 23)
            {
                return true;
            }
            return area.Aligned(move.Cell, target.Cell);
        }

        int castingSlot;
        public void FaceTarget()
        {
            if (target != null && skills.NeedsTarget(castingSlot))
            {
                move.Face(target.Cell);
            }
        }

        public void Cast(uint id)
        {
            SkillConfig row = skills.Row(castingSlot);
            // The magic shield buff owns its looping animation.
            if (row.buffType == (int)BuffKind.MagicShield)
            {
                return;
            }
            ActorView destination = null;
            if (skills.NeedsTarget(castingSlot) && target != null)
            {
                destination = target.View;
            }
            effects.Skills.OnSkill(id, player.View, destination, row.delayMs * .001f, move.Direction);
        }

        public bool Step(bool hold)
        {
            hold |= Charging;
            if (move.Tick(hold))
            {
                player.MarkDirty();
            }
            return !hold && move.Moving;
        }

        void Direction(int cell, out int dx, out int dy)
        {
            int x = area.X(origin, cell);
            int y = area.Y(origin, cell);
            dx = Math.Sign(x);
            dy = Math.Sign(y);
        }

        // 冲撞只沿八方向可通行的直线前进；遇墙、传送点或其他怪物即停止。
        void Charge(Monster mob)
        {
            int dx;
            int dy;
            Direction(mob.Cell, out dx, out dy);
            int step = dx + dy * Width;
            int destination = origin;
            int range = skills.Range(impactSlot);
            for (int i = 0; i < range; i++)
            {
                int next = destination + step;
                if (next == mob.Cell)
                {
                    if (!map.Grid.CanStep(next % Width, next / Width, dx, dy))
                    {
                        break;
                    }
                    if (Occupied(next + step))
                    {
                        break;
                    }
                    mob.Cell += step;
                }
                else if (Occupied(next))
                {
                    break;
                }
                destination = next;
            }
            move.FinishCharge(destination, mob.Cell);
            Vector2 point = map.Point(mob.Cell);
            SkillDamage hit = skills.Hit(impactSlot, 0, mob.Stats);
            effects.Skills.Hit(point, hit);
        }

        bool Charging
        {
            get
            {
                if (impactTarget == null)
                {
                    return false;
                }
                SkillConfig row = skills.Row(impactSlot);
                return row.buffType == (int)BuffKind.Push && skills.NeedsTarget(impactSlot);
            }
        }

        void Damage(Monster mob, SkillDamage damage)
        {
            Vector2 point = map.Point(mob.Cell);
            effects.Skills.Hit(point, damage);
            mob.TakeDamage(damage);
            if (mob.Life > 0)
            {
                return;
            }
            player.Stats.RecordKill();
            if (target == mob)
            {
                if (move.Chasing)
                {
                    move.Stop();
                }
                SelectNearest();
            }
            player.Checkpoint();
        }

        void Impact()
        {
            Monster primary = impactTarget;
            bool charge = Charging;
            impactTarget = null;
            player.MarkDirty();
            SkillConfig row = skills.Row(impactSlot);
            bool self = !skills.NeedsTarget(impactSlot);
            if (!self && primary.Life <= 0)
            {
                return;
            }
            if (charge)
            {
                Charge(primary);
                return;
            }
            int remaining = row.targets;
            int aim = self ? origin : primary.Cell;
            if (row.groundFire)
            {
                fireSlot = impactSlot;
                if (fires.Count == 0)
                {
                    nextFire = Time.time + 1;
                }
                fires[aim] = Time.time + 5;
            }
            for (int i = self ? 0 : -1; i < monsters.Length && remaining > 0; i++)
            {
                Monster mob = i < 0 ? primary : monsters[i];
                if (mob.Life <= 0)
                {
                    continue;
                }
                if (i >= 0 && !self && mob == primary)
                {
                    continue;
                }
                if (i >= 0 && !area.Contains(origin, aim, mob.Cell, row))
                {
                    continue;
                }
                remaining--;
                ResolveHit(mob, row);
            }
        }

        void ResolveHit(Monster mob, SkillConfig row)
        {
            BuffKind kind = row.push ? BuffKind.Push : (BuffKind)row.buffType;
            switch (kind)
            {
                case BuffKind.HolyWord:
                    // 离线没有不死族标记，对普通怪按技能等级判定即死。
                    if (Random.Range(0, 100) < 20 + 10 * row.level)
                    {
                        SkillDamage execution = SkillDamage.Execute(row, mob.Life);
                        Damage(mob, execution);
                    }
                    else
                    {
                        player.Notify("圣言术被抵抗");
                    }
                    return;
                case BuffKind.Stun:
                    mob.Stun(row);
                    return;
                case BuffKind.Poison:
                    mob.Poison(row);
                    return;
                case BuffKind.Push:
                    Push(mob);
                    return;
            }
            int distance = area.Distance(origin, mob.Cell);
            SkillDamage hit = skills.Hit(impactSlot, distance, mob.Stats);
            int dealt = (int)Math.Min(mob.Life, hit.Amount);
            Damage(mob, hit);
            if (row.drain && dealt > 0)
            {
                int amount = Math.Max(1, dealt / 3);
                buffs.Heal(amount);
            }
        }

        void Push(Monster mob)
        {
            int dx;
            int dy;
            Direction(mob.Cell, out dx, out dy);
            int next = mob.Cell + dx + dy * Width;
            if (!map.Grid.CanStep(mob.Cell % Width, mob.Cell / Width, dx, dy))
            {
                return;
            }
            if (Occupied(next))
            {
                return;
            }
            mob.Cell = next;
            if (move.Chasing && mob == target)
            {
                move.Chase(next);
            }
        }

        public void TryStrike(int slot)
        {
            if (move.Position != map.Point(move.Cell) || impactTarget != null || Time.time < skills.NextAttack)
            {
                return;
            }
            string error = skills.Check(slot);
            if (error != null)
            {
                motion.CancelPreparation();
                player.Notify(error);
                return;
            }
            SkillConfig row = skills.Row(slot);
            if (row.cure && !buffs.Poisoned(Time.time))
            {
                motion.CancelPreparation();
                player.Notify("当前未中毒");
                return;
            }
            player.MarkDirty();
            if (!skills.Commit(slot))
            {
                motion.CancelPreparation();
                player.Notify(row.name + "施放失败");
                return;
            }
            castingSlot = slot;
            uint id = 0;
            if (slot != 0)
            {
                id = skills.Id(slot);
            }
            motion.ReleaseSkill(id, Time.time, .42f);
            bool self = !skills.NeedsTarget(slot);
            if (self)
            {
                string displayName = SkillPanel.DisplayName(row.name);
                player.Notify(displayName);
                if (row.summonId != 0)
                {
                    Summon(row);
                    return;
                }
                if (buffs.Apply(row, slot, Time.time))
                {
                    return;
                }
                if (row.damageType == 3)
                {
                    return;
                }
            }
            if (target == null)
            {
                return;
            }
            origin = move.Cell;
            impactTarget = target;
            impactSlot = slot;
            impactTime = Time.time + row.delayMs * .001f;
            if (impactTime <= Time.time)
            {
                Impact();
            }
        }

        void TickFires(float now)
        {
            if (fires.Count == 0 || now < nextFire)
            {
                return;
            }
            nextFire = now + 1;
            List<int> cells = new List<int>(fires.Keys);
            foreach (int cell in cells)
            {
                if (now > fires[cell])
                {
                    fires.Remove(cell);
                    continue;
                }
                SkillConfig row = skills.Row(fireSlot);
                foreach (Monster mob in monsters)
                {
                    if (mob.Life > 0 && area.Contains(origin, cell, mob.Cell, row))
                    {
                        SkillDamage hit = skills.Hit(fireSlot, 0, mob.Stats);
                        Damage(mob, hit);
                    }
                }
            }
        }

        public void Tick()
        {
            float now = Time.time;
            if (now >= nextRegen)
            {
                player.Stats.RegenMana(5);
                nextRegen = now + 1;
            }
            if (target == null && now >= respawn)
            {
                Spawn();
            }
            if (impactTarget != null && now >= impactTime)
            {
                Impact();
            }
            buffs.Tick(now);
            TickFires(now);
            TickSummon(now);
            int before = move.Cell;
            motion.Tick(move.Moving, now, Time.deltaTime);
            if (move.Cell != before && (move.Cell == gateA || move.Cell == gateB))
            {
                Warp();
                Draw();
                return;
            }
            foreach (Monster mob in monsters)
            {
                if (mob.Life <= 0)
                {
                    continue;
                }
                SkillConfig poison = mob.TickPoison();
                if (poison != null)
                {
                    SkillDamage pulse = skills.Periodic(poison);
                    Damage(mob, pulse);
                    player.MarkDirty();
                }
                if (monsterAI.TryAttack(mob, move.Cell, now) && !player.Stats.Alive)
                {
                    Revive(now);
                    break;
                }
            }
            Draw();
        }

        void Revive(float now)
        {
            motion.SetAlive(false);
            effects.Skills.Clear();
            player.Stats.Revive();
            buffs.Clear();
            fires.Clear();
            ClearSummon();
            impactTarget = null;
            target = null;
            move.Stop();
            foreach (Monster other in monsters)
            {
                other.Despawn();
            }
            respawn = now + 2;
            player.Checkpoint();
            player.Notify("已原地复活");
        }

        void Draw()
        {
            foreach (Monster mob in monsters)
            {
                mob.View.Visible = mob.Life > 0;
                mob.View.SetHealth(mob.Life, mob.Stats.hp);
                if (mob.Life <= 0)
                {
                    continue;
                }
                Vector2 point = map.Point(mob.Cell);
                int facing = PlayerGridMoveCtrl.Facing(move.Position - point);
                mob.View.Draw(point, facing, mob.NextHit > Time.time ? 2 : 0);
                mob.View.Tint = mob.Stunned > Time.time ? Color.cyan : mob.Flash > Time.time ? Color.red : Color.white;
            }
        }
    }
}
