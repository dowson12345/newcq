using System;
using UnityEngine;

namespace NewCq
{
    internal sealed partial class PlayerActor
    {
        int pendingSlot = -1;
        NetworkPlayer pendingTarget;
        bool CanControl => !disposed && motion.CanAct && !motion.Swinging && pendingSlot < 0 && !UIMgr.Instance.IsVisible(UIRegister.DialogPackage);

        internal static readonly (KeyCode key, string label)[] SkillKeys = {
            (KeyCode.Space, "Space"), (KeyCode.Alpha1, "1"), (KeyCode.Alpha2, "2"),
            (KeyCode.Alpha3, "3"), (KeyCode.Alpha4, "4"), (KeyCode.Alpha5, "5"),
            (KeyCode.Alpha6, "6"), (KeyCode.Alpha7, "7"), (KeyCode.Alpha8, "8"),
            (KeyCode.Alpha9, "9"), (KeyCode.Alpha0, "0"), (KeyCode.Minus, "-"),
            (KeyCode.Equals, "="), (KeyCode.F1, "F1"), (KeyCode.F2, "F2"), (KeyCode.F3, "F3")
        };

        void Controls(Vector2 axis)
        {
            for (int slot = 0; slot < SkillKeys.Length; slot++)
                if (Input.GetKeyDown(SkillKeys[slot].key)) Use(slot);
            if (Input.GetKeyDown(KeyCode.B)) { BagDialog.Open(); return; }
            if (!CanControl || motion.PreparedSlot != 0) return;
            if (Input.GetKeyDown(KeyCode.T)) Travel();
            if (axis.sqrMagnitude < .04f)
                axis = new Vector2((Input.GetKey(KeyCode.D) ? 1 : 0) - (Input.GetKey(KeyCode.A) ? 1 : 0),
                                 (Input.GetKey(KeyCode.W) ? 1 : 0) - (Input.GetKey(KeyCode.S) ? 1 : 0));
            if (axis.sqrMagnitude > .04f) { move.ControlMove(axis); return; }
            if (!Input.GetMouseButtonDown(0) || UIMgr.Instance.IsTouchOnUI()) return;
            Vector2 point = map.ScreenToMap(Input.mousePosition);
            var picked = others?.Pick(point);
            if (picked != null) { Use(0, picked); return; }
            if (encounter != null && encounter.Click(point)) return;
            move.Move(map.Grid.Nearest(Mathf.FloorToInt(point.x / 48), Mathf.FloorToInt(point.y / 32)));
        }

        public void Navigate(int x, int y)
        {
            if (!CanControl) return;
            move.Move(map.Grid.Nearest(x, y));
        }

        public void Travel()
        {
            if (!CanControl) return;
            if (encounter == null) Notify("联机地图暂未开放传送");
            else encounter.Travel();
        }

        public void Use(int slot) => Use(slot, others?.Nearest(Position));
        void Use(int slot, NetworkPlayer target)
        {
            if (!CanControl) return;
            string error = skills.Check(slot, SkillTime, mp);
            if (error != null) { Notify(error); return; }
            uint id = skills.Id(slot);

            bool self = !skills.NeedsTarget(slot);
            if (!self && (encounter?.Life ?? target?.Hp ?? 0) <= 0) { Notify("附近没有目标"); return; }
            // Commit the current step before replacing the route with a chase or cast.
            if (move.Moving && (online != null || Position != map.Point(move.Cell)))
            {
                move.CancelAutoMove();
                motion.CancelPreparation();
                pendingSlot = slot;
                pendingTarget = target;
                return;
            }
            if (self) move.Stop();
            if (online != null && self)
                online.Command(seq => new Gameplay.CastSkillReq { Seq = seq, SkillId = id, TargetId = online.Map.RoleId, X = move.Cell % map.Width, Y = move.Cell / map.Width });
            else if (online != null) SkillCommand.Send(online, id, target, map.Width);
            else encounter.Attack(slot);
        }
    }
}
