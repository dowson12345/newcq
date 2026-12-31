using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
namespace GF
{
    /// <summary>
    /// CheckBoxGroup
    /// </summary>
    public class CheckBoxGroup : MonoBehaviour
    {
        [Header("允许关闭自己")]
        public bool alowSwitchOff = false;
        private List<UICheckBox> lstCheckBoxs = new List<UICheckBox>();
        private UICheckBox lastChecked;
        public void ValidateCheckBoxIsInGroup(UICheckBox checkBox)
        {
            if (checkBox == null || !lstCheckBoxs.Contains(checkBox))
                throw new ArgumentException($"CheckBox {checkBox.name} 不在Group{gameObject.name}中");
        }
        public void RegisterCheckBox(UICheckBox checkBox)
        {
            if (!lstCheckBoxs.Contains(checkBox))
            {
                lstCheckBoxs.Add(checkBox);
                if (checkBox.IsOn) SaveChecked(checkBox);
            }
        }
        public void UnregisterCheckBox(UICheckBox checkBox)
        {
            if (lstCheckBoxs.Contains(checkBox))
                lstCheckBoxs.Remove(checkBox);
        }
        /// <summary>
        /// 选中按钮
        /// </summary>
        /// <param name="checkBox"></param>
        public void NotifyCheckBoxOn(UICheckBox checkBox)
        {
            ValidateCheckBoxIsInGroup(checkBox);
            SaveChecked(checkBox);
            for (int i = 0; i < lstCheckBoxs.Count; i++)
            {
                if (lstCheckBoxs[i] == checkBox)
                    continue;
                lstCheckBoxs[i].IsOn = false;
            }
        }
        private void SaveChecked(UICheckBox checkBox)
        {
            lastChecked = checkBox;
        }
        /// <summary>
        /// 获取选中的CheckBox
        /// </summary>
        /// <returns></returns>
        public UICheckBox GetActiveCheckBox() => lastChecked;
    }
}
