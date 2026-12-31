using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using UnityEngine;
namespace GF
{
    public class UIContainer : MonoBehaviour
    {
        private Dictionary<string, UIControl> dicControls = new Dictionary<string, UIControl>();

        public void Init()
        {
            UIControl[] controls = GetComponentsInChildren<UIControl>(true);
            for (int i = 0; i < controls.Length; i++)
            {
                controls[i].SetReference();
                controls[i].Init();
                dicControls[controls[i].name] = controls[i];
            }
            UIControl uIControl = GetComponent<UIControl>();
            if (null != uIControl)
            {
                dicControls[gameObject.name] = uIControl;
            }
        }

        /// <summary>
        /// 获取控件
        /// </summary>
        /// <param name="controlName"></param>
        /// <param name="needLog"></param>
        /// <returns></returns>
        public UIControl GetControl(string controlName, bool needLog = true)
        {
            UIControl temp = null;
            if (!dicControls.TryGetValue(controlName, out temp))
            {
                if (needLog)
                {
                    Debug.LogError("UIContainer: " + gameObject.name + ", 控件:" + controlName + "不存在!!!");
                }
            }
            return temp;
        }
        public T GetControl<T>(string controlName, bool needLog = true) where T : UIControl
        {
            UIControl temp = null;
            if (!dicControls.TryGetValue(controlName, out temp))
            {
                if (needLog)
                {
                    Debug.LogError("UIContainer: " + gameObject.name + ", 控件:" + controlName + "不存在!!!");
                }
            }
            return temp as T;
        }
        public void BindControl(object uiObj)
        {
            Type t = uiObj.GetType();
            FieldInfo[] fieldInfos = t.GetFields((BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance));
            foreach (var item in fieldInfos)
            {
                UINameAttribute uINameAttributes = item.GetCustomAttribute<UINameAttribute>();
                if (null != uINameAttributes)
                {
                    item.SetValue(uiObj, GetControl(uINameAttributes.name));
                }
            }
        }
    }

}