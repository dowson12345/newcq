using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace GF
{
    public class UISlider : UIControl
    {
        [SerializeField]
        private long maxNum = 100;
        [SerializeField]
        public Slider slider;
        private TextMeshProUGUI labValue;
        public Action<float> OnValueChangedAction;
        public long MaxNum
        {
            get => maxNum;
            set
            {
                maxNum = value;
                SetShowText();
            }
        }
        public int NowNum
        {
            get { return (int)(slider.value * maxNum); }
        }
        public override void Init()
        {
            slider = GetComponent<Slider>();
            slider.onValueChanged.AddListener(OnValueChange);
            labValue = slider.transform.Find("LabValue")?.GetComponent<TextMeshProUGUI>();
            OnValueChange(0);
        }

        private void OnValueChange(float arg0)
        {
            OnValueChangedAction?.Invoke(arg0);
            SetShowText();
        }
        private void SetShowText()
        {
            if (null != labValue)
            {
                if (Mathf.Approximately(slider.value, 1))
                {
                    labValue.text = maxNum.ToString();
                }
                else
                {
                    labValue.text = ((int)(slider.value * maxNum)).ToString();
                }
            }
        }
        public float SliderValue
        {
            get => slider.value;
            set => slider.value = value;
        }
        public long Value
        {
            get
            {
                if (Mathf.Approximately(slider.value, 1))
                {
                    return maxNum;
                }
                return (long)(slider.value * maxNum);
            }
        }

    }
}
