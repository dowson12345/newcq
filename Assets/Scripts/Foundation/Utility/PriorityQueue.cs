using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace GF
{
    /// <summary>
    /// 优先队列
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class PriorityQueue<T> where T : IComparable<T>
    {
        private List<T> items;
        public PriorityQueue()
        {
            items = new List<T>();
        }
        public T First
        {
            get
            {
                return items[0];
            }
        }
        public List<T> Items => items;
        public void Push(T item)
        {
            items.Add(item);
            SiftUp(0, items.Count - 1);
        }
        public T Pop()
        {
            T item;
            T last = items[items.Count - 1];
            items.RemoveAt(items.Count - 1);
            if (items.Count > 0)
            {
                item = items[0];
                items[0] = last;
                SiftDown(0);
            }
            else
            {
                item = last;
            }
            return item;
        }
        private void SiftUp(int start, int pos)
        {
            T temp = items[pos];
            while (pos > start)
            {
                int parentPos = (pos - 1) >> 1;
                T parent = items[parentPos];
                if (CompareTo(parent, temp) <= 0)
                {
                    break;
                }
                items[pos] = parent;
                pos = parentPos;
            }
            items[pos] = temp;
        }
        public int Count
        {
            get => items.Count;
        }
        public bool Empty => items.Count == 0;
        private void SiftDown(int pos)
        {
            T temp = items[pos];
            int lastPos = items.Count;
            var childPos = 2 * pos + 1;
            while (childPos < lastPos)
            {
                int rightPos = childPos + 1;
                if (rightPos < lastPos && CompareTo(items[childPos], items[rightPos]) > 0)
                {
                    childPos = rightPos;
                }
                T childItem = items[childPos];
                if (CompareTo(temp, childItem) > 0)
                {
                    items[pos] = childItem;
                    pos = childPos;
                    childPos = 2 * childPos + 1;
                }
                else
                {
                    break;
                }
            }
            items[pos] = temp;
        }
        public int CompareTo(T a, T b)
        {
            return a.CompareTo(b);
        }
    }
}