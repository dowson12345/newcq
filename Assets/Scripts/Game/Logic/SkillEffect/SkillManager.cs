using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace NewCq
{
    // Draw sprite rectangles directly on the map canvas.
    internal sealed class SkillManager
    {
        static readonly string[] Directions = { "Top", "RightTop", "Right", "RightBttm", "Bttm", "LeftBttm", "Left", "LeftTop" };
        sealed class Effect
        {
            public RawImage Image;
            public Track Clip;
            public Vector2 From, To;
            public float Start, Duration;
            public ActorView Owner;
            public bool Shield;
            public bool Ground;
        }

        readonly RectTransform layer;
        [System.Serializable] sealed class Index { public Track[] rows; }
        [System.Serializable] sealed class Track
        {
            public string name;
            public bool flip;
            public float length;
            public Frame[] frames;
        }
        [System.Serializable] sealed class Frame
        {
            public string path;
            public float time, u, v, du, dv, w, h, px, py;
        }
        readonly DamageHud hud;
        readonly List<Effect> active = new List<Effect>();
        readonly Stack<Effect> pool = new Stack<Effect>();
        readonly Dictionary<string, Track> clips = new Dictionary<string, Track>();

        public SkillManager(RectTransform layer, DamageHud hud)
        {
            this.layer = layer;
            this.hud = hud;
            var data = AssetMgr.Instance.LoadShared<TextAsset>(AssetMgr.DataPath + "skill_frames.json");
            foreach (var track in JsonUtility.FromJson<Index>(data.text).rows) clips.Add(track.name, track);
        }

        Track Clip(uint resource, string name)
        {
            string key = resource + "/" + name;
            if (!clips.TryGetValue(key, out var clip)) Debug.LogError("Missing skill track: " + key);
            return clip;
        }

        public void OnSkill(uint id, ActorView caster, ActorView destination = null, float flightTime = 0, int direction = 0)
        {
            if (id < 1001 || id >= 4000 || id % 1000 == 0 || id == 1006) return;
            Vector2 source = caster.Position;
            Vector2 target = destination?.Position ?? source;
            if (target != source) direction = PlayerGridMoveCtrl.Facing(target - source);
            string face = Directions[direction & 7];
            // The table maps Dragon Shadow to 1009 and Lion's Roar to the 1011 effect family.
            uint resource = id == 1011 ? 1009u : id == 1012 ? 1011u : id;
            if (resource < 1010 || id == 2010)
            {
                Play(Clip(resource, "start_" + face), source, owner: caster);
                return;
            }
            if (id == 1012 || id == 3016)
            {
                var recipient = id == 1012 ? caster : destination ?? caster;
                Play(Clip(resource, "bomb_Top"), recipient.Position, owner: recipient);
                return;
            }
            if (flightTime <= 0) flightTime = (Catalog.Find("magic", id, 1)?.delayMs ?? 0) * .001f;
            if (id == 3003)
            {
                Play(Clip(id, "start_" + face), source, owner: caster);
                if (destination != null)
                {
                    float travel = Mathf.Max(.01f, flightTime - .1f);
                    Play(Clip(id, "fly_" + face), source - Vector2.up * 20, .1f, travel, target);
                    Play(Clip(id, "bomb_Top"), target, .1f + travel, owner: destination);
                }
                return;
            }
            bool plain = id == 2004 || id == 3007;
            Play(Clip(id, plain ? "start" : "start_Top"), source, owner: caster);
            switch (id)
            {
                case 1010: case 2004: case 2005: case 2011: case 3006:
                case 3010: case 3011: case 3012: case 3013: return;
                case 2007:
                    GroundFire(target, flightTime);
                    return;
                // Area magic stays at the selected map point, even if the victim moves.
                case 2002: case 2017: case 3017:
                    if (id == 3017) target.y += 20;
                    Play(Clip(id, "bomb_Top"), target, flightTime);
                    return;
            }
            Play(Clip(id, plain ? "bomb" : "bomb_Top"), target, flightTime, owner: destination ?? caster);
        }

        void GroundFire(Vector2 center, float delay)
        {
            var clip = Clip(2007, "bomb_Top");
            for (int i = -1; i <= 1; ++i)
            {
                Flame(center + Vector2.right * (i * MapManager.CellWidth));
                if (i != 0) Flame(center + Vector2.up * (i * MapManager.CellHeight));
            }
            void Flame(Vector2 point)
            {
                foreach (var e in active)
                    if (e.Ground && e.From == point)
                    {
                        e.Duration = Time.time - e.Start + delay + 5;
                        return;
                    }
                Play(clip, point, delay, 5, ground: true);
            }
        }

        public void Hit(Vector2 point, SkillDamage hit, bool self = false) => hud.Show(point, hit.Amount, hit.Critical, self);
        public void Heal(Vector2 point, int amount)
        {
            if (amount > 0) hud.Show(point, -amount, false, true);
        }

        public void SetShield(ActorView owner, uint id, float duration)
        {
            RemoveShield(owner);
            Play(Clip(id, id == 1010 ? "1010" : "bomb"), owner.Position, 0, duration, owner: owner, shield: true);
        }

        public void RemoveShield(ActorView owner)
        {
            for (int i = active.Count - 1; i >= 0; --i)
                if (active[i].Shield && active[i].Owner == owner) Recycle(i);
        }

        Effect Create()
        {
            var image = new GameObject("SkillEffect", typeof(RectTransform)).AddComponent<RawImage>();
            image.rectTransform.SetParent(layer, false);
            image.rectTransform.anchorMin = image.rectTransform.anchorMax = Vector2.up;
            image.raycastTarget = false;
            return new Effect { Image = image };
        }

        void Play(Track clip, Vector2 from, float delay = 0, float duration = 0,
            Vector2? to = null, ActorView owner = null, bool ground = false, bool shield = false)
        {
            if (clip == null || clip.length <= 0) return;
            var e = pool.Count == 0 ? Create() : pool.Pop();
            e.Clip = clip;
            e.From = from;
            e.To = to ?? from;
            e.Start = Time.time + delay;
            e.Duration = duration > 0 ? duration : clip.length;
            e.Owner = owner;
            e.Ground = ground;
            e.Shield = shield;
            e.Image.enabled = false;
            if (ground) e.Image.transform.SetAsFirstSibling();
            else e.Image.transform.SetAsLastSibling();
            active.Add(e);
        }

        void Draw(Effect e, float age)
        {
            float t = Mathf.Repeat(age, e.Clip.length);
            var frames = e.Clip.frames;
            int i = 0;
            while (i + 1 < frames.Length && frames[i + 1].time <= t) ++i;
            var frame = frames[i];
            var r = e.Image.rectTransform;
            e.Image.texture = AssetMgr.Instance.LoadShared<Texture2D>(frame.path);
            e.Image.uvRect = new Rect(frame.u, frame.v, frame.du, frame.dv);
            r.sizeDelta = new Vector2(frame.w, frame.h);
            r.pivot = new Vector2(frame.px, frame.py);
            r.localScale = new Vector3(e.Clip.flip ? -1 : 1, 1, 1);
            e.Image.enabled = true;
            Vector2 point = e.Owner != null ? e.Owner.Position : Vector2.Lerp(e.From, e.To, age / e.Duration);
            r.anchoredPosition = new Vector2(point.x, -point.y + (e.Owner != null && e.Clip.name == "2004/bomb" ? 31 : 0));
        }

        void Recycle(int i)
        {
            var e = active[i];
            active.RemoveAt(i);
            e.Owner = null;
            e.Image.enabled = false;
            if (pool.Count < 64) pool.Push(e);
            else Object.Destroy(e.Image.gameObject);
        }

        public void OnUpdate(float now)
        {
            for (int i = active.Count - 1; i >= 0; --i)
            {
                var e = active[i];
                float age = now - e.Start;
                if (e.Owner != null && !e.Owner.Showing)
                {
                    // Finish lethal impacts where the target disappeared, never on its respawn.
                    if (e.Shield) { Recycle(i); continue; }
                    e.From = e.To = e.Owner.Position;
                    e.Owner = null;
                }
                if (age >= e.Duration) Recycle(i);
                else if (age >= 0) Draw(e, age);
            }
        }

        public void Clear(bool keepShields = false)
        {
            for (int i = active.Count - 1; i >= 0; --i)
                if (!keepShields || !active[i].Shield) Recycle(i);
        }
    }
}
