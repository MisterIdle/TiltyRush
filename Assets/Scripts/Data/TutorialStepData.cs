
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Com.IsartDigital.Rush
{
    [Serializable]
    public class TutorialStepConfig
    {
        public string stepType;
        public string iconType;
        public Vector3Int gridPos;
        public string requiredPrefab;
        public float placeCameraDist;
        public float cameraDist;
        public bool shouldFocus;
        public bool isTilePair;
        public bool useDefaultTeleporterTint;
        public string placeTitleKey;
        public string placeBodyKey;
        public string explainTitleKey;
        public string explainBodyKey;
    }

    [Serializable]
    public class TutorialStepsDatabase
    {
        public List<TutorialStepConfig> steps = new List<TutorialStepConfig>();
    }
}
