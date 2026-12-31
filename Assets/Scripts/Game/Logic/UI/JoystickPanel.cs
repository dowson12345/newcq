namespace NewCq
{
    public sealed class JoystickPanel : BasePanel
    {
        public override void OnInit()
        {
            base.OnInit();
            displayObject.AddComponent<JoystickInputBridge>();
        }
    }
}
