using System;
using NewCq.Gameplay;

namespace NewCq
{
    internal sealed class PlayerStats
    {
        public int Hp { get; private set; }
        public int Mp { get; private set; }
        public int MaxHp { get; private set; }
        public int MaxMp { get; private set; }
        public int Attack { get; private set; }
        public int Defense { get; private set; }
        public int Kills { get; private set; }
        public bool Alive
        {
            get
            {
                return Hp > 0;
            }
        }

        public PlayerStats(int maxHp, int maxMp)
        {
            MaxHp = maxHp;
            MaxMp = maxMp;
            Revive();
        }

        public void Sync(VitalState state)
        {
            if (state == null)
            {
                Hp = 0;
                Mp = 0;
                MaxHp = 0;
                MaxMp = 0;
                return;
            }
            Hp = (int)Math.Min(int.MaxValue, state.Hp);
            Mp = (int)Math.Min(int.MaxValue, state.Mp);
            MaxHp = (int)Math.Min(int.MaxValue, state.MaxHp);
            MaxMp = (int)Math.Min(int.MaxValue, state.MaxMp);
        }

        public void Restore(int hp, int kills)
        {
            hp = Math.Max(0, hp);
            Hp = Math.Min(MaxHp, hp);
            Kills = kills;
        }

        public void SetEquipment(int attack, int defense)
        {
            Attack = Math.Max(0, attack);
            Defense = Math.Max(0, defense);
        }

        public void RecordKill()
        {
            Kills++;
        }

        public void Revive()
        {
            Hp = MaxHp;
            Mp = MaxMp;
        }

        public void RegenMana(int amount)
        {
            amount = Math.Max(0, amount);
            Mp += Math.Min(MaxMp - Mp, amount);
        }

        public bool SpendMana(int amount)
        {
            if (amount < 0 || amount > Mp)
            {
                return false;
            }
            Mp -= amount;
            return true;
        }

        public int Heal(int amount)
        {
            amount = Math.Max(0, amount);
            int gain = Math.Min(MaxHp - Hp, amount);
            Hp += gain;
            return gain;
        }

        public int TakeDamage(long amount, bool lethal = true)
        {
            int limit = Hp;
            if (!lethal && limit > 0)
            {
                limit--;
            }
            amount = Math.Max(0L, amount);
            int loss = (int)Math.Min(limit, amount);
            Hp -= loss;
            return loss;
        }
    }
}
