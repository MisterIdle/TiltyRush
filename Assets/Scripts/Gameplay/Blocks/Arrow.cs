
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using UnityEngine;

namespace Com.IsartDigital.Rush
{
    public class Arrow : BlockBehavior, IRotatable
    {
        public Vector3Int CurrentDirection
        {
            get => Vector3Int.RoundToInt(transform.forward);
        }

        public void SetDirection(Vector3Int pDirection)
        {
            transform.forward = pDirection;
        }

        public override bool DoAction(Block pBlock)
        {
            PlayTileStepEffect(pBlock);
            AudioManager.Instance?.Play(AudioManager.AudioType.TileArrow);

            pBlock.TriggerDirection(CurrentDirection, false);
            pBlock.CheckEnvironment(true);

            return true;
        }
    }
}
