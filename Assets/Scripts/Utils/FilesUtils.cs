
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System.IO;
using UnityEngine;

namespace Com.IsartDigital.Rush
{
    public static class FileUtils
    {
        private const string LEVELS_FOLDER = "Levels";
        private const string RESOURCES_FOLDER = "Resources";
        private const string SAVE_FOLDER = "Save";
        private const string SAVE_FILE_NAME = "save";
        private const string LOCALIZATION_RESOURCE_PATH = "Localization/localization";
        private const string TUTORIAL_STEPS_RESOURCE_PATH = "Tutorial/tutorial_steps";
        private const string JSON_EXTENSION = ".json";

        public static string GetLevelsDirectory()
        {
            string lPath = Path.Combine(Application.dataPath, RESOURCES_FOLDER, LEVELS_FOLDER);

            if (!Directory.Exists(lPath))
                Directory.CreateDirectory(lPath);

            return lPath;
        }

        public static string GetLevelFilePath(string pLevelName)
        {
            return Path.Combine(GetLevelsDirectory(), $"{pLevelName}{JSON_EXTENSION}");
        }

        public static string GetLevelsResourceFolder()
        {
            return LEVELS_FOLDER;
        }

        public static string GetLevelResourcePath(string pLevelName)
        {
            return $"{LEVELS_FOLDER}/{pLevelName}";
        }

        public static string GetSaveDirectory()
        {
            string lPath = Path.Combine(Application.persistentDataPath, SAVE_FOLDER);

            if (!Directory.Exists(lPath))
                Directory.CreateDirectory(lPath);

            return lPath;
        }

        public static string GetSaveFilePath()
        {
            return Path.Combine(GetSaveDirectory(), $"{SAVE_FILE_NAME}{JSON_EXTENSION}");
        }

        public static string GetLocalizationResourcePath()
        {
            return LOCALIZATION_RESOURCE_PATH;
        }

        public static string GetTutorialStepsResourcePath()
        {
            return TUTORIAL_STEPS_RESOURCE_PATH;
        }
    }
}
