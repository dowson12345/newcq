using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace GF
{
    public class TimerEvent : System.IComparable<TimerEvent>, IPoolObject
    {
        public enum TimerType
        {
            None = 0,
            Once = 1,
            Frame = 2,
            Duration = 3
        }
        /// <summary>
        /// 1 once 2 frame 3 duration
        /// </summary>
        public TimerType type;
        public int id;
        public double startAt;
        public Action action;
        public bool alive;
        public int frameCount;
        public int nowCount;
        public float duration;
        public float nextInvokeTime;
        public void Dispose()
        {

        }

        public int CompareTo(TimerEvent other)
        {
            return startAt.CompareTo(other.startAt);
        }
        public void Do()
        {
            if (type == TimerType.Frame)
            {
                if (nowCount >= frameCount)
                {
                    action?.Invoke();
                    nowCount = 0;
                }
                nowCount++;
                return;
            }
            if (type == TimerType.Duration)
            {
                if (Time.realtimeSinceStartup >= nextInvokeTime)
                {
                    action?.Invoke();
                    nextInvokeTime = Time.realtimeSinceStartup + duration;
                }
                return;
            }
        }
        public void Reset()
        {
            type = TimerType.None;
            id = 0;
            startAt = 0;
            action = null;
            alive = true;
            frameCount = 0;
            nowCount = 0;
            duration = 0;
            nextInvokeTime = 0;
        }
    }
}
