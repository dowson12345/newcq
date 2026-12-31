using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class TipsMgr
{
    readonly Queue<string> pending = new Queue<string>();
    float remaining;
    public void Init() => pending.Clear();
    public void ShowTip(string message) => pending.Enqueue(message);
    public void OnUpdate(float deltaTime)
    {
        remaining -= deltaTime;
        if (remaining > 0 || pending.Count == 0 || NewCq.Client.Current == null) return;
        NewCq.Client.Current.Message(pending.Dequeue());
        remaining = 2;
    }
}

public class I18N
{
    readonly Dictionary<int, string> strings = new Dictionary<int, string>();
    public async Task InitAsync()
    {
        const string path = AssetMgr.DataPath + "i18n.json";
        if (!AssetMgr.Instance.Package.CheckLocationValid(path)) return;
        using var handle = await AssetMgr.Instance.LoadAssetAsync(path);
        if (!(handle.AssetObject is TextAsset asset)) return;
        foreach (var row in JsonUtility.FromJson<Table>(asset.text).rows) strings[row.id] = row.name;
    }
    [System.Serializable] class Table { public NewCq.Catalog.Row[] rows = null; }
    public string GetStr(int id) => strings.TryGetValue(id, out var text) ? text : string.Empty;
}
