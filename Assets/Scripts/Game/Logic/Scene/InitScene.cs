using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using YooAsset;

public class InitScene : IScene
{
    public override int SceneCode => SceneType.InitScene;
    public override async Task OnEnter(SceneChangeInfo data = null)
    {
        await Game.Instance.I18N.InitAsync();
        Game.Instance.CameraMgr.Init();
        Game.Instance.UIMgr.Init(Game.Instance.CameraMgr.UICamera);
        UIRegister.Init();
        await Task.Delay(2);
        Game.Instance.SceneMgr.ChangeScene(new LoginScene());
    }
    public override async Task OnExit()
    {
        await base.OnExit();
        await Game.Instance.AssetMgr.UnloadUnusedAssetsAsync();
    }
}
