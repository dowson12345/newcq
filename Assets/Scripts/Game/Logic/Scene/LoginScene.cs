using System.Threading.Tasks;
using UnityEngine.SceneManagement;

public class LoginScene : IScene
{
    private readonly bool offline;

    public LoginScene(bool offline = true)
    {
        this.offline = offline;
    }

    public override int SceneCode => SceneType.LoginScene;
    public override async Task OnEnter(SceneChangeInfo data = null)
    {
        await base.OnEnter(data);
        if (SceneManager.GetActiveScene().name != "Game")
            SceneManager.LoadScene("Game");

        if (offline) NewCq.Client.Start();
        else NewCq.Client.StartOnline();
    }
}
