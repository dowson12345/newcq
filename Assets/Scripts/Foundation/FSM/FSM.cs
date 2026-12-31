using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF
{
    public class FSM<T> : IDisposable, IUpdate
    {
        public BaseState<T> curState;
        public Dictionary<int, BaseState<T>> states;
        public T behaviour;
        public FSM(T behaviour)
        {
            this.behaviour = behaviour;
            states = new Dictionary<int, BaseState<T>>();
        }
        public void AddState<ST>(int stateType) where ST : BaseState<T>, new()
        {
            BaseState<T> state = new ST
            {
                StateType = stateType,
                Behaviour = behaviour
            };
            if (states.ContainsKey(stateType))
            {
                Log.defaultLog.Error("已经存在相同状态  " + stateType);
                return;
            }
            states.Add(stateType, state);
        }
        public void AddState<ST>(int stateType, ST state) where ST : BaseState<T>
        {
            state.StateType = stateType;
            state.Behaviour = behaviour;
            if (states.ContainsKey(stateType))
            {
                Log.defaultLog.Error("已经存在相同状态  " + stateType);
                return;
            }
            states.Add(stateType, state);
        }
        public ST GetState<ST>(int stateType) where ST : BaseState<T>
        {
            states.TryGetValue(stateType, out var state);
            return state as ST;
        }
        /// <summary>
        /// Transition切换状态，同状态不会再走enter
        /// </summary>
        /// <param name="stateType"></param>
        public void Transition(int stateType)
        {
            if (!states.TryGetValue(stateType, out var state))
            {
                Log.defaultLog.Error("状态不存在 " + state);
                return;
            }
            if (curState == state) return;
            curState?.OnExit();
            curState = state;
            curState.OnEnter();
        }
        /// <summary>
        /// Play会直接切换状态，即使在当前状态也会重新走一遍exit，enter
        /// </summary>
        /// <param name="state"></param>
        public void Play(int stateType)
        {
            if (!states.TryGetValue(stateType, out var state))
            {
                Log.defaultLog.Error("状态不存在 " + state);
                return;
            }
            curState?.OnExit();
            curState = state;
            curState.OnEnter();
        }
        public void OnUpdate(float deltaTime)
        {
            curState?.OnUpdate(deltaTime);
        }
        public void OnFixedUpdate()
        {
            curState?.OnFixedUpdate();
        }
        public void Dispose()
        {
            foreach (var state in states)
            {
                state.Value.Dispose();
            }
            curState = null;
        }
    }
}
