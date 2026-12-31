using System;
using System.Collections;
using System.Collections.Generic;
using GF;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace GF
{
    public class UICheckBox : UIControl, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [Header("音效ID")]
        public int soundID;
        [SerializeField]
        private bool isOn;
        [SerializeField]
#pragma warning disable 0649
        private CheckBoxGroup group;
        [SerializeField]
#pragma warning disable 0649
        private Graphic background;
        [SerializeField]
#pragma warning disable 0649
        private Graphic select;
        [SerializeField]
        private Transform offGraphic;
        /// <summary>
        /// CheckBox状态改变事件
        /// </summary>
        /// <returns></returns>
        public CheckBoxValueChanged onValueChanged = new CheckBoxValueChanged();
        public ConditionAction conditionAction;
        public delegate bool ConditionAction();
        [HideInInspector]
        public bool touchable = true;
        protected override void Awake()
        {
            base.Awake();
        }
        public override void Init()
        {
            if (null != group) group.RegisterCheckBox(this);
        }
        /// <summary>
        /// 背景
        /// </summary>
        /// <value></value>
        public Graphic BackgroundGraphic
        {
            get => background;
        }
        /// <summary>
        /// 选中状态
        /// </summary>
        /// <value></value>
        public Graphic SelectGraphic
        {
            get => select;
        }
        /// <summary>
        /// CheckBoxGroup
        /// </summary>
        public CheckBoxGroup Group
        {
            get => group;
        }
        public bool IsOn
        {
            get { return isOn; }
            set
            {

                SetValue(value);
            }
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            SetSelectEffect();
        }
        private void SetValue(bool value)
        {
            if (value)
            {
                if (soundID != -1)
                {
                    EventSystem.DefaultInt.Dispatch(GFEvent.PlaySound, soundID);
                }
            }
            if (isOn == value)
            {
                onValueChanged.Invoke(value);
                return;
            }
            if (null != group && !value)
            {
                UICheckBox lastChecked = group.GetActiveCheckBox();
                if (null != lastChecked && lastChecked == this && !group.alowSwitchOff)
                {
                    return;
                }
            }
            isOn = value;
            if (value && null != group)
            {
                group.NotifyCheckBoxOn(this);
            }
            SetSelectEffect();
            onValueChanged.Invoke(value);
        }
        /// <summary>
        /// 暂时直接隐藏，如果需要消失动画这里处理
        /// </summary>
        private void SetSelectEffect()
        {
            if (null != offGraphic) offGraphic.gameObject.SetActive(!IsOn);
            select.gameObject.SetActive(IsOn);
        }
        public override void Release()
        {
            onValueChanged.RemoveAllListeners();
        }

        public void SetAlpha(float alpha)
        {
            Color c = background.color;
            c.a = alpha;
            background.color = c;
            c = select.color;
            c.a = alpha;
            select.color = c;
        }

        public void SetColor(Color color)
        {
            background.color = color;
            select.color = color;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!touchable) return;
            if (null != conditionAction && !conditionAction()) return;
            IsOn = !IsOn;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!touchable) return;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!touchable) return;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (!touchable) return;
        }
    }
    public class CheckBoxValueChanged : UIEventBase<bool>
    {
    }
}
