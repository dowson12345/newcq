using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace GF
{
    public class EventSystem
    {
        public static EventSystem<string> Default = EventSystem<string>.Create("Default");
        public static EventSystem<int> DefaultInt = EventSystem<int>.Create("DefaultInt");
        private readonly string name;
        private EventSystem(string strName)
        {
            name = strName;
        }
        public static EventSystem Create(string strName)
        {
            EventSystem ev = new EventSystem(strName);
            return ev;
        }
        private readonly Dictionary<int, EventBase> dicEvents = new Dictionary<int, EventBase>();
        public void AddListener(int eventType, Action callBack)
        {
            if (!dicEvents.TryGetValue(eventType, out EventBase eventTemp))
            {
                eventTemp = new EventBase();
                dicEvents[eventType] = eventTemp;
            }
            eventTemp.AddListener(callBack);
        }
        public void RemoveListener(int eventType, Action callBack)
        {
            if (dicEvents.TryGetValue(eventType, out EventBase eventTemp))
            {
                eventTemp.RemoveListener(callBack);
                if (eventTemp.EventCount == 0)
                {
                    dicEvents.Remove(eventType);
                }
            }
        }
        public void RemoveAllListener()
        {
            dicEvents.Clear();
        }
        public void Dispatch(int eventType)
        {
            if (dicEvents.TryGetValue(eventType, out EventBase eventTemp))
            {
                eventTemp.Invoke();
            }
        }
    }
    public class EventSystem<T>
    {
        private readonly string name;
        private EventSystem(string strName)
        {
            name = strName;
        }
        public static EventSystem<T> Create(string strName)
        {
            EventSystem<T> ev = new EventSystem<T>(strName);
            return ev;
        }
        private readonly Dictionary<int, EventBase<T>> dicEvents = new Dictionary<int, EventBase<T>>();
        public void AddListener(int eventType, Action<T> callBack)
        {
            if (!dicEvents.TryGetValue(eventType, out EventBase<T> eventTemp))
            {
                eventTemp = new EventBase<T>();
                dicEvents[eventType] = eventTemp;
            }
            eventTemp.AddListener(callBack);
        }
        public void RemoveListener(int eventType, Action<T> callBack)
        {
            if (dicEvents.TryGetValue(eventType, out EventBase<T> eventTemp))
            {
                eventTemp.RemoveListener(callBack);
                if (eventTemp.EventCount == 0)
                {
                    dicEvents.Remove(eventType);
                }
            }
        }
        public void RemoveAllListener()
        {
            dicEvents.Clear();
        }
        public void Dispatch(int eventType, T userData)
        {
            if (dicEvents.TryGetValue(eventType, out EventBase<T> eventTemp))
            {
                eventTemp.Invoke(userData);
            }
        }
    }
    internal class EventBase
    {
        private event Action Action;
        public virtual void AddListener(Action action)
        {
            this.Action -= action;
            this.Action += action;
        }
        public void RemoveListener(Action action)
        {
            this.Action -= action;
        }
        public void RemoveAllListeners()
        {
            this.Action -= Action;
        }
        public void Invoke()
        {
            this.Action?.Invoke();
        }
        public int EventCount => Action == null ? 0 : Action.GetInvocationList().Length;
    }
    internal class EventBase<T0>
    {
        private event Action<T0> Action;
        public virtual void AddListener(Action<T0> action)
        {
            this.Action -= action;
            this.Action += action;
        }
        public void RemoveListener(Action<T0> action)
        {
            this.Action -= action;
        }
        public void RemoveAllListeners()
        {
            this.Action -= Action;
        }
        public void Invoke(T0 arg0)
        {
            this.Action?.Invoke(arg0);
        }
        public int EventCount => Action == null ? 0 : Action.GetInvocationList().Length;
    }
}