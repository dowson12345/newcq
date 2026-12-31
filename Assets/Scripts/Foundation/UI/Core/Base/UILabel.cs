using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace GF
{
    public class UILabel : UIGraphicControl
    {
        [SerializeField]
#pragma warning disable 0649
        private TextMeshProUGUI lab;
        public string LabelText
        {
            get => lab.text;
            set => lab.text = value;
        }

        /// <summary>
        /// 字体
        /// </summary>
        /// <value></value>
        public TMP_FontAsset LabelFont
        {
            get => lab.font;
            set => lab.font = value;
        }
        /// <summary>
        /// 字体大小
        /// </summary>
        /// <value></value>
        public float FontSize
        {
            get => lab.fontSize;
            set => lab.fontSize = value;
        }
        public bool RaycastTarget
        {
            get => lab.raycastTarget;
            set => lab.raycastTarget = value;
        }
        public float PreferredWidth
        {
            get => lab.preferredWidth;
        }
        public float PreferredHeight
        {
            get => lab.preferredHeight;
        }
        public override void Init()
        {
            if (null == lab) lab = GetComponent<TextMeshProUGUI>();
            graphic = lab;
        }

        public void SetAlignMent(TextAlignmentOptions value) 
        {
            if (null != lab) lab.alignment = value;
        }


        /// <summary>
        /// 设置位图字
        /// </summary>
        /// <param name="str"></param>
        public void SetBmTxt(string str) 
        {
            string tempStr = "";
            for (int i=0; i<str.Length;i++) 
            {
                tempStr += $"<sprite={str[i]}>";
            }
            LabelText = tempStr;
        }
        public override void Release()
        {

        }
    }
}