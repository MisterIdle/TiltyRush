
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System;
using System.Collections.Generic;

namespace Com.IsartDigital.Rush
{
    [Serializable]
    public class SettingsSaveData
    {
        public const float DEFAULT_VOLUME = 1f;

        public float musicVolume = DEFAULT_VOLUME;
        public float sfxVolume = DEFAULT_VOLUME;
        public bool hasSavedLanguage;
        public ELang language = ELang.English;
    }

    [Serializable]
    public class ProgressSaveData
    {
        public List<string> completedLevels = new List<string>();
    }

    [Serializable]
    public class SaveData
    {
        public SettingsSaveData settings = new SettingsSaveData();
        public ProgressSaveData progress = new ProgressSaveData();
    }
}
