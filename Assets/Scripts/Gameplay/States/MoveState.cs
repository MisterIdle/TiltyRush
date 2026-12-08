
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

namespace Com.IsartDigital.Rush
{
    public class MoveState : State<Block>, IUpdateableState, ITickableState
    {
        public MoveState(Block pBlock) : base(pBlock) { }

        public override void Enter()
        {
            owner.MovingDirection = owner.FacingDirection;
        }

        public void Update()
        {
            owner.Rotation();
            owner.Movement();
        }

        public void TickUpdate()
        {
            owner.CheckEnvironment();
        }
    }
}
