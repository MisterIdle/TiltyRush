
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using UnityEngine;

namespace Com.IsartDigital.Rush
{
    public class Stop : BlockBehavior
    {
        [SerializeField] private int stopDuration = 3;

        public override bool DoAction(Block pBlock)
        {
            PlayTileStepEffect(pBlock);
            AudioManager.Instance?.Play(AudioManager.AudioType.TileStop);

            pBlock.TriggerWait(stopDuration);
            return true;
        }
    }
}
