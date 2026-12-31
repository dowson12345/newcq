using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace GF
{
    [RequireComponent(typeof(Image))]
    public class UIImage : UIGraphicControl
    {
        [SerializeField]
        protected Image image;
        private Vector2 sizeDelta;
        public string spriteAddress;
        public override void Init()
        {
            if (image == null) image = gameObject.GetComponent<Image>();
            graphic = image;
            if (image != null)
            {
                sizeDelta = image.rectTransform.sizeDelta;
            }
            else
            {
                sizeDelta = Vector2.one;
            }
        }
        public void SetSprite(Sprite sp)
        {
            image.sprite = sp;
        }
        public bool raycastTarget
        {
            get => image.raycastTarget;
            set => image.raycastTarget = value;
        }
        public override Color color
        {
            get => image.color;
            set => image.color = value;
        }

        /// <summary>
        /// 设置image未sprite原始大小
        /// </summary>
        public void SetNativeSize()
        {
            image.SetNativeSize();
        }
        public override void Release()
        {
            image.sprite = null;
        }


        public float FillAmount
        {
            get
            {
                if (image.type == Image.Type.Filled)
                {
                    //填充
                    return image.fillAmount;
                }
                else
                {
                    return sizeDelta.x == 0 ? 0 : image.rectTransform.sizeDelta.x / sizeDelta.x;
                }
            }
            set
            {
                value = Mathf.Clamp(value, 0, 1);
                if (image.type == Image.Type.Filled)
                {
                    //填充
                    image.fillAmount = value;
                }
                else
                {
                    Vector2 delta = image.rectTransform.sizeDelta;
                    delta.x = sizeDelta.x * value;
                    image.rectTransform.sizeDelta = delta;
                }
            }
        }
    }
}
