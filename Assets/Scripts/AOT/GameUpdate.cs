using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using GF;
using HybridCLR;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using YooAsset;

public class GameUpdate : MonoBehaviour
{
    public UIRawImage imgBG;
    public UIProgress progressBar;
    private UIImage imgProgressBG;
    private float fullWidth;
    // private string cdnPath;
    public UILabel labUpdate;
    private UINode downloadConfirm;
    private UILabel labDownloadText;
    private UIButton btnCancelDownload;
    private UIButton btnConfirmDownload;
    private Action downloadAction;
    private UINode downloadFailed;
    private UIButton btnDownloadFailedConfirm;
    private GameObject eventSystemObj;
    private CDN cdn;
    private UIImage imgCircle;
    private string showText = "请稍后...";
    private ResourcePackage package;
    private bool started;
    private bool sdkHasInit = false;
    public void Start()
    {
        GameObject gameObject = new GameObject("ExceptionCatcher");
        gameObject.AddComponent<ExceptionCatcher>();
        Application.runInBackground = true;
        SDKManager.Instance.Init();
        SDKManager.Instance.InitBridge(() =>
        {
#if UNITY_EDITOR
            SDKManager.Instance.sdkBridge = new NormalBridge();
#else
#if UNITY_ANDROID
             SDKManager.Instance.sdkBridge = new AndroidBridge();
#elif UNITY_IOS
             SDKManager.Instance.sdkBridge = new IOSBridge();
#else
             SDKManager.Instance.sdkBridge = new NormalBridge();
#endif
#endif
        });
        SDKManager.Instance.RegisterCallBack("LoginFromBox", (data) =>
        {
            if (!string.IsNullOrEmpty(data))
            {
                OpenFromBoxData openFromBoxData = JsonConvert.DeserializeObject<OpenFromBoxData>(data);
                if (openFromBoxData.ErrorCode == 0)
                {
                    SDKManager.Instance.Infos["openFromBox"] = "1";
                }
            }
        });
        SDKManager.Instance.SDKInit("", (data) =>
        {
            sdkHasInit = true;
            if (!string.IsNullOrEmpty(data))
            {
                InitData initData = JsonConvert.DeserializeObject<InitData>(data);
                if (initData.ErrorCode == 0)
                {
                    SDKManager.Instance.Infos["deviceID"] = initData.DeviceId;
                }
                else
                {
                    SDKManager.Instance.Infos["deviceID"] = "unknown";
                }
            }
            else
            {
                SDKManager.Instance.Infos["deviceID"] = "unknown";
            }
        });
        eventSystemObj = GameObject.Find("EventSystem");
        UIContainer uIContainer = GameObject.Find("Canvas").GetComponent<UIContainer>();
        uIContainer.Init();
        downloadConfirm = uIContainer.GetControl<UINode>("Dialogtongyongtishi");
        labDownloadText = uIContainer.GetControl<UILabel>("UILabel-1945296");
        btnCancelDownload = uIContainer.GetControl<UIButton>("UIButton2");
        btnCancelDownload.onClick.AddListener(OnBtnCancelDownloadClick);
        btnConfirmDownload = uIContainer.GetControl<UIButton>("UIButton1");
        btnConfirmDownload.onClick.AddListener(OnBtnConfirmDownloadClick);
        downloadFailed = uIContainer.GetControl<UINode>("DownloadFail");
        btnDownloadFailedConfirm = uIContainer.GetControl<UIButton>("UIButton111");
        btnDownloadFailedConfirm.onClick.AddListener(() =>
                {
                    Application.Quit();
                });
        imgBG = uIContainer.GetControl<UIRawImage>("UIRawImage-10221654");
        imgProgressBG = uIContainer.GetControl<UIImage>("ProgressBG");
        progressBar = uIContainer.GetControl<UIProgress>("ProgressBar");
        labUpdate = uIContainer.GetControl<UILabel>("LabUpdate");
        imgCircle = uIContainer.GetControl<UIImage>("ImgCircle");
        EventSystem.Default.AddListener(GFEvent.OnUpdateTextChanged, OnUpdateInfo);
        StartCoroutine(LoadBgAsync());
        showText = "等待网络连接";
    }
    public void OnSDKInitCallBack(string data)
    {
        sdkHasInit = true;
        if (!string.IsNullOrEmpty(data))
        {
            InitData initData = JsonConvert.DeserializeObject<InitData>(data);
            if (initData.ErrorCode == 0)
            {
                SDKManager.Instance.Infos["deviceID"] = initData.DeviceId;
            }
            else
            {
                SDKManager.Instance.Infos["deviceID"] = "unknown";
            }
        }
        else
        {
            SDKManager.Instance.Infos["deviceID"] = "unknown";
        }
    }
    private void OnBtnConfirmDownloadClick()
    {
        downloadAction?.Invoke();
        downloadAction = null;
        downloadConfirm.gameObject.SetActive(false);
    }

