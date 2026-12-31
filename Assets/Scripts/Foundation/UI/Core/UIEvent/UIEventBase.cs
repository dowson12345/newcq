using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace GF
{
    public class UIEventBase
    {
        private event Action action;
        public virtual void AddListener(Action action)
        {
            this.action -= action;
            this.action += action;
        }
        public void RemoveListener(Action action)
        {
            this.action -= action;
        }
        public void RemoveAllListeners()
        {
            action -= action;
        }
        public void Invoke()
        {
            if (null != action) action.Invoke();
        }
    }
    public class UIEventBase<T0>
    {
        private event Action<T0> action;
        public virtual void AddListener(Action<T0> action)
        {
            this.action -= action;
            this.action += action;
        }
        public void RemoveListener(Action<T0> action)
        {
            this.action -= action;
        }
        public void RemoveAllListeners()
        {
            action -= action;
        }
        public void Invoke(T0 arg0)
        {
            if (null != action) action.Invoke(arg0);
        }
    }

}
