
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Com.IsartDigital.Rush
{
    public class LevelSelectorUI : BaseMenu
    {
        [Header("UI")]
        [SerializeField] private TMP_Text levelName;
        [SerializeField] private LevelSlot slot;
        [SerializeField] private Transform slotContainer;

        [Header("Visuals")]
        [SerializeField] private RectTransform levelBannerRect;
        [SerializeField] private TMP_Text levelCounterText;
        [SerializeField] private Button previousButton;
        [SerializeField] private Button nextButton;
        [SerializeField] private RectTransform playPromptRect;
        [SerializeField] private TMP_Text playPromptText;

        private const float PLAY_PULSE_SCALE = 1.055f;
        private const float PLAY_PULSE_DURATION = 0.72f;

        private List<LevelSlot> activeSlots = new List<LevelSlot>();

        private void OnEnable()
        {
            Subscribe();
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            Unsubscribe();

            levelBannerRect.DOKill();
            playPromptRect.DOKill();
        }

        private void Start()
        {
            Subscribe();

            GenerateSlots();
            RefreshCurrentLevel();
            Show(() =>
            {
                EffectUI.PlayPulseLoop(playPromptRect, PLAY_PULSE_SCALE, PLAY_PULSE_DURATION);
            });
        }

        private void Subscribe()
        {
            if (LevelSelector.Instance != null)
            {
                LevelSelector.Instance.OnLevelFocusChanged -= HandleLevelFocusChanged;
                LevelSelector.Instance.OnLevelFocusChanged += HandleLevelFocusChanged;
                LevelSelector.Instance.OnLevelEntered -= Hide;
                LevelSelector.Instance.OnLevelEntered += Hide;
                LevelSelector.Instance.OnReturnedToSelector -= Show;
                LevelSelector.Instance.OnReturnedToSelector += Show;
            }

            if (LangManager.HasInstance)
            {
                LangManager.Instance.OnLangChanged -= RefreshCurrentLevel;
                LangManager.Instance.OnLangChanged += RefreshCurrentLevel;
            }

            if (SceneLoaderManager.Instance != null)
            {
                SceneLoaderManager.Instance.OnProgressReset -= RefreshCurrentLevel;
                SceneLoaderManager.Instance.OnProgressReset += RefreshCurrentLevel;
                SceneLoaderManager.Instance.OnProgressChanged -= RefreshCurrentLevel;
                SceneLoaderManager.Instance.OnProgressChanged += RefreshCurrentLevel;
            }
        }

        private void Unsubscribe()
        {
            if (LevelSelector.Instance != null)
            {
                LevelSelector.Instance.OnLevelFocusChanged -= HandleLevelFocusChanged;
                LevelSelector.Instance.OnLevelEntered -= Hide;
                LevelSelector.Instance.OnReturnedToSelector -= Show;
            }

            if (LangManager.HasInstance)
                LangManager.Instance.OnLangChanged -= RefreshCurrentLevel;

            if (SceneLoaderManager.Instance != null)
            {
                SceneLoaderManager.Instance.OnProgressReset -= RefreshCurrentLevel;
                SceneLoaderManager.Instance.OnProgressChanged -= RefreshCurrentLevel;
            }
        }

        private void GenerateSlots()
        {
            foreach (LevelSlot lSlot in activeSlots)
            {
                if (lSlot != null)
                    Destroy(lSlot.gameObject);
            }

            activeSlots.Clear();

            if (LevelSelector.Instance == null || slot == null || slotContainer == null)
                return;

            List<LevelData> lLevels = LevelSelector.Instance.Levels;

            for (int lI = 0; lI < lLevels.Count; lI++)
            {
                LevelSlot lNewSlot = Instantiate(slot, slotContainer);
                lNewSlot.Initialize(lLevels[lI], lI);
                activeSlots.Add(lNewSlot);
            }

            if (slotContainer is RectTransform lContainerRect)
                LayoutRebuilder.ForceRebuildLayoutImmediate(lContainerRect);
        }

        private void RefreshCurrentLevel()
        {
            if (LevelSelector.Instance == null)
                return;

            List<LevelData> lLevels = LevelSelector.Instance.Levels;
            if (lLevels.Count == 0)
                return;

            int lCurrentIndex = LevelSelector.Instance.CurrentIndex;
            HandleLevelFocusChanged(lLevels[lCurrentIndex].levelName);
        }

        private void HandleLevelFocusChanged(string pLevelName)
        {
            levelName.text = LangManager.Instance.GetLevelName(pLevelName).ToUpperInvariant();

            int lCurrentIndex = LevelSelector.Instance.CurrentIndex;
            int lTotal = LevelSelector.Instance.Levels.Count;

            if (levelCounterText != null)
                levelCounterText.gameObject.SetActive(false);

            previousButton.interactable = lCurrentIndex > 0;
            nextButton.interactable = lCurrentIndex < lTotal - 1;
            playPromptText.text = LangManager.Instance.GetText(ETextKey.TapToPlay);

            EffectUI.PlayBannerPop(levelBannerRect);
            UpdateSlotsSelection(lCurrentIndex);
        }

        private void UpdateSlotsSelection(int pCurrentIndex)
        {
            if (LevelSelector.Instance == null)
                return;

            List<LevelData> lLevels = LevelSelector.Instance.Levels;
            if (activeSlots.Count != lLevels.Count)
                GenerateSlots();

            for (int lI = 0; lI < activeSlots.Count; lI++)
            {
                bool lCompleted = lI < lLevels.Count
                    && SceneLoaderManager.Instance != null
                    && SceneLoaderManager.Instance.HasCompletedLevel(lLevels[lI].levelName);

                activeSlots[lI].SetCompleted(lCompleted);
                activeSlots[lI].UpdateSelection(pCurrentIndex);
            }
        }

        public void OnPlayClicked()
        {
            if (LevelSelector.Instance != null)
                LevelSelector.Instance.EnterCurrentLevel();
        }

        public void OnPreviousClicked()
        {
            if (LevelSelector.Instance != null)
                LevelSelector.Instance.PreviousLevel();
        }

        public void OnNextClicked()
        {
            if (LevelSelector.Instance != null)
                LevelSelector.Instance.NextLevel();
        }
    }
}