    private void OnBtnCancelDownloadClick()
    {
        Application.Quit();
    }

    public IEnumerator StartGame()
    {
        GF.Report.ReportAppStart();
        showText = "加载中 10%";
        string configPath = Application.streamingAssetsPath + "/config.txt";
#if UNITY_IPHONE && !UNITY_EDITOR
        configPath = "file://" + configPath;
        Debug.LogError("配置路径: " + configPath);
#endif
        using UnityWebRequest unityWebRequest = UnityWebRequest.Get(configPath);
        yield return unityWebRequest.SendWebRequest();
        if (string.IsNullOrEmpty(unityWebRequest.error))
        {
            Config config = JsonUtility.FromJson<Config>(unityWebRequest.downloadHandler.text);
            Config.Instance = config;
            if (config.resType == 1)
            {
                imgProgressBG.gameObject.SetActive(true);
                progressBar.gameObject.SetActive(true);
                yield return InitLocal();
            }
            else if (config.resType == 4)
            {
                imgProgressBG.gameObject.SetActive(true);
                progressBar.gameObject.SetActive(true);
                yield return InitLocalOffline();
            }
            else
            {
                showText = "加载中 20%";
                yield return GetCDNPath(config.getCDNPath + $"?baoming={Application.identifier}&banben={Application.version}");
                ExceptionCatcher.URL = cdn.bug_report_endpoint;
                if (cdn.type == 1)
                {
                    imgProgressBG.gameObject.SetActive(false);
                    progressBar.gameObject.SetActive(false);
                    yield return InitLocalOffline();
                }
                else
                {
                    imgProgressBG.gameObject.SetActive(true);
                    progressBar.gameObject.SetActive(true);
                    bool isGray = PlayerPrefs.GetInt("lastservergray", 0) == 1;
                    string cdnPath = isGray ? cdn.gray : cdn.cdn;
                    yield return InitWithCDN(cdnPath);
                }
            }
        }
        else
        {
            Debug.Log("获取项目配置文件失败:  " + unityWebRequest.error);
        }
    }

