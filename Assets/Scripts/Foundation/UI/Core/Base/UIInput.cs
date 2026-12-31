using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using TMPro;
namespace GF
{
    public class UIInput : UIControl
    {
        [SerializeField]
#pragma warning disable 0649
        private TMP_InputField inputFiled;
        private TextMeshProUGUI placeHolderText;
        public override void Init()
        {
            if (inputFiled == null) inputFiled = gameObject.GetComponent<TMP_InputField>();
            placeHolderText = inputFiled.placeholder as TextMeshProUGUI;
#if wechat
            gameObject.AddComponent<WechatInput>();
#endif
        }
        public TMP_InputField.ContentType InputType
        {
            get => inputFiled.contentType;
            set => inputFiled.contentType = value;
        }
        /// <summary>
        /// 输入的字符串
        /// </summary>
        /// <value></value>
        public string InputText
        {
            get => inputFiled.text;
            set => inputFiled.text = value;
        }
        /// <summary>
        /// 默认展示的字符串
        /// </summary>
        /// <value></value>
        public string PlaceText
        {
            get => placeHolderText.text;
            set => placeHolderText.text = value;
        }
        public void AddOnEndEdit(UnityAction<string> onEndEdit)
        {
            inputFiled.onEndEdit.RemoveListener(onEndEdit);
            inputFiled.onEndEdit.AddListener(onEndEdit);
        }
        public void RemoveEndEdit(UnityAction<string> onEndEdit)
        {
            inputFiled.onEndEdit.RemoveListener(onEndEdit);
        }
        public void AddOnValueChanged(UnityAction<string> onValueChanged)
        {
            inputFiled.onValueChanged.RemoveListener(onValueChanged);
            inputFiled.onValueChanged.AddListener(onValueChanged);
        }
        public void RemoveOnValueChanged(UnityAction<string> onValueChanged)
        {
            inputFiled.onValueChanged.RemoveListener(onValueChanged);
        }
        public override void Release()
        {
            inputFiled.onEndEdit.RemoveAllListeners();
            inputFiled.onValueChanged.RemoveAllListeners();
        }
    }
}