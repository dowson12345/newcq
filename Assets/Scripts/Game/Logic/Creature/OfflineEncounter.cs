using System;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace NewCq
{
    internal sealed partial class PlayerActor
    {
        sealed partial class OfflineEncounter : IDisposable
        {
            sealed class Monster
            {
                public ActorView View;
                public Catalog.Row Stats, Poison;
                public float PoisonEnd, PoisonTick;
                public int Cell, Life;
                public float NextHit, Stunned, Flash;
            }

            readonly PlayerActor player;
            readonly OfflineSkills skills;
            MapManager map => player.map;
            PlayerGridMoveCtrl move => player.move;
            WorldEffects effects => player.effects;
            PlayerMotion motion => player.motion;
            readonly Monster[] monsters;
            readonly int gateA, gateB;
            Monster target, impactTarget;
            Catalog.Row shield;
            float shieldEnd, hiddenUntil;
            int durability;
            float armorEnd, spiritEnd, healEnd, nextHeal, poisonEnd, nextPoison;
            Catalog.Row healing;
            // 离线表没有地面持续时间，火墙每秒结算一次，同点重放刷新。
            readonly System.Collections.Generic.Dictionary<int, float> fires = new System.Collections.Generic.Dictionary<int, float>();
            int fireSlot;
            float nextFire;
            int impactSlot, origin;
            float nextRegen, respawn, impactTime;
            int Width => map.Width;
            public int Life => target?.Life ?? 0;

            public OfflineEncounter(PlayerActor player)
            {
                this.player = player;
                skills = (OfflineSkills)player.skills;
                gateA = map.Grid.Nearest(96, 100);
                gateB = map.Grid.Nearest(108, 100);
                map.AddPortal(map.Point(gateA));
                map.AddPortal(map.Point(gateB));
                var candidates = Catalog.All("monster").Where(m => m.hp > 0 && m.attack > 0 && m.intervalMs > 0 && m.range > 0)
                    .OrderByDescending(m => m.mapName == map.Name).ThenBy(m => m.hp).ThenBy(m => m.required).ThenBy(m => m.id);
                var stats = candidates.FirstOrDefault();
                if (stats == null) throw new InvalidOperationException("Missing combat monster");
                monsters = new Monster[Math.Max(1, skills.MaxTargets)];
                for (int i = 0; i < monsters.Length; i++)
                    monsters[i] = new Monster { Stats = stats, View = player.views.Monster() };
                Spawn();
                Draw();
            }

            public void Dispose()
            {
                ClearSummon();
                foreach (var mob in monsters) mob.View.Dispose();
            }

            int X(int from, int to) => to % Width - from % Width;
            int Y(int from, int to) => to / Width - from / Width;
            int Distance(int from, int to) => Math.Max(Math.Abs(X(from, to)), Math.Abs(Y(from, to)));

            bool Occupied(int cell)
            {
                if (cell == gateA || cell == gateB) return true;
                foreach (var mob in monsters)
                    if (mob.Life > 0 && mob.Cell == cell) return true;
                return false;
            }

            void SelectNearest()
            {
                target = null;
                foreach (var mob in monsters)
                    if (mob.Life > 0 && (target == null || Distance(move.Cell, mob.Cell) < Distance(move.Cell, target.Cell)))
                        target = mob;
                if (target == null) respawn = Time.time + 2;
            }

            void Spawn()
            {
                foreach (var mob in monsters) mob.Life = 0;
                int center = move.Cell;
                foreach (var mob in monsters)
                {
                    int radius = center == move.Cell ? 6 : 1;
                    for (int i = 0; i < 24; i++)
                    {
                        int x = center % Width + Random.Range(-radius, radius + 1);
                        int y = center / Width + Random.Range(-radius, radius + 1);
                        int cell = x + y * Width;
                        if (!map.Grid.Free(x, y) || Occupied(cell) || Distance(move.Cell, cell) < 2) continue;
                        int steps = map.Grid.Path(move.Cell, cell).Count;
                        if (steps == 0 || steps > 12) continue;
                        mob.Cell = cell;
                        mob.Life = mob.Stats.hp;
                        mob.Poison = null;
                        mob.NextHit = mob.Stunned = mob.Flash = 0;
                        if (center == move.Cell) center = cell;
                        break;
                    }
                }
                SelectNearest();
            }

            public bool Click(Vector2 p)
            {
                Monster clicked = null;
                float closest = 36 * 36;
                foreach (var mob in monsters)
                {
                    float d = (p - map.Point(mob.Cell) + Vector2.up * 24).sqrMagnitude;
                    if (mob.Life <= 0 || d >= closest) continue;
                    closest = d;
                    clicked = mob;
                }
                if (clicked != null) { target = clicked; player.Use(0); }
                else if ((p - map.Point(gateA) + Vector2.up * 28).magnitude < 40) move.Move(gateA);
                else if ((p - map.Point(gateB) + Vector2.up * 28).magnitude < 40) move.Move(gateB);
                else return false;
                return true;
            }

            public void Travel()
            {
                int goal = (move.Position - map.Point(gateA)).sqrMagnitude < (move.Position - map.Point(gateB)).sqrMagnitude ? gateA : gateB;
                if (move.Cell == goal) Warp(); else move.Move(goal);
            }

            void Warp()
            {
                impactTarget = null;
                fires.Clear();
                motion.CancelPreparation();
                effects.Skills.Clear(keepShields: true);
                effects.Warp(move.Position);
                move.Warp(move.Cell == gateA ? gateB : gateA);
                player.dirty = true;
                effects.Warp(move.Position);
                Spawn();
                player.Checkpoint();
                player.Notify("传送完成");
            }

            public void Attack(int slot)
            {
                if (skills.Passive(slot)) { player.Notify(skills.Row(slot).name + "为被动技能"); return; }
                motion.PrepareSkill(slot);
                if (slot == 0) Chase(slot);
            }

            public bool Chase(int slot)
            {
                if (!skills.NeedsTarget(slot)) return true;
                if (target == null) return false;
                move.Chase(target.Cell);
                if (!move.Chasing) player.Notify("无法到达目标");
                return move.Chasing;
            }

            public bool Valid(int slot) => !skills.NeedsTarget(slot) || (move.Chasing && target != null);
            public bool InRange(int slot) => !skills.NeedsTarget(slot) ||
                (target != null && move.InRange(skills.Range(slot)) &&
                 (skills.Row(slot).shape >= 4 && skills.Row(slot).shape != 23 || Aligned(move.Cell, target.Cell)));

            int castingSlot;
            public void FaceTarget()
            {
                if (target != null && skills.NeedsTarget(castingSlot)) move.Face(target.Cell);
            }

            public void Cast(uint id)
            {
                if (id == 2004) return; // The buff owns the only shield animation.
                var row = skills.Row(castingSlot);
                bool aimed = skills.NeedsTarget(castingSlot) && target != null;
                effects.Skills.OnSkill(id, player.view, aimed ? target.View : null, row.delayMs * .001f, move.Direction);
            }

            public bool Step(bool hold)
            {
                hold |= Charging;
                if (move.Tick(hold)) player.dirty = true;
                return !hold && move.Moving;
            }

            bool Aligned(int from, int to)
            {
                int dx = X(from, to), dy = Y(from, to);
                if (dx != 0 && dy != 0 && Math.Abs(dx) != Math.Abs(dy)) return false;
                int stepX = Math.Sign(dx), stepY = Math.Sign(dy);
                while (from != to)
                {
                    if (!map.Grid.CanStep(from % Width, from / Width, stepX, stepY)) return false;
                    from += stepX + stepY * Width;
                }
                return true;
            }

            // 冲撞只沿八方向可通行的直线前进；遇墙、传送点或其他怪物即停止。
            void Charge(Monster mob)
            {
                int dx = Math.Sign(X(origin, mob.Cell)), dy = Math.Sign(Y(origin, mob.Cell));
                int step = dx + dy * Width;
                int destination = origin;
                for (int i = 0; i < skills.Range(impactSlot); i++)
                {
                    int next = destination + step;
                    if (next == mob.Cell)
                    {
                        if (!map.Grid.CanStep(next % Width, next / Width, dx, dy) || Occupied(next + step)) break;
                        mob.Cell += step;
                    }
                    else if (Occupied(next)) break;
                    destination = next;
                }
                move.FinishCharge(destination, mob.Cell);
                effects.Skills.Hit(map.Point(mob.Cell), skills.Hit(impactSlot, 0, mob.Stats));
            }

            bool InArea(Monster mob, int aim, Catalog.Row row)
            {
                int cell = mob.Cell;
                int x = X(origin, cell), y = Y(origin, cell);
                int dx = X(origin, aim), dy = Y(origin, aim);
                int dot = x * dx + y * dy;
                switch (row.shape)
                {
                    case 1: case 3: case 23:
                        return Distance(origin, cell) <= row.range && dot > 0 && x * dy == y * dx && Aligned(origin, cell);
                    case 2: return Distance(origin, cell) <= row.range && dot >= 0 && Aligned(origin, cell);
                    case 4: case 5: case 13:
                        int radius = (int)Math.Sqrt(row.targets) / 2;
                        return Distance(aim, cell) <= radius;
                    case 8: return Math.Abs(X(aim, cell)) + Math.Abs(Y(aim, cell)) <= row.targets / 4;
                    default: return false;
                }
            }

            bool Charging => impactTarget != null && skills.Row(impactSlot).buffType == (int)BuffKind.Push && skills.NeedsTarget(impactSlot);

            void Damage(Monster mob, SkillDamage damage)
            {
                effects.Skills.Hit(map.Point(mob.Cell), damage);
                mob.Flash = Time.time + .12f;
                mob.Life = (int)Math.Max(0L, mob.Life - damage.Amount);
                if (mob.Life > 0) return;
                player.kills++;
                if (target == mob)
                {
                    if (move.Chasing) move.Stop();
                    SelectNearest();
                }
                player.Checkpoint();
            }

            void Impact()
            {
                var primary = impactTarget;
                bool charge = Charging;
                impactTarget = null;
                player.dirty = true;
                var row = skills.Row(impactSlot);
                bool self = !skills.NeedsTarget(impactSlot);
                if (!self && primary.Life <= 0) return;
                if (charge) { Charge(primary); return; }
                int remaining = row.targets;
                int aim = self ? origin : primary.Cell;
                if (row.id == 2007)
                {
                    fireSlot = impactSlot;
                    if (fires.Count == 0) nextFire = Time.time + 1;
                    fires[aim] = Time.time + 5;
                }
                for (int i = self ? 0 : -1; i < monsters.Length && remaining > 0; i++)
                {
                    Monster mob = i < 0 ? primary : monsters[i];
                    if (mob.Life <= 0 || (i >= 0 && ((!self && mob == primary) || !InArea(mob, aim, row)))) continue;
                    remaining--;
                    var kind = row.id == 3004 ? BuffKind.Push : (BuffKind)row.buffType;
                    switch (kind)
                    {
                        case BuffKind.HolyWord:
                            // 离线没有不死族标记，对普通怪按技能等级判定即死。
                            if (Random.Range(0, 100) < 20 + 10 * row.level) Damage(mob, SkillDamage.Execute(row, mob.Life));
                            else player.Notify("圣言术被抵抗");
                            continue;
                        case BuffKind.Stun: mob.Stunned = Time.time + row.buffMs * .001f; break;
                        case BuffKind.Poison:
                            if (row.buffIntervalMs <= 0) break;
                            mob.Poison = row;
                            mob.PoisonTick = Time.time + row.buffIntervalMs * .001f;
                            mob.PoisonEnd = Time.time + row.buffMs * .001f;
                            break;
                        case BuffKind.Push:
                            int dx = Math.Sign(X(origin, mob.Cell)), dy = Math.Sign(Y(origin, mob.Cell));
                            int next = mob.Cell + dx + dy * Width;
                            if (map.Grid.CanStep(mob.Cell % Width, mob.Cell / Width, dx, dy) && !Occupied(next))
                            {
                                mob.Cell = next;
                                if (move.Chasing && mob == target) move.Chase(next);
                            }
                            break;
                    }
                    if (kind == BuffKind.Push || kind == BuffKind.Stun || kind == BuffKind.Poison) continue;
                    var hit = skills.Hit(impactSlot, Distance(origin, mob.Cell), mob.Stats);
                    int dealt = (int)Math.Min(mob.Life, hit.Amount);
                    Damage(mob, hit);
                    if (row.id == 3015 && dealt > 0) Heal(Math.Max(1, dealt / 3));
                }
            }

            public void TryStrike(int slot)
            {
                if (move.Position != map.Point(move.Cell) || impactTarget != null || Time.time < skills.NextAttack) return;
                string error = skills.Check(slot, Time.time, player.mp);
                if (error != null) { motion.CancelPreparation(); player.Notify(error); return; }
                var row = skills.Row(slot);
                if (row.id == 3016 && Time.time >= poisonEnd)
                {
                    motion.CancelPreparation();
                    player.Notify("当前未中毒");
                    return;
                }
                player.dirty = true;
                if (!skills.Commit(slot, Time.time, ref player.mp)) { motion.CancelPreparation(); player.Notify(row.name + "施放失败"); return; }
                castingSlot = slot;
                motion.ReleaseSkill(slot == 0 ? 0u : skills.Id(slot), Time.time, .42f);
                bool self = !skills.NeedsTarget(slot);
                if (self)
                {
                    player.Notify(SkillPanel.DisplayName(row.name));
                    switch (row.id)
                    {
                        case 3009: skills.FocusUntil = Time.time + 3; return;
                        case 3012: case 3013: Summon(row); return;
                        case 3016: poisonEnd = 0; player.Notify("已解毒"); return;
                    }
                    switch ((BuffKind)row.buffType)
                    {
                        case BuffKind.Hide: hiddenUntil = Time.time + row.buffMs * .001f; return;
                        case BuffKind.Enhance:
                            if (row.id == 3006) armorEnd = Time.time + 60;
                            else spiritEnd = Time.time + 60;
                            return;
                        case BuffKind.Shield: case BuffKind.MagicShield:
                            shield = row;
                            shieldEnd = row.buffMs > 0 ? Time.time + row.buffMs * .001f : float.PositiveInfinity;
                            durability = row.buffDurability > 0 ? row.buffDurability : (row.id == 1010 ? 3 : 0);
                            effects.Skills.SetShield(player.view, skills.Id(slot), shieldEnd - Time.time);
                            return;
                        case BuffKind.Heal:
                            healing = row;
                            nextHeal = Time.time;
                            healEnd = Time.time + 5;
                            return;
                    }
                    if (row.damageType == 3) return;
                }
                if (target == null) return;
                origin = move.Cell;
                impactTarget = target;
                impactSlot = slot;
                impactTime = Time.time + row.delayMs * .001f;
                if (impactTime <= Time.time) Impact();
            }

            void Heal(int amount)
            {
                amount = Math.Min(LocalHero.MaxHp - player.hp, amount);
                if (amount <= 0) return;
                player.hp += amount;
                player.dirty = true;
                effects.Skills.Heal(move.Position, amount);
            }

            void TickEffects(float now)
            {
                if (healing != null && now >= nextHeal)
                {
                    if (now >= healEnd) healing = null;
                    else
                    {
                        Heal((int)skills.Periodic(healing).Amount);
                        nextHeal = now + Math.Max(1, healing.buffIntervalMs) * .001f;
                    }
                }
                if (now < poisonEnd && now >= nextPoison)
                {
                    nextPoison = now + 1;
                    int loss = Math.Min(player.hp - 1, now < spiritEnd ? 1 : 2);
                    if (loss > 0)
                    {
                        player.hp -= loss;
                        player.dirty = true;
                        effects.Skills.Hit(move.Position, SkillDamage.Execute(Catalog.Find("magic", 3007, 1), loss), true);
                    }
                }
                if (fires.Count == 0 || now < nextFire) return;
                nextFire = now + 1;
                foreach (int cell in fires.Keys.ToArray())
                {
                    if (now > fires[cell]) { fires.Remove(cell); continue; }
                    foreach (var mob in monsters)
                        if (mob.Life > 0 && InArea(mob, cell, skills.Row(fireSlot)))
                            Damage(mob, skills.Hit(fireSlot, 0, mob.Stats));
                }
            }

            public void Tick()
            {
                float now = Time.time;
                if (now >= nextRegen) { player.mp = Math.Min(LocalHero.MaxMp, player.mp + 5); nextRegen = now + 1; }
                if (target == null && now >= respawn) Spawn();
                if (impactTarget != null && now >= impactTime) Impact();
                TickEffects(now);
                TickSummon(now);
                int before = move.Cell;
                motion.Tick(move.Moving, now, Time.deltaTime);
                if (move.Cell != before && (move.Cell == gateA || move.Cell == gateB))
                {
                    Warp();
                    Draw();
                    return;
                }
                foreach (var mob in monsters)
                {
                    if (mob.Life <= 0) continue;
                    if (mob.Poison != null && now >= mob.PoisonTick)
                    {
                        if (mob.PoisonTick <= mob.PoisonEnd)
                        {
                            Damage(mob, skills.Periodic(mob.Poison));
                            mob.PoisonTick += mob.Poison.buffIntervalMs * .001f;
                            player.dirty = true;
                        }
                        else mob.Poison = null;
                    }
                    if (mob.Life <= 0 || now < hiddenUntil || now < mob.NextHit || now < mob.Stunned ||
                        Distance(move.Cell, mob.Cell) > mob.Stats.range || !Aligned(move.Cell, mob.Cell)) continue;
                    mob.NextHit = now + mob.Stats.intervalMs * .001f;
                    if (now >= shieldEnd) shield = null;
                    int armor = (now < armorEnd ? 2 : 0) + (now < spiritEnd ? 1 : 0);
                    var damage = skills.Receive(mob.Stats, shield, armor);
                    if (damage.Amount > 0 && (mob.Stats.name.Contains("毒") || mob.Stats.name.Contains("蜘蛛")))
                    {
                        if (now >= poisonEnd) nextPoison = now + 1;
                        poisonEnd = now + 6;
                        player.Notify("中毒");
                    }
                    if (shield != null && durability > 0 && --durability == 0)
                    {
                        shield = null;
                        effects.Skills.RemoveShield(player.view);
                    }
                    player.hp -= (int)damage.Amount;
                    player.dirty = true;
                    effects.Skills.Hit(move.Position, damage, true);
                    if (player.hp > 0) continue;
                    motion.SetAlive(false);
                    effects.Skills.Clear();
                    player.hp = LocalHero.MaxHp;
                    player.mp = LocalHero.MaxMp;
                    shield = null;
                    hiddenUntil = armorEnd = spiritEnd = poisonEnd = skills.FocusUntil = 0;
                    healing = null;
                    fires.Clear();
                    ClearSummon();
                    impactTarget = target = null;
                    move.Stop();
                    foreach (var other in monsters) other.Life = 0;
                    respawn = now + 2;
                    player.Checkpoint();
                    player.Notify("已原地复活");
                    break;
                }
                Draw();
            }

            void Draw()
            {
                foreach (var mob in monsters)
                {
                    mob.View.Visible = mob.Life > 0;
                    mob.View.SetHealth(mob.Life, mob.Stats.hp);
                    if (mob.Life <= 0) continue;
                    Vector2 point = map.Point(mob.Cell);
                    mob.View.Draw(point, PlayerGridMoveCtrl.Facing(move.Position - point), mob.NextHit > Time.time ? 2 : 0);
                    mob.View.Tint = mob.Stunned > Time.time ? Color.cyan : mob.Flash > Time.time ? Color.red : Color.white;
                }
            }
        }
    }
}
