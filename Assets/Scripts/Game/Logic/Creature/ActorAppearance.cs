using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using YooAsset;

namespace NewCq
{
    internal sealed class ActorAppearance
    {
        sealed class Layer
        {
            public RawImage Image;
            public AssetHandle Handle;
            public Part Model;
            public int Id;
        }

        readonly SortedList<EquipPart, Layer> layers = new();
        readonly Layer body;
        bool female;
        public RectTransform Root { get; }

        public ActorAppearance(Transform parent)
        {
            Root = (RectTransform)new GameObject("Actor", typeof(RectTransform)).transform;
            Root.SetParent(parent, false);
            Root.anchorMin = Root.anchorMax = Root.pivot = Vector2.up;
            Root.sizeDelta = new Vector2(128, 84);
            body = AddLayer(EquipPart.Clothes);
        }

        Layer AddLayer(EquipPart slot)
        {
            var image = new GameObject(slot.ToString(), typeof(RectTransform)).AddComponent<RawImage>();
            image.rectTransform.SetParent(Root, false);
            image.rectTransform.anchoredPosition = Vector2.zero;
            image.raycastTarget = false;
            image.enabled = false;
            var layer = new Layer { Image = image };
            layers.Add(slot, layer);
            int index = 0;
            foreach (var entry in layers.Values) entry.Image.transform.SetSiblingIndex(index++);
            return layer;
        }

        public void Init(bool mob, bool isFemale)
        {
            female = isFemale;
            var image = body.Image;
            image.texture = AssetMgr.Instance.LoadShared<Texture2D>(AssetMgr.WorldPath + (mob ? "mob.png" : "hero.png"));
            image.rectTransform.sizeDelta = Root.sizeDelta;
            image.uvRect = new Rect(0, 0, 1, 1);
            image.color = Color.white;
            image.enabled = true;
        }

        public void Tint(Color value)
        {
            for (int i = 0; i < layers.Count; i++) layers.Values[i].Image.color = value;
        }

        public void SetEquipment(EquipPart slot, int id)
        {
            catalog ??= Catalog.Load();
            if (body.Model == null && slot != EquipPart.Clothes) SetEquipment(EquipPart.Clothes, 0);
            if (slot != EquipPart.Clothes)
            {
                SetOverlay(slot, id);
                return;
            }

            // Some outfit IDs exist for only one sex. Match overlays to the actual model.
            var parts = catalog.lookup;
            if (!parts.TryGetValue((slot, id, female), out var model) &&
                !parts.TryGetValue((slot, id, !female), out model))
                model = parts[(slot, female ? catalog.femaleDefault : catalog.maleDefault, female)];
            if (body.Model == model) return;
            bool changed = body.Model != null && body.Model.female != model.female;
            Apply(body, model);
            if (!changed) return;
            foreach (var pair in layers)
                if (pair.Key != EquipPart.Clothes) SetOverlay(pair.Key, pair.Value.Id);
        }

        void SetOverlay(EquipPart slot, int id)
        {
            catalog.lookup.TryGetValue((slot, id, body.Model.female), out var model);
            if (!layers.TryGetValue(slot, out var layer))
            {
                if (id == 0 || (model == null && !catalog.lookup.ContainsKey((slot, id, !body.Model.female)))) return;
                layer = AddLayer(slot);
            }
            Apply(layer, id == 0 ? null : model);
            layer.Id = id;
            layer.Image.color = body.Image.color;
        }

        public Clip ActionClip(int action) => body.Model == null ? null : catalog.actions[action];

        public void Draw(int action, int face, int frame)
        {
            if (body.Model == null)
            {
                body.Image.uvRect = new Rect(frame / 6f, (23 - action * 8 - face) / 24f, 1f / 6, 1f / 24);
                return;
            }
            var clip = catalog.actions[action];
            int index = clip.start + face * clip.count + frame;
            float width = 1f / catalog.columns, height = 1f / catalog.rows;
            var uv = new Rect(index % catalog.columns * width,
                (catalog.rows - 1 - index / catalog.columns) * height, width, height);
            for (int i = 0; i < layers.Count; i++)
            {
                var layer = layers.Values[i];
                if (layer.Model != null) layer.Image.uvRect = uv;
            }
            if (!layers.TryGetValue(EquipPart.Weapon, out var weapon)) return;
            int order = body.Image.transform.GetSiblingIndex();
            int current = weapon.Image.transform.GetSiblingIndex();
            if ((face >= 5) != (current < order)) weapon.Image.transform.SetSiblingIndex(order);
        }

        public void Reset()
        {
            foreach (var layer in layers.Values)
            {
                if (layer.Image)
                {
                    layer.Image.texture = null;
                    layer.Image.enabled = false;
                }
                layer.Handle?.Release();
                layer.Handle = null;
                layer.Model = null;
                layer.Id = 0;
            }
        }

        [Serializable]
        sealed class Part
        {
            public int id, width, height;
            public bool female;
            public int slot;
            public string sheet;
        }

        [Serializable]
        internal sealed class Clip
        {
            public int count;
            public float fps;
            [NonSerialized] public int start;
        }

        [Serializable]
        sealed class Catalog
        {
            public int columns, rows, maleDefault, femaleDefault;
            public Clip[] actions;
            public Part[] parts;
            [NonSerialized] public Dictionary<(EquipPart, int, bool), Part> lookup;

            public static Catalog Load()
            {
                var file = AssetMgr.Instance.LoadShared<TextAsset>(AssetMgr.DataPath + "actor_parts.json");
                var data = JsonUtility.FromJson<Catalog>(file.text);
                data.lookup = new Dictionary<(EquipPart, int, bool), Part>();
                foreach (var part in data.parts)
                    data.lookup.Add(((EquipPart)part.slot, part.id, part.female), part);
                int start = 0;
                foreach (var clip in data.actions)
                {
                    clip.start = start;
                    start += clip.count * 8;
                }
                return data;
            }
        }

        static Catalog catalog;

        // Each equipped layer owns its handle; switching gear must not pin every visited atlas.
        static void Apply(Layer target, Part part)
        {
            if (target.Model == part) return;
            var layer = target.Image;
            var next = part == null ? null : AssetMgr.Instance.Package.LoadAssetSync<Texture2D>(
                AssetMgr.WorldPath + part.sheet + ".png");
            if (next != null && !next.AssetObject)
            {
                next.Release();
                throw new InvalidOperationException("Missing actor sheet: " + part.sheet);
            }
            layer.texture = next?.AssetObject as Texture2D;
            layer.enabled = next != null;
            if (layer.enabled)
                layer.rectTransform.sizeDelta = new Vector2(part.width, part.height);
            target.Handle?.Release();
            target.Handle = next;
            target.Model = part;
        }

    }
}
