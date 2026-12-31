using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
public class ExceptionInfo
{
    /// <summary>
    /// 时间戳
    /// </summary>
    public long time;
    /// <summary>
    /// 日志类型 :Exception,Error
    /// </summary>
    public string logType;
    /// <summary>
    /// 堆栈
    /// </summary>
    public string stackTrace;
    /// <summary>
    /// log字符串
    /// </summary>
    public string logString;
    /// <summary>
    /// 角色名,可能为空
    /// </summary>
    public string roleName = string.Empty;
    /// <summary>
    /// 账号名可能为空
    /// </summary>
    public string account = string.Empty;
    /// <summary>
    /// 这条日志的数量，同一个堆栈的日志周期内只记录一次，数量加一
    /// </summary>
    public int count = 0;
}
public class ExceptionCatcher : MonoBehaviour
{
    public static bool CatchOpen { get; set; } = true;
    public static string RoleName { get; set; } = string.Empty;
    public static string Account { get; set; } = string.Empty;
    public static int CheckInterval { get; set; } = 3000;
    public static int StackLength { get; set; } = 300;
    public static string URL { get; set; }
    private ConcurrentDictionary<int, ExceptionInfo> infos;
    private ConcurrentQueue<ExceptionInfo> freeInfosQueue;
    private ConcurrentQueue<string> sendStrs;
    void Start()
    {
        DontDestroyOnLoad(gameObject);
        infos = new ConcurrentDictionary<int, ExceptionInfo>();
        freeInfosQueue = new ConcurrentQueue<ExceptionInfo>();
        sendStrs = new ConcurrentQueue<string>();
        Application.logMessageReceivedThreaded -= HandleLogThreaded;
        Application.logMessageReceivedThreaded += HandleLogThreaded;
        Task.Run(HandleExceptionAsycn);
    }
    private void HandleExceptionAsycn()
    {
        while (true)
        {
            if (infos.Count > 0)
            {
                foreach (var item in infos)
                {
                    sendStrs.Enqueue(JsonConvert.SerializeObject(item.Value));
                    RecycleInfo(item.Value);
                }
                infos.Clear();
            }
            Thread.Sleep(CheckInterval);
        }
    }
    private void HandleLogThreaded(string logString, string stackTrace, LogType type)
    {
        if (!CatchOpen) return;
        if (type == LogType.Exception || type == LogType.Error)
        {
            SaveException(logString, stackTrace, type.ToString());
        }
    }
    private ExceptionInfo FetchInfo()
    {
        if (freeInfosQueue.TryDequeue(out ExceptionInfo result))
        {
            return result;
        }
        return new ExceptionInfo();
    }
    private void RecycleInfo(ExceptionInfo info)
    {
        info.count = 0;
        info.logString = string.Empty;
        info.logType = string.Empty;
        info.roleName = string.Empty;
        info.stackTrace = string.Empty;
        info.time = 0;
        info.account = string.Empty;
        freeInfosQueue.Enqueue(info);
    }
    private void SaveException(string message, string stackTrace, string type)
    {
        try
        {
            int hash = stackTrace.GetHashCode();
            if (infos.TryGetValue(hash, out var existingInfo))
            {
                existingInfo.count += 1;
                return;
            }
            ExceptionInfo exceptionInfo = FetchInfo();
            infos.TryAdd(hash, exceptionInfo);
            exceptionInfo.roleName = RoleName;
            exceptionInfo.account = Account;
            exceptionInfo.time = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            exceptionInfo.logType = type;
            exceptionInfo.stackTrace = stackTrace.Length < StackLength ? stackTrace : stackTrace.Substring(0, StackLength);
            exceptionInfo.logString = message;
            exceptionInfo.count = 1;
        }
        catch (Exception ex)
        {
            Debug.LogError("SaveException failed: " + ex);
        }
    }
    void OnDestroy()
    {
        Application.logMessageReceivedThreaded -= HandleLogThreaded;
    }
    private void Update()
    {
        if (sendStrs.Count > 0)
        {
            if (sendStrs.TryDequeue(out var json))
            {
                if (!string.IsNullOrEmpty(URL))
                {
#if UNITY_EDITOR
                    Debug.Log("Send!!!!!!!!!!    " + json);
#endif
                    StartCoroutine(SendOne(json));
                }
            }
        }
    }
    private IEnumerator SendOne(string str)
    {
        using UnityWebRequest request = PostJson(URL, str);
        yield return request.SendWebRequest();
    }
    public UnityWebRequest PostJson(string url, string jsonData)
    {
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonData);
        UnityWebRequest webRequest = new UnityWebRequest(url, "POST");
        webRequest.useHttpContinue = false;
        webRequest.uploadHandler = new UploadHandlerRaw(bodyRaw);
        webRequest.downloadHandler = new DownloadHandlerBuffer();
        webRequest.timeout = 5;
        return webRequest;
    }
}
