public class GameScene : IScene
{
    public override int SceneCode => SceneType.GameScene;

    public override void OnUpdate(float deltaTime)
    {
        base.OnUpdate(deltaTime);
        NewCq.World.Update();
    }
}
