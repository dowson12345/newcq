using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using YooAsset;

public class AssetMgr
{
        public ResourcePackage Package { get; set; }
        private static AssetMgr instance;
        public static AssetMgr Instance => instance ?? (instance = new AssetMgr());
        public const string UIPath = "Assets/ResourcesAB/NewCqUI/";
        public const string WorldPath = "Assets/ResourcesAB/NewCqWorld/";
        public const string DataPath = "Assets/ResourcesAB/NewCqData/";

        // Only shared, session-long assets. Tiles and data files own short-lived handles.
        private readonly Dictionary<string, AssetHandle> shared = new Dictionary<string, AssetHandle>();

        public T LoadShared<T>(string address) where T : UnityEngine.Object
        {
                if (!shared.TryGetValue(address, out var handle))
                {
                        handle = Package.LoadAssetSync<T>(address);
                        if (!handle.AssetObject)
                        {
                                handle.Release();
                                throw new InvalidOperationException("Missing asset: " + address);
                        }
                        shared.Add(address, handle);
                }
                return (T)handle.AssetObject;
        }

        public void ReleaseShared()
        {
                foreach (var handle in shared.Values)
                        if (handle.IsValid) handle.Release();
                shared.Clear();
        }

        public AssetHandle LoadAsset(string address)
        {
                return Package.LoadAssetSync<UnityEngine.Object>(address);
        }
        public async void LoadAssetWithCallback(string address, Action<AssetHandle> loadDone)
        {
                AssetHandle loaded = await LoadAssetAsync(address);
                //#if UNITY_EDITOR
                //        await Task.Delay(UnityEngine.Random.Range(50, 200));
                //#endifE
                loadDone?.Invoke(loaded);
        }
        public async Task<AssetHandle> LoadAssetAsync(string address)
        {
                AssetHandle handle = Package.LoadAssetAsync<UnityEngine.Object>(address);
                await handle.Task;
#if UNITY_EDITOR
                await Task.Delay(UnityEngine.Random.Range(10, 20));
#endif
                return handle;
        }
        /// <summary>
        ///  增加方便中断加载
        /// </summary>
        /// <param name="address"></param>
        /// <param name="loadDone"></param>
        /// <returns></returns>
        public async Task<AssetHandle> LoadAssetAsync(string address, Action<AssetHandle> loadDone)
        {
                AssetHandle handle = Package.LoadAssetAsync<UnityEngine.Object>(address);
                await handle.Task;
#if UNITY_EDITOR
                await Task.Delay(UnityEngine.Random.Range(10, 20));
#endif
                loadDone?.Invoke(handle);
                return handle;
        }

        public SceneHandle LoadScene(string address, LoadSceneMode sceneMode = LoadSceneMode.Single)
        {
                return Package.LoadSceneSync(address, sceneMode);
        }
        public async void LoadSceneWithCallback(string address, Action<SceneHandle> loadDone, LoadSceneMode sceneMode = LoadSceneMode.Single)
        {
                SceneHandle loaded = await LoadSceneAsync(address, sceneMode);
                //#if UNITY_EDITOR
                //        await Task.Delay(UnityEngine.Random.Range(50, 200));
                //#endif
                loadDone?.Invoke(loaded);
        }
        public async Task<SceneHandle> LoadSceneAsync(string address, LoadSceneMode sceneMode = LoadSceneMode.Single)
        {
                SceneHandle handle = Package.LoadSceneAsync(address, sceneMode);
                await handle.Task;
#if UNITY_EDITOR
                await Task.Delay(UnityEngine.Random.Range(10, 20));
#endif
                return handle;
        }
        public AssetHandle LoadSprite(string address)
        {
                return Package.LoadAssetSync<UnityEngine.Sprite>(address);
        }
        public async Task<AssetHandle> LoadSpriteAsync(string address)
        {
                AssetHandle handle = Package.LoadAssetAsync<UnityEngine.Sprite>(address);
                await handle.Task;
#if UNITY_EDITOR
                await Task.Delay(UnityEngine.Random.Range(1, 10));
#endif
                return handle;
        }
        public async void LoadSpriteWithCallBack(string address, Action<AssetHandle> loadDone)
        {
                AssetHandle handle = await LoadSpriteAsync(address);
                await handle.Task;
#if UNITY_EDITOR
                await Task.Delay(UnityEngine.Random.Range(50, 200));
#endif
                loadDone?.Invoke(handle);
        }
        public async void LoadSubAssetWithCallback<T>(string address, Action<SubAssetsHandle> loadDone) where T : UnityEngine.Object
        {
                SubAssetsHandle subAssetsOperationHandle = await LoadSubAssetsAsync<T>(address);
#if UNITY_EDITOR
                await Task.Delay(UnityEngine.Random.Range(50, 200));
#endif
                loadDone?.Invoke(subAssetsOperationHandle);
        }
        public async Task<SubAssetsHandle> LoadSubAssetsAsync<T>(string address) where T : UnityEngine.Object
        {
                SubAssetsHandle handle = Package.LoadSubAssetsAsync<T>(address);
                await handle.Task;
#if UNITY_EDITOR
                await Task.Delay(UnityEngine.Random.Range(50, 200));
#endif
                return handle;
        }
        public void UnloadAsset(string address)
        {
                Package.TryUnloadUnusedAsset(address);
        }
        public async Task UnloadUnusedAssetsAsync()
        {
                await Package.UnloadUnusedAssetsAsync().Task;
        }
}
