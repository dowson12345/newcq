using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GF
{
    public abstract class UIGraphicControl : UIControl
    {
        public Graphic graphic;
        public virtual Color color
        {
            get => graphic.color;
            set => graphic.color = value;
        }
        public virtual void SetAlpha(float a)
        {
            Color color = graphic.color;
            color.a = a;
            graphic.color = color;
        }
    }
}
