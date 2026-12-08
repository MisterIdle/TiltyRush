
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System;
using UnityEngine;

namespace Com.IsartDigital.Rush
{
    [Serializable]
    public class BlockData
    {
        public string prefabName;
        public Vector3Int gridPosition;
        public ECategory category;
        public EColor color;
        public Vector3Int direction;
        public uint startTick;
        public uint tickDelay;
        public uint cubeSpawn;
    }
}
