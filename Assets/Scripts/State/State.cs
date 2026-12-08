
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

namespace Com.IsartDigital.Rush
{
    public abstract class State<T> : IState
    {
        protected T owner;
        protected State(T pOwner) => owner = pOwner;
        public virtual void Enter() { }
        public virtual void Exit() { }
    }
}
