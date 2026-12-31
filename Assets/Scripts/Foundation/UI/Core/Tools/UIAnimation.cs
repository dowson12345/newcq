using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
namespace GF
{
    [RequireComponent(typeof(Image))]
    public class UIAnimation : MonoBehaviour
    {
        [SerializeField]
        private List<Sprite> lstFrames = new List<Sprite>();
        private Image image;
        [SerializeField]
        private float duration = 0.1f;
        private float stateTime;
        [Header("是否循环播放")]
        [SerializeField]
        private bool loop;
        private int nowFrame = 0;
        [SerializeField]
        private bool playing = true;
        public UnityAction animFinish;
        private void Start()
        {
            image = GetComponent<Image>();
            SetFrame(0);
        }
        public void SetFrames(params Sprite[] sps)
        {
            lstFrames.AddRange(sps);
            SetFrame(0);
        }
        public void SetFrames(List<Sprite> sps)
        {
            SetFrames(sps.ToArray());
        }
        private void Update()
        {
            if (!Playing || lstFrames.Count == 0) return;
            stateTime += Mathf.Min(Time.deltaTime, 0.033f);
            int index = ((int)(stateTime / Duration));
            int frameIndex = index % lstFrames.Count;
            if (Loop)
            {
                if (frameIndex != nowFrame)
                {
                    nowFrame = frameIndex;
                    SetFrame(nowFrame);
                }
            }
            else
            {
                if (frameIndex != nowFrame)
                {
                    nowFrame = frameIndex;
                    SetFrame(nowFrame);
                }
                if (frameIndex == lstFrames.Count - 1)
                {
                    Playing = false;
                    if (null != animFinish) animFinish();
                }
            }
        }
        /// <summary>
        /// 重新播放动画
        /// </summary>
        public void Replay()
        {
            Playing = true;
            stateTime = 0;
        }
        private void SetFrame(int index)
        {
            if (lstFrames.Count > index)
                image.sprite = lstFrames[index];
        }
        /// <summary>
        /// 动画间隔
        /// </summary>
        /// <value></value>
        [SerializeField]
        public float Duration
        {
            get => duration;
            set => duration = value;
        }
        public bool Playing
        {
            get => playing;
            set => playing = value;
        }
        public bool Loop
        {
            get => loop;
            set => loop = value;
        }

        public void ClearCacheFrames()
        {
            lstFrames.Clear();
        }
    }
}
