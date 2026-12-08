
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Com.IsartDigital.Rush
{
    public static class EffectUI
    {
        private const float MENU_SHOW_DURATION = 0.3f;
        private const float MENU_HIDE_DURATION = 0.2f;
        private const float MENU_FADE_RATIO = 0.8f;
        private const float MENU_SHOW_OVERSHOOT = 1.5f;
        private const float MENU_HIDE_SCALE = 0.8f;
        private const float MENU_HIDE_OVERSHOOT = 1.4f;
        private const float BANNER_DROP_OFFSET_Y = 85f;
        private const float BANNER_DURATION = 0.4f;
        private const float BANNER_START_SCALE = 0.7f;
        private const float BANNER_MOVE_OVERSHOOT = 1.5f;
        private const float BANNER_SCALE_OVERSHOOT = 1.6f;
        private const float BANNER_FADE_RATIO = 0.55f;
        private const float BANNER_WIN_ANGLE = -6f;
        private const float BANNER_FAIL_ANGLE = 5f;
        private const float BANNER_WIN_PULSE_SCALE = 1.05f;
        private const float BANNER_WIN_PULSE_DURATION = 0.7f;
        private const float BANNER_FAIL_SHAKE_DURATION = 0.3f;
        private const int BANNER_FAIL_SHAKE_VIBRATO = 16;
        private const float BANNER_FAIL_SHAKE_RANDOMNESS = 90f;
        private const bool BANNER_FAIL_SHAKE_SNAPPING = false;
        private const bool BANNER_FAIL_SHAKE_FADE_OUT = true;
        private const float POP_DURATION = 0.3f;
        private const float POP_OVERSHOOT = 1.8f;
        private const float HALF = 0.5f;
        private const float ALPHA_VISIBLE = 1f;
        private const float ALPHA_HIDDEN = 0f;
        private const int INFINITE_LOOPS = -1;
        private const float DEFAULT_FLOAT_HEIGHT = 10f;
        private const float DEFAULT_FLOAT_DURATION = 1.4f;
        private const float DEFAULT_FLOAT_ANGLE = 1.6f;
        private const float DEFAULT_PULSE_SCALE = 1.07f;
        private const float DEFAULT_PULSE_DURATION = 0.72f;
        private const float TUTO_ICON_POP_SCALE = 0.84f;
        private const float TUTO_ICON_POP_DURATION = 0.2f;
        private const float TUTO_ICON_POP_OVERSHOOT = 1.4f;
        private const float TUTO_BODY_DURATION = 0.16f;
        private const float TUTO_BODY_START_ALPHA = 0.35f;

        private static Vector3 MENU_START_SCALE = new Vector3(0.8f, 0.8f, 1f);
        private static Vector3 BANNER_WIN_START_SCALE = new Vector3(0.55f, 1.25f, 1f);
        private static Vector3 BANNER_FAIL_START_SCALE = new Vector3(1.15f, 0.7f, 1f);
        private static Vector2 BANNER_FAIL_SHAKE = new Vector2(18f, 3f);
        private static Vector3 POP_START_SCALE = new Vector3(0.85f, 1.15f, 1f);

        public static void ShowStatusBanner(TMP_Text pText, Vector2 pBasePosition, string pMessage, Color pColor)
        {
            if (pText == null)
                return;

            RectTransform lRect = pText.rectTransform;
            lRect.DOKill();
            pText.DOKill();

            pText.gameObject.SetActive(true);
            pText.text = pMessage;
            pText.color = new Color(pColor.r, pColor.g, pColor.b, ALPHA_HIDDEN);

            lRect.anchoredPosition = pBasePosition + Vector2.up * BANNER_DROP_OFFSET_Y;
            lRect.localScale = Vector3.one * BANNER_START_SCALE;

            Sequence lSeq = DOTween.Sequence()
                .SetTarget(lRect)
                .SetUpdate(true)
                .SetLink(pText.gameObject);

            lSeq.Append(lRect.DOAnchorPos(pBasePosition, BANNER_DURATION)
                .SetEase(Ease.OutBack, BANNER_MOVE_OVERSHOOT));

            lSeq.Join(lRect.DOScale(Vector3.one, BANNER_DURATION)
                .SetEase(Ease.OutBack, BANNER_SCALE_OVERSHOOT));

            lSeq.Join(pText.DOFade(ALPHA_VISIBLE, BANNER_DURATION * BANNER_FADE_RATIO)
                .SetEase(Ease.OutQuad));
        }

        public static void ShowStatusBanner(
            RectTransform pBannerRoot,
            TMP_Text pTitleText,
            TMP_Text pSubtitleText,
            Image pBannerBackground,
            Sprite pBannerSprite,
            Vector2 pBasePosition,
            string pMessage,
            string pSubtitle,
            Color pTitleColor,
            bool pIsWin)
        {
            if (pBannerRoot == null)
            {
                ShowStatusBanner(pTitleText, pBasePosition, pMessage, pTitleColor);
                return;
            }

            pBannerRoot.DOKill();
            pBannerRoot.gameObject.SetActive(true);

            if (pBannerBackground != null && pBannerSprite != null)
                pBannerBackground.sprite = pBannerSprite;

            if (pTitleText != null)
            {
                pTitleText.gameObject.SetActive(true);
                pTitleText.text = pMessage;
                pTitleText.color = pTitleColor;
            }

            if (pSubtitleText != null)
            {
                bool lHasSub = !string.IsNullOrEmpty(pSubtitle);
                pSubtitleText.gameObject.SetActive(lHasSub);
                if (lHasSub)
                    pSubtitleText.text = pSubtitle;
            }

            if (!pBannerRoot.TryGetComponent(out CanvasGroup lGroup))
                lGroup = pBannerRoot.gameObject.AddComponent<CanvasGroup>();

            lGroup.DOKill();
            lGroup.alpha = ALPHA_HIDDEN;
            pBannerRoot.anchoredPosition = pBasePosition + Vector2.up * BANNER_DROP_OFFSET_Y;
            pBannerRoot.localScale = pIsWin ? BANNER_WIN_START_SCALE : BANNER_FAIL_START_SCALE;
            pBannerRoot.localRotation = Quaternion.Euler(0f, 0f, pIsWin ? BANNER_WIN_ANGLE : BANNER_FAIL_ANGLE);

            Sequence lSeq = DOTween.Sequence()
                .SetTarget(pBannerRoot)
                .SetUpdate(true)
                .SetLink(pBannerRoot.gameObject);

            lSeq.Append(pBannerRoot.DOAnchorPos(pBasePosition, BANNER_DURATION)
                .SetEase(Ease.OutBack, BANNER_SCALE_OVERSHOOT));

            lSeq.Join(pBannerRoot.DOScale(Vector3.one, BANNER_DURATION)
                .SetEase(Ease.OutBack, BANNER_SCALE_OVERSHOOT));

            lSeq.Join(pBannerRoot.DOLocalRotate(Vector3.zero, BANNER_DURATION)
                .SetEase(Ease.OutBack));

            lSeq.Join(lGroup.DOFade(ALPHA_VISIBLE, BANNER_DURATION * HALF)
                .SetEase(Ease.OutQuad));

            if (pIsWin)
            {
                lSeq.OnComplete(() =>
                {
                    pBannerRoot.DOScale(Vector3.one * BANNER_WIN_PULSE_SCALE, BANNER_WIN_PULSE_DURATION)
                        .SetEase(Ease.InOutSine)
                        .SetLoops(INFINITE_LOOPS, LoopType.Yoyo)
                        .SetUpdate(true)
                        .SetTarget(pBannerRoot)
                        .SetLink(pBannerRoot.gameObject);
                });
            }
            else
            {
                lSeq.Append(pBannerRoot.DOShakeAnchorPos(
                    BANNER_FAIL_SHAKE_DURATION,
                    BANNER_FAIL_SHAKE,
                    BANNER_FAIL_SHAKE_VIBRATO,
                    BANNER_FAIL_SHAKE_RANDOMNESS,
                    BANNER_FAIL_SHAKE_SNAPPING,
                    BANNER_FAIL_SHAKE_FADE_OUT));
            }
        }

        public static void HideStatusBanner(TMP_Text pText)
        {
            if (pText == null)
                return;

            pText.rectTransform.DOKill();
            pText.DOKill();
            pText.gameObject.SetActive(false);
        }

        public static void HideStatusBanner(RectTransform pBannerRoot, TMP_Text pFallbackText)
        {
            if (pBannerRoot != null)
            {
                pBannerRoot.DOKill();
                if (pBannerRoot.TryGetComponent(out CanvasGroup lGroup))
                    lGroup.DOKill();

                pBannerRoot.gameObject.SetActive(false);
            }

            if (pFallbackText != null && (pBannerRoot == null || !pFallbackText.transform.IsChildOf(pBannerRoot)))
                HideStatusBanner(pFallbackText);
        }

        public static void PlayBannerPop(RectTransform pRect)
        {
            if (pRect == null)
                return;

            pRect.DOKill();
            pRect.localScale = POP_START_SCALE;
            pRect.DOScale(Vector3.one, POP_DURATION)
                .SetEase(Ease.OutBack, POP_OVERSHOOT)
                .SetUpdate(true)
                .SetTarget(pRect)
                .SetLink(pRect.gameObject);
        }

        public static void PlayFloatLoop(
            RectTransform pRect,
            float pHeight = DEFAULT_FLOAT_HEIGHT,
            float pDuration = DEFAULT_FLOAT_DURATION,
            float pAngle = DEFAULT_FLOAT_ANGLE)
        {
            if (pRect == null)
                return;

            pRect.DOKill();
            Vector2 lBasePos = pRect.anchoredPosition;
            float lMinY = lBasePos.y - pHeight * HALF;
            float lMaxY = lBasePos.y + pHeight;

            Sequence lIntro = DOTween.Sequence()
                .SetTarget(pRect)
                .SetUpdate(true)
                .SetLink(pRect.gameObject);

            lIntro.Append(pRect.DOAnchorPosY(lMinY, pDuration * HALF)
                .SetEase(Ease.InOutSine));

            lIntro.Join(pRect.DOLocalRotate(Vector3.forward * -pAngle, pDuration * HALF)
                .SetEase(Ease.InOutSine));

            lIntro.OnComplete(() =>
            {
                Sequence lLoop = DOTween.Sequence()
                    .SetTarget(pRect)
                    .SetUpdate(true)
                    .SetLink(pRect.gameObject);

                lLoop.Append(pRect.DOAnchorPosY(lMaxY, pDuration)
                    .SetEase(Ease.InOutSine));

                lLoop.Join(pRect.DOLocalRotate(Vector3.forward * pAngle, pDuration)
                    .SetEase(Ease.InOutSine));

                lLoop.SetLoops(INFINITE_LOOPS, LoopType.Yoyo);
            });
        }

        public static void PlayPulseLoop(
            RectTransform pRect,
            float pScale = DEFAULT_PULSE_SCALE,
            float pDuration = DEFAULT_PULSE_DURATION)
        {
            if (pRect == null)
                return;

            pRect.DOKill();
            pRect.localScale = Vector3.one;
            pRect.DOScale(Vector3.one * pScale, pDuration)
                .SetEase(Ease.InOutSine)
                .SetLoops(INFINITE_LOOPS, LoopType.Yoyo)
                .SetUpdate(true)
                .SetTarget(pRect)
                .SetLink(pRect.gameObject);
        }

        public static void ShowMenu(RectTransform pRect, CanvasGroup pCanvasGroup, bool pAnimateScale, Action pOnComplete = null)
        {
            if (pRect == null || pCanvasGroup == null)
            {
                pOnComplete?.Invoke();
                return;
            }

            pRect.DOKill();
            pCanvasGroup.DOKill();

            pRect.gameObject.SetActive(true);
            pCanvasGroup.interactable = true;
            pCanvasGroup.blocksRaycasts = true;
            pCanvasGroup.alpha = ALPHA_HIDDEN;

            Sequence lSeq = DOTween.Sequence()
                .SetUpdate(true)
                .SetTarget(pRect)
                .SetLink(pRect.gameObject);

            lSeq.Append(pCanvasGroup.DOFade(ALPHA_VISIBLE, MENU_SHOW_DURATION * MENU_FADE_RATIO)
                .SetEase(Ease.OutQuad));

            if (pAnimateScale)
            {
                pRect.localScale = MENU_START_SCALE;
                lSeq.Join(pRect.DOScale(Vector3.one, MENU_SHOW_DURATION)
                    .SetEase(Ease.OutBack, MENU_SHOW_OVERSHOOT));
            }

            lSeq.OnComplete(() => pOnComplete?.Invoke());
        }

        public static void HideMenu(RectTransform pRect, CanvasGroup pCanvasGroup, bool pAnimateScale, Action pOnComplete = null)
        {
            if (pRect == null || pCanvasGroup == null || !pRect.gameObject.activeSelf)
            {
                pOnComplete?.Invoke();
                return;
            }

            pRect.DOKill();
            pCanvasGroup.DOKill();

            pCanvasGroup.interactable = false;
            pCanvasGroup.blocksRaycasts = false;

            Sequence lSeq = DOTween.Sequence()
                .SetUpdate(true)
                .SetTarget(pRect)
                .SetLink(pRect.gameObject);

            lSeq.Append(pCanvasGroup.DOFade(ALPHA_HIDDEN, MENU_HIDE_DURATION)
                .SetEase(Ease.InQuad));

            if (pAnimateScale)
            {
                lSeq.Join(pRect.DOScale(Vector3.one * MENU_HIDE_SCALE, MENU_HIDE_DURATION)
                    .SetEase(Ease.InBack, MENU_HIDE_OVERSHOOT));
            }

            lSeq.OnComplete(() =>
            {
                pRect.gameObject.SetActive(false);

                if (pAnimateScale)
                    pRect.localScale = Vector3.one;

                pOnComplete?.Invoke();
            });
        }

        public static void PlayTutorialStepTransition(RectTransform pIconRect, CanvasGroup pBodyGroup)
        {
            if (pIconRect != null)
            {
                pIconRect.DOKill();
                pIconRect.localScale = Vector3.one * TUTO_ICON_POP_SCALE;
                pIconRect.DOScale(Vector3.one, TUTO_ICON_POP_DURATION)
                    .SetEase(Ease.OutBack, TUTO_ICON_POP_OVERSHOOT)
                    .SetUpdate(true)
                    .SetTarget(pIconRect)
                    .SetLink(pIconRect.gameObject);
            }

            if (pBodyGroup != null)
            {
                pBodyGroup.DOKill();
                pBodyGroup.alpha = TUTO_BODY_START_ALPHA;
                pBodyGroup.DOFade(ALPHA_VISIBLE, TUTO_BODY_DURATION)
                    .SetEase(Ease.OutQuad)
                    .SetUpdate(true)
                    .SetTarget(pBodyGroup)
                    .SetLink(pBodyGroup.gameObject);
            }
        }
    }
}
