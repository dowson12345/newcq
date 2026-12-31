using System;

namespace NewCq
{
    internal sealed class PlayerBuffs
    {
        readonly PlayerActor player;
        readonly OfflineSkills skills;
        SkillConfig shield;
        SkillConfig healing;
        int durability;
        float shieldEnd;
        float hiddenUntil;
        float armorEnd;
        float spiritEnd;
        float healEnd;
        float nextHeal;
        float poisonEnd;
        float nextPoison;

        public PlayerBuffs(PlayerActor player, OfflineSkills skills)
        {
            this.player = player;
            this.skills = skills;
        }

        public bool Hidden(float now)
        {
            return now < hiddenUntil;
        }

        public bool Poisoned(float now)
        {
            return now < poisonEnd;
        }

        public void Clear()
        {
            shield = null;
            healing = null;
            hiddenUntil = 0;
            armorEnd = 0;
            spiritEnd = 0;
            poisonEnd = 0;
            skills.FocusUntil = 0;
        }

        public bool Apply(SkillConfig row, int slot, float now)
        {
            if (row.focus)
            {
                skills.FocusUntil = now + 3;
                return true;
            }
            if (row.cure)
            {
                poisonEnd = 0;
                player.Notify("已解毒");
                return true;
            }
            switch ((BuffKind)row.buffType)
            {
                case BuffKind.Hide:
                    hiddenUntil = now + row.buffMs * .001f;
                    return true;
                case BuffKind.Enhance:
                    if (row.armor)
                    {
                        armorEnd = now + 60;
                    }
                    else
                    {
                        spiritEnd = now + 60;
                    }
                    return true;
                case BuffKind.Shield:
                case BuffKind.MagicShield:
                    shield = row;
                    shieldEnd = row.buffMs > 0 ? now + row.buffMs * .001f : float.PositiveInfinity;
                    durability = row.shieldHits;
                    uint id = skills.Id(slot);
                    player.Effects.Skills.SetShield(player.View, id, shieldEnd - now);
                    return true;
                case BuffKind.Heal:
                    healing = row;
                    nextHeal = now;
                    healEnd = now + 5;
                    return true;
                default:
                    return false;
            }
        }

        public void Heal(int amount)
        {
            int gained = player.Stats.Heal(amount);
            if (gained > 0)
            {
                player.MarkDirty();
                player.Effects.Skills.Heal(player.Move.Position, gained);
            }
        }

        public void Tick(float now)
        {
            if (healing != null && now >= nextHeal)
            {
                if (now >= healEnd)
                {
                    healing = null;
                }
                else
                {
                    SkillDamage pulse = skills.Periodic(healing);
                    Heal((int)pulse.Amount);
                    nextHeal = now + Math.Max(1, healing.buffIntervalMs) * .001f;
                }
            }
            if (now < poisonEnd && now >= nextPoison)
            {
                nextPoison = now + 1;
                int loss = player.Stats.TakeDamage(now < spiritEnd ? 1 : 2, lethal: false);
                if (loss > 0)
                {
                    player.MarkDirty();
                    SkillDamage damage = SkillDamage.Execute(SkillConfig.PoisonSource, loss);
                    player.Effects.Skills.Hit(player.Move.Position, damage, true);
                }
            }
        }

        public void Receive(MonsterConfig attacker, float now)
        {
            if (now >= shieldEnd)
            {
                shield = null;
            }
            int armor = (now < armorEnd ? 2 : 0) + (now < spiritEnd ? 1 : 0);
            SkillDamage damage = skills.Receive(attacker, shield, armor);
            if (damage.Amount > 0 && Venomous(attacker))
            {
                if (now >= poisonEnd)
                {
                    nextPoison = now + 1;
                }
                poisonEnd = now + 6;
                player.Notify("中毒");
            }
            if (shield != null && durability > 0)
            {
                durability--;
                if (durability == 0)
                {
                    shield = null;
                    player.Effects.Skills.RemoveShield(player.View);
                }
            }
            player.Stats.TakeDamage(damage.Amount);
            player.MarkDirty();
            player.Effects.Skills.Hit(player.Move.Position, damage, true);
        }

        static bool Venomous(MonsterConfig attacker)
        {
            if (attacker.name.Contains("毒"))
            {
                return true;
            }
            return attacker.name.Contains("蜘蛛");
        }
    }
}
