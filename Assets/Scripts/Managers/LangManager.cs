
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Com.IsartDigital.Rush
{
    public enum ELang
    {
        French,
        English
    }

    public enum ETextKey
    {
        StartPrompt,
        SettingsTitle,
        Music,
        Sfx,
        Lang,
        QuitGame,
        LevelClear,
        TooBad,
        TapContinue,
        TapRetry,
        TapToPlay,
        ResetAudio,
        ResetLevels,
        ConfirmReset,
        ResetDone,
        Credits,
        CreditsRefsTitle,
        CreditsRefsBody,
        Back,
        TutoWallExplainTitle,
        TutoWallExplainBody,
        TutoArrowPlaceTitle,
        TutoArrowPlaceBody,
        TutoArrowExplainTitle,
        TutoArrowExplainBody,
        TutoStopPlaceTitle,
        TutoStopPlaceBody,
        TutoStopExplainTitle,
        TutoStopExplainBody,
        TutoConveyorPlaceTitle,
        TutoConveyorPlaceBody,
        TutoConveyorExplainTitle,
        TutoConveyorExplainBody,
        TutoTeleporterExplainTitle,
        TutoTeleporterExplainBody,
        TutoFractionatorPlaceTitle,
        TutoFractionatorPlaceBody,
        TutoFractionatorExplainTitle,
        TutoFractionatorExplainBody,
        TutoSpeedTitle,
        TutoSpeedBody,
        TutoReadyTitle,
        TutoReadyBody,
        TutoControlsTitle,
        TutoControlsBody,
        TutoBadgePlace,
        TutoBadgeExplain,
        TutoBadgeReady,
        TutoActionHint,
        TutoNext,
        TutoGotIt
    }

    public class LangManager : MonoBehaviour
    {
        private static LangManager instance;
        private static bool quitting;

        public static bool HasInstance => instance != null;

        public static LangManager Instance
        {
            get
            {
                if (instance == null && !quitting)
                    CreateInstance();

                return instance;
            }
        }

        public Action OnLangChanged;

        private ELang currentLang = ELang.English;

        private Dictionary<ETextKey, string> frenchTexts = new Dictionary<ETextKey, string>();
        private Dictionary<ETextKey, string> englishTexts = new Dictionary<ETextKey, string>();
        private Dictionary<string, string> frenchLevelNames = new Dictionary<string, string>();

        private const string MANAGER_NAME = "LangManager";
        private const string LOCALIZATION_MISSING_WARNING = "LangManager: Localization JSON not found.";

        public ELang CurrentLang => currentLang;

        private static void CreateInstance()
        {
            GameObject lObject = new GameObject(MANAGER_NAME);
            instance = lObject.AddComponent<LangManager>();
        }

        private void OnApplicationQuit()
        {
            quitting = true;
        }

        private void OnDestroy()
        {
            if (instance == this)
                instance = null;
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);

            LoadLocalization();
            currentLang = LoadStartLang();
        }

        private void LoadLocalization()
        {
            frenchTexts.Clear();
            englishTexts.Clear();
            frenchLevelNames.Clear();

            TextAsset lFile = Resources.Load<TextAsset>(FileUtils.GetLocalizationResourcePath());
            if (lFile == null)
            {
                Debug.LogWarning(LOCALIZATION_MISSING_WARNING);
                return;
            }

            LocalizationDatabase lDatabase = JsonUtility.FromJson<LocalizationDatabase>(lFile.text);
            if (lDatabase == null)
                return;

            if (lDatabase.texts != null)
            {
                for (int lI = 0; lI < lDatabase.texts.Count; lI++)
                {
                    LocalizationEntry lEntry = lDatabase.texts[lI];
                    if (lEntry == null || !Enum.TryParse(lEntry.key, out ETextKey lKey))
                        continue;

                    frenchTexts[lKey] = lEntry.fr ?? string.Empty;
                    englishTexts[lKey] = lEntry.en ?? string.Empty;
                }
            }

            if (lDatabase.levelNames != null)
            {
                for (int lI = 0; lI < lDatabase.levelNames.Count; lI++)
                {
                    LevelNameEntry lLevel = lDatabase.levelNames[lI];
                    if (lLevel == null || string.IsNullOrEmpty(lLevel.levelName))
                        continue;

                    frenchLevelNames[lLevel.levelName] = lLevel.fr ?? lLevel.levelName;
                }
            }
        }

        private ELang LoadStartLang()
        {
            if (SaveManager.TryGetLanguage(out ELang lSavedLang))
                return lSavedLang;

            if (Application.systemLanguage == SystemLanguage.French)
                return ELang.French;

            return ELang.English;
        }

        public void SetLang(ELang pLang)
        {
            if (currentLang == pLang)
                return;

            currentLang = pLang;
            SaveManager.SetLanguage(currentLang);

            OnLangChanged?.Invoke();
        }

        public string GetText(ETextKey pKey)
        {
            Dictionary<ETextKey, string> lTable = currentLang == ELang.French ? frenchTexts : englishTexts;

            if (lTable.TryGetValue(pKey, out string lValue))
                return lValue;

            return string.Empty;
        }

        public string GetLevelName(string pLevelName)
        {
            if (string.IsNullOrEmpty(pLevelName))
                return string.Empty;

            if (currentLang == ELang.French && frenchLevelNames.TryGetValue(pLevelName, out string lFrenchName))
                return lFrenchName;

            return pLevelName;
        }
    }
}
