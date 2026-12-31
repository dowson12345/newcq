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
            ((OnlineSkills)Skills).Bind(Business.Skills.Rows);
        }

        void Refresh(string message)
        {
            if (message == "InventoryPush")
            {
                Equipment.Sync();
                BagDialog bag = UIMgr.Instance.GetDialog(UIRegister.DialogPackage) as BagDialog;
                if (bag != null && bag.Visiable)
                {
                    bag.Refresh();
                }
            }
            Entry.EnterMapRsp entry = online.Map;
            if (message == "MovePush" || message == "CombatPush")
            {
                others.Refresh();
            }
            if (message == "MovePush" && Business.Positions.Rows.TryGetValue(entry.RoleId, out Gameplay.PositionState own))
            {
                Move.Sync(own);
            }
            if (message == "SkillPush")
            {
                ((OnlineSkills)Skills).Bind(Business.Skills.Rows);
            }
            if (message == "ActionRsp" && Business.LastResponse.Code != 0)
            {
                Notify("操作被拒绝：" + Business.LastResponse.Code);
            }
            Business.Vitals.Rows.TryGetValue(entry.RoleId, out Gameplay.VitalState me);
            Stats.Sync(me);
            if (me == null)
            {
                View.SetHealth(0, 0);
            }
            else
            {
                View.SetHealth(me.Hp, me.MaxHp);
            }
            Motion.SetAlive(Stats.Alive);
            if (message == "CombatPush" && Business.LastHit is Gameplay.Hit impact)
            {
                if (impact.TargetId == entry.RoleId)
                {
                    SkillDamage damage = SkillDamage.FromServer(impact);
                    Effects.Skills.Hit(Position, damage, true);
                }
                if (impact.SourceId == entry.RoleId)
                {
                    Motion.ReleaseSkill(impact.SkillId, Time.time, .45f);
                }
                others.Hit(impact, View);
            }
        }
    }
}
