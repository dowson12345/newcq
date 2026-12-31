using System;
using UnityEngine;
using UnityEngine.UI;
using YooAsset;
using System.Collections.Generic;

namespace NewCq
{
    internal sealed class MapManager : IDisposable
    {
        public const float CellWidth = 48f;
        public const float CellHeight = 32f;
        readonly CameraMgr cameraMgr = Game.Instance.CameraMgr;
        WorldLayer mapLayer;
        readonly List<RawImage> portals = new List<RawImage>();
        int portalFrame = -1;
        MapTileLayer tiles;
        public Vector2 Extent { get; private set; }

        public bool Alive { get { return mapLayer != null && mapLayer.Alive; } }
        public string RadarPath { get; private set; }
        public string Name { get; private set; }
        public int Width { get; private set; }
        public Grid Grid { get; private set; }

        public Vector2 Open(Entry.EnterMapRsp map)
        {
            Dispose();
            string folder = ResolveFolder(map.MapId);
            Grid grid = LoadGrid(folder);
            int spawn = grid.Nearest(map.X, map.Y);
            if (spawn < 0)
                throw new InvalidOperationException("No walkable cell: " + folder);

            Grid = grid;
            Width = grid.Width;
            Extent = new Vector2(grid.Width * CellWidth, grid.Height * CellHeight);
            mapLayer = new WorldLayer("Map", "Terrain", Extent, -100, false);
            var ground = mapLayer.Content.gameObject.AddComponent<RawImage>();
            ground.color = Color.black;
            ground.raycastTarget = false;
            var tileRoot = new GameObject("Tiles", typeof(RectTransform)).GetComponent<RectTransform>();
            tileRoot.SetParent(mapLayer.Content, false);
            tileRoot.anchorMin = tileRoot.anchorMax = tileRoot.pivot = Vector2.up;
            tileRoot.anchoredPosition = Vector2.zero;
            tileRoot.sizeDelta = Extent;
            tiles = new MapTileLayer(tileRoot, folder);
            return Point(spawn);
        }

        string ResolveFolder(uint id)
        {
            string resource = id.ToString();
            Name = resource;
            Catalog.Row info = Catalog.Find("mapinfo", id);
            if (info != null)
            {
                if (info.name != null) Name = info.name;
                if (info.resource != null) resource = info.resource;
            }
            RadarPath = AssetMgr.WorldPath + resource + "_radar.jpg";
            return AssetMgr.WorldPath + resource + "/";
        }

        static Grid LoadGrid(string folder)
        {
            using (AssetHandle handle = AssetMgr.Instance.LoadAsset(folder + "grid.bytes"))
            {
                TextAsset data = handle.AssetObject as TextAsset;
                if (data == null)
                    throw new InvalidOperationException("Missing map: " + folder);
                return Grid.FromBytes(data.bytes, folder);
            }
        }

        public void AddPortal(Vector2 point)
        {
            var image = new GameObject("Portal", typeof(RectTransform)).AddComponent<RawImage>();
            var rect = image.rectTransform;
            rect.SetParent(mapLayer.Content, false);
            rect.anchorMin = rect.anchorMax = Vector2.up;
            rect.pivot = new Vector2(.5f, 64f / 224f);
            rect.sizeDelta = new Vector2(200, 224);
            rect.anchoredPosition = new Vector2(point.x, -point.y);
            image.raycastTarget = false;
            image.texture = AssetMgr.Instance.LoadShared<Texture2D>(AssetMgr.WorldPath + "portalFx.png");
            image.uvRect = PortalFrame(Mathf.Max(0, portalFrame));
            portals.Add(image);
        }

        static Rect PortalFrame(int frame) => new Rect((frame % 5) * .2f, frame < 5 ? .5f : 0f, .2f, .5f);

        public void Tick()
        {
            if (portals.Count == 0) return;
            int frame = Mathf.FloorToInt(Time.unscaledTime * 12) % 10;
            if (frame == portalFrame) return;
            portalFrame = frame;
            foreach (var portal in portals) portal.uvRect = PortalFrame(frame);
        }

        public Vector2 Point(int cell)
        {
            float x = (cell % Width + .5f) * CellWidth;
            float y = (cell / Width + .5f) * CellHeight;
            return new Vector2(x, y);
        }

        public Vector2 ScreenToMap(Vector2 screen)
        {
            return cameraMgr.ScreenToMap(screen);
        }

        internal void ApplyViewport(Vector2 origin, float scale, RectInt visible)
        {
            mapLayer.ApplyViewport(origin, scale);
            tiles.RefreshTiles(visible);
        }

        public void Dispose()
        {
            cameraMgr.Unbind(this);
            if (tiles != null) tiles.Dispose();
            portals.Clear();
            portalFrame = -1;
            mapLayer?.Dispose();
            mapLayer = null;
            tiles = null;
            Grid = null;
        }
    }
}
