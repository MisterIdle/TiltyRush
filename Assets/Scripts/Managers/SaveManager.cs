
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Com.IsartDigital.Rush
{
    public static class SaveManager
    {
        private static SaveData currentData;
        private static bool isLoaded;
        private static bool isDirty;

        private const string LOAD_ERROR_FORMAT = "SaveManager: Failed to load save file: {0}";
        private const string SAVE_ERROR_FORMAT = "SaveManager: Failed to write save file: {0}";

        private static void EnsureLoaded()
        {
            if (!isLoaded)
                Load();
        }

        public static void Load()
        {
            currentData = new SaveData();

            try
            {
                string lPath = FileUtils.GetSaveFilePath();
                if (File.Exists(lPath))
                {
                    string lJson = File.ReadAllText(lPath);
                    if (!string.IsNullOrEmpty(lJson))
                    {
                        SaveData lLoaded = JsonUtility.FromJson<SaveData>(lJson);
                        if (lLoaded != null)
                            currentData = lLoaded;
                    }
                }
            }
            catch (Exception lEx)
            {
                Debug.LogWarning(string.Format(LOAD_ERROR_FORMAT, lEx.Message));
                currentData = new SaveData();
            }

            if (currentData.settings == null)
                currentData.settings = new SettingsSaveData();

            if (currentData.progress == null)
                currentData.progress = new ProgressSaveData();

            if (currentData.progress.completedLevels == null)
                currentData.progress.completedLevels = new List<string>();

            currentData.settings.musicVolume = Mathf.Clamp01(currentData.settings.musicVolume);
            currentData.settings.sfxVolume = Mathf.Clamp01(currentData.settings.sfxVolume);

            isLoaded = true;
            isDirty = false;
        }

        public static void Save()
        {
            EnsureLoaded();

            try
            {
                string lPath = FileUtils.GetSaveFilePath();
                string lJson = JsonUtility.ToJson(currentData, true);
                File.WriteAllText(lPath, lJson);
                isDirty = false;
            }
            catch (Exception lEx)
            {
                Debug.LogWarning(string.Format(SAVE_ERROR_FORMAT, lEx.Message));
            }
        }

        public static void SaveIfDirty()
        {
            if (isDirty)
                Save();
        }

        public static float GetMusicVolume()
        {
            EnsureLoaded();
            return currentData.settings.musicVolume;
        }

        public static void SetMusicVolume(float pVolume, bool pSaveNow = true)
        {
            EnsureLoaded();
            currentData.settings.musicVolume = Mathf.Clamp01(pVolume);
            isDirty = true;

            if (pSaveNow)
                Save();
        }

        public static float GetSfxVolume()
        {
            EnsureLoaded();
            return currentData.settings.sfxVolume;
        }

        public static void SetSfxVolume(float pVolume, bool pSaveNow = true)
        {
            EnsureLoaded();
            currentData.settings.sfxVolume = Mathf.Clamp01(pVolume);
            isDirty = true;

            if (pSaveNow)
                Save();
        }

        public static bool TryGetLanguage(out ELang pLanguage)
        {
            EnsureLoaded();

            if (currentData.settings.hasSavedLanguage && Enum.IsDefined(typeof(ELang), currentData.settings.language))
            {
                pLanguage = currentData.settings.language;
                return true;
            }

            pLanguage = ELang.English;
            return false;
        }

        public static void SetLanguage(ELang pLanguage)
        {
            EnsureLoaded();
            currentData.settings.hasSavedLanguage = true;
            currentData.settings.language = pLanguage;
            isDirty = true;
            Save();
        }

        public static bool HasCompletedLevel(string pLevelName)
        {
            EnsureLoaded();

            if (string.IsNullOrEmpty(pLevelName))
                return false;

            return currentData.progress.completedLevels.Contains(pLevelName);
        }

        public static void MarkLevelCompleted(string pLevelName)
        {
            EnsureLoaded();

            if (string.IsNullOrEmpty(pLevelName))
                return;

            if (!currentData.progress.completedLevels.Contains(pLevelName))
                currentData.progress.completedLevels.Add(pLevelName);

            isDirty = true;
            Save();
        }

        public static void ResetProgress()
        {
            EnsureLoaded();
            currentData.progress.completedLevels.Clear();
            isDirty = true;
            Save();
        }
    }
}
