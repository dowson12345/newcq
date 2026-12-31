using UnityEngine;

namespace NewCq
{
    internal sealed partial class PlayerActor
    {
        int pendingSlot = -1;
        NetworkPlayer pendingTarget;
        bool CanControl
        {
            get
            {
                return !disposed && Motion.CanAct && !Motion.Swinging && pendingSlot < 0 && !UIMgr.Instance.IsVisible(UIRegister.DialogPackage);
            }
        }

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
            {
                if (Input.GetKeyDown(SkillKeys[slot].key))
                {
                    Use(slot);
                }
            }
            if (Input.GetKeyDown(KeyCode.B))
            {
                BagDialog.Open();
                return;
            }
            if (!CanControl || Motion.PreparedSlot != 0)
            {
                return;
            }
            if (Input.GetKeyDown(KeyCode.T))
            {
                Travel();
            }
            if (axis.sqrMagnitude < .04f)
            {
                bool right = Input.GetKey(KeyCode.D);
                bool left = Input.GetKey(KeyCode.A);
                bool up = Input.GetKey(KeyCode.W);
                bool down = Input.GetKey(KeyCode.S);
                axis.x = (right ? 1 : 0) - (left ? 1 : 0);
                axis.y = (up ? 1 : 0) - (down ? 1 : 0);
            }
            if (axis.sqrMagnitude > .04f)
            {
                Move.ControlMove(axis);
                return;
            }
            if (!Input.GetMouseButtonDown(0))
            {
                return;
            }
            if (UIMgr.Instance.IsTouchOnUI())
            {
                return;
            }
            Vector2 point = Map.ScreenToMap(Input.mousePosition);
            if (others != null)
            {
                NetworkPlayer picked = others.Pick(point);
                if (picked != null)
                {
                    Use(0, picked);
                    return;
                }
            }
            if (encounter != null && encounter.Click(point))
            {
                return;
            }
            int x = Mathf.FloorToInt(point.x / 48);
            int y = Mathf.FloorToInt(point.y / 32);
            MoveToNearest(x, y);
        }

        void MoveToNearest(int x, int y)
        {
            int cell = Map.Grid.Nearest(x, y);
            Move.Move(cell);
        }

        public void Navigate(int x, int y)
        {
            if (!CanControl)
            {
                return;
            }
            MoveToNearest(x, y);
        }

        public void Travel()
        {
            if (!CanControl)
            {
                return;
            }
            if (encounter == null)
            {
                Notify("联机地图暂未开放传送");
            }
            else
            {
                encounter.Travel();
            }
        }

        NetworkPlayer NearestPlayer()
        {
            if (others == null)
            {
                return null;
            }
            return others.Nearest(Position);
        }

        int TargetLife(NetworkPlayer target)
        {
            if (encounter != null)
            {
                return encounter.Life;
            }
            if (target == null)
            {
                return 0;
            }
            return target.Hp;
        }

        public void Use(int slot)
        {
            NetworkPlayer target = NearestPlayer();
            Use(slot, target);
        }

        void Use(int slot, NetworkPlayer target)
        {
            if (!CanControl)
            {
                return;
            }
            string error = Skills.Check(slot);
            if (error != null)
            {
                Notify(error);
                return;
            }
            uint id = Skills.Id(slot);

            bool self = !Skills.NeedsTarget(slot);
            if (!self && TargetLife(target) <= 0)
            {
                Notify("附近没有目标");
                return;
            }
            // Commit the current step before replacing the route with a chase or cast.
            if (Move.Moving && (online != null || Position != Map.Point(Move.Cell)))
            {
                Move.CancelAutoMove();
                Motion.CancelPreparation();
                pendingSlot = slot;
                pendingTarget = target;
                return;
            }
            if (self)
            {
                Move.Stop();
            }
            if (online != null && self)
            {
                SendSelfCast(id);
            }
            else if (online != null)
            {
                SkillCommand.Send(online, id, target, Map.Width);
            }
            else
            {
                encounter.Attack(slot);
            }
        }

        void SendSelfCast(uint id)
        {
            Gameplay.CastSkillReq BuildRequest(uint sequence)
            {
                Gameplay.CastSkillReq request = new Gameplay.CastSkillReq();
                request.Seq = sequence;
                request.SkillId = id;
                request.TargetId = online.Map.RoleId;
                request.X = Move.Cell % Map.Width;
                request.Y = Move.Cell / Map.Width;
                return request;
            }

            online.Command<Gameplay.CastSkillReq>(BuildRequest);
        }
    }
}
