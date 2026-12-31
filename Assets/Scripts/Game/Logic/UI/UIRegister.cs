using NewCq;
public class UIRegister
{
    public const string DialogConfimeZuanshiTiShi = nameof(DialogConfimeZuanshiTiShi);
    public const string DialogConfirm = nameof(DialogConfirm);
    public const string DialogHuoBiBuZuTiShi = nameof(DialogHuoBiBuZuTiShi);
    public const string DialogOprateTips = nameof(DialogOprateTips);
    public const string DialogSecondTips = nameof(DialogSecondTips);
    public const string DialogTextMessage = nameof(DialogTextMessage);
    public const string DialogXiaoHaoTiShi = nameof(DialogXiaoHaoTiShi);
    public const string Dialogtongyongtishi1 = nameof(Dialogtongyongtishi1);

    public const string BaseUIAddress = "Assets/ResourcesAB/Prefabs/UI/";
    public const string DialogLogin = nameof(DialogLogin);
    public const string DialogCreateHero = nameof(DialogCreateHero);
    public const string DialogMainCity = nameof(DialogMainCity);
    public const string DialogPackage = "Dialogbeibao";

    public static void Init()
    {
        Game.Instance.UIMgr.RegisterUI(new UIConfig { sortOrder = 10, dialogName = DialogLogin, address = "Assets/ResourcesAB/Prefabs/UI/DialogLogin.prefab", cls = typeof(LoginDialog), layer = (int)UILayer.Middle, modal = true, sync = true });
        Game.Instance.UIMgr.RegisterUI(new UIConfig { sortOrder = 20, dialogName = DialogCreateHero, address = BaseUIAddress + "denglujiemian/DialogCreateHero.prefab", cls = typeof(HeroDialog), layer = (int)UILayer.Middle, modal = true, sync = true });
        Game.Instance.UIMgr.RegisterUI(new UIConfig { sortOrder = 10, dialogName = DialogMainCity, address = BaseUIAddress + "MainCity/DialogMainCity.prefab", cls = typeof(CityDialog), layer = (int)UILayer.Bottom, modal = false, sync = true });
        Game.Instance.UIMgr.RegisterUI(new UIConfig { sortOrder = 30, dialogName = DialogPackage, address = BaseUIAddress + "beibao/Dialogbeibao.prefab", cls = typeof(BagDialog), layer = (int)UILayer.Middle, modal = true, sync = true });
    }
}
