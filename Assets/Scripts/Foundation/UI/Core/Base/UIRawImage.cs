using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GF
{
    [RequireComponent(typeof(RawImage))]
    public class UIRawImage : UIGraphicControl
    {
        [SerializeField]
#pragma warning disable 0649
        private RawImage rawImage;
        /// <summary>
        /// 要显示的texture
        /// </summary>
        /// <value></value>
        public Texture targetTexture
        {
            get => rawImage.texture;
            set => rawImage.texture = value;
        }

        public override void Init()
        {
            if (null == rawImage) rawImage = gameObject.GetComponent<RawImage>();
            graphic = rawImage;
        }

        public override void Release()
        {

        }
    }
}
