using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using GF;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using YooAsset;

public class Game
{
    private static Game instance;
    public static Game Instance => instance ?? (instance = new Game());
    private GameEntry gameEnrty;
    public MonoBehaviour MonoBehaviour { get; private set; }
    public GameEvent Event { get; private set; }
    public AssetMgr AssetMgr { get; private set; }
    public CameraMgr CameraMgr { get; private set; }
    public UIMgr UIMgr { get; private set; }
    public I18N I18N { get; private set; }
    public VFXController VFXController { get; set; }
    public Timer Timer { get; private set; }
    public DataMgr DataMgr { get; private set; }
    public NetEngine NetEngine { get; private set; }
    public MsgFactory MsgFactory { get; private set; }
    public Log Log { get; private set; }
    public GameDebug GameDebug { get; private set; }
    public SceneMgr SceneMgr { get; private set; }
    public TipsMgr TipsMgr { get; private set; }
    public float DeltaTime => Time.deltaTime;
    public float FixedDeltaTime => Time.fixedDeltaTime;
    public float TimeScale
    {
        get => Time.time;
        set => Time.timeScale = value;
    }
    public float RealtimeSinceStartup => Time.time;

    public void RegisterModulesAsync(ResourcePackage package)
    {
        ExceptionCatcher.CatchOpen = true;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        Application.targetFrameRate = 60;
        Physics.queriesHitBackfaces = true;
        QualitySettings.lodBias = 1;
        QualitySettings.vSyncCount = 0;
        QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;
        QualitySettings.skinWeights = SkinWeights.FourBones;
        SetUploadHighLevel();
        SetResolution();
        NavMesh.pathfindingIterationsPerFrame = 1500; //增加navmesh每帧迭代次数
        GameObject gameObject = new GameObject("Game");
        gameEnrty = gameObject.AddComponent<GameEntry>();
        SetMonoMethod();
        Event = new GameEvent();
        AssetMgr = AssetMgr.Instance;
        AssetMgr.Package = package;
        CameraMgr = new CameraMgr();
        DataMgr = new DataMgr();
        Timer = new Timer();
        I18N = new I18N();
        UIMgr = new UIMgr();
        TipsMgr = new TipsMgr();
        TipsMgr.Init();
        // Config.Instance.log = (0 << 0) | (0 << 1) | (1 << 2) | (0 << 3);
        Log = Log.Create("Game", new LogConfig()
        {
            showInfo = (Config.Instance.log & (1 << 0)) != 0,
            showWarning = (Config.Instance.log & (1 << 1)) != 0,
            showError = (Config.Instance.log & (1 << 2)) != 0,
            showTodo = (Config.Instance.log & (1 << 3)) != 0,
        });
        GameDebug = new GameDebug();
        GameDebug.Init(this.GetType().Assembly);
        VFXController = VFXController.Instance;
        NetEngine = new NetEngine();
        NetEngine.RegisterDll(this.GetType().Assembly);
        NetEngine.onNetCloseEvent = OnNetClose;
        MsgFactory = MsgFactory.Instance;
        SceneMgr = new SceneMgr();
        SceneMgr.ChangeScene(new InitScene());
    }
    private void OnNetClose()
    {
        TipsMgr.ShowTip("网络连接断开");
    }
    public void SetMonoMethod()
    {
        MonoBehaviour = gameEnrty;
        gameEnrty.update = Update;
        gameEnrty.fixedUpdate = FixedUpdate;
        gameEnrty.lateUpdate = LateUpdate;
        gameEnrty.drawGizmo = DrawGizmo;
        gameEnrty.onApplicationQuit = OnApplicationQuit;
        gameEnrty.onApplicationFocus = OnApplicationFocus;
    }
    private void SetResolution()
    {
        int targetHeight = GameConfig.TargetResoulutionHigh;
        if (Screen.height <= targetHeight) return;
        int targetWidth = (int)((float)targetHeight * Screen.width / Screen.height);
#if UNITY_EDITOR || UNITY_STANDALONE
        Screen.SetResolution(targetWidth, targetHeight, false);
#else
        Screen.SetResolution(targetWidth, targetHeight, true);
#endif
    }
    private void Update()
    {
        Timer?.OnUpdate(DeltaTime);
        SceneMgr?.OnUpdate(DeltaTime);
        SceneMgr?.OnLazyUpdate();
        VFXController?.OnUpdate(DeltaTime);
        GameDebug?.OnUpdate(DeltaTime);
        TipsMgr?.OnUpdate(DeltaTime);
        NetEngine?.OnUpdate(DeltaTime);
    }
    private void LateUpdate()
    {
        SceneMgr?.OnLateUpdate();
        CameraMgr?.OnLateUpdate();
    }
    private void DrawGizmo()
    {
        SceneMgr?.DrawGizmo();
    }
    private void FixedUpdate()
    {
        SceneMgr?.OnFixedUpdate();
    }
    public void SetUploadHighLevel()
    {
        Application.backgroundLoadingPriority = ThreadPriority.High;
        QualitySettings.asyncUploadTimeSlice = 30;
        QualitySettings.asyncUploadBufferSize = 32;
    }
    public void SetUploadLowLevel()
    {
        Application.backgroundLoadingPriority = ThreadPriority.Normal;
        QualitySettings.asyncUploadTimeSlice = 4;
        QualitySettings.asyncUploadBufferSize = 16;
    }
    private void OnApplicationFocus(bool obj)
    {
        if (obj)
        {
            NetEngine?.OnUpdate(0);
        }
    }
    private void OnApplicationQuit()
    {
        AssetMgr?.ReleaseShared();
#if UNITY_EDITOR
        NetEngine.Close();
#endif
    }
    public class GameEvent
    {
        public GF.EventSystem EventSystem { get; private set; }
        public EventSystem<int> EventSystemWithInt { get; private set; }
        public EventSystem<float> EventSystemWithFloat { get; private set; }
        public EventSystem<long> EventSystemWithLong { get; private set; }
        public EventSystem<string> EventSystemWithString { get; private set; }
        public EventSystem<object> EventSystemWithObject { get; private set; }
        public GameEvent()
        {
            EventSystem = GF.EventSystem.Create("Default");
            EventSystemWithInt = EventSystem<int>.Create("EventSystemWithInt");
            EventSystemWithFloat = EventSystem<float>.Create("EventSystemWithFloat");
            EventSystemWithLong = EventSystem<long>.Create("EventSystemWithLong");
            EventSystemWithString = EventSystem<string>.Create("EventSystemWithString");
            EventSystemWithObject = EventSystem<object>.Create("EventSystemWithObject");
        }
    }
    public class NetState
    {
        public string netstate;
    }
}
