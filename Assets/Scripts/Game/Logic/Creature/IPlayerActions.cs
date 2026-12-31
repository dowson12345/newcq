namespace NewCq
{
    internal interface IPlayerActions
    {
        void Play(int clip, float duration);
        void Stop();
        bool Chase(int slot);
        bool Valid(int slot);
        bool InRange(int slot);
        bool Step(bool hold);
        void TryStrike(int slot);
        void FaceTarget();
        void Cast(uint id);
    }
}
