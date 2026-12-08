
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

namespace Com.IsartDigital.Rush
{
    public class SlideState : State<Block>, IUpdateableState, ITickableState
    {
        public SlideState(Block pBlock) : base(pBlock) { }

        public override void Enter()
        {
            if (owner.HasWall(owner.MovingDirection))
                owner.TriggerLock();
        }

        public void TickUpdate()
        {
            owner.CheckEnvironment();
        }

        public void Update()
        {
            if (owner.HasWall(owner.MovingDirection))
            {
                owner.TriggerLock();
                return;
            }

            owner.Movement();
        }
    }
}
