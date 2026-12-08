
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Com.IsartDigital.Rush
{
    public static class LevelSerializer
    {
        public static void SaveToFile(LevelData pData)
        {
            if (pData == null)
                return;

            if (string.IsNullOrEmpty(pData.levelName))
                return;

            string lPath = FileUtils.GetLevelsDirectory();

            if (!Directory.Exists(lPath))
                Directory.CreateDirectory(lPath);

            string lFile = FileUtils.GetLevelFilePath(pData.levelName);
            string lJson = JsonUtility.ToJson(pData, true);

            File.WriteAllText(lFile, lJson);
        }

        public static List<LevelData> GetAllLevels()
        {
            List<LevelData> lLevels = new List<LevelData>();

            TextAsset[] lFiles = Resources.LoadAll<TextAsset>(FileUtils.GetLevelsResourceFolder());

            foreach (TextAsset lFile in lFiles)
            {
                LevelData lData = JsonUtility.FromJson<LevelData>(lFile.text);

                if (lData != null)
                    lLevels.Add(lData);
            }

            lLevels.Sort((pA, pB) => pA.levelID.CompareTo(pB.levelID));

            return lLevels;
        }

        public static LevelData LoadLevel(string pLevelName)
        {
            TextAsset lFile = Resources.Load<TextAsset>(FileUtils.GetLevelResourcePath(pLevelName));

            if (lFile != null)
                return JsonUtility.FromJson<LevelData>(lFile.text);

            return null;
        }
    }
}
