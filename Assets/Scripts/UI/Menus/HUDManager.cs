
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
    public class HUDManager : BaseMenu
    {
        [Header("UI")]
        [SerializeField] private Canvas canvas;
        [SerializeField] private InventoryUI inventoryUI;
        [SerializeField] private Slider timeScaleSlide;
        [SerializeField] private GameObject topMenu;
        [SerializeField] private GameObject solveSpeedBar;
        [SerializeField] private TMP_Text speedValueText;

        [Header("Buttons")]
        [SerializeField] private GameObject startButton;

        [Header("Status Message")]
        [SerializeField] private RectTransform statusBannerRoot;
        [SerializeField] private Image statusBannerBackground;
        [SerializeField] private TMP_Text statusMessageText;
        [SerializeField] private TMP_Text statusSubtitleText;
        [SerializeField] private GameObject winStarsGroup;
        [SerializeField] private Sprite winBannerSprite;
        [SerializeField] private Sprite failBannerSprite;
        [SerializeField] private Image failFlashOverlay;
        [SerializeField] private string winMessage = "LEVEL CLEAR!";
        [SerializeField] private string failMessage = "TOO BAD!";
        [SerializeField] private string winSubtitle = "TAP TO CONTINUE";
        [SerializeField] private string failSubtitle = "TAP TO RETRY";

        private Vector2 statusBasePosition;

        private const float DEFAULT_TIME_SCALE = 1f;
        private const string FAIL_FLASH_OBJECT_NAME = "FailFlashOverlay";
        private const string SPEED_FORMAT = "x{0:0.0}";
        private const float FAIL_FLASH_PEAK_ALPHA = 0.2f;
        private const float FAIL_FLASH_HOLD_ALPHA = 0.05f;
        private const float FAIL_FLASH_CLEAR_ALPHA = 0f;
        private const float FAIL_FLASH_IN_DURATION = 0.15f;
        private const float FAIL_FLASH_SETTLE_DURATION = 0.35f;
        private const float FAIL_FLASH_OUT_DURATION = 0.2f;
        private const float FALLBACK_PORTRAIT_BANNER_Y = -240f;
        private const float FALLBACK_LANDSCAPE_BANNER_Y = -220f;
        private const float SLIDER_MIN_PITCH = 0.85f;
        private const float SLIDER_MAX_PITCH = 1.25f;

        private static Color WIN_TITLE_COLOR = new Color(0.25f, 0.9f, 0.5f, 1f);
        private static Color FAIL_TITLE_COLOR = new Color(1f, 0.3f, 0.35f, 1f);
        private static Color WIN_PILL_COLOR = new Color(0.1f, 0.7f, 0.35f, 0.95f);
        private static Color FAIL_PILL_COLOR = new Color(0.9f, 0.15f, 0.3f, 0.95f);
        private static Color FAIL_FLASH_COLOR = new Color(0.9f, 0.1f, 0.2f, 0f);
        private static Vector2 TOP_CENTER_ANCHOR = new Vector2(0.5f, 1f);

        private void Start()
        {
            canvas.worldCamera = GetWorldCamera();
            LevelManager.Instance.OnModeChanged += HandleModeChanged;
            Interactor.OnSpacePressed += ToggleGame;
            LangManager.Instance.OnLangChanged += UpdateBannerTexts;

            if (SceneLoaderManager.Instance != null)
                SceneLoaderManager.Instance.OnExitingToSelector += Hide;

            statusBasePosition = statusBannerRoot.anchoredPosition;
            statusMessageText.raycastTarget = false;
            statusSubtitleText.raycastTarget = false;

            EnsureFailFlashOverlay();

            UpdateSpeedLabel(DEFAULT_TIME_SCALE);
            RefreshHUD();
            Show();
        }

        private void EnsureFailFlashOverlay()
        {
            if (failFlashOverlay != null || canvas == null)
                return;

            GameObject lOverlayObject = new GameObject(FAIL_FLASH_OBJECT_NAME, typeof(RectTransform), typeof(Image));
            RectTransform lRect = lOverlayObject.GetComponent<RectTransform>();
            lRect.SetParent(canvas.transform, false);
            lRect.SetAsFirstSibling();
            lRect.anchorMin = Vector2.zero;
            lRect.anchorMax = Vector2.one;
            lRect.offsetMin = Vector2.zero;
            lRect.offsetMax = Vector2.zero;

            failFlashOverlay = lOverlayObject.GetComponent<Image>();
            failFlashOverlay.color = FAIL_FLASH_COLOR;
            failFlashOverlay.raycastTarget = false;
            lOverlayObject.SetActive(false);
        }

        private void SetFailFlash(bool pVisible)
        {
            if (failFlashOverlay == null)
                return;

            failFlashOverlay.DOKill();

            if (pVisible)
            {
                failFlashOverlay.gameObject.SetActive(true);
                Color lStart = FAIL_FLASH_COLOR;
                lStart.a = FAIL_FLASH_CLEAR_ALPHA;
                failFlashOverlay.color = lStart;

                Sequence lSeq = DOTween.Sequence()
                    .SetUpdate(true)
                    .SetTarget(failFlashOverlay)
                    .SetLink(failFlashOverlay.gameObject);

                lSeq.Append(failFlashOverlay.DOFade(FAIL_FLASH_PEAK_ALPHA, FAIL_FLASH_IN_DURATION)
                    .SetEase(Ease.OutQuad));

                lSeq.Append(failFlashOverlay.DOFade(FAIL_FLASH_HOLD_ALPHA, FAIL_FLASH_SETTLE_DURATION)
                    .SetEase(Ease.OutQuad));
                return;
            }

            if (!failFlashOverlay.gameObject.activeSelf)
                return;

            failFlashOverlay.DOFade(FAIL_FLASH_CLEAR_ALPHA, FAIL_FLASH_OUT_DURATION)
                .SetEase(Ease.OutQuad)
                .SetUpdate(true)
                .SetTarget(failFlashOverlay)
                .SetLink(failFlashOverlay.gameObject)
                .OnComplete(() => failFlashOverlay.gameObject.SetActive(false));
        }

        private Vector2 GetCurrentBannerPosition()
        {
            statusBannerRoot.anchorMin = TOP_CENTER_ANCHOR;
            statusBannerRoot.anchorMax = TOP_CENTER_ANCHOR;

            if (statusBannerRoot.TryGetComponent(out ResponsiveElement lBannerElement))
                return lBannerElement.GetAnchoredPosition(ResponsiveUI.GetScreenLayout());

            float lY = ResponsiveUI.GetScreenLayout() == EScreenLayout.Phone ? FALLBACK_PORTRAIT_BANNER_Y : FALLBACK_LANDSCAPE_BANNER_Y;
            return new Vector2(0f, lY);
        }

        private void LateUpdate()
        {
            if (canvas != null && canvas.worldCamera == null)
                canvas.worldCamera = GetWorldCamera();
        }

        private Camera GetWorldCamera()
        {
            if (CameraManager.Instance != null && CameraManager.Instance.TryGetComponent(out Camera lCam))
                return lCam;

            return Camera.main;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            statusBannerRoot.DOKill();

            if (failFlashOverlay != null)
                failFlashOverlay.DOKill();

            statusMessageText.rectTransform.DOKill();
            statusMessageText.DOKill();

            if (LevelManager.Instance != null)
                LevelManager.Instance.OnModeChanged -= HandleModeChanged;

            if (SceneLoaderManager.Instance != null)
                SceneLoaderManager.Instance.OnExitingToSelector -= Hide;

            if (LangManager.HasInstance)
                LangManager.Instance.OnLangChanged -= UpdateBannerTexts;

            Interactor.OnSpacePressed -= ToggleGame;
        }

        private void HandleModeChanged()
        {
            RefreshHUD();
        }

        private void RefreshHUD()
        {
            EMode lMode = LevelManager.Instance.CurrentMode;

            if (lMode == EMode.Reflection)
            {
                inventoryUI.Show();
                timeScaleSlide.SetValueWithoutNotify(DEFAULT_TIME_SCALE);
                UpdateSpeedLabel(DEFAULT_TIME_SCALE);
            }
            else
                inventoryUI.Hide();

            startButton.SetActive(lMode == EMode.Reflection);
            topMenu.SetActive(lMode == EMode.Reflection);
            solveSpeedBar.SetActive(lMode == EMode.Solve);

            RefreshStatusMessage(lMode);
        }

        private void UpdateBannerTexts()
        {
            if (LevelManager.Instance == null)
                return;

            EMode lMode = LevelManager.Instance.CurrentMode;

            if (lMode == EMode.Victory)
            {
                statusMessageText.text = GetLangOrFallback(ETextKey.LevelClear, winMessage);
                statusSubtitleText.text = GetLangOrFallback(ETextKey.TapContinue, winSubtitle);
            }
            else if (lMode == EMode.Fail)
            {
                statusMessageText.text = GetLangOrFallback(ETextKey.TooBad, failMessage);
                statusSubtitleText.text = GetLangOrFallback(ETextKey.TapRetry, failSubtitle);
            }
        }

        private string GetLangOrFallback(ETextKey pKey, string pFallback)
        {
            string lText = LangManager.Instance.GetText(pKey);
            return string.IsNullOrEmpty(lText) ? pFallback : lText;
        }

        private void RefreshStatusMessage(EMode pMode)
        {
            statusBasePosition = GetCurrentBannerPosition();

            if (pMode == EMode.Victory)
            {
                SetFailFlash(false);

                if (winStarsGroup != null)
                    winStarsGroup.SetActive(true);

                statusBannerBackground.color = WIN_PILL_COLOR;

                string lTitle = GetLangOrFallback(ETextKey.LevelClear, winMessage);
                string lSub = GetLangOrFallback(ETextKey.TapContinue, winSubtitle);

                EffectUI.ShowStatusBanner(
                    statusBannerRoot,
                    statusMessageText,
                    statusSubtitleText,
                    statusBannerBackground,
                    winBannerSprite,
                    statusBasePosition,
                    lTitle,
                    lSub,
                    WIN_TITLE_COLOR,
                    true);
                return;
            }

            if (pMode == EMode.Fail)
            {
                SetFailFlash(true);

                if (winStarsGroup != null)
                    winStarsGroup.SetActive(false);

                statusBannerBackground.color = FAIL_PILL_COLOR;

                string lTitle = GetLangOrFallback(ETextKey.TooBad, failMessage);
                string lSub = GetLangOrFallback(ETextKey.TapRetry, failSubtitle);

                EffectUI.ShowStatusBanner(
                    statusBannerRoot,
                    statusMessageText,
                    statusSubtitleText,
                    statusBannerBackground,
                    failBannerSprite,
                    statusBasePosition,
                    lTitle,
                    lSub,
                    FAIL_TITLE_COLOR,
                    false);
                return;
            }

            SetFailFlash(false);
            EffectUI.HideStatusBanner(statusBannerRoot, statusMessageText);
        }

        private void ToggleGame()
        {
            if (LevelManager.Instance.CurrentMode == EMode.Reflection)
                LevelManager.Instance.TriggerSolve();
            else
                LevelManager.Instance.TriggerReflection();
        }

        public void OnStartClicked()
        {
            ToggleGame();
        }

        public void OnQuitClicked()
        {
            SceneLoaderManager.Instance.LoadSelectorScene();
        }

        public void OnResetClicked()
        {
            if (LevelManager.Instance != null)
                LevelManager.Instance.ResetLevel();
        }

        public void OnSlide()
        {
            float lValue = timeScaleSlide.value;
            if (TickManager.Instance != null)
                TickManager.Instance.SetTimeScale(lValue);

            AudioManager.Instance?.Play(AudioManager.AudioType.SliderTick, Mathf.Lerp(SLIDER_MIN_PITCH, SLIDER_MAX_PITCH, timeScaleSlide.normalizedValue));
            UpdateSpeedLabel(lValue);
        }

        private void UpdateSpeedLabel(float pValue)
        {
            speedValueText.text = string.Format(SPEED_FORMAT, pValue);
        }
    }
}
