using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace GF
{
    public class UIButton : UIGraphicControl, IPointerClickHandler, IPointerDownHandler, IPointerEnterHandler, IPointerUpHandler, IPointerExitHandler
    {
        [Header("按钮绑定背景图片")]
        [SerializeField]
#pragma warning disable 0649
        private Image imgBg;
        [SerializeField]
        [Header("按钮绑定文本")]
#pragma warning disable 0649
        private TextMeshProUGUI labText;
        [Header("音效ID")]
        public int soundID;
        /// <summary>
        /// 按钮点击间隔
        /// </summary>
        [Header("按钮点击间隔")]
        public float clickInterval = 0;
        private float lastClickTime = 0f;
        [Header("按钮是否可以点击")]
        [SerializeField]
        private bool interactable = true;
        [SerializeField]
        private Color normalColor;
        [Header("按钮操作颜色")]
        [SerializeField]
        private UIColorBlock colorBlock = UIColorBlock.defaultColor;
        [Header("按下图片")]
        public Sprite downSprite;
        private Sprite upSprite;
        public string spriteAddress;
        public UIButtonClick onClick = new UIButtonClick();
        private Action<BaseEventData> onBtnUp;
        public Action<BaseEventData> onBtnDown;
        private Action<BaseEventData> onBtnEnter;
        private Action<BaseEventData> onBtnExit;
        public bool IsDown { get; private set; }
        /// <summary>
        /// 按钮是否可以点击
        /// </summary>
        /// <value></value>
        public bool Interactable
        {
            get => interactable;
            set
            {
                interactable = value;
                if (interactable == false)
                {
                    IsDown = false;
                }
            }
        }
        public string BtnText
        {
            get => labText?.text;
            set
            {
                if (null != labText)
                    labText.text = value;
            }
        }
        public override void Init()
        {
            if (null == upSprite)
            {
                upSprite = imgBg.sprite;
            }
            Transform labTrans = gameObject.transform.Find("Text");
            if (null != labTrans)
            {
                labText = labTrans.GetComponent<TextMeshProUGUI>();
            }
            graphic = imgBg;
        }
        public override Color color
        {
            get => graphic.color;
            set
            {
                normalColor = value;
                graphic.color = value;
            }
        }
        public override void Release()
        {
            onClick.RemoveAllListeners();
        }
        protected override void Awake()
        {
            base.Awake();
            normalColor = imgBg.color;
        }
        protected override void OnEnable()
        {
            base.OnEnable();
            if (null == upSprite)
            {
                upSprite = imgBg.sprite;
            }
            SetSprite(false);
            imgBg.color = normalColor;
            // StartColorTween(imgBg.color, false);
        }
        /// <summary>
        /// 设置按钮图片
        /// </summary>
        /// <param name="sp"></param>
        public void SetSprite(Sprite sp)
        {
            imgBg.sprite = sp;
        }
        public void OnPointerClick(PointerEventData eventData)
        {
            if (!Interactable || (Time.realtimeSinceStartup - lastClickTime < clickInterval)) return;
            lastClickTime = Time.realtimeSinceStartup;
            StartColorTween(colorBlock.PressedColor * colorBlock.ColorMultiplier, true);
            onClick.Invoke();
            StartColorTween(normalColor, false);
            SetSprite(false);
            if (soundID != -1)
            {
                EventSystem.DefaultInt.Dispatch(GFEvent.PlaySound, soundID);
            }
        }
        void SetSprite(bool down)
        {
            if (downSprite != null)
            {
                imgBg.sprite = down ? downSprite : upSprite;
            }
        }
        void StartColorTween(Color targetColor, bool instant)
        {
            imgBg.CrossFadeColor(targetColor, instant ? 0f : colorBlock.FadeDuration, true, true);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!Interactable) return;
            IsDown = true;
            SetSprite(true);
            if (null != onBtnDown) onBtnDown(eventData);
            isPointerDown = true;
            recordTime = Time.time;
        }
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!Interactable) return;
            IsDown = true;
            SetSprite(true);
            this.onBtnEnter?.Invoke(eventData);
        }
        public void OnPointerUp(PointerEventData eventData)
        {
            if (!Interactable) return;
            IsDown = false;
            SetSprite(false);
            if (null != onBtnUp) onBtnUp(eventData);
            isPointerDown = false;
            hadInvoke = false;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (!Interactable) return;
            IsDown = false;
            SetSprite(false);
            if (null != onBtnExit) onBtnExit(eventData);
            hadInvoke = false;
        }

        public void AddOnBtnDownListener(Action<BaseEventData> onBtnDown)
        {
            this.onBtnDown = onBtnDown;
        }

        public void AddOnBtnUpListener(Action<BaseEventData> onBtnUp)
        {
            this.onBtnUp = onBtnUp;
        }
        public void AddOnBtnExitListerner(Action<BaseEventData> onBtnExit)
        {
            this.onBtnExit = onBtnExit;
        }
        public void AddOnBtnEnterListerner(Action<BaseEventData> onBtnEnter)
        {
            this.onBtnEnter = onBtnEnter;
        }

        #region  长按操作
        private bool invokeOnce = false;//是否只调用一次  
        private bool hadInvoke = false;//是否已经调用过  
        public float interval = 0.2f;
        public Action onPress;
        private bool isPointerDown = false;
        private float recordTime;

        protected override void OnDisable()
        {
            base.OnDisable();
            isPointerDown = false;
        }

        void Update()
        {
            if ((invokeOnce && hadInvoke) || interactable == false) return;
            if (isPointerDown)
            {
                if ((Time.time - recordTime) > interval)
                {
                    onPress?.Invoke();
                    hadInvoke = true;
                }
            }
        }
        #endregion

        public class UIButtonClick : UIEventBase
        {

        }
    }
}