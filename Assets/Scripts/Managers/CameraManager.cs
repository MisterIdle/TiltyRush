
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Com.IsartDigital.Rush
{
    public class CameraManager : MonoBehaviour
    {
        private static CameraManager instance;
        public static CameraManager Instance
        {
            get => instance;
            private set => instance = value;
        }

        [Header("Target")]
        [SerializeField] private Transform currentPivot;
        [SerializeField] private float distance = 15f;

        [Header("Level Orbit")]
        [SerializeField] private float sensitivity = 0.2f;
        [SerializeField] private float minPitch = -20f;
        [SerializeField] private float maxPitch = 60f;
        [SerializeField] private float defaultPitch = 20f;

        [Header("Level Selector")]
        [SerializeField] private float selectorDistance = 22f;
        [SerializeField] private float selectorYaw = 180f;
        [SerializeField] private float selectorPitch = 40f;
        [SerializeField] private float pivotLerpSpeed = 8f;
        [SerializeField] private float selectorSwipeOffset = 2.5f;
        [SerializeField] private float focusBumpDistance = -1.4f;
        [SerializeField] private float focusBumpDuration = 0.3f;

        [Header("Transition Sky")]
        [SerializeField] private float skyPitch = -75f;
        [SerializeField] private float skyLiftHeight = 6f;
        [SerializeField] private float skyLiftDuration = 0.7f;
        [SerializeField] private float skyDropDuration = 0.75f;

        [Header("Scene Backgrounds")]
        [SerializeField] private string gameplaySceneName = "Gameplay";
        [SerializeField] private string levelSceneName = "Levels";

        [SerializeField] private Color gameplayBackgroundColor = Color.beige;
        [SerializeField] private Color levelBackgroundColor = Color.azure;

        [Header("Incident Focus")]
        [SerializeField] private float incidentDistanceRatio = 0.56f;
        [SerializeField] private float incidentMinDistance = 6.5f;
        [SerializeField] private float incidentMaxDistance = 9.5f;
        [SerializeField] private float incidentFocusDuration = 0.45f;
        [SerializeField] private float incidentRestoreDuration = 0.35f;
        [SerializeField] private float incidentPitch = 34f;
        [SerializeField] private float incidentShakeStrength = 0.35f;
        [SerializeField] private float incidentShakeDuration = 0.28f;
        [SerializeField] private float portraitDistanceFactor = 1.25f;

        [Header("Zoom")]
        [SerializeField] private float minZoomRatio = 0.55f;
        [SerializeField] private float maxZoomRatio = 1.45f;
        [SerializeField] private float zoomLerpSpeed = 10f;

        [Header("Sky Fade")]
        [SerializeField] private Canvas skyFadeCanvas;
        [SerializeField] private Image skyFadeImage;

        private Vector3 smoothPivotPosition;
        private Vector3 incidentPosition;
        private Vector3 incidentShakeOffset;

        private float yaw = 0f;
        private float pitch;
        private float skyRatio = 0f;
        private float selectorSwipeNormalized = 0f;
        private float focusBumpOffset = 0f;
        private float microBumpOffset = 0f;
        private float incidentDistanceOffset = 0f;
        private float targetZoomOffset = 0f;
        private float currentZoomOffset = 0f;

        private Sequence focusBumpSequence;
        private Sequence microBumpSequence;
        private Tween incidentZoomTween;
        private Tween incidentPitchTween;
        private Tween incidentShakeTween;

        private Material sourceSkyboxMaterial;
        private Material runtimeSkyboxMaterial;
        private Camera cachedCamera;

        private enum ECameraState
        {
            Normal,
            SkyTransition,
            Focus
        }

        private bool hasPivotPosition;
        private ECameraState cameraState = ECameraState.Normal;

        private struct SkyPalette
        {
            public Color zenith;
            public Color mid;
            public Color horizon;
            public Color sun;
        }

        private const string SKY_PROP_ZENITH = "_ZenithColor";
        private const string SKY_PROP_MID = "_MidColor";
        private const string SKY_PROP_HORIZON = "_HorizonColor";
        private const string SKY_PROP_SUN = "_SunColor";
        private const string SKY_FADE_CANVAS_NAME = "SkyFadeCanvas";
        private const string SKY_FADE_IMAGE_NAME = "SkyFadeImage";
        private const int SKY_FADE_SORT_ORDER = 500;
        private const float SKY_FADE_START = 0.35f;
        private const float SKY_FADE_EPSILON = 0.001f;
        private const float SKY_RATIO_MIN = 0f;
        private const float SKY_RATIO_MAX = 1f;
        private const float ZERO_OFFSET = 0f;
        private const float DEFAULT_FOCUS_DISTANCE = 7.5f;
        private const int HASH_MULTIPLIER = 31;

        private const float INCIDENT_LERP_MULTIPLIER = 1.45f;
        private const int INCIDENT_SHAKE_VIBRATO = 18;
        private const float INCIDENT_SHAKE_RANDOMNESS = 90f;
        private const float PORTRAIT_ASPECT_LIMIT = 0.85f;
        private const float MIN_ZOOM_DISTANCE = 6f;
        private const float DEFAULT_MICRO_BUMP = 0.45f;
        private const float MICRO_BUMP_IN_DURATION = 0.08f;
        private const float MICRO_BUMP_OUT_DURATION = 0.22f;
        private const float FOCUS_BUMP_IN_RATIO = 0.35f;
        private const float FOCUS_BUMP_OUT_RATIO = 0.65f;

        private static Color SKY_FADE_COLOR = new Color(0.96f, 0.98f, 1f, 0f);

        private static SkyPalette[] LEVEL_SKY_PALETTES =
        {
            new SkyPalette
            {
                zenith = new Color(0.16f, 0.45f, 0.78f, 1f),
                mid = new Color(0.32f, 0.64f, 0.90f, 1f),
                horizon = new Color(0.76f, 0.89f, 0.96f, 1f),
                sun = new Color(1.00f, 0.94f, 0.78f, 1f)
            },
            new SkyPalette
            {
                zenith = new Color(0.11f, 0.46f, 0.56f, 1f),
                mid = new Color(0.26f, 0.66f, 0.70f, 1f),
                horizon = new Color(0.76f, 0.90f, 0.86f, 1f),
                sun = new Color(1.00f, 0.96f, 0.80f, 1f)
            },
            new SkyPalette
            {
                zenith = new Color(0.24f, 0.34f, 0.68f, 1f),
                mid = new Color(0.50f, 0.52f, 0.82f, 1f),
                horizon = new Color(0.92f, 0.76f, 0.74f, 1f),
                sun = new Color(1.00f, 0.90f, 0.74f, 1f)
            },
            new SkyPalette
            {
                zenith = new Color(0.16f, 0.28f, 0.58f, 1f),
                mid = new Color(0.36f, 0.44f, 0.74f, 1f),
                horizon = new Color(0.80f, 0.76f, 0.88f, 1f),
                sun = new Color(1.00f, 0.94f, 0.82f, 1f)
            },
            new SkyPalette
            {
                zenith = new Color(0.18f, 0.48f, 0.80f, 1f),
                mid = new Color(0.40f, 0.68f, 0.90f, 1f),
                horizon = new Color(0.90f, 0.86f, 0.74f, 1f),
                sun = new Color(1.00f, 0.92f, 0.72f, 1f)
            }
        };

        private void Awake()
        {
            if (instance != null)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            pitch = defaultPitch;
            cachedCamera = GetComponent<Camera>();

            DontDestroyOnLoad(gameObject);
            EnsureSkyFadeOverlay();
        }

        private void OnDestroy()
        {
            if (instance == this)
                instance = null;
        }

        private void OnEnable()
        {
            Interactor.OnDrag += HandleOrbitDrag;
            Interactor.OnZoom += HandleZoom;
        }

        private void Start()
        {
            if (MapManager.Instance != null)
            {
                MapManager.Instance.OnPivotChanged += SetPivot;
                MapManager.Instance.OnLevelGenerated += HandleLevelGenerated;
            }

            SceneManager.sceneLoaded += HandleSceneLoaded;

            ApplySceneBackground(SceneManager.GetActiveScene().name);
        }

        private void OnDisable()
        {
            Interactor.OnDrag -= HandleOrbitDrag;
            Interactor.OnZoom -= HandleZoom;

            DOTween.Kill(this);
            focusBumpSequence?.Kill();
            microBumpSequence?.Kill();
            incidentZoomTween?.Kill();
            incidentPitchTween?.Kill();
            incidentShakeTween?.Kill();

            if (runtimeSkyboxMaterial != null)
            {
                Destroy(runtimeSkyboxMaterial);
                runtimeSkyboxMaterial = null;
            }

            if (MapManager.Instance != null)
            {
                MapManager.Instance.OnPivotChanged -= SetPivot;
                MapManager.Instance.OnLevelGenerated -= HandleLevelGenerated;
            }

            SceneManager.sceneLoaded -= HandleSceneLoaded;
        }

        private void Update()
        {
            UpdateSkyFadeOverlay();

            if (currentPivot == null)
                return;

            if (cameraState != ECameraState.SkyTransition && GameState.BaseState == EGameState.LevelSelector)
            {
                yaw = selectorYaw;
                pitch = selectorPitch;
            }

            UpdateSmoothPivot();
            currentZoomOffset = Mathf.Lerp(currentZoomOffset, targetZoomOffset, Time.deltaTime * zoomLerpSpeed);

            float lCurrentDistance = GetCurrentDistance();
            Vector3 lTargetPosition = MathR.GetOrbitPosition(smoothPivotPosition, pitch, yaw, lCurrentDistance, out Quaternion lRotation);
            lTargetPosition += incidentShakeOffset;

            if (skyRatio > 0f)
            {
                Vector3 lSkyPosition = smoothPivotPosition + Vector3.up * skyLiftHeight;
                Quaternion lSkyRotation = Quaternion.Euler(skyPitch, yaw, 0f);

                lTargetPosition = Vector3.Lerp(lTargetPosition, lSkyPosition, skyRatio);
                lRotation = Quaternion.Slerp(lRotation, lSkyRotation, skyRatio);
            }

            transform.SetPositionAndRotation(lTargetPosition, lRotation);
        }

        private void HandleOrbitDrag(Vector2 pDelta)
        {
            if (cameraState == ECameraState.SkyTransition || GameState.BaseState == EGameState.LevelSelector)
                return;

            yaw += pDelta.x * sensitivity;
            pitch = Mathf.Clamp(pitch - pDelta.y * sensitivity, minPitch, maxPitch);
        }

        public void SetYaw(float pYaw)
        {
            if (cameraState == ECameraState.SkyTransition || GameState.BaseState == EGameState.LevelSelector)
                return;

            yaw = pYaw;
        }

        public void AddYaw(float pDelta)
        {
            if (cameraState == ECameraState.SkyTransition || GameState.BaseState == EGameState.LevelSelector)
                return;

            yaw += pDelta;
        }

        private void HandleZoom(float pDelta)
        {
            if (cameraState != ECameraState.Normal || GameState.BaseState == EGameState.LevelSelector)
                return;

            float lMinDist = Mathf.Max(MIN_ZOOM_DISTANCE, distance * minZoomRatio);
            float lMaxDist = distance * maxZoomRatio;
            targetZoomOffset = Mathf.Clamp(targetZoomOffset - pDelta, lMinDist - distance, lMaxDist - distance);
        }

        private void ResetZoom()
        {
            targetZoomOffset = 0f;
            currentZoomOffset = 0f;
        }

        public void SetSelectorSwipeOffset(float pNormalized)
        {
            selectorSwipeNormalized = pNormalized;
        }

        public void FocusOnPoint(Vector3 pWorldPosition, float pTargetDistance = DEFAULT_FOCUS_DISTANCE)
        {
            if (cameraState == ECameraState.SkyTransition || GameState.BaseState == EGameState.LevelSelector)
                return;

            bool lWasFocused = cameraState == ECameraState.Focus;
            cameraState = ECameraState.Focus;
            incidentPosition = pWorldPosition;

            float lTargetOffset = pTargetDistance - distance;

            incidentZoomTween?.Kill();
            incidentZoomTween = DOTween.To(() => incidentDistanceOffset, pValue => incidentDistanceOffset = pValue, lTargetOffset, incidentFocusDuration)
                .SetEase(Ease.OutCubic)
                .SetUpdate(true)
                .SetTarget(this)
                .SetLink(gameObject);

            if (!lWasFocused)
            {
                incidentPitchTween?.Kill();
                float lTargetPitch = Mathf.Clamp(incidentPitch, minPitch, maxPitch);
                incidentPitchTween = DOTween.To(() => pitch, pValue => pitch = pValue, lTargetPitch, incidentFocusDuration)
                    .SetEase(Ease.OutCubic)
                    .SetUpdate(true)
                    .SetTarget(this)
                    .SetLink(gameObject);
            }
        }

        public void FocusOnIncident(Vector3 pWorldPosition)
        {
            if (cameraState == ECameraState.SkyTransition || GameState.BaseState == EGameState.LevelSelector)
                return;

            bool lWasFocused = cameraState == ECameraState.Focus;
            cameraState = ECameraState.Focus;
            incidentPosition = pWorldPosition;

            float lTargetDist = Mathf.Clamp(distance * incidentDistanceRatio, incidentMinDistance, incidentMaxDistance);
            float lTargetOffset = lTargetDist - distance;

            incidentZoomTween?.Kill();
            incidentZoomTween = DOTween.To(() => incidentDistanceOffset, pValue => incidentDistanceOffset = pValue, lTargetOffset, incidentFocusDuration)
                .SetEase(Ease.OutCubic)
                .SetUpdate(true)
                .SetTarget(this)
                .SetLink(gameObject);

            if (!lWasFocused)
            {
                incidentPitchTween?.Kill();
                float lTargetPitch = Mathf.Clamp(incidentPitch, minPitch, maxPitch);
                incidentPitchTween = DOTween.To(() => pitch, pValue => pitch = pValue, lTargetPitch, incidentFocusDuration)
                    .SetEase(Ease.OutCubic)
                    .SetUpdate(true)
                    .SetTarget(this)
                    .SetLink(gameObject);

                incidentShakeTween?.Kill();
                incidentShakeOffset = Vector3.zero;
                incidentShakeTween = DOTween.Shake(() => incidentShakeOffset, pVal => incidentShakeOffset = pVal, incidentShakeDuration, incidentShakeStrength, INCIDENT_SHAKE_VIBRATO, INCIDENT_SHAKE_RANDOMNESS)
                    .SetUpdate(true)
                    .SetTarget(this)
                    .SetLink(gameObject)
                    .OnComplete(() => incidentShakeOffset = Vector3.zero);
            }
        }

        public void ClearIncidentFocus(bool pInstant = false)
        {
            if (cameraState == ECameraState.Focus)
                cameraState = ECameraState.Normal;

            incidentPitchTween?.Kill();
            incidentShakeTween?.Kill();
            incidentShakeOffset = Vector3.zero;
            incidentZoomTween?.Kill();

            if (pInstant)
            {
                incidentDistanceOffset = ZERO_OFFSET;
                return;
            }

            incidentZoomTween = DOTween.To(() => incidentDistanceOffset, pValue => incidentDistanceOffset = pValue, ZERO_OFFSET, incidentRestoreDuration)
                .SetEase(Ease.OutCubic)
                .SetUpdate(true)
                .SetTarget(this)
                .SetLink(gameObject);
        }

        public void PlayFocusBump()
        {
            focusBumpSequence?.Kill();

            float lInDuration = focusBumpDuration * FOCUS_BUMP_IN_RATIO;
            float lOutDuration = focusBumpDuration * FOCUS_BUMP_OUT_RATIO;

            focusBumpSequence = DOTween.Sequence()
                .SetUpdate(true)
                .SetTarget(this)
                .SetLink(gameObject);

            focusBumpSequence.Append(DOTween.To(() => focusBumpOffset, pValue => focusBumpOffset = pValue, focusBumpDistance, lInDuration)
                .SetEase(Ease.OutQuad));

            focusBumpSequence.Append(DOTween.To(() => focusBumpOffset, pValue => focusBumpOffset = pValue, ZERO_OFFSET, lOutDuration)
                .SetEase(Ease.OutBack));
        }

        public void PlayMicroBump(float pStrength = DEFAULT_MICRO_BUMP)
        {
            if (cameraState != ECameraState.Normal || GameState.BaseState == EGameState.Titlecard)
                return;

            microBumpSequence?.Kill();
            microBumpSequence = DOTween.Sequence()
                .SetUpdate(true)
                .SetTarget(this)
                .SetLink(gameObject);

            microBumpSequence.Append(DOTween.To(() => microBumpOffset, pValue => microBumpOffset = pValue, -pStrength, MICRO_BUMP_IN_DURATION)
                .SetEase(Ease.OutQuad));

            microBumpSequence.Append(DOTween.To(() => microBumpOffset, pValue => microBumpOffset = pValue, ZERO_OFFSET, MICRO_BUMP_OUT_DURATION)
                .SetEase(Ease.OutBack));
        }

        private void HandleSceneLoaded(Scene pScene, LoadSceneMode pMode)
        {
            ApplySceneBackground(pScene.name);
        }

        private void ApplySceneBackground(string pSceneName)
        {
            ClearIncidentFocus(true);
            ResetZoom();

            if (cachedCamera == null)
                cachedCamera = Camera.main;

            if (cachedCamera == null)
                return;

            if (pSceneName == gameplaySceneName)
            {
                hasPivotPosition = false;
                selectorSwipeNormalized = ZERO_OFFSET;
                focusBumpOffset = ZERO_OFFSET;
                cachedCamera.backgroundColor = gameplayBackgroundColor;
                return;
            }

            if (pSceneName == levelSceneName)
            {
                hasPivotPosition = false;
                selectorSwipeNormalized = ZERO_OFFSET;
                focusBumpOffset = ZERO_OFFSET;
                yaw = selectorYaw;
                pitch = selectorPitch;
                cachedCamera.backgroundColor = levelBackgroundColor;

                if (cameraState == ECameraState.SkyTransition)
                    PlaySkyDrop();
            }
        }

        private void HandleLevelGenerated()
        {
            if (MapManager.Instance == null || MapManager.Instance.CurrentLevelData == null)
                return;

            float lJsonDistance = MapManager.Instance.CurrentLevelData.cameraDistance;
            if (lJsonDistance > 0f)
                distance = lJsonDistance;

            ApplyLevelSkyPalette(MapManager.Instance.CurrentLevelData.levelName);
            ResetZoom();

            if (cameraState == ECameraState.SkyTransition)
            {
                pitch = defaultPitch;
                PlaySkyDrop();
            }
        }

        private void ApplyLevelSkyPalette(string pLevelName)
        {
            Material lSkybox = RenderSettings.skybox;
            if (lSkybox == null)
                return;

            if (sourceSkyboxMaterial == null && lSkybox != runtimeSkyboxMaterial)
                sourceSkyboxMaterial = lSkybox;

            if (runtimeSkyboxMaterial == null)
                runtimeSkyboxMaterial = new Material(sourceSkyboxMaterial != null ? sourceSkyboxMaterial : lSkybox);

            int lHash = 0;
            if (!string.IsNullOrEmpty(pLevelName))
            {
                for (int lI = 0; lI < pLevelName.Length; lI++)
                    lHash = lHash * HASH_MULTIPLIER + pLevelName[lI];
            }

            int lIndex = Mathf.Abs(lHash) % LEVEL_SKY_PALETTES.Length;
            SkyPalette lPalette = LEVEL_SKY_PALETTES[lIndex];

            if (runtimeSkyboxMaterial.HasProperty(SKY_PROP_ZENITH))
                runtimeSkyboxMaterial.SetColor(SKY_PROP_ZENITH, lPalette.zenith);

            if (runtimeSkyboxMaterial.HasProperty(SKY_PROP_MID))
                runtimeSkyboxMaterial.SetColor(SKY_PROP_MID, lPalette.mid);

            if (runtimeSkyboxMaterial.HasProperty(SKY_PROP_HORIZON))
                runtimeSkyboxMaterial.SetColor(SKY_PROP_HORIZON, lPalette.horizon);

            if (runtimeSkyboxMaterial.HasProperty(SKY_PROP_SUN))
                runtimeSkyboxMaterial.SetColor(SKY_PROP_SUN, lPalette.sun);

            RenderSettings.skybox = runtimeSkyboxMaterial;
        }

        public void PlaySkyLift(Action pOnComplete)
        {
            DOTween.Kill(this);
            focusBumpSequence?.Kill();
            microBumpSequence?.Kill();
            ClearIncidentFocus(true);
            ResetZoom();
            selectorSwipeNormalized = ZERO_OFFSET;
            focusBumpOffset = ZERO_OFFSET;
            microBumpOffset = ZERO_OFFSET;
            cameraState = ECameraState.SkyTransition;
            skyRatio = SKY_RATIO_MIN;
            UpdateSkyFadeOverlay();

            DOTween.To(() => skyRatio, pValue => skyRatio = pValue, SKY_RATIO_MAX, skyLiftDuration)
                .SetEase(Ease.InCubic)
                .SetUpdate(true)
                .SetTarget(this)
                .SetLink(gameObject)
                .OnComplete(() =>
                {
                    UpdateSkyFadeOverlay();
                    pOnComplete?.Invoke();
                });
        }

        private void PlaySkyDrop()
        {
            DOTween.Kill(this);
            cameraState = ECameraState.SkyTransition;
            skyRatio = SKY_RATIO_MAX;
            UpdateSkyFadeOverlay();

            DOTween.To(() => skyRatio, pValue => skyRatio = pValue, SKY_RATIO_MIN, skyDropDuration)
                .SetEase(Ease.OutCubic)
                .SetUpdate(true)
                .SetTarget(this)
                .SetLink(gameObject)
                .OnComplete(() =>
                {
                    cameraState = ECameraState.Normal;
                    UpdateSkyFadeOverlay();
                });
        }

        private void EnsureSkyFadeOverlay()
        {
            if (skyFadeCanvas != null && skyFadeImage != null)
                return;

            GameObject lCanvasObj = new GameObject(SKY_FADE_CANVAS_NAME, typeof(RectTransform), typeof(Canvas));
            lCanvasObj.transform.SetParent(transform, false);

            skyFadeCanvas = lCanvasObj.GetComponent<Canvas>();
            skyFadeCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            skyFadeCanvas.sortingOrder = SKY_FADE_SORT_ORDER;

            GameObject lImageObj = new GameObject(SKY_FADE_IMAGE_NAME, typeof(RectTransform), typeof(Image));
            RectTransform lRect = lImageObj.GetComponent<RectTransform>();
            lRect.SetParent(lCanvasObj.transform, false);
            lRect.anchorMin = Vector2.zero;
            lRect.anchorMax = Vector2.one;
            lRect.offsetMin = Vector2.zero;
            lRect.offsetMax = Vector2.zero;

            skyFadeImage = lImageObj.GetComponent<Image>();
            skyFadeImage.color = SKY_FADE_COLOR;
            skyFadeImage.raycastTarget = false;

            lCanvasObj.SetActive(false);
        }

        private void UpdateSkyFadeOverlay()
        {
            if (skyFadeCanvas == null || skyFadeImage == null)
                return;

            float lAlpha = Mathf.SmoothStep(SKY_RATIO_MIN, SKY_RATIO_MAX, Mathf.InverseLerp(SKY_FADE_START, SKY_RATIO_MAX, skyRatio));
            if (lAlpha <= SKY_FADE_EPSILON)
            {
                if (skyFadeCanvas.gameObject.activeSelf)
                    skyFadeCanvas.gameObject.SetActive(false);

                return;
            }

            if (!skyFadeCanvas.gameObject.activeSelf)
                skyFadeCanvas.gameObject.SetActive(true);

            Color lCol = SKY_FADE_COLOR;
            lCol.a = lAlpha;
            skyFadeImage.color = lCol;
        }

        private float GetCurrentDistance()
        {
            bool lFocused = cameraState == ECameraState.Focus;
            float lGameplayDist = lFocused
                ? distance + incidentDistanceOffset
                : distance + currentZoomOffset + microBumpOffset;
            float lBase = GameState.BaseState == EGameState.LevelSelector ? selectorDistance + focusBumpOffset : lGameplayDist;

            if (!lFocused && Screen.width > 0 && Screen.height > 0)
            {
                float lAspect = (float)Screen.width / Screen.height;
                if (lAspect < PORTRAIT_ASPECT_LIMIT)
                    lBase *= portraitDistanceFactor;
            }

            return lBase;
        }

        private void UpdateSmoothPivot()
        {
            bool lFocused = cameraState == ECameraState.Focus;
            Vector3 lTargetPivot = lFocused ? incidentPosition : currentPivot.position;

            if (GameState.BaseState == EGameState.LevelSelector)
                lTargetPivot += Vector3.right * (selectorSwipeNormalized * selectorSwipeOffset);

            if (!hasPivotPosition)
            {
                smoothPivotPosition = lTargetPivot;
                hasPivotPosition = true;
                return;
            }

            float lSpeed = lFocused ? pivotLerpSpeed * INCIDENT_LERP_MULTIPLIER : pivotLerpSpeed;
            smoothPivotPosition = Vector3.Lerp(smoothPivotPosition, lTargetPivot, Time.deltaTime * lSpeed);
        }

        public void SetPivot(Transform pPivot)
        {
            currentPivot = pPivot;

            if (pPivot == null)
                return;

            if (hasPivotPosition)
                return;

            smoothPivotPosition = pPivot.position;
            hasPivotPosition = true;
        }
    }
}
