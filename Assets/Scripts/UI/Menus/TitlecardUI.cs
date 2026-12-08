
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Com.IsartDigital.Rush
{
    public class TitlecardUI : BaseMenu
    {
        [Header("UI")]
        [SerializeField] private TMP_Text startText;
        [SerializeField] private RectTransform titleRect;
        [SerializeField] private RectTransform promptBadgeRect;

        [Header("Config")]
        [SerializeField] private string selectorSceneName = "Levels";
        [SerializeField] private string startMessage = "TAP POUR COMMENCER";

        private const float FLOAT_HEIGHT = 10f;
        private const float FLOAT_DURATION = 1.5f;
        private const float FLOAT_ANGLE = 1.4f;
        private const float PULSE_SCALE = 1.07f;
        private const float PULSE_DURATION = 0.72f;
        private const float PUNCH_SCALE = 0.2f;
        private const float PUNCH_DURATION = 0.2f;
        private const int PUNCH_VIBRATO = 4;
        private const float PUNCH_ELASTICITY = 0.6f;

        private void OnEnable()
        {
            Interactor.OnEmptyTap += StartGame;
            Interactor.OnSpacePressed += StartGame;
            BlockBehavior.OnBlockClicked += HandleBlockClicked;
        }

        private void OnDisable()
        {
            Interactor.OnEmptyTap -= StartGame;
            Interactor.OnSpacePressed -= StartGame;
            BlockBehavior.OnBlockClicked -= HandleBlockClicked;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            if (LangManager.HasInstance)
                LangManager.Instance.OnLangChanged -= UpdateTexts;

            titleRect.DOKill();
            promptBadgeRect.DOKill();
        }

        private void Start()
        {
            LangManager.Instance.OnLangChanged += UpdateTexts;
            UpdateTexts();

            startText.raycastTarget = false;

            Show(() =>
            {
                EffectUI.PlayFloatLoop(titleRect, FLOAT_HEIGHT, FLOAT_DURATION, FLOAT_ANGLE);
                EffectUI.PlayPulseLoop(promptBadgeRect, PULSE_SCALE, PULSE_DURATION);
            });
        }

        private void UpdateTexts()
        {
            string lText = LangManager.Instance.GetText(ETextKey.StartPrompt);
            startText.text = string.IsNullOrEmpty(lText) ? startMessage : lText;
        }

        private void HandleBlockClicked(BlockBehavior pBlock, Vector3Int pNormal)
        {
            StartGame();
        }

        private void StartGame()
        {
            if (GameState.Current == EGameState.Settings || GameState.Current == EGameState.Credits)
                return;

            enabled = false;
            Interactor.OnEmptyTap -= StartGame;
            Interactor.OnSpacePressed -= StartGame;
            BlockBehavior.OnBlockClicked -= HandleBlockClicked;

            if (AudioManager.Instance != null)
                AudioManager.Instance.Play(AudioManager.AudioType.GameStart);

            titleRect.DOKill();
            promptBadgeRect.DOKill();
            promptBadgeRect.DOPunchScale(Vector3.one * PUNCH_SCALE, PUNCH_DURATION, PUNCH_VIBRATO, PUNCH_ELASTICITY)
                .SetUpdate(true)
                .SetLink(promptBadgeRect.gameObject);

            Hide(() =>
            {
                SceneManager.LoadScene(selectorSceneName);
            });
        }
    }
}
