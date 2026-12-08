
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Com.IsartDigital.Rush
{
    public class SettingsUI : MonoBehaviour
    {
        private static SettingsUI instance;

        [Header("UI")]
        [SerializeField] private GameObject panel;
        [SerializeField] private RectTransform settingsButton;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;

        [Header("Visuals")]
        [SerializeField] private CanvasGroup backdropGroup;
        [SerializeField] private RectTransform gearIcon;
        [SerializeField] private Image musicIcon;
        [SerializeField] private Image sfxIcon;
        [SerializeField] private Sprite musicOnSprite;
        [SerializeField] private Sprite musicOffSprite;
        [SerializeField] private Sprite sfxOnSprite;
        [SerializeField] private Sprite sfxOffSprite;
        [SerializeField] private TMP_Text musicPercentText;
        [SerializeField] private TMP_Text sfxPercentText;

        [Header("Texts")]
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text musicLabelText;
        [SerializeField] private TMP_Text sfxLabelText;
        [SerializeField] private TMP_Text langLabelText;
        [SerializeField] private TMP_Text quitLabelText;
        [SerializeField] private TMP_Text resetAudioLabelText;
        [SerializeField] private TMP_Text resetLevelsLabelText;
        [SerializeField] private TMP_Text creditsButtonLabelText;
        [SerializeField] private TMP_Text creditsBackLabelText;
        [SerializeField] private TMP_Text creditsRefsText;

        [Header("Pages")]
        [SerializeField] private GameObject settingsContent;
        [SerializeField] private GameObject creditsContent;

        [Header("Reset")]
        [SerializeField] private Image resetLevelsButtonImage;

        [Header("Lang")]
        [SerializeField] private RectTransform frenchButtonRect;
        [SerializeField] private RectTransform englishButtonRect;
        [SerializeField] private Image frenchButtonImage;
        [SerializeField] private Image englishButtonImage;

        [Header("Panel Sizes")]
        [SerializeField] private Vector2 pcSettingsSize = new Vector2(660f, 570f);
        [SerializeField] private Vector2 phoneSettingsSize = new Vector2(760f, 650f);
        [SerializeField] private Vector2 pcCreditsSize = new Vector2(680f, 700f);
        [SerializeField] private Vector2 phoneCreditsSize = new Vector2(740f, 760f);

        private RectTransform panelRect;
        private CanvasGroup panelCanvasGroup;
        private ResponsiveUI responsiveUI;

        private bool pressedOutside;
        private bool awaitingLevelResetConfirm;
        private int lastMusicTickStep;
        private int lastSfxTickStep;
        private Tween resetStateTween;
        private Tween panelSizeTween;

        private const float DEFAULT_VOLUME = 1f;
        private const float GEAR_OPEN_ANGLE = -90f;
        private const float GEAR_CLOSED_ANGLE = 0f;
        private const float GEAR_DURATION = 0.35f;
        private const float BACKDROP_OPEN_ALPHA = 1f;
        private const float BACKDROP_CLOSED_ALPHA = 0f;
        private const float BACKDROP_IN_DURATION = 0.2f;
        private const float BACKDROP_OUT_DURATION = 0.2f;
        private const float PANEL_RESIZE_DURATION = 0.2f;
        private const float MUTE_THRESHOLD = 0.001f;
        private const float PERCENT_SCALE = 100f;
        private const float FLAG_ACTIVE_SCALE = 1.1f;
        private const float FLAG_IDLE_SCALE = 0.95f;
        private const float FLAG_ANIM_DURATION = 0.2f;
        private const float FLAG_ACTIVE_ALPHA = 1f;
        private const float FLAG_IDLE_ALPHA = 0.45f;
        private const float CONFIRM_RESET_DURATION = 3f;
        private const float FEEDBACK_RESET_DURATION = 1.4f;
        private const float SLIDER_MIN_PITCH = 0.85f;
        private const float SLIDER_MAX_PITCH = 1.25f;
        private const float SLIDER_SOUND_STEP = 0.1f;
        private const string CREDITS_REFS_FORMAT = "<color=#FAD100>{0}</color>{1}";

        private static Color RESET_LEVELS_IDLE_COLOR = new Color(0.95f, 0.55f, 0.1f, 1f);
        private static Color RESET_LEVELS_CONFIRM_COLOR = new Color(0.9f, 0.15f, 0.15f, 1f);
        private static Color RESET_LEVELS_DONE_COLOR = new Color(0.15f, 0.7f, 0.35f, 1f);

        private void Awake()
        {
            if (instance != null)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;

            panelRect = panel.transform as RectTransform;
            responsiveUI = GetComponent<ResponsiveUI>();

            if (responsiveUI != null)
                responsiveUI.OnLayoutChanged += HandleLayoutChanged;

            if (!panel.TryGetComponent(out panelCanvasGroup))
                panelCanvasGroup = panel.AddComponent<CanvasGroup>();

            panel.SetActive(false);
            SetCreditsVisible(false);

            backdropGroup.alpha = 0f;
            backdropGroup.blocksRaycasts = false;
            backdropGroup.interactable = false;
            backdropGroup.gameObject.SetActive(false);

            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            float lMusic = AudioManager.Instance != null ? AudioManager.Instance.MusicVolume : DEFAULT_VOLUME;
            float lSfx = AudioManager.Instance != null ? AudioManager.Instance.SfxVolume : DEFAULT_VOLUME;

            musicSlider.SetValueWithoutNotify(lMusic);
            sfxSlider.SetValueWithoutNotify(lSfx);

            lastMusicTickStep = Mathf.RoundToInt(lMusic / SLIDER_SOUND_STEP);
            lastSfxTickStep = Mathf.RoundToInt(lSfx / SLIDER_SOUND_STEP);

            UpdateMusicUI(lMusic);
            UpdateSfxUI(lSfx);

            LangManager.Instance.OnLangChanged += UpdateTexts;
            UpdateTexts();
            UpdateLangButtons(false);
        }

        private void OnEnable()
        {
            Interactor.OnAnyPressStarted += HandlePointerPressed;
            Interactor.OnAnyPressEnded += HandlePointerReleased;
        }

        private void OnDisable()
        {
            Interactor.OnAnyPressStarted -= HandlePointerPressed;
            Interactor.OnAnyPressEnded -= HandlePointerReleased;
        }

        private void OnDestroy()
        {
            if (instance != this)
                return;

            instance = null;

            Interactor.OnAnyPressStarted -= HandlePointerPressed;
            Interactor.OnAnyPressEnded -= HandlePointerReleased;

            if (responsiveUI != null)
                responsiveUI.OnLayoutChanged -= HandleLayoutChanged;

            if (LangManager.HasInstance)
                LangManager.Instance.OnLangChanged -= UpdateTexts;

            panelRect.DOKill();
            panelCanvasGroup.DOKill();
            backdropGroup.DOKill();
            gearIcon.DOKill();
            frenchButtonRect.DOKill();
            englishButtonRect.DOKill();

            resetStateTween?.Kill();
            resetStateTween = null;

            panelSizeTween?.Kill();
            panelSizeTween = null;
        }

        private void HandlePointerPressed(Vector2 pScreenPosition)
        {
            if (GameState.Current != EGameState.Settings && GameState.Current != EGameState.Credits)
                return;

            pressedOutside = !RectTransformUtility.RectangleContainsScreenPoint(panelRect, pScreenPosition)
                && !RectTransformUtility.RectangleContainsScreenPoint(settingsButton, pScreenPosition);
        }

        private void HandlePointerReleased()
        {
            if (GameState.Current != EGameState.Settings && GameState.Current != EGameState.Credits)
                return;

            if (pressedOutside)
                ToggleMenu();
        }

        public void ToggleMenu()
        {
            bool lOpening = GameState.Current != EGameState.Settings && GameState.Current != EGameState.Credits;
            pressedOutside = false;

            if (lOpening)
                GameState.OpenMenu(EGameState.Settings);
            else
            {
                SaveManager.SaveIfDirty();
                RestoreResetLevelsButton();
                SetCreditsVisible(false);
                GameState.CloseMenu();
            }

            if (TickManager.Instance != null)
                TickManager.Instance.SetMenuPaused(lOpening);

            if (AudioManager.Instance != null)
                AudioManager.Instance.Play(lOpening ? AudioManager.AudioType.UiOpen : AudioManager.AudioType.UiClose);

            MoveGear(lOpening);
            FadeBackdrop(lOpening);

            if (lOpening)
                EffectUI.ShowMenu(panelRect, panelCanvasGroup, true);
            else
                EffectUI.HideMenu(panelRect, panelCanvasGroup, true);
        }

        private void MoveGear(bool pOpen)
        {
            gearIcon.DOKill();
            gearIcon.DOLocalRotate(Vector3.forward * (pOpen ? GEAR_OPEN_ANGLE : GEAR_CLOSED_ANGLE), GEAR_DURATION)
                .SetEase(Ease.OutBack)
                .SetUpdate(true)
                .SetLink(gearIcon.gameObject);
        }

        private void FadeBackdrop(bool pOpen)
        {
            backdropGroup.DOKill();

            if (pOpen)
            {
                backdropGroup.gameObject.SetActive(true);
                backdropGroup.blocksRaycasts = true;
                backdropGroup.DOFade(BACKDROP_OPEN_ALPHA, BACKDROP_IN_DURATION)
                    .SetEase(Ease.OutQuad)
                    .SetUpdate(true)
                    .SetLink(backdropGroup.gameObject);
            }
            else
            {
                backdropGroup.blocksRaycasts = false;
                backdropGroup.DOFade(BACKDROP_CLOSED_ALPHA, BACKDROP_OUT_DURATION)
                    .SetEase(Ease.InQuad)
                    .SetUpdate(true)
                    .SetLink(backdropGroup.gameObject)
                    .OnComplete(() => backdropGroup.gameObject.SetActive(false));
            }
        }

        public void OnMusicChanged(float pValue)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetMusicVolume(pValue);

                int lStep = Mathf.RoundToInt(pValue / SLIDER_SOUND_STEP);
                if (lStep != lastMusicTickStep)
                {
                    lastMusicTickStep = lStep;
                    AudioManager.Instance.Play(AudioManager.AudioType.SliderTick, Mathf.Lerp(SLIDER_MIN_PITCH, SLIDER_MAX_PITCH, pValue));
                }
            }

            UpdateMusicUI(pValue);
        }

        public void OnSfxChanged(float pValue)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetSfxVolume(pValue);

                int lStep = Mathf.RoundToInt(pValue / SLIDER_SOUND_STEP);
                if (lStep != lastSfxTickStep)
                {
                    lastSfxTickStep = lStep;
                    AudioManager.Instance.Play(AudioManager.AudioType.SliderTick, Mathf.Lerp(SLIDER_MIN_PITCH, SLIDER_MAX_PITCH, pValue));
                }
            }

            UpdateSfxUI(pValue);
        }

        public void OnFrenchClicked()
        {
            LangManager.Instance.SetLang(ELang.French);
            UpdateLangButtons(true);
        }

        public void OnEnglishClicked()
        {
            LangManager.Instance.SetLang(ELang.English);
            UpdateLangButtons(true);
        }

        private void UpdateTexts()
        {
            titleText.text = LangManager.Instance.GetText(GameState.Current == EGameState.Credits ? ETextKey.Credits : ETextKey.SettingsTitle);
            musicLabelText.text = LangManager.Instance.GetText(ETextKey.Music);
            sfxLabelText.text = LangManager.Instance.GetText(ETextKey.Sfx);
            langLabelText.text = LangManager.Instance.GetText(ETextKey.Lang);
            quitLabelText.text = LangManager.Instance.GetText(ETextKey.QuitGame);
            resetAudioLabelText.text = LangManager.Instance.GetText(ETextKey.ResetAudio);
            resetLevelsLabelText.text = LangManager.Instance.GetText(awaitingLevelResetConfirm ? ETextKey.ConfirmReset : ETextKey.ResetLevels);
            creditsButtonLabelText.text = LangManager.Instance.GetText(ETextKey.Credits);
            creditsBackLabelText.text = LangManager.Instance.GetText(ETextKey.Back);
            creditsRefsText.text = string.Format(CREDITS_REFS_FORMAT, LangManager.Instance.GetText(ETextKey.CreditsRefsTitle), LangManager.Instance.GetText(ETextKey.CreditsRefsBody));

            UpdateLangButtons(false);
        }

        private void UpdateLangButtons(bool pAnimate)
        {
            bool lIsFrench = LangManager.Instance.CurrentLang == ELang.French;

            ApplyFlagState(frenchButtonRect, frenchButtonImage, lIsFrench, pAnimate);
            ApplyFlagState(englishButtonRect, englishButtonImage, !lIsFrench, pAnimate);
        }

        private void ApplyFlagState(RectTransform pRect, Image pImage, bool pActive, bool pAnimate)
        {
            Color lColor = Color.white;
            lColor.a = pActive ? FLAG_ACTIVE_ALPHA : FLAG_IDLE_ALPHA;
            pImage.color = lColor;

            Vector3 lTargetScale = Vector3.one * (pActive ? FLAG_ACTIVE_SCALE : FLAG_IDLE_SCALE);

            if (pRect.TryGetComponent(out UIButtonJuice lJuice))
                lJuice.SetBaseScale(lTargetScale);

            if (pAnimate)
            {
                pRect.DOKill();
                pRect.DOScale(lTargetScale, FLAG_ANIM_DURATION)
                    .SetEase(pActive ? Ease.OutBack : Ease.OutQuad)
                    .SetUpdate(true)
                    .SetLink(pRect.gameObject);
            }
            else
                pRect.localScale = lTargetScale;
        }

        private void UpdateMusicUI(float pValue)
        {
            musicPercentText.text = $"{Mathf.RoundToInt(pValue * PERCENT_SCALE)}%";
            musicIcon.sprite = pValue > MUTE_THRESHOLD ? musicOnSprite : musicOffSprite;
        }

        private void UpdateSfxUI(float pValue)
        {
            sfxPercentText.text = $"{Mathf.RoundToInt(pValue * PERCENT_SCALE)}%";
            sfxIcon.sprite = pValue > MUTE_THRESHOLD ? sfxOnSprite : sfxOffSprite;
        }

        public void OnResetAudioClicked()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.ResetVolumes();
                AudioManager.Instance.Play(AudioManager.AudioType.UiConfirm);
            }

            musicSlider.SetValueWithoutNotify(DEFAULT_VOLUME);
            sfxSlider.SetValueWithoutNotify(DEFAULT_VOLUME);

            lastMusicTickStep = Mathf.RoundToInt(DEFAULT_VOLUME / SLIDER_SOUND_STEP);
            lastSfxTickStep = Mathf.RoundToInt(DEFAULT_VOLUME / SLIDER_SOUND_STEP);

            UpdateMusicUI(DEFAULT_VOLUME);
            UpdateSfxUI(DEFAULT_VOLUME);
        }

        public void OnResetLevelsClicked()
        {
            resetStateTween?.Kill();
            resetStateTween = null;

            if (!awaitingLevelResetConfirm)
            {
                awaitingLevelResetConfirm = true;
                AudioManager.Instance?.Play(AudioManager.AudioType.UiWarning);

                resetLevelsLabelText.text = LangManager.Instance.GetText(ETextKey.ConfirmReset);
                resetLevelsButtonImage.color = RESET_LEVELS_CONFIRM_COLOR;

                resetStateTween = DOVirtual.DelayedCall(CONFIRM_RESET_DURATION, RestoreResetLevelsButton)
                    .SetUpdate(true)
                    .SetLink(gameObject);
                return;
            }

            awaitingLevelResetConfirm = false;
            AudioManager.Instance?.Play(AudioManager.AudioType.LevelReset);
            SceneLoaderManager.Instance?.ResetAllProgress();

            resetLevelsLabelText.text = LangManager.Instance.GetText(ETextKey.ResetDone);
            resetLevelsButtonImage.color = RESET_LEVELS_DONE_COLOR;

            resetStateTween = DOVirtual.DelayedCall(FEEDBACK_RESET_DURATION, RestoreResetLevelsButton)
                .SetUpdate(true)
                .SetLink(gameObject);
        }

        private void RestoreResetLevelsButton()
        {
            resetStateTween?.Kill();
            resetStateTween = null;
            awaitingLevelResetConfirm = false;

            if (LangManager.HasInstance)
                resetLevelsLabelText.text = LangManager.Instance.GetText(ETextKey.ResetLevels);

            resetLevelsButtonImage.color = RESET_LEVELS_IDLE_COLOR;
        }

        public void OnCreditsClicked()
        {
            SetCreditsVisible(true);

            if (AudioManager.Instance != null)
                AudioManager.Instance.Play(AudioManager.AudioType.UiOpen);
        }

        public void OnCreditsBackClicked()
        {
            SetCreditsVisible(false);

            if (AudioManager.Instance != null)
                AudioManager.Instance.Play(AudioManager.AudioType.UiClose);
        }

        private void HandleLayoutChanged(EScreenLayout pLayout)
        {
            if (panelRect != null)
                panelRect.sizeDelta = GetPanelSize(GameState.Current == EGameState.Credits);
        }

        private Vector2 GetPanelSize(bool pShowCredits)
        {
            bool lPhone = ResponsiveUI.GetScreenLayout() == EScreenLayout.Phone;
            if (pShowCredits)
                return lPhone ? phoneCreditsSize : pcCreditsSize;

            return lPhone ? phoneSettingsSize : pcSettingsSize;
        }

        private void SetCreditsVisible(bool pVisible)
        {
            bool lMenuOpen = GameState.Current == EGameState.Settings || GameState.Current == EGameState.Credits;
            if (lMenuOpen)
                GameState.OpenMenu(pVisible ? EGameState.Credits : EGameState.Settings);

            settingsContent.SetActive(!pVisible);
            creditsContent.SetActive(pVisible);

            if (panelRect != null)
            {
                panelSizeTween?.Kill();
                Vector2 lTargetSize = GetPanelSize(pVisible);

                if (lMenuOpen)
                {
                    panelSizeTween = panelRect.DOSizeDelta(lTargetSize, PANEL_RESIZE_DURATION)
                        .SetEase(Ease.OutCubic)
                        .SetUpdate(true)
                        .SetLink(panelRect.gameObject);
                }
                else
                    panelRect.sizeDelta = lTargetSize;
            }

            if (LangManager.HasInstance)
                titleText.text = LangManager.Instance.GetText(pVisible ? ETextKey.Credits : ETextKey.SettingsTitle);
        }

        public void OnQuitClick()
        {
            Application.Quit();
        }
    }
}
