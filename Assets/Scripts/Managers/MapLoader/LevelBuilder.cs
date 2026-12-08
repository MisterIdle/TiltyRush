
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using UnityEngine;

namespace Com.IsartDigital.Rush
{
    public static class LevelBuilder
    {
        public static void ApplyDataToBlock(BlockBehavior pBlock, BlockData pData)
        {
            pBlock.ApplyConfiguration(pData.direction, pData.color);

            if (pBlock is not ISpawnable)
                return;

            ISpawnable lSpawn = (ISpawnable)pBlock;

            lSpawn.StartTick = pData.startTick;
            lSpawn.TicksBetweenSpawn = pData.tickDelay;
            lSpawn.CubeSpawn = pData.cubeSpawn;
        }
    }
}
