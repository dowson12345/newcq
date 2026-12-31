using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace GF
{
    [RequireComponent(typeof(Image))]
    public class UIProgress : UIGraphicControl
    {
        private Image image;
        private float fullSize;
        public override void Init()
        {
            image = GetComponent<Image>();
            fullSize = image.rectTransform.sizeDelta.x;
            graphic = image;
        }
        public float Progress
        {
            get
            {
                if (image.type == Image.Type.Filled)
                {
                    return image.fillAmount;
                }
                else
                {
                    Vector2 sizeDelta = image.rectTransform.sizeDelta;
                    return sizeDelta.x / fullSize;
                }
            }
            set
            {
                float p = Mathf.Clamp(value, 0, 1);
                if (image.type == Image.Type.Filled)
                {
                    image.fillAmount = p;
                }
                else
                {
                    Vector2 sizeDelta = image.rectTransform.sizeDelta;
                    sizeDelta.x = fullSize * p;
                    image.rectTransform.sizeDelta = sizeDelta;
                }
            }
        }
        public void Set(int now, int max)
        {
            if (max == 0)
            {
                Progress = 0;
            }
            else
            {
                Progress = (float)now / max;
            }
        }
        public void SetSprite(Sprite sp)
        {
            image.sprite = sp;
        }
    }
}
