using System;
using UnityEngine;

namespace NewCq
{
    internal sealed partial class PlayerActor
    {
        void StartOnline()
        {
            online.Updated += Refresh;
            Equipment.Sync();
            Refresh("MovePush");
            ((OnlineSkills)skills).Bind(Business.Skills.Rows);
        }

        void Refresh(string message)
        {
            if (message == "InventoryPush") Equipment?.Sync();
            if (message == "InventoryPush" && UIMgr.Instance.GetDialog(UIRegister.DialogPackage) is BagDialog bag && bag.Visiable) bag.Refresh();
            var entry = online.Map;
            if (message == "MovePush" || message == "CombatPush") others.Refresh();
            if (message == "MovePush" && Business.Positions.Rows.TryGetValue(entry.RoleId, out var own)) move.Sync(own);
            if (message == "SkillPush") ((OnlineSkills)skills).Bind(Business.Skills.Rows);
            if (message == "ActionRsp" && Business.LastResponse.Code != 0) Notify("操作被拒绝：" + Business.LastResponse.Code);
            if (Business.Vitals.Rows.TryGetValue(entry.RoleId, out var me))
            {
                view.SetHealth(me.Hp, me.MaxHp);
                hp = (int)Math.Min(int.MaxValue, me.Hp);
                mp = (int)Math.Min(int.MaxValue, me.Mp);
            }
            else { hp = mp = 0; view.SetHealth(0, 0); }
            motion.SetAlive(hp > 0);
            if (message == "CombatPush" && Business.LastHit is Gameplay.Hit impact)
            {
                if (impact.TargetId == entry.RoleId) effects.Skills.Hit(Position, SkillDamage.FromServer(impact), true);
                if (impact.SourceId == entry.RoleId)
                {
                    motion.ReleaseSkill(impact.SkillId, Time.time, .45f);
                }
                others.Hit(impact, effects.Skills, view);
            }
        }
    }
}
