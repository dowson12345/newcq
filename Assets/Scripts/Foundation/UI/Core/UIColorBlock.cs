using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
namespace GF
{
    [Serializable]
    public struct UIColorBlock
    {
        [SerializeField]
        [FormerlySerializedAs("PressedColor")]
        private Color pressedColor;
        /// <summary>
        /// 点击颜色
        /// </summary>
        public Color PressedColor
        {
            get => pressedColor;
            set => pressedColor = value;
        }
        [SerializeField]
        [Range(1, 3)]
        private float colorMultiplier;
        public float ColorMultiplier
        {
            get => colorMultiplier;
            set => colorMultiplier = value;
        }
        [SerializeField]
        [FormerlySerializedAs("FadeDuration")]
        [Range(0.1f, 0.3f)]
        private float fadeDuration;
        public float FadeDuration
        {
            get => fadeDuration;
            set => fadeDuration = value;
        }
        public static UIColorBlock defaultColor
        {
            get
            {
                UIColorBlock color = new UIColorBlock
                {
                    pressedColor = new Color32(200, 200, 200, 255),
                    colorMultiplier = 1.0f,
                    fadeDuration = 0.2f
                };
                return color;
            }
        }
    }
}
