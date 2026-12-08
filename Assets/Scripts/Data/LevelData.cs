
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System;
using System.Collections.Generic;

namespace Com.IsartDigital.Rush
{
    [Serializable]
    public class LevelData
    {
        public string levelName;
        public int levelID;
        public float cameraDistance = 15f;
        public List<BlockData> blocks = new List<BlockData>();
    }
}
