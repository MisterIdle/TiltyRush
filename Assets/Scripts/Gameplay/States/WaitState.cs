
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using UnityEngine;

namespace Com.IsartDigital.Rush
{
    public class WaitState : State<Block>, ITickableState
    {
        private int ticks = 1;

        public WaitState(Block pBlock) : base(pBlock) { }

        public void SetWaitTicks(int pTicks)
        {
            ticks = Mathf.Max(1, pTicks);
        }

        public override void Enter()
        {
            owner.MovingDirection = Vector3Int.zero;
        }

        public void TickUpdate()
        {
            ticks--;

            if (ticks > 0)
                return;

            ticks = 1;
            owner.CheckEnvironment(true);
        }
    }
}
