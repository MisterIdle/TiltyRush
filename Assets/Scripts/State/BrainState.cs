
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

namespace Com.IsartDigital.Rush
{
    public class BrainState : IUpdateableState, ITickableState
    {
        public IState currentState;

        public void ChangeState(IState pNewState)
        {
            if (currentState == pNewState)
                return;

            currentState?.Exit();
            currentState = pNewState;
            currentState?.Enter();
        }

        public void Update()
        {
            if (currentState is IUpdateableState lState)
                lState.Update();
        }

        public void TickUpdate()
        {
            if (currentState is ITickableState lState)
                lState.TickUpdate();
        }
    }
}
