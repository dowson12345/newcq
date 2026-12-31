using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using YooAsset;

namespace NewCq
{
    internal sealed class MapTileLayer : IDisposable
    {
        const int TileSize = MapBounds.TileSize;
        readonly RectTransform parent;
        readonly string folder;
        readonly Dictionary<Vector2Int, Tile> loaded = new Dictionary<Vector2Int, Tile>();
        readonly List<Vector2Int> expired = new List<Vector2Int>();
        readonly Stack<Tile> pool = new Stack<Tile>();
        RectInt visible;

        public MapTileLayer(RectTransform parent, string folder)
        {
            this.parent = parent;
            this.folder = folder;
        }

        public void RefreshTiles(RectInt next)
        {
            if (next.Equals(visible)) return;

            // Keep previously visited neighbours for quick reversals.
            RectInt keep = new RectInt(next.x - 1, next.y - 1, next.width + 2, next.height + 2);
            RecycleOutside(keep);
            foreach (Vector2Int key in next.allPositionsWithin)
            {
                if (loaded.ContainsKey(key)) continue;
                LoadTile(key);
            }
            visible = next;
        }

        void RecycleOutside(RectInt keep)
        {
            expired.Clear();
            foreach (Vector2Int key in loaded.Keys)
            {
                if (!keep.Contains(key)) expired.Add(key);
            }

            foreach (Vector2Int key in expired)
            {
                Tile tile = loaded[key];
                loaded.Remove(key);
                tile.ReleaseTexture();
                pool.Push(tile);
            }
        }

        void LoadTile(Vector2Int key)
        {
            Tile tile;
            if (pool.Count > 0)
                tile = pool.Pop();
            else
                tile = new Tile(parent);

            string path = folder + key.x + "_" + key.y + ".jpg";
            tile.Bind(key, path);
            loaded.Add(key, tile);
        }

        public void Dispose()
        {
            // The world canvas owns all nodes, including the idle ones.
            foreach (Tile tile in loaded.Values)
                tile.ReleaseTexture();
            loaded.Clear();
            pool.Clear();
        }

        sealed class Tile
        {
            readonly RawImage image;
            AssetHandle handle;

            public Tile(RectTransform parent)
            {
                GameObject node = new GameObject("Tile", typeof(RectTransform), typeof(RawImage));
                image = node.GetComponent<RawImage>();
                image.raycastTarget = false;
                RectTransform rect = image.rectTransform;
                rect.SetParent(parent, false);
                rect.anchorMin = Vector2.up;
                rect.anchorMax = Vector2.up;
                rect.pivot = Vector2.up;
                rect.sizeDelta = Vector2.one * TileSize;
            }

            public void Bind(Vector2Int key, string path)
            {
                handle = AssetMgr.Instance.LoadAsset(path);
                image.rectTransform.anchoredPosition = new Vector2(key.x * TileSize, -key.y * TileSize);
                image.texture = handle.AssetObject as Texture2D;
                image.enabled = image.texture != null;
            }

            public void ReleaseTexture()
            {
                if (image != null)
                {
                    image.enabled = false;
                    image.texture = null;
                }
                string path = handle.GetAssetInfo().AssetPath;
                handle.Release();
                handle = null;
                if (!string.IsNullOrEmpty(path)) AssetMgr.Instance.UnloadAsset(path);
            }
        }
    }
}