    private IEnumerator InitLocalOffline()
    {
        YooAssets.Initialize();
        package = YooAssets.CreatePackage("DefaultPackage");
        YooAssets.SetDefaultPackage(package);
        var decryption = new FileOffsetDecryption();
        var buildinFileSystemParams = FileSystemParameters.CreateDefaultBuildinFileSystemParameters(decryption);
        buildinFileSystemParams.AddParameter(FileSystemParametersDefine.DISABLE_CATALOG_FILE, true);
        var initParameters = new OfflinePlayModeParameters();
        initParameters.BuildinFileSystemParameters = buildinFileSystemParams;
        initParameters.BuildinFileSystemParameters.AddParameter(FileSystemParametersDefine.MANIFEST_SERVICES, new UnCompressService());
        var initOperation = package.InitializeAsync(initParameters);
        yield return initOperation;
        if (initOperation.Status == EOperationStatus.Succeed)
        {
            Debug.Log("资源包初始化成功！");
        }
        else
        {
            showText = "资源包初始化失败";
            Debug.LogError($"资源包初始化失败：{initOperation.Error}");
        }
        // 请求资源版本
        var requetVersionOp = package.RequestPackageVersionAsync();
        yield return requetVersionOp;
        if (requetVersionOp.Status != EOperationStatus.Succeed)
            Debug.LogError(requetVersionOp.Error);
        // 更新资源清单
        var updateManifestOp = package.UpdatePackageManifestAsync(requetVersionOp.PackageVersion);
        yield return updateManifestOp;
        SetProgress(1);
        EnterGame();
    }
    private IEnumerator GetCDNPath(string address)
    {
        int maxAttempts = 3;
        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            using UnityWebRequest unityWebRequest = UnityWebRequest.Get(address + "?_=" + DateTime.Now.Ticks);
            yield return unityWebRequest.SendWebRequest();
            if (string.IsNullOrEmpty(unityWebRequest.error))
            {
                cdn = JsonConvert.DeserializeObject<CDN>(unityWebRequest.downloadHandler.text);
                if (cdn.ErrorCode == 0)
                {
                    Debug.Log("cdnPath   " + unityWebRequest.downloadHandler.text);
                }
                else
                {
                    showText = "获取游戏版本错误 " + cdn.ErrorCode;
                    Debug.Log("获取cdn地址错误:  " + cdn.ErrorCode);
                }
                yield break;
            }
            else
            {
                showText = "获取游戏版本失败 " + unityWebRequest.error;
                Debug.Log("获取cdn地址失败:  " + unityWebRequest.error);
            }
            if (attempt < maxAttempts)
            {
                Debug.Log($"GetCDNPath retry after 1s");
                yield return new WaitForSeconds(1f);
            }
            else
            {
                showText = "获取游戏版本失败,已超过最大尝试次数";
            }
        }
    }
    private void OnUpdateInfo(string obj)
    {
        showText = obj;
    }
    private IEnumerator InitLocal()
    {
        YooAssets.Initialize();
        package = YooAssets.CreatePackage("DefaultPackage");
        YooAssets.SetDefaultPackage(package);

#if UNITY_EDITOR
        // Rebuild locations from current collectors before opening the simulated package.
        var build = EditorSimulateModeHelper.SimulateBuild(package.PackageName);
        if (string.IsNullOrEmpty(build?.PackageRootDirectory))
        {
            Debug.LogError("YooAsset simulation did not produce a package directory.");
            yield break;
        }
        var packageRoot = build.PackageRootDirectory;
#elif UNITY_ANDROID
        var packageRoot = $"Bundles/Android/DefaultPackage/Simulate";
#elif UNITY_IPHONE
        var packageRoot = $"Bundles/iOS/DefaultPackage/Simulate";
#elif UNITY_OPENHARMONY
        var packageRoot = $"Bundles/OpenHarmony/DefaultPackage/Simulate";
#else
        var packageRoot = $"Bundles/StandaloneWindows64/DefaultPackage/Simulate";
#endif
        var editorFileSystemParams = FileSystemParameters.CreateDefaultEditorFileSystemParameters(packageRoot);
        var initParameters = new EditorSimulateModeParameters();
        initParameters.EditorFileSystemParameters = editorFileSystemParams;
        var initOperation = package.InitializeAsync(initParameters);
        yield return initOperation;
        if (initOperation.Status != EOperationStatus.Succeed)
        {
            Debug.LogError(initOperation.Error);
            yield break;
        }
        var version = package.RequestPackageVersionAsync();
        yield return version;
        if (version.Status != EOperationStatus.Succeed)
        {
            Debug.LogError(version.Error);
            yield break;
        }
        var manifest = package.UpdatePackageManifestAsync(version.PackageVersion);
        yield return manifest;
        if (manifest.Status != EOperationStatus.Succeed)
        {
            Debug.LogError(manifest.Error);
            yield break;
        }

        SetProgress(1);
        EnterGame();
    }
    public IEnumerator InitWithCDN(string cdn)
    {
        if (string.IsNullOrEmpty(cdn))
        {
            Debug.LogError("cdn地址错误！");
            yield break;
        }
        showText = "加载中 30%";
        YooAssets.Initialize();
        package = YooAssets.CreatePackage("DefaultPackage");
        YooAssets.SetDefaultPackage(package);
        //var initParameters = new OfflinePlayModeParameters();
        //yield return package.InitializeAsync(initParameters);
        showText = "加载中 40%";
        yield return new WaitForEndOfFrame();
        SetProgress(0.1f);
        IRemoteServices remoteServices = new RemoteServices(cdn, cdn);
        var decryption = new FileOffsetDecryption();
        var cacheFileSystemParams = FileSystemParameters.CreateDefaultCacheFileSystemParameters(remoteServices, decryption);
        var buildinFileSystemParams = FileSystemParameters.CreateDefaultBuildinFileSystemParameters(decryption);

        var initParameters = new HostPlayModeParameters();
        initParameters.BuildinFileSystemParameters = buildinFileSystemParams;
        initParameters.CacheFileSystemParameters = cacheFileSystemParams;
        initParameters.CacheFileSystemParameters.AddParameter(FileSystemParametersDefine.MANIFEST_SERVICES, new UnCompressService());
        initParameters.BuildinFileSystemParameters.AddParameter(FileSystemParametersDefine.MANIFEST_SERVICES, new UnCompressService());
        var initOperation = package.InitializeAsync(initParameters);
        yield return initOperation;
        SetProgress(0.2f);
        if (initOperation.Status == EOperationStatus.Succeed)
        {
            Debug.Log("资源包初始化成功！");
            var operation = package.RequestPackageVersionAsync();
            yield return operation;
            SetProgress(0.3f);
            if (operation.Status == EOperationStatus.Succeed)
            {
                showText = "加载中 50%";
                //更新成功
                string packageVersion = operation.PackageVersion;
                Debug.Log($"Updated package Version : {packageVersion}");
                var operation1 = package.UpdatePackageManifestAsync(packageVersion);
                yield return operation1;
                SetProgress(1);
                if (operation1.Status == EOperationStatus.Succeed)
                {
                    //更新成功
                    Debug.Log("更新资源清单成功！");
                    showText = "加载中 60%";
                    StartCoroutine(Download());
                }
                else
                {
                    showText = "更新资源清单失败";
                    //更新失败
                    Debug.LogError(operation1.Error);
                }
            }
            else
            {
                showText = "资源包初始化失败";
                //更新失败
                Debug.LogError(operation.Error);
            }
        }
        else
        {
            Debug.LogError($"资源包初始化失败：{initOperation.Error}");
        }
    }
    private IEnumerator Download()
    {
        GF.Report.ReportHotUpdateStart();

        int downloadingMaxNum = 10;
        int failedTryAgain = 3;
        var package = YooAssets.GetPackage("DefaultPackage");
        //var downloader = package.CreateResourceDownloader(downloadingMaxNum, failedTryAgain);
        var downloader = package.CreateResourceDownloader(downloadingMaxNum, failedTryAgain);
        //没有需要下载的资源
        if (downloader.TotalDownloadCount == 0)
        {
            EnterGame();
            yield break;
        }

        //需要下载的文件总数和总大小
        int totalDownloadCount = downloader.TotalDownloadCount;
        long totalDownloadBytes = downloader.TotalDownloadBytes;

        //注册回调方法
        downloader.DownloadErrorCallback = OnDownloadErrorFunction;
        downloader.DownloadUpdateCallback = OnDownloadProgressUpdateFunction;
        downloader.DownloadFinishCallback = OnDownloadOverFunction;
        downloader.DownloadFileBeginCallback = OnStartDownloadFileFunction;

        if (Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork)
        {
            downloadConfirm.gameObject.SetActive(false);
            StartCoroutine(DownloadInternal(downloader));
        }
        else
        {
            downloadConfirm.gameObject.SetActive(true);
            labDownloadText.LabelText = $"当前处于非wifi环境，是否继续下载？\n需要下载{(double)totalDownloadBytes / (1024 * 1024):F2}m的资源";
            downloadAction = () =>
            {
                StartCoroutine(DownloadInternal(downloader));
            };
        }
    }
    private IEnumerator DownloadInternal(ResourceDownloaderOperation downloader)
    {
        float startTime = Time.realtimeSinceStartup;
        long totalDownloadBytes = downloader.TotalDownloadBytes;
        //开启下载
        downloader.BeginDownload();
        yield return downloader;

        //检测下载结果
        if (downloader.Status == EOperationStatus.Succeed)
        {
            GF.Report.ReportHotUpdateEnd((int)(Time.realtimeSinceStartup - startTime), (int)(totalDownloadBytes / (1024f * 1024)));
            //下载成功
            EnterGame();
        }
        else
        {
            //下载失败
            downloadFailed.gameObject.SetActive(true);
        }
    }
    private void OnStartDownloadFileFunction(DownloadFileData data)
    {

    }

    private void OnDownloadOverFunction(DownloaderFinishData data)
    {

    }

    private void OnDownloadProgressUpdateFunction(DownloadUpdateData data)
    {
        SetProgress((float)data.CurrentDownloadBytes / data.TotalDownloadBytes);
        progressBar.Progress = (float)data.CurrentDownloadBytes / data.TotalDownloadBytes;
        showText = $"资源下载中{(double)data.CurrentDownloadBytes / (1024 * 1024):F2}/{(double)data.TotalDownloadBytes / (1024 * 1024):F2}m ({data.CurrentDownloadCount}/{data.TotalDownloadCount})";
    }

    private void OnDownloadErrorFunction(DownloadErrorData data)
    {

    }

    // private void OnStartDownloadFileFunction(string fileName, long sizeBytes)
    // {
    // }

    // private void OnDownloadOverFunction(bool isSucceed)
    // {
    // }

    // private void OnDownloadProgressUpdateFunction(int totalDownloadCount, int currentDownloadCount, long totalDownloadBytes, long currentDownloadBytes)
    // {
    //     SetProgress((float)currentDownloadBytes / totalDownloadBytes);
    //     // imgProgressBar.fillAmount = (float)currentDownloadBytes / totalDownloadBytes;
    //     showText = $"资源下载中{(double)currentDownloadBytes / (1024 * 1024):F2}/{(double)totalDownloadBytes / (1024 * 1024):F2}m ({currentDownloadCount}/{totalDownloadCount})";
    // }
    private void SetProgress(float progress)
    {
        progressBar.Progress = progress;
    }
    // private void OnDownloadErrorFunction(string fileName, string error)
    // {
    // }

    private async void EnterGame()
    {
        Debug.Log("更新完毕");
        eventSystemObj.SetActive(false);
        showText = "加载中 100%";
        Assembly gameAssembly = null;
#if UNITY_EDITOR
        await Task.Delay(0);
        foreach (var item in AppDomain.CurrentDomain.GetAssemblies())
        {
            if (item.GetName().Name == "Game")
            {
                gameAssembly = item;
                break;
            }
        }
#else
        AssetHandle handle = package.LoadAssetAsync<TextAsset>("Assets/ResourcesAB/AOTAssembly/allaot.txt");
        await handle.Task;
        string strAot = (handle.AssetObject as TextAsset).text;
        handle.Release();
        string[] dlls = strAot.Split('|');
        foreach (var item in dlls)
        {
            if (string.IsNullOrEmpty(item)) continue;
            handle = package.LoadAssetAsync<TextAsset>($"Assets/ResourcesAB/AOTAssembly/{item}.bytes");
            await handle.Task;
            byte[] dBytes = (handle.AssetObject as TextAsset).bytes;
            handle.Release();
            // 加载assembly对应的dll，会自动为它hook。一旦aot泛型函数的native函数不存在，用解释器版本代码
            LoadImageErrorCode err = RuntimeApi.LoadMetadataForAOTAssembly(dBytes, HomologousImageMode.SuperSet);
        }
        byte[] behaviourDllBytes =await LoadDllBytes("Assets/ResourcesAB/Code/Bind.dll.bytes");
        byte[] behaviourPdbBytes =await LoadDllBytes("Assets/ResourcesAB/Code/Bind.pdb.bytes");
        byte[] gameDllBytes =await LoadDllBytes("Assets/ResourcesAB/Code/Game.dll.bytes");
        byte[] pdbDllBytes =await LoadDllBytes("Assets/ResourcesAB/Code/Game.pdb.bytes");
        Assembly.Load(Decryption(behaviourDllBytes), behaviourPdbBytes);
        gameAssembly = Assembly.Load(Decryption(gameDllBytes), pdbDllBytes);
#endif
        object instance = gameAssembly.GetType("Game").GetProperty("Instance").GetValue(null);
        Type gameType = instance.GetType();
        gameType.GetMethod("RegisterModulesAsync").Invoke(instance, new object[] { package });
    }
    private async Task<byte[]> LoadDllBytes(string path)
    {
        string[] strs = path.Split("/");
        string fileName = strs[strs.Length - 1];
        string streamingPath = Application.streamingAssetsPath + "/" + fileName;
#if UNITY_ANDROID
        using UnityWebRequest unityWebRequest = UnityWebRequest.Get(streamingPath);
        await unityWebRequest.SendWebRequest();
        if (string.IsNullOrEmpty(unityWebRequest.error))
        {
            return unityWebRequest.downloadHandler.data;
        }
#else
        if (File.Exists(streamingPath))
        {
            return File.ReadAllBytes(streamingPath);
        }
#endif
        AssetHandle handle = package.LoadAssetSync<TextAsset>(path);
        byte[] bytes = (handle.AssetObject as TextAsset).bytes;
        handle.Release();
        return bytes;
    }
    private byte[] Decryption(byte[] bytes)
    {
        int key = 135;
        for (int i = 0; i < bytes.Length; i++)
        {
            bytes[i] = (byte)(bytes[i] ^ key);
        }
        return bytes;
    }
    /// <summary>
    /// 网络可达性
    /// </summary>
    /// <returns></returns>
    public bool IsNetworkReachability()
    {
        switch (Application.internetReachability)
        {
            case NetworkReachability.ReachableViaLocalAreaNetwork:
                return true;
            case NetworkReachability.ReachableViaCarrierDataNetwork:
                return true;
            default:
                return false;
        }
    }
    private void Update()
    {
        if (null != labUpdate)
        {
            labUpdate.LabelText = showText;
        }
        if (!started && IsNetworkReachability() && sdkHasInit)
        {
            started = true;
            StartCoroutine(StartGame());
        }
        imgCircle.transform.Rotate(new Vector3(0, 0, -10 * 30 * Time.deltaTime));
    }
    public IEnumerator LoadBgAsync()
    {
        string loadingPath = Application.streamingAssetsPath + "/loading.jpg";
#if UNITY_IPHONE && !UNITY_EDITOR
        loadingPath = "file://" + loadingPath;
        Debug.LogError("loading图片路径: " + loadingPath);
#endif
        using UnityWebRequest unityWebRequest = UnityWebRequestTexture.GetTexture(loadingPath);
        yield return unityWebRequest.SendWebRequest();
        imgBG.targetTexture = ((DownloadHandlerTexture)unityWebRequest.downloadHandler).texture;
        imgBG.color = new Color(1, 1, 1, 1);
    }
    private void OnDestroy()
    {
        StopAllCoroutines();
    }
    /// <summary>
	/// 远端资源地址查询服务类
	/// </summary>
	private class RemoteServices : IRemoteServices
    {
        private readonly string _defaultHostServer;
        private readonly string _fallbackHostServer;

        public RemoteServices(string defaultHostServer, string fallbackHostServer)
        {
            _defaultHostServer = defaultHostServer;
            _fallbackHostServer = fallbackHostServer;
        }
        string IRemoteServices.GetRemoteMainURL(string fileName)
        {
            return $"{_defaultHostServer}/{fileName}";
        }
        string IRemoteServices.GetRemoteFallbackURL(string fileName)
        {
            return $"{_fallbackHostServer}/{fileName}";
        }
    }
    /// <summary>
    /// 资源文件解密服务类
    /// </summary>
    public class FileOffsetDecryption : IDecryptionServices
    {
        private static ulong GetFileOffset()
        {
            return 4;
        }

        public DecryptResult LoadAssetBundle(DecryptFileInfo fileInfo)
        {
            DecryptResult decryptResult = new DecryptResult();
            decryptResult.Result = AssetBundle.LoadFromFile(fileInfo.FileLoadPath, fileInfo.FileLoadCRC, GetFileOffset());
            return decryptResult;
        }

        public DecryptResult LoadAssetBundleAsync(DecryptFileInfo fileInfo)
        {
            DecryptResult decryptResult = new DecryptResult();
            decryptResult.CreateRequest = AssetBundle.LoadFromFileAsync(fileInfo.FileLoadPath, fileInfo.FileLoadCRC, GetFileOffset());
            return decryptResult;
        }

        public DecryptResult LoadAssetBundleFallback(DecryptFileInfo fileInfo)
        {
            throw new NotImplementedException();
        }

        public byte[] ReadFileData(DecryptFileInfo fileInfo)
        {
            throw new NotImplementedException();
        }

        public string ReadFileText(DecryptFileInfo fileInfo)
        {
            throw new NotImplementedException();
        }
    }
    public class CDN
    {
        public int ErrorCode;
        public string cdn;
        public string gray;
        /// <summary>
        /// 0正式 1审核
        /// </summary>
        public int type;
        public string bug_report_endpoint;
    }
}
