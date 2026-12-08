
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

namespace Com.IsartDigital.Rush
{
    public class Brick : BlockBehavior, IStackable
    {
        public void PlayUnderBounce(Block pBlock)
        {
            PlayTileStepEffect(pBlock, false);
        }

        public override bool DoAction(Block pBlock)
        {
            PlayTileStepEffect(pBlock);

            return false;
        }
    }
}
