using System;
using NewCq;

class CheckPlayerMotion
{
    static int count;
    static void Check(bool ok, string label)
    {
        if (!ok) throw new Exception(label);
        count++;
    }
    sealed class Actions : IPlayerActions
    {
        public string log = "";
        public bool ready;
        public void Play(int clip, float duration) => log += "play" + clip + " ";
        public void Stop() => log += "stop ";
        public bool Chase(int slot) { log += "chase" + slot + " "; return true; }
        public bool Valid(int slot) => true;
        public bool InRange(int slot) => ready;
        public bool Step(bool hold) { log += hold ? "hold " : "step "; return !hold; }
        public void TryStrike(int slot) => log += "strike" + slot + " ";
        public void FaceTarget() => log += "face ";
        public void Cast(uint id) => log += "cast" + id + " ";
    }

    static void Main()
    {
        using (var motion = new PlayerMotion())
        {
            Check(motion.CanAct && motion.Animation == 0, "spawn idle");
            motion.Tick(true, 1, .1f);
            Check(motion.Animation == 1, "start moving");
            motion.Attack(1, .5f);
            motion.Attack(1.25f, .5f);
            motion.Tick(true, 1.5f, .5f);
            Check(motion.Animation == 2, "repeat attack extends animation");
            motion.Tick(true, 1.75f, .25f);
            Check(motion.Animation == 1, "resume movement");
            motion.Tick(false, 2, .25f);
            Check(motion.Animation == 0, "stop moving");
            motion.Attack(2, .5f);
            motion.SetAlive(false);
            motion.Attack(2, 1);
            motion.Tick(true, 2.1f, .1f);
            Check(!motion.CanAct && motion.Animation == 0, "death interrupts and blocks attack");
            motion.SetAlive(true);
            motion.Tick(false, 2.2f, .1f);
            Check(motion.CanAct && motion.Animation == 0, "respawn clears attack");
            motion.PrepareSkill(2);
            motion.Tick(true, 3, .1f);
            Check(motion.PreparedSlot == 2 && motion.Animation == 1, "prepare while chasing");
            motion.PrepareSkill(4);
            Check(motion.PreparedSlot == 4, "replace preparation");
            motion.CancelPreparation();
            Check(motion.PreparedSlot == 0 && motion.Animation == 1, "cancel during chase");
            motion.PrepareSkill(3);
            motion.ReleaseSkill(1003, 3, .5f);
            Check(motion.PreparedSlot == 0 && motion.ActiveSkill == 1003 && motion.Animation == 2, "release");
            motion.Tick(true, 3.5f, .5f);
            Check(motion.ActiveSkill == 0 && motion.Animation == 1, "resume after skill");
            motion.PrepareSkill(2);
            motion.SetAlive(false);
            motion.ReleaseSkill(1002, 4, .5f);
            Check(motion.PreparedSlot == 0 && motion.ActiveSkill == 0 && !motion.CanAct, "death cancels skill");
        }
        var actor = new Actions();
        using (var motion = new PlayerMotion(actor))
        {
            motion.Tick(false, 0, 0);
            Check(actor.log == "play0 step play1 ", "idle advances route and starts move clip");
            actor.log = "";
            motion.PrepareSkill(3);
            motion.Tick(true, 1, .1f);
            actor.ready = true;
            motion.Tick(true, 2, .1f);
            Check(actor.log == "chase3 play1 step hold strike3 play0 ", "chase until in range");
            actor.log = "";
            motion.ReleaseSkill(1003, 2, .5f);
            actor.ready = false;
            motion.Tick(true, 2.1f, .1f);
            Check(actor.log == "face play2 cast1003 " && motion.Swinging, "cast once without advancing a queued route");
            actor.log = "";
            motion.Tick(true, 2.5f, .1f);
            Check(!motion.Swinging && motion.Animation == 1, "unlock after recovery");
            actor.log = "";
            motion.Attack(3, .5f);
            motion.Attack(3.1f, .5f);
            Check(actor.log == "face play2 face play2 ", "restart repeated attack");
            actor.log = "";
            motion.SetAlive(false);
            motion.Tick(true, 4, .1f);
            motion.ReleaseSkill(1003, 4, .5f);
            Check(actor.log == "stop play0 ", "death stops route and suppresses casts");
        }
        Console.WriteLine("PASS PlayerMotion: " + count);
    }
}
