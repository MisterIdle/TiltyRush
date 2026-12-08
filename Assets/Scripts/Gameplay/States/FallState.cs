
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using UnityEngine;

namespace Com.IsartDigital.Rush
{
    public class FallState : State<Block>, IUpdateableState, ITickableState
    {
        public FallState(Block pBlock) : base(pBlock) { }

        public override void Enter()
        {
            owner.MovingDirection = Vector3Int.down;
        }

        public void TickUpdate()
        {
            if (owner.OutOfBounds())
            {
                owner.TriggerLock();
                return;
            }

            owner.CheckEnvironment();
        }

        public void Update()
        {
            owner.Movement();
        }
    }
}
