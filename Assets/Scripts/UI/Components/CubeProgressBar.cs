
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
    public class CubeProgressBar : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private RectTransform barContainer;
        [SerializeField] private Image trackMaskImage;
        [SerializeField] private RectTransform fillRect;
        [SerializeField] private Image fillImage;
        [SerializeField] private RectTransform ghostFillRect;
        [SerializeField] private Image ghostFillImage;
        [SerializeField] private RectTransform shineRect;
        [SerializeField] private RectTransform starBadge;
        [SerializeField] private TMP_Text countText;
        [SerializeField] private TMP_Text percentText;

        [Header("Sparkles")]
        [SerializeField] private RectTransform[] sparkleStars;

        [Header("Colors")]
        [SerializeField] private Color colorZero = new Color(0.96f, 0.24f, 0.24f, 1f);
        [SerializeField] private Color colorMidLow = new Color(1f, 0.56f, 0.12f, 1f);
        [SerializeField] private Color colorMidHigh = new Color(1f, 0.85f, 0.15f, 1f);
        [SerializeField] private Color colorFull = new Color(0.20f, 0.86f, 0.34f, 1f);
        [SerializeField] private Color flashColor = new Color(1f, 0.98f, 0.82f, 1f);

        [Header("Animation")]
        [SerializeField] private float fillDuration = 0.38f;
        [SerializeField] private float resetDuration = 0.22f;
        [SerializeField] private float shineDuration = 0.55f;

        private const float RATIO_EPSILON = 0.001f;
        private const float FULL_RATIO_THRESHOLD = 0.999f;
        private const float COLOR_MID_LOW_THRESHOLD = 0.35f;
        private const float COLOR_MID_HIGH_THRESHOLD = 0.7f;
        private const float COLOR_HIGH_SPAN = 0.3f;
        private const float GHOST_END_ALPHA = 0.35f;
        private const float GHOST_DURATION_SCALE = 1.15f;
        private const float FILL_FLASH_LERP = 0.45f;
        private const float FILL_OVERSHOOT = 1.3f;
        private const float PERCENT_SCALE = 100f;
        private const float PUNCH_SCALE_STEP = 0.3f;
        private const float PUNCH_DURATION = 0.3f;
        private const int PUNCH_VIBRATO = 5;
        private const float PUNCH_ELASTICITY = 0.7f;
        private const float BAR_PUNCH_DURATION = 0.3f;
        private const int BAR_PUNCH_VIBRATO = 5;
        private const float BAR_PUNCH_ELASTICITY = 0.65f;
        private const float BADGE_STEP_PUNCH = 0.3f;
        private const float BADGE_FULL_PUNCH = 0.45f;
        private const float BADGE_STEP_ROT_Z = -20f;
        private const float BADGE_FULL_ROT_Z = 360f;
        private const float BADGE_STEP_ROT_DURATION = 0.35f;
        private const float BADGE_FULL_ROT_DURATION = 0.55f;
        private const float BADGE_PUNCH_SCALE_DURATION = 0.35f;
        private const int BADGE_PUNCH_VIBRATO = 5;
        private const float BADGE_PUNCH_ELASTICITY = 0.7f;
        private const int BADGE_ROT_VIBRATO = 3;
        private const float BADGE_ROT_ELASTICITY = 0.5f;
        private const float SHINE_START_X = -120f;
        private const float SHINE_END_PADDING = 180f;
        private const float STAR_BIG_RADIUS = 80f;
        private const float STAR_SMALL_RADIUS = 50f;
        private const float STAR_BIG_SCALE = 1.15f;
        private const float STAR_SMALL_SCALE = 0.8f;
        private const float FULL_CIRCLE_DEGREES = 360f;
        private const float STAR_ANGLE_JITTER = 18f;
        private const float STAR_SPIN_RANGE = 140f;
        private const float STAR_POP_DURATION = 0.15f;
        private const float STAR_MOVE_DURATION = 0.4f;
        private const float STAR_FADE_DELAY = 0.2f;
        private const float STAR_FADE_DURATION = 0.25f;
        private const float STAR_HIDDEN_ALPHA = 0f;
        private const float WIN_BADGE_SCALE = 1.15f;
        private const float WIN_BADGE_ANGLE = 10f;
        private const float WIN_BADGE_DURATION = 0.35f;
        private const float FAIL_SHAKE_DURATION = 0.4f;
        private const int FAIL_SHAKE_VIBRATO = 20;
        private const float FAIL_SHAKE_RANDOMNESS = 90f;
        private const bool FAIL_SHAKE_SNAPPING = false;
        private const bool FAIL_SHAKE_FADE_OUT = true;
        private const float FAIL_COLOR_DURATION = 0.4f;
        private const int INFINITE_LOOPS = -1;

        private static Color CAPSULE_BG_COLOR = new Color(0.11f, 0.125f, 0.17f, 0.88f);
        private static Color PERCENT_TEXT_COLOR = new Color(1f, 0.92f, 0.35f, 1f);
        private static Vector3 BAR_FULL_PUNCH = new Vector3(0.12f, 0.24f, 0f);
        private static Vector3 BAR_STEP_PUNCH = new Vector3(0.06f, 0.15f, 0f);
        private static Vector2 FAIL_SHAKE_STRENGTH = new Vector2(18f, 4f);
        private static Vector2 SHINE_ANCHOR_MIN = new Vector2(0f, 0f);
        private static Vector2 SHINE_ANCHOR_MAX = new Vector2(0f, 1f);

        private const float TRACK_CENTER_PIVOT = 0.5f;

        private float displayedRatio;
        private uint lastSavedCount;
        private Vector2 baseAnchoredPosition;
        private float starBadgeBaseY;
        private Quaternion starBadgeBaseRotation;
        private Image[] sparkleStarImages;
        private Tween fillTween;
        private Tween ghostTween;
        private Tween colorTween;
        private Tween shineTween;
        private Sequence winLoop;

        private void Awake()
        {
            baseAnchoredPosition = barContainer.anchoredPosition;
            if (starBadge != null)
            {
                starBadgeBaseY = starBadge.anchoredPosition.y;
                starBadgeBaseRotation = starBadge.localRotation;
            }

            if (!barContainer.TryGetComponent(out Image _))
            {
                Image lCapsule = barContainer.gameObject.AddComponent<Image>();
                lCapsule.color = CAPSULE_BG_COLOR;
                lCapsule.raycastTarget = false;

                if (trackMaskImage.sprite != null && trackMaskImage.type == Image.Type.Sliced)
                {
                    lCapsule.sprite = trackMaskImage.sprite;
                    lCapsule.type = Image.Type.Sliced;
                }
            }

            countText.color = Color.white;
            percentText.color = PERCENT_TEXT_COLOR;

            CacheSparkleImages();
            HideSparkles();
            SetFillNow(0f);
        }

        private void CacheSparkleImages()
        {
            if (sparkleStars == null)
                return;

            sparkleStarImages = new Image[sparkleStars.Length];
            for (int lI = 0; lI < sparkleStars.Length; lI++)
            {
                if (sparkleStars[lI] != null)
                    sparkleStars[lI].TryGetComponent(out sparkleStarImages[lI]);
            }
        }

        private void Start()
        {
            Subscribe();
            if (LevelManager.Instance != null)
                UpdateProgress(LevelManager.Instance.CubesSaved, LevelManager.Instance.TotalCubes, true);
        }

        private void OnEnable()
        {
            Subscribe();
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        private void OnDestroy()
        {
            Unsubscribe();
            KillTweens();
        }

        private void Subscribe()
        {
            if (LevelManager.Instance == null)
                return;

            LevelManager.Instance.OnCubeProgressChanged -= HandleProgressChanged;
            LevelManager.Instance.OnCubeProgressChanged += HandleProgressChanged;
            LevelManager.Instance.OnModeChanged -= HandleModeChanged;
            LevelManager.Instance.OnModeChanged += HandleModeChanged;
        }

        private void Unsubscribe()
        {
            if (LevelManager.Instance == null)
                return;

            LevelManager.Instance.OnCubeProgressChanged -= HandleProgressChanged;
            LevelManager.Instance.OnModeChanged -= HandleModeChanged;
        }

        private void HandleModeChanged()
        {
            if (LevelManager.Instance == null)
                return;

            EMode lMode = LevelManager.Instance.CurrentMode;
            if (lMode == EMode.Reflection)
            {
                StopWinLoop();
                UpdateProgress(0, LevelManager.Instance.TotalCubes, false);
            }
            else if (lMode == EMode.Fail)
            {
                StopWinLoop();
                PlayFailShake();
            }
            else if (lMode == EMode.Victory)
            {
                PlayWinEffect();
            }
        }

        private void HandleProgressChanged(uint pSaved, uint pTotal)
        {
            UpdateProgress(pSaved, pTotal, false);
        }

        public void UpdateProgress(uint pSaved, uint pTotal, bool pInstant)
        {
            float lTargetRatio = pTotal > 0 ? Mathf.Clamp01((float)pSaved / pTotal) : 0f;
            bool lIncreased = pSaved > lastSavedCount;
            lastSavedCount = pSaved;

            UpdateLabels(pSaved, pTotal, lTargetRatio, lIncreased && !pInstant);
            Color lTargetColor = GetProgressColor(lTargetRatio);

            if (pInstant)
            {
                StopWinLoop();
                SetFillNow(lTargetRatio);
                fillImage.color = lTargetColor;
                return;
            }

            fillTween?.Kill();
            ghostTween?.Kill();
            colorTween?.Kill();

            if (lIncreased)
            {
                ghostFillRect.gameObject.SetActive(lTargetRatio > RATIO_EPSILON);
                ghostFillRect.anchorMax = new Vector2(lTargetRatio, 1f);

                ghostFillImage.DOKill();
                ghostFillImage.color = flashColor;
                ghostFillImage.DOFade(GHOST_END_ALPHA, fillDuration * GHOST_DURATION_SCALE)
                    .SetEase(Ease.OutQuad)
                    .SetUpdate(true)
                    .SetTarget(ghostFillImage)
                    .SetLink(ghostFillImage.gameObject);

                fillRect.gameObject.SetActive(true);

                fillTween = DOTween.To(() => displayedRatio, SetFillAnchor, lTargetRatio, fillDuration)
                    .SetEase(Ease.OutBack, FILL_OVERSHOOT)
                    .SetUpdate(true)
                    .SetTarget(this)
                    .SetLink(gameObject);

                fillImage.color = Color.Lerp(lTargetColor, Color.white, FILL_FLASH_LERP);
                colorTween = fillImage.DOColor(lTargetColor, fillDuration)
                    .SetEase(Ease.OutQuad)
                    .SetUpdate(true)
                    .SetTarget(fillImage)
                    .SetLink(fillImage.gameObject);

                PlayStepEffect(lTargetRatio >= FULL_RATIO_THRESHOLD);
            }
            else
            {
                float lStartRatio = displayedRatio;
                fillTween = DOTween.To(() => displayedRatio, SetFillAnchor, lTargetRatio, resetDuration)
                    .SetEase(Ease.OutCubic)
                    .SetUpdate(true)
                    .SetTarget(this)
                    .SetLink(gameObject)
                    .OnComplete(() =>
                    {
                        if (displayedRatio <= RATIO_EPSILON)
                        {
                            fillRect.gameObject.SetActive(false);
                            ghostFillRect.gameObject.SetActive(false);
                        }
                    });

                float lGhost = lStartRatio;
                ghostTween = DOTween.To(() => lGhost, pValue =>
                {
                    lGhost = pValue;
                    ghostFillRect.anchorMax = new Vector2(lGhost, 1f);
                }, lTargetRatio, resetDuration)
                    .SetEase(Ease.OutCubic)
                    .SetUpdate(true)
                    .SetTarget(ghostFillRect)
                    .SetLink(gameObject);

                colorTween = fillImage.DOColor(lTargetColor, resetDuration)
                    .SetEase(Ease.OutQuad)
                    .SetUpdate(true)
                    .SetTarget(fillImage)
                    .SetLink(fillImage.gameObject);
            }
        }

        private void SetFillNow(float pRatio)
        {
            displayedRatio = pRatio;
            bool lVisible = pRatio > RATIO_EPSILON;

            fillRect.gameObject.SetActive(lVisible);
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = new Vector2(pRatio, 1f);

            ghostFillRect.gameObject.SetActive(lVisible);
            ghostFillRect.anchorMin = Vector2.zero;
            ghostFillRect.anchorMax = new Vector2(pRatio, 1f);

            UpdateGemDotPosition(pRatio);
        }

        private void SetFillAnchor(float pValue)
        {
            displayedRatio = Mathf.Clamp01(pValue);
            fillRect.gameObject.SetActive(displayedRatio > RATIO_EPSILON);
            fillRect.anchorMax = new Vector2(displayedRatio, 1f);
            UpdateGemDotPosition(pValue);
        }

        private void UpdateGemDotPosition(float pRatio)
        {
            if (starBadge == null || trackMaskImage == null)
                return;

            RectTransform lTrack = trackMaskImage.rectTransform;
            float lTrackWidth = lTrack.rect.width > 0f ? lTrack.rect.width : lTrack.sizeDelta.x;
            float lX = lTrack.anchoredPosition.x + (pRatio - TRACK_CENTER_PIVOT) * lTrackWidth;
            starBadge.anchoredPosition = new Vector2(lX, starBadgeBaseY);
        }

        private void UpdateLabels(uint pSaved, uint pTotal, float pRatio, bool pPunch)
        {
            int lPercent = Mathf.RoundToInt(pRatio * PERCENT_SCALE);

            countText.text = $"{pSaved}/{pTotal}";
            if (pPunch)
            {
                countText.rectTransform.DOKill();
                countText.rectTransform.localScale = Vector3.one;
                countText.rectTransform.DOPunchScale(Vector3.one * PUNCH_SCALE_STEP, PUNCH_DURATION, PUNCH_VIBRATO, PUNCH_ELASTICITY)
                    .SetUpdate(true)
                    .SetLink(countText.gameObject);
            }

            percentText.text = $"{lPercent}%";
            if (pPunch)
            {
                percentText.rectTransform.DOKill();
                percentText.rectTransform.localScale = Vector3.one;
                percentText.rectTransform.DOPunchScale(Vector3.one * PUNCH_SCALE_STEP, PUNCH_DURATION, PUNCH_VIBRATO, PUNCH_ELASTICITY)
                    .SetUpdate(true)
                    .SetLink(percentText.gameObject);
            }
        }

        private Color GetProgressColor(float pRatio)
        {
            if (pRatio <= COLOR_MID_LOW_THRESHOLD)
                return Color.Lerp(colorZero, colorMidLow, pRatio / COLOR_MID_LOW_THRESHOLD);
            if (pRatio <= COLOR_MID_HIGH_THRESHOLD)
                return Color.Lerp(colorMidLow, colorMidHigh, (pRatio - COLOR_MID_LOW_THRESHOLD) / COLOR_MID_LOW_THRESHOLD);

            return Color.Lerp(colorMidHigh, colorFull, (pRatio - COLOR_MID_HIGH_THRESHOLD) / COLOR_HIGH_SPAN);
        }

        private void PlayStepEffect(bool pFull)
        {
            baseAnchoredPosition = barContainer.anchoredPosition;
            barContainer.DOKill();
            barContainer.localScale = Vector3.one;
            barContainer.anchoredPosition = baseAnchoredPosition;
            Vector3 lPunch = pFull ? BAR_FULL_PUNCH : BAR_STEP_PUNCH;
            barContainer.DOPunchScale(lPunch, BAR_PUNCH_DURATION, BAR_PUNCH_VIBRATO, BAR_PUNCH_ELASTICITY)
                .SetUpdate(true)
                .SetLink(barContainer.gameObject);

            float lBadgePunch = pFull ? BADGE_FULL_PUNCH : BADGE_STEP_PUNCH;
            float lRotZ = pFull ? BADGE_FULL_ROT_Z : BADGE_STEP_ROT_Z;
            float lRotDuration = pFull ? BADGE_FULL_ROT_DURATION : BADGE_STEP_ROT_DURATION;

            starBadge.DOKill();
            starBadge.localScale = Vector3.one;
            starBadge.localRotation = starBadgeBaseRotation;
            starBadge.DOPunchScale(Vector3.one * lBadgePunch, BADGE_PUNCH_SCALE_DURATION, BADGE_PUNCH_VIBRATO, BADGE_PUNCH_ELASTICITY)
                .SetUpdate(true)
                .SetLink(starBadge.gameObject);

            starBadge.DOPunchRotation(Vector3.forward * lRotZ, lRotDuration, BADGE_ROT_VIBRATO, BADGE_ROT_ELASTICITY)
                .SetUpdate(true)
                .SetLink(starBadge.gameObject);

            PlayShine();
            PlayStars(pFull);
        }

        private void PlayShine()
        {
            shineTween?.Kill();
            shineRect.gameObject.SetActive(true);
            shineRect.anchorMin = SHINE_ANCHOR_MIN;
            shineRect.anchorMax = SHINE_ANCHOR_MAX;
            shineRect.anchoredPosition = new Vector2(SHINE_START_X, 0f);

            float lTravel = barContainer.rect.width + SHINE_END_PADDING;
            shineTween = shineRect.DOAnchorPosX(lTravel, shineDuration)
                .SetEase(Ease.OutQuad)
                .SetUpdate(true)
                .SetLink(shineRect.gameObject)
                .OnComplete(() => shineRect.gameObject.SetActive(false));
        }

        private void PlayStars(bool pBig)
        {
            if (sparkleStars == null || sparkleStars.Length == 0)
                return;

            float lRadius = pBig ? STAR_BIG_RADIUS : STAR_SMALL_RADIUS;
            float lScale = pBig ? STAR_BIG_SCALE : STAR_SMALL_SCALE;

            for (int lI = 0; lI < sparkleStars.Length; lI++)
            {
                RectTransform lStar = sparkleStars[lI];
                if (lStar == null)
                    continue;

                lStar.DOKill();
                lStar.gameObject.SetActive(true);
                lStar.anchoredPosition = Vector2.zero;
                lStar.localScale = Vector3.zero;
                lStar.localRotation = Quaternion.identity;

                float lAngle = (lI * (FULL_CIRCLE_DEGREES / sparkleStars.Length) + Random.Range(-STAR_ANGLE_JITTER, STAR_ANGLE_JITTER)) * Mathf.Deg2Rad;
                Vector2 lOffset = new Vector2(Mathf.Cos(lAngle), Mathf.Sin(lAngle)) * lRadius;

                Image lImg = sparkleStarImages != null && lI < sparkleStarImages.Length ? sparkleStarImages[lI] : null;
                if (lImg != null)
                {
                    lImg.DOKill();
                    lImg.color = Color.white;
                }

                Sequence lSeq = DOTween.Sequence()
                    .SetUpdate(true)
                    .SetLink(lStar.gameObject);

                lSeq.Append(lStar.DOScale(Vector3.one * lScale, STAR_POP_DURATION)
                    .SetEase(Ease.OutBack));

                lSeq.Join(lStar.DOAnchorPos(lOffset, STAR_MOVE_DURATION)
                    .SetEase(Ease.OutQuad));

                lSeq.Join(lStar.DOLocalRotate(Vector3.forward * Random.Range(-STAR_SPIN_RANGE, STAR_SPIN_RANGE), STAR_MOVE_DURATION, RotateMode.FastBeyond360)
                    .SetEase(Ease.OutQuad));

                if (lImg != null)
                {
                    lSeq.Insert(STAR_FADE_DELAY, lImg.DOFade(STAR_HIDDEN_ALPHA, STAR_FADE_DURATION)
                        .SetEase(Ease.InQuad));
                }

                lSeq.OnComplete(() => lStar.gameObject.SetActive(false));
            }
        }

        private void PlayWinEffect()
        {
            StopWinLoop();
            PlayStars(true);
            PlayShine();

            winLoop = DOTween.Sequence()
                .SetUpdate(true)
                .SetLink(gameObject);

            float lBaseZ = starBadgeBaseRotation.eulerAngles.z;

            winLoop.Append(starBadge.DOScale(Vector3.one * WIN_BADGE_SCALE, WIN_BADGE_DURATION)
                .SetEase(Ease.InOutSine));

            winLoop.Join(starBadge.DOLocalRotate(Vector3.forward * (lBaseZ + WIN_BADGE_ANGLE), WIN_BADGE_DURATION)
                .SetEase(Ease.InOutSine));

            winLoop.Append(starBadge.DOScale(Vector3.one, WIN_BADGE_DURATION)
                .SetEase(Ease.InOutSine));

            winLoop.Join(starBadge.DOLocalRotate(Vector3.forward * (lBaseZ - WIN_BADGE_ANGLE), WIN_BADGE_DURATION)
                .SetEase(Ease.InOutSine));

            winLoop.SetLoops(INFINITE_LOOPS, LoopType.Yoyo);
        }

        private void StopWinLoop()
        {
            winLoop?.Kill();
            winLoop = null;

            starBadge.localScale = Vector3.one;
            starBadge.localRotation = starBadgeBaseRotation;
        }

        private void PlayFailShake()
        {
            baseAnchoredPosition = barContainer.anchoredPosition;
            barContainer.DOKill();
            barContainer.anchoredPosition = baseAnchoredPosition;
            barContainer.DOShakeAnchorPos(
                FAIL_SHAKE_DURATION,
                FAIL_SHAKE_STRENGTH,
                FAIL_SHAKE_VIBRATO,
                FAIL_SHAKE_RANDOMNESS,
                FAIL_SHAKE_SNAPPING,
                FAIL_SHAKE_FADE_OUT)
                .SetUpdate(true)
                .SetLink(barContainer.gameObject);

            Color lBefore = fillImage.color;
            fillImage.DOKill();
            fillImage.color = colorZero;
            fillImage.DOColor(lBefore, FAIL_COLOR_DURATION)
                .SetEase(Ease.OutQuad)
                .SetUpdate(true)
                .SetLink(fillImage.gameObject);
        }

        private void HideSparkles()
        {
            if (sparkleStars == null)
                return;

            foreach (RectTransform lStar in sparkleStars)
                lStar?.gameObject.SetActive(false);
        }

        private void KillTweens()
        {
            fillTween?.Kill();
            ghostTween?.Kill();
            colorTween?.Kill();
            shineTween?.Kill();
            StopWinLoop();
            barContainer?.DOKill();
            starBadge?.DOKill();
            ghostFillImage?.DOKill();
            fillImage?.DOKill();
            countText?.rectTransform.DOKill();
            percentText?.rectTransform.DOKill();

            if (sparkleStars != null)
            {
                for (int lI = 0; lI < sparkleStars.Length; lI++)
                    sparkleStars[lI]?.DOKill();
            }

            if (sparkleStarImages != null)
            {
                for (int lI = 0; lI < sparkleStarImages.Length; lI++)
                    sparkleStarImages[lI]?.DOKill();
            }
        }
    }
}
