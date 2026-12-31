using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace GF
{
    class TimerEventPool
    {
        private Queue<TimerEvent> timerEvents = new Queue<TimerEvent>();
        public TimerEvent Fetch()
        {
            if (timerEvents.Count > 0)
            {
                return timerEvents.Dequeue();
            }
            return new TimerEvent();
        }
        public void Free(TimerEvent timerEvent)
        {
            timerEvent.id = -1;
            timerEvent.startAt = 0;
            timerEvent.action = null;
            timerEvent.alive = false;
        }
    }
    public class Timer : IUpdate
    {
        private ObjectPool timerEventPool = new ObjectPool(() =>
             {
                 return new TimerEvent();
             });
        private PriorityQueue<TimerEvent> onceEvents = new PriorityQueue<TimerEvent>();
        public List<TimerEvent> loopEvents = new List<TimerEvent>();
        public bool Playing { get; set; } = true;
        private double stateTime;
        /// <summary>
        /// 每帧调用
        /// </summary>
        /// <param name="action"></param>
        /// <param name="frameCount">间隔帧，默认0每帧更新</param>
        /// <returns></returns>
        public int Frame(Action action, int frameCount = 0)
        {
            int id = IdGenerator.Generator();

            TimerEvent timerEvent = timerEventPool.Fetch<TimerEvent>();
            timerEvent.type = TimerEvent.TimerType.Frame;
            timerEvent.action = action;
            timerEvent.id = id;
            timerEvent.alive = true;
            timerEvent.frameCount = frameCount;
            timerEvent.nowCount = 0;
            loopEvents.Add(timerEvent);
            return id;
        }
        public int Invoke(Action action, float duration = 1)
        {
            int id = IdGenerator.Generator();

            TimerEvent timerEvent = timerEventPool.Fetch<TimerEvent>();
            timerEvent.type = TimerEvent.TimerType.Duration;
            timerEvent.action = action;
            timerEvent.id = id;
            timerEvent.alive = true;
            timerEvent.duration = duration;
            loopEvents.Add(timerEvent);
            return id;
        }
        public void RemoveLoop(int id)
        {
            for (int i = loopEvents.Count - 1; i >= 0; i--)
            {
                if (loopEvents[i].id == id)
                {
                    TimerEvent timerEvent = loopEvents[i];
                    timerEvent.action = null;
                    timerEvent.alive = false;
                }
            }
        }
        /// <summary>
        /// 调用一次
        /// </summary>
        public int Once(float delay, Action action)
        {
            //if (delay == 0)
            //{
            //    action?.Invoke();
            //    return 0;
            //}
            int id = IdGenerator.Generator();
            TimerEvent timerEvent = timerEventPool.Fetch<TimerEvent>();
            timerEvent.type = TimerEvent.TimerType.Once;
            timerEvent.startAt = stateTime + delay;
            timerEvent.id = id;
            timerEvent.action = action;
            timerEvent.alive = true;
            onceEvents.Push(timerEvent);
            return id;
        }
        public void RemoveOnce(int id)
        {
            foreach (var item in onceEvents.Items)
            {
                if (item.id == id)
                {
                    item.id = -1;
                    item.action = null;
                    item.alive = false;
                }
            }
        }
        public void OnUpdate(float deltaTime)
        {
            if (!Playing) return;
            stateTime += deltaTime;
            while (onceEvents.Count > 0 && onceEvents.First.startAt <= stateTime)
            {
                TimerEvent timerEvent = onceEvents.Pop();
                if (timerEvent.alive)
                {
                    try
                    {
                        timerEvent.action?.Invoke();
                    }
                    catch (Exception e)
                    {
                        Debug.LogError(e);
                    }
                }
                timerEventPool.Free(timerEvent);
            }
            for (int i = loopEvents.Count - 1; i >= 0; i--)
            {
                try
                {
                    TimerEvent timerEvent = loopEvents[i];
                    if (timerEvent.alive)
                    {
                        timerEvent.Do();
                    }
                    else
                    {
                        timerEventPool.Free(timerEvent);
                        loopEvents.RemoveAt(i);
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError(e);
                }
            }
        }

    }
}
