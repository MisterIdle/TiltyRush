
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Com.IsartDigital.Rush
{
    public class SceneLoaderManager : MonoBehaviour
    {
        private static SceneLoaderManager instance;
        public static SceneLoaderManager Instance
        {
            get => instance;
            private set => instance = value;
        }

        public Action<string> OnGameplayLoaded;
        public Action OnSelectorLoaded;
        public Action OnExitingToSelector;
        public Action OnProgressReset;
        public Action OnProgressChanged;

        [Header("Scenes")]
        [SerializeField] private string selectorSceneName = "Levels";
        [SerializeField] private string gameplaySceneName = "Gameplay";

        private enum ELoadState
        {
            Idle,
            Loading
        }

        private string pendingLevelName;
        private string lastCompletedLevelName;
        private ELoadState loadState = ELoadState.Idle;
        private Tween exitPreviewTween;
        private DebugShortcuts debugShortcuts;

        private const int MIN_TARGET_FPS = 60;
        private const int UNLIMITED_FPS = -1;
        private const int VSYNC_EVERY_VBLANK = 1;
        private const int MOBILE_VSYNC_OFF = 0;

        public string CurrentLevelName => pendingLevelName;

        private void Awake()
        {
            if (instance != null)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
            ApplyFrameRateSettings();
            DebugShortcuts.ApplyDesktopFullscreen();
        }

        private void ApplyFrameRateSettings()
        {
            int lRefreshRate = Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value);

            if (Application.isMobilePlatform)
            {
                QualitySettings.vSyncCount = MOBILE_VSYNC_OFF;
                Application.targetFrameRate = lRefreshRate >= MIN_TARGET_FPS ? lRefreshRate : MIN_TARGET_FPS;
                return;
            }

            QualitySettings.vSyncCount = VSYNC_EVERY_VBLANK;
            Application.targetFrameRate = UNLIMITED_FPS;
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += HandleSceneLoaded;

            if (instance == this)
            {
                if (debugShortcuts == null)
                    debugShortcuts = new DebugShortcuts(DebugCompleteLevel);

                debugShortcuts.Initialize();
            }
        }

        private void OnDisable()
        {
            exitPreviewTween?.Kill();
            exitPreviewTween = null;
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            debugShortcuts?.Dispose();
        }

        private void OnDestroy()
        {
            debugShortcuts?.Dispose();
            debugShortcuts = null;

            if (instance == this)
                instance = null;
        }

        private void DebugCompleteLevel(int pLevelId)
        {
            List<LevelData> lLevels = LevelSerializer.GetAllLevels();
            if (lLevels.Count == 0)
                return;

            LevelData lTarget = null;
            for (int lI = 0; lI < lLevels.Count; lI++)
            {
                if (lLevels[lI].levelID == pLevelId)
                {
                    lTarget = lLevels[lI];
                    break;
                }
            }

            if (lTarget == null && pLevelId >= 0 && pLevelId < lLevels.Count)
                lTarget = lLevels[pLevelId];

            if (lTarget != null)
                MarkLevelCompleted(lTarget.levelName);
        }

        public void MarkLevelCompleted(string pLevelName)
        {
            if (string.IsNullOrEmpty(pLevelName))
                return;

            lastCompletedLevelName = pLevelName;
            SaveManager.MarkLevelCompleted(pLevelName);
            OnProgressChanged?.Invoke();
        }

        public bool HasCompletedLevel(string pLevelName)
        {
            return SaveManager.HasCompletedLevel(pLevelName);
        }

        public string ConsumeLastCompletedLevel()
        {
            string lResult = lastCompletedLevelName;
            lastCompletedLevelName = null;
            return lResult;
        }

        public void ResetAllProgress()
        {
            lastCompletedLevelName = null;
            SaveManager.ResetProgress();
            OnProgressReset?.Invoke();
        }

        public void LoadGameplayScene(string pLevelName)
        {
            loadState = ELoadState.Idle;
            pendingLevelName = pLevelName;

            Scene lActiveScene = SceneManager.GetActiveScene();
            if (lActiveScene.name != gameplaySceneName)
            {
                SceneManager.LoadScene(gameplaySceneName);
                return;
            }

            StartGameplayLevel();
        }

        public void LoadSelectorScene()
        {
            Scene lActiveScene = SceneManager.GetActiveScene();
            if (lActiveScene.name != selectorSceneName)
            {
                if (loadState == ELoadState.Loading)
                    return;

                loadState = ELoadState.Loading;
                AudioManager.Instance?.Play(AudioManager.AudioType.LevelExit);
                OnExitingToSelector?.Invoke();
                TickManager.Instance.ResetTime();

                Transform lMapContainer = MapManager.Instance.MapContainer;
                if (lMapContainer != null)
                {
                    lMapContainer.gameObject.SetCollidersEnabled(false);
                    exitPreviewTween?.Kill();
                    exitPreviewTween = EffectIG.PlayPreviewExit(lMapContainer, null);
                }

                if (CameraManager.Instance != null)
                    CameraManager.Instance.PlaySkyLift(FinishExitToSelector);
                else
                    FinishExitToSelector();

                return;
            }

            AudioManager.Instance?.Play(AudioManager.AudioType.LevelExit);
            MapManager.Instance.ClearMap();
            TickManager.Instance.ResetTime();
            LevelSelector.Instance.ExitCurrentLevel();
            OnSelectorLoaded?.Invoke();
        }

        private void FinishExitToSelector()
        {
            loadState = ELoadState.Idle;
            exitPreviewTween?.Kill();
            exitPreviewTween = null;
            MapManager.Instance.ClearMap();
            SceneManager.LoadScene(selectorSceneName);
        }

        private void HandleSceneLoaded(Scene pScene, LoadSceneMode pMode)
        {
            loadState = ELoadState.Idle;

            if (pScene.name == selectorSceneName)
            {
                OnSelectorLoaded?.Invoke();
                return;
            }

            if (pScene.name != gameplaySceneName)
                return;

            if (!string.IsNullOrEmpty(pendingLevelName))
                StartGameplayLevel();
        }

        private void StartGameplayLevel()
        {
            if (string.IsNullOrEmpty(pendingLevelName))
                return;

            MapManager.Instance.GenerateLevel(pendingLevelName);
            OnGameplayLoaded?.Invoke(pendingLevelName);
        }
    }
}
