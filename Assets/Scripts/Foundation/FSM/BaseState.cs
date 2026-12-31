using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF
{
    public abstract class BaseState<T> : IDisposable, IUpdate
    {
        public T Behaviour { get; set; }
        public int StateType { get; set; }
        public abstract void OnEnter();
        public abstract void OnUpdate(float deltaTime);
        public virtual void OnFixedUpdate() { }
        public abstract void OnExit();
        public virtual void Dispose()
        {
        }
        public bool MotionFinish { get; set; }
    
    }
}
