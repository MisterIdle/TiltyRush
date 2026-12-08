
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System;
using System.Collections.Generic;

namespace Com.IsartDigital.Rush
{
    [Serializable]
    public class LocalizationEntry
    {
        public string key;
        public string fr;
        public string en;
    }

    [Serializable]
    public class LevelNameEntry
    {
        public string levelName;
        public string fr;
    }

    [Serializable]
    public class LocalizationDatabase
    {
        public List<LocalizationEntry> texts = new List<LocalizationEntry>();
        public List<LevelNameEntry> levelNames = new List<LevelNameEntry>();
    }
}
