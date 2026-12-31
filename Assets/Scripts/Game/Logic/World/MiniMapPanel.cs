using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using YooAsset;

namespace NewCq
{
    internal sealed class MiniMapPanel
    {
        const int MaxZoom = 4;
        readonly TMP_Text title;
        readonly TMP_Text coordinates;
        readonly TMP_Text zoomLabel;
        readonly RectTransform viewport;
        readonly Image mapImage;
        readonly RectTransform mapRect;
        readonly RectTransform marker;

        AssetHandle radarHandle;
        PlayerActor player;
        int zoom = 1;
        Vector2Int lastCell;

        public MiniMapPanel(Transform root)
        {
            Transform frame = root.Find("Imageditu");
            title = root.Find("Textdangqianditu").GetComponent<TMP_Text>();
            coordinates = frame.Find("Textzuobiao").GetComponent<TMP_Text>();
            zoomLabel = frame.Find("Textquyu").GetComponent<TMP_Text>();
            viewport = frame.Find("MapMask").GetComponent<RectTransform>();
            mapImage = viewport.Find("minimap").GetComponent<Image>();
            mapRect = mapImage.rectTransform;

            ConfigureMapImage();
            marker = CreatePlayerMarker();
            RegisterMapClick(frame.Find("OpenMapBtn").GetComponent<Image>());
            RegisterZoomButton();
        }

        void ConfigureMapImage()
        {
            mapImage.type = Image.Type.Simple;
            mapImage.preserveAspect = false;
            mapImage.raycastTarget = false;
            mapImage.color = Color.white;

            // 地图和标记都以图片左上角为参考点，缩放后无需额外补偿中心偏移。
            mapRect.anchorMin = Vector2.up;
            mapRect.anchorMax = Vector2.up;
            mapRect.pivot = Vector2.up;
        }

        RectTransform CreatePlayerMarker()
        {
            GameObject node = new GameObject("PlayerMarker", typeof(RectTransform), typeof(Image));
            Image dot = node.GetComponent<Image>();
            dot.raycastTarget = false;
            dot.color = new Color(0.2f, 1f, 0.65f);

            RectTransform rect = dot.rectTransform;
            rect.SetParent(mapRect, false);
            rect.anchorMin = Vector2.up;
            rect.anchorMax = Vector2.up;
            rect.sizeDelta = new Vector2(9, 9);
            rect.localRotation = Quaternion.Euler(0, 0, 45);

            Outline outline = node.AddComponent<Outline>();
            outline.effectColor = Color.black;
            outline.effectDistance = Vector2.one * 1.5f;
            return rect;
        }

        void RegisterMapClick(Image clickArea)
        {
            clickArea.raycastTarget = true;
            EventTrigger trigger = clickArea.GetComponent<EventTrigger>();
            if (trigger == null)
                trigger = clickArea.gameObject.AddComponent<EventTrigger>();

            EventTrigger.Entry click = new EventTrigger.Entry();
            click.eventID = EventTriggerType.PointerClick;
            click.callback.AddListener(OnMapClick);
            trigger.triggers.Add(click);
        }

        void RegisterZoomButton()
        {
            zoomLabel.transform.SetAsLastSibling();
            zoomLabel.raycastTarget = true;
            Button button = zoomLabel.GetComponent<Button>();
            if (button == null)
                button = zoomLabel.gameObject.AddComponent<Button>();
            button.targetGraphic = zoomLabel;
            button.onClick.AddListener(OnZoomClick);
        }

        public void Bind(PlayerActor actor)
        {
            Unbind();
            player = actor;
            title.text = actor.MapName;
            lastCell = new Vector2Int(-1, -1);

            ResourcePackage package = AssetMgr.Instance.Package;
            string path = actor.Map.RadarPath;
            if (package.CheckLocationValid(path))
            {
                radarHandle = package.LoadAssetSync<Sprite>(path);
                mapImage.sprite = radarHandle.AssetObject as Sprite;
            }

            // 没有雷达图时仍显示地图名称和玩家坐标。
            bool hasMap = mapImage.sprite != null;
            viewport.gameObject.SetActive(hasMap);
            zoomLabel.gameObject.SetActive(hasMap);
            if (hasMap) ApplyZoom();
            Refresh();
        }

        public void Unbind()
        {
            player = null;
            mapImage.sprite = null;
            if (radarHandle != null)
            {
                radarHandle.Release();
                radarHandle = null;
            }
        }

        void OnZoomClick()
        {
            if (mapImage.sprite == null) return;
            zoom *= 2;
            if (zoom > MaxZoom) zoom = 1;
            ApplyZoom();
            Refresh();
        }

        void ApplyZoom()
        {
            zoomLabel.text = "×" + zoom;
            mapRect.sizeDelta = mapImage.sprite.rect.size * zoom;
        }

        public void Refresh()
        {
            if (player == null) return;

            // 标记使用带小数的格子坐标平滑移动，只有坐标文字需要取整。
            Vector2 position = player.Position;
            Vector2 cell = new Vector2(position.x / MapManager.CellWidth, position.y / MapManager.CellHeight);
            UpdateCoordinates(Vector2Int.FloorToInt(cell));
            if (mapImage.sprite == null) return;

            Vector2 size = mapRect.sizeDelta;
            Vector2 point = CellToMapPoint(cell, player.Map.Grid, size);
            marker.anchoredPosition = new Vector2(point.x, -point.y);
            FollowPlayer(point, size);
        }

        void UpdateCoordinates(Vector2Int cell)
        {
            if (lastCell == cell) return;
            lastCell = cell;
            coordinates.text = cell.x + "," + cell.y;
        }

        void FollowPlayer(Vector2 point, Vector2 size)
        {
            Vector2 view = viewport.rect.size;
            float left = MapBounds.GetOffset(point.x, size.x, view.x);
            float top = MapBounds.GetOffset(point.y, size.y, view.y);
            mapRect.anchoredPosition = new Vector2(-left, top);
        }

        void OnMapClick(BaseEventData data)
        {
            if (player == null || mapImage.sprite == null) return;
            PointerEventData pointer = data as PointerEventData;
            if (pointer == null || pointer.button != PointerEventData.InputButton.Left) return;

            // 直接转到图片局部坐标，已包含视口滚动偏移。UI 向上为正，地图向下为正。
            Vector2 local;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                mapRect, pointer.position, pointer.pressEventCamera, out local)) return;

            Vector2 point = new Vector2(local.x, -local.y);
            Vector2Int cell;
            if (TryGetCell(point, player.Map.Grid, mapRect.sizeDelta, out cell))
                player.Navigate(cell.x, cell.y);
        }

        // 横纵轴分别按比例换算，雷达图不必与真实地图等比。
        static Vector2 CellToMapPoint(Vector2 cell, Grid grid, Vector2 size)
        {
            float x = cell.x / grid.Width * size.x;
            float y = cell.y / grid.Height * size.y;
            return new Vector2(x, y);
        }

        static bool TryGetCell(Vector2 point, Grid grid, Vector2 size, out Vector2Int cell)
        {
            // 忽略图片外的留白。右边界和下边界不属于有效格子。
            cell = Vector2Int.zero;
            if (point.x < 0 || point.x >= size.x) return false;
            if (point.y < 0 || point.y >= size.y) return false;

            int x = Mathf.FloorToInt(point.x / size.x * grid.Width);
            int y = Mathf.FloorToInt(point.y / size.y * grid.Height);
            cell = new Vector2Int(x, y);
            return true;
        }
    }
}
