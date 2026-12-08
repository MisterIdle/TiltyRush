
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Com.IsartDigital.Rush
{
    [RequireComponent(typeof(CanvasScaler))]
    public class ResponsiveUI : MonoBehaviour
    {
        public Action<EScreenLayout> OnLayoutChanged;

        [Header("Resolution")]
        [SerializeField] private Vector2 referenceResolution = new Vector2(1920f, 1080f);
        [SerializeField] private Vector2 portraitReferenceResolution = new Vector2(1080f, 1920f);
        [SerializeField] private float wideAspectThreshold = 1.85f;
        [SerializeField] private float narrowAspectThreshold = 1.5f;

        [Header("Safe Area")]
        [SerializeField] private RectTransform safeAreaRoot;
        [SerializeField] private bool applySafeArea = true;

        [Header("Scale")]
        [SerializeField] private float mobileScaleFactor = 1.3f;
        [SerializeField] private float portraitMobileScaleFactor = 1.25f;

        private CanvasScaler canvasScaler;
        private Vector2Int lastScreenSize;
        private Rect lastSafeArea;
        private ScreenOrientation lastOrientation;

        private const float MIN_MATCH_RATIO = 0.35f;
        private const float MAX_MATCH_RATIO = 0.85f;

        private static List<ResponsiveUI> activeInstances = new List<ResponsiveUI>();
        private static bool debugPhoneOverride;

        public EScreenLayout CurrentLayout { get; private set; } = EScreenLayout.PC;
        public float WideAspectThreshold => wideAspectThreshold;

        public static EScreenLayout GetScreenLayout()
        {
            if (debugPhoneOverride)
                return EScreenLayout.Phone;

            return Screen.height > Screen.width ? EScreenLayout.Phone : EScreenLayout.PC;
        }

        public static void SetDebugPhoneMode(bool pEnabled)
        {
            debugPhoneOverride = pEnabled;

            for (int lI = 0; lI < activeInstances.Count; lI++)
            {
                if (activeInstances[lI] != null)
                    activeInstances[lI].UpdateLayout();
            }
        }

        private void Awake()
        {
            canvasScaler = GetComponent<CanvasScaler>();
            UpdateLayout();
        }

        private void OnEnable()
        {
            if (!activeInstances.Contains(this))
                activeInstances.Add(this);

            UpdateLayout();
        }

        private void OnDisable()
        {
            activeInstances.Remove(this);
        }

        private void Update()
        {
            if (Screen.width != lastScreenSize.x ||
                Screen.height != lastScreenSize.y ||
                Screen.safeArea != lastSafeArea ||
                Screen.orientation != lastOrientation)
            {
                UpdateLayout();
            }
        }

        public void UpdateLayout()
        {
            lastScreenSize = new Vector2Int(Screen.width, Screen.height);
            lastSafeArea = Screen.safeArea;
            lastOrientation = Screen.orientation;
            CurrentLayout = GetScreenLayout();

            UpdateCanvasScaler(CurrentLayout);
            UpdateSafeArea();
            UpdateElements(CurrentLayout);

            OnLayoutChanged?.Invoke(CurrentLayout);
        }

        private void UpdateCanvasScaler(EScreenLayout pLayout)
        {
            if (canvasScaler == null || Screen.width <= 0 || Screen.height <= 0)
                return;

            float lRatio = (float)Screen.width / Screen.height;
            bool lPhone = Application.isMobilePlatform || lRatio >= wideAspectThreshold || pLayout == EScreenLayout.Phone;

            canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;

            if (pLayout == EScreenLayout.Phone)
            {
                float lScale = Mathf.Max(1f, portraitMobileScaleFactor);
                canvasScaler.referenceResolution = portraitReferenceResolution / lScale;
                canvasScaler.matchWidthOrHeight = 0f;
                return;
            }

            Vector2 lTargetRes = referenceResolution;
            if (lPhone && mobileScaleFactor > 1f)
                lTargetRes = referenceResolution / mobileScaleFactor;

            canvasScaler.referenceResolution = lTargetRes;

            if (lRatio >= wideAspectThreshold)
                canvasScaler.matchWidthOrHeight = 1f;
            else if (lRatio <= narrowAspectThreshold)
                canvasScaler.matchWidthOrHeight = 0f;
            else
            {
                float lT = Mathf.InverseLerp(narrowAspectThreshold, wideAspectThreshold, lRatio);
                canvasScaler.matchWidthOrHeight = Mathf.Lerp(MIN_MATCH_RATIO, MAX_MATCH_RATIO, lT);
            }
        }

        private void UpdateSafeArea()
        {
            if (!applySafeArea || safeAreaRoot == null || Screen.width <= 0 || Screen.height <= 0)
                return;

            Rect lSafe = Screen.safeArea;
            Vector2 lMin = lSafe.position;
            Vector2 lMax = lSafe.position + lSafe.size;

            lMin.x = Mathf.Clamp01(lMin.x / Screen.width);
            lMin.y = Mathf.Clamp01(lMin.y / Screen.height);
            lMax.x = Mathf.Clamp01(lMax.x / Screen.width);
            lMax.y = Mathf.Clamp01(lMax.y / Screen.height);

            safeAreaRoot.anchorMin = lMin;
            safeAreaRoot.anchorMax = lMax;
            safeAreaRoot.offsetMin = Vector2.zero;
            safeAreaRoot.offsetMax = Vector2.zero;
        }

        private void UpdateElements(EScreenLayout pLayout)
        {
            ResponsiveElement[] lElements = GetComponentsInChildren<ResponsiveElement>(true);
            for (int lI = 0; lI < lElements.Length; lI++)
                lElements[lI].ApplyLayout(pLayout);
        }
    }
}
