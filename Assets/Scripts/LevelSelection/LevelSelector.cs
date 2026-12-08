
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Com.IsartDigital.Rush
{
    public class LevelSelector : MonoBehaviour
    {
        private static LevelSelector instance;
        public static LevelSelector Instance
        {
            get => instance;
            private set => instance = value;
        }

        public Action<string> OnLevelFocusChanged;
        public Action OnLevelEntered;
        public Action OnReturnedToSelector;

        [Header("Nodes")]
        [SerializeField] private LevelNode levelNode;
        [SerializeField] private float nodeSpacing = 22f;

        [Header("Swipe Preview")]
        [SerializeField] private float swipePreviewDistance = 1.2f;
        [SerializeField] private float swipePreviewLift = 0.25f;
        [SerializeField] private float swipePreviewTiltAngle = 8f;
        [SerializeField] private float swipeMaxDragPixels = 200f;
        [SerializeField] private float swipeDragDeadzone = 12f;
        [SerializeField] private float swipeFollowSpeed = 18f;
        [SerializeField] private float swipeResetDuration = 0.2f;

        [Header("All Completed Celebration")]
        [SerializeField] private Particule celebrationFireworkPrefab;
        [SerializeField] private Material allCompletedSkybox;

        private struct SteppingPlatform
        {
            public Transform transform;
            public MeshRenderer renderer;
            public Vector3 baseLocalPos;
            public Vector3 baseScale;
            public Vector3 cubeLandingWorldPos;
        }

        private List<LevelData> levels = new List<LevelData>();
        private List<LevelNode> nodes = new List<LevelNode>();
        private List<SteppingPlatform[]> bridgeSegments = new List<SteppingPlatform[]>();

        private const int STEPPING_PLATFORMS_BETWEEN = 2;

        private LevelNode currentNode;

        private Transform selectorCubeRoot;
        private Transform selectorCubeVisual;

        private enum ESelectorState
        {
            Idle,
            Swiping,
            EnteringLevel
        }

        private int currentIndex = 0;
        private int indexAtSwipeStart = 0;

        private ESelectorState selectorState = ESelectorState.Idle;
        private bool hasMovedDuringSwipe = false;

        private Vector2 swipeStartPos;

        private const string SELECTOR_CUBE = "SelectorCube";
        private const string STEP_PLATFORM_NAME_FORMAT = "StepPlatform_{0}_{1}";

        private const float AXIS_THRESHOLD = 0.5f;
        private const float EDGE_RESISTANCE = 0.25f;
        private const float AUTO_ADVANCE_DELAY = 0.5f;
        private const float COMPLETED_BOUNCE_STAGGER = 0.1f;
        private const float STEP_SCALE_XZ = 0.6f;
        private const float STEP_SCALE_Y = 0.9f;
        private const float BOUNCE_PITCH_STEP = 0.05f;
        private const float MAX_BOUNCE_PITCH = 1.5f;
        private const int MAX_TWEENERS = 4000;
        private const int MAX_SEQUENCES = 250;
        private const int INFINITE_LOOPS = -1;
        private const int NOT_FOUND_INDEX = -1;
        private const float BASE_BOUNCE_PITCH = 1f;
        private const float DEFAULT_DURATION_SCALE = 1f;
        private const float ZERO_SWIPE_OFFSET = 0f;
        private const float CELEBRATION_FIREWORK_INTERVAL = 0.4f;
        private const float CELEBRATION_FIREWORK_MIN_HEIGHT = 2.8f;
        private const float CELEBRATION_FIREWORK_MAX_HEIGHT = 6.2f;
        private const float CELEBRATION_FIREWORK_SPREAD = 3.2f;

        private static Color COMPLETED_PLATFORM_COLOR = new Color(1f, 0.8f, 0f, 1f);
        private static Color[] CELEBRATION_COLORS =
        {
            new Color(0.95f, 0.2f, 0.25f, 1f),
            new Color(0.2f, 0.55f, 1f, 1f),
            new Color(1f, 0.85f, 0.1f, 1f),
            new Color(0.2f, 0.85f, 0.4f, 1f),
            new Color(1f, 0.55f, 0.1f, 1f),
            new Color(0.72f, 0.32f, 1f, 1f)
        };

        private Tween autoAdvanceTween;
        private Sequence celebrationFireworkSequence;
        private Material defaultSkybox;
        private int celebrationNodeCursor;
        private Color defaultStepPlatformColor = Color.white;

        public List<LevelData> Levels => levels;

        public int CurrentIndex => currentIndex;

        private void Awake()
        {
            if (instance != null)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DOTween.SetTweensCapacity(MAX_TWEENERS, MAX_SEQUENCES);
            levels = LevelSerializer.GetAllLevels();
        }

        private void OnEnable()
        {
            GameState.SetBase(EGameState.LevelSelector);

            Interactor.OnPressStarted += HandlePressStarted;
            Interactor.OnPressEnded += HandlePressEnded;
            Interactor.OnEmptySwipe += HandleSwipe;
            Interactor.OnSpacePressed += HandleSpaceInput;
            Interactor.OnMovePerformed += HandleMoveInput;

            if (SceneLoaderManager.Instance != null)
            {
                SceneLoaderManager.Instance.OnProgressReset -= HandleProgressReset;
                SceneLoaderManager.Instance.OnProgressReset += HandleProgressReset;
                SceneLoaderManager.Instance.OnProgressChanged -= ApplyCompletedPlatforms;
                SceneLoaderManager.Instance.OnProgressChanged += ApplyCompletedPlatforms;
            }
        }

        private void OnDisable()
        {
            autoAdvanceTween?.Kill();
            StopCelebrationFireworks();
            DOTween.Kill(this);
            Interactor.OnPressStarted -= HandlePressStarted;
            Interactor.OnPressEnded -= HandlePressEnded;
            Interactor.OnEmptySwipe -= HandleSwipe;
            Interactor.OnSpacePressed -= HandleSpaceInput;
            Interactor.OnMovePerformed -= HandleMoveInput;

            if (SceneLoaderManager.Instance != null)
            {
                SceneLoaderManager.Instance.OnProgressReset -= HandleProgressReset;
                SceneLoaderManager.Instance.OnProgressChanged -= ApplyCompletedPlatforms;
            }
        }

        private void OnDestroy()
        {
            if (instance == this)
                instance = null;

            autoAdvanceTween?.Kill();
            StopCelebrationFireworks();
            DOTween.Kill(this);

            if (SceneLoaderManager.Instance != null)
            {
                SceneLoaderManager.Instance.OnProgressReset -= HandleProgressReset;
                SceneLoaderManager.Instance.OnProgressChanged -= ApplyCompletedPlatforms;
            }

            if (selectorCubeRoot != null)
                selectorCubeRoot.DOKill();

            if (selectorCubeVisual != null)
                selectorCubeVisual.DOKill();

            foreach (SteppingPlatform[] lSeg in bridgeSegments)
            {
                if (lSeg == null)
                    continue;

                foreach (SteppingPlatform lPlat in lSeg)
                {
                    if (lPlat.transform != null)
                        lPlat.transform.DOKill();
                }
            }
        }

        private void Start()
        {
            defaultSkybox = RenderSettings.skybox;

            if (levels == null || levels.Count == 0)
                levels = LevelSerializer.GetAllLevels();

            if (levels.Count == 0)
                return;

            BuildAllNodes();
            currentIndex = FindStartLevelIndex();
            ApplyCompletedPlatforms();
            FocusOnCurrentLevel();

            string lJustCompleted = null;
            if (SceneLoaderManager.Instance != null)
                lJustCompleted = SceneLoaderManager.Instance.ConsumeLastCompletedLevel();

            TryAutoAdvanceFromCompleted(lJustCompleted);
        }

        private void Update()
        {
            UpdateSwipePreview();
        }

        private void HandlePressStarted(Vector2 pScreenPosition)
        {
            if (selectorState == ESelectorState.EnteringLevel || levels.Count == 0 || currentNode == null)
                return;

            swipeStartPos = pScreenPosition;
            indexAtSwipeStart = currentIndex;
            selectorState = ESelectorState.Swiping;
            hasMovedDuringSwipe = false;
        }

        private void HandlePressEnded()
        {
            if (selectorState != ESelectorState.Swiping)
                return;

            selectorState = ESelectorState.Idle;

            if (hasMovedDuringSwipe)
            {
                hasMovedDuringSwipe = false;

                if (CameraManager.Instance != null)
                    CameraManager.Instance.SetSelectorSwipeOffset(ZERO_SWIPE_OFFSET);

                if (currentIndex == indexAtSwipeStart)
                    ResetSwipePreview();
            }
        }

        private void UpdateSwipePreview()
        {
            if (selectorState != ESelectorState.Swiping || levels.Count == 0 || currentNode == null || Interactor.Instance == null)
                return;

            if (Interactor.Instance.PressState == EPressState.None)
                return;

            Vector2 lCurrentPos = Interactor.Instance.PointerPosition;
            Vector2 lDelta = lCurrentPos - swipeStartPos;

            if (lDelta.magnitude < swipeDragDeadzone)
                return;

            if (Mathf.Abs(lDelta.x) <= Mathf.Abs(lDelta.y))
            {
                if (hasMovedDuringSwipe)
                {
                    hasMovedDuringSwipe = false;
                    ResetSwipePreview();
                }
                return;
            }

            if (!hasMovedDuringSwipe)
            {
                hasMovedDuringSwipe = true;
                selectorCubeRoot.DOKill();
                selectorCubeVisual.DOKill();
            }

            bool lSwipingToNext = lDelta.x < 0f;
            bool lAtEdge = (lSwipingToNext && currentIndex >= levels.Count - 1) || (!lSwipingToNext && currentIndex <= 0);

            float lAmount = Mathf.Clamp01(Mathf.Abs(lDelta.x) / swipeMaxDragPixels);
            if (lAtEdge)
                lAmount *= EDGE_RESISTANCE;

            float lWorldDir = lSwipingToNext ? 1f : -1f;
            float lSignedAmount = lWorldDir * lAmount;

            if (CameraManager.Instance != null)
                CameraManager.Instance.SetSelectorSwipeOffset(lSignedAmount);

            Vector3 lBasePos = currentNode.GetCubeWorldPosition();
            Vector3 lTargetPos = lBasePos + Vector3.right * (lSignedAmount * swipePreviewDistance);
            lTargetPos.y += lAmount * swipePreviewLift;

            selectorCubeRoot.position = Vector3.Lerp(selectorCubeRoot.position, lTargetPos, Time.deltaTime * swipeFollowSpeed);

            Quaternion lTargetRot = Quaternion.Euler(0f, 0f, -lSignedAmount * swipePreviewTiltAngle);
            selectorCubeVisual.localRotation = Quaternion.Slerp(selectorCubeVisual.localRotation, lTargetRot, Time.deltaTime * swipeFollowSpeed);
        }

        private void ResetSwipePreview()
        {
            if (CameraManager.Instance != null)
                CameraManager.Instance.SetSelectorSwipeOffset(ZERO_SWIPE_OFFSET);

            if (currentNode == null || selectorCubeRoot == null || selectorCubeVisual == null)
                return;

            selectorCubeRoot.DOKill();
            selectorCubeVisual.DOKill();

            selectorCubeRoot.DOMove(currentNode.GetCubeWorldPosition(), swipeResetDuration)
                .SetEase(Ease.OutQuad)
                .SetUpdate(true)
                .SetLink(selectorCubeRoot.gameObject);

            selectorCubeVisual.DOLocalRotate(Vector3.zero, swipeResetDuration)
                .SetEase(Ease.OutQuad)
                .SetUpdate(true)
                .SetLink(selectorCubeVisual.gameObject);
        }

        private int FindStartLevelIndex()
        {
            if (SceneLoaderManager.Instance == null)
                return 0;

            string lCurrentLevel = SceneLoaderManager.Instance.CurrentLevelName;
            if (string.IsNullOrEmpty(lCurrentLevel))
                return 0;

            int lFound = levels.FindIndex(pL => pL.levelName == lCurrentLevel);

            if (lFound != NOT_FOUND_INDEX)
                return lFound;

            return 0;
        }

        public void OnMove(InputAction.CallbackContext pContext)
        {
            if (!pContext.performed)
                return;

            HandleMoveInput(pContext.ReadValue<Vector2>());
        }

        private void HandleMoveInput(Vector2 pDir)
        {
            if (levels.Count == 0)
                return;

            if (pDir.x < -AXIS_THRESHOLD)
            {
                PreviousLevel();
                return;
            }

            if (pDir.x > AXIS_THRESHOLD)
                NextLevel();
        }

        private void HandleSpaceInput()
        {
            if (levels.Count == 0)
                return;

            EnterLevel(levels[currentIndex].levelName);
        }

        private void BuildAllNodes()
        {
            foreach (LevelNode lNode in nodes)
            {
                if (lNode != null)
                    Destroy(lNode.gameObject);
            }

            nodes.Clear();
            ClearBridgePlatforms();

            for (int lI = 0; lI < levels.Count; lI++)
            {
                Vector3 lNodePos = transform.position + Vector3.right * (lI * nodeSpacing);
                LevelNode lNode = Instantiate(levelNode, lNodePos, Quaternion.identity, transform);
                lNode.Initialize(levels[lI].levelName, this);

                if (lI == 0)
                    SetupSelectorCube(lNode);
                else
                    lNode.HideCube();

                lNode.ClearPreview();
                nodes.Add(lNode);
            }

            BuildBridgePlatforms();
        }

        private void ClearBridgePlatforms()
        {
            foreach (SteppingPlatform[] lSegment in bridgeSegments)
            {
                if (lSegment == null)
                    continue;

                foreach (SteppingPlatform lPlat in lSegment)
                {
                    if (lPlat.transform != null)
                    {
                        lPlat.transform.DOKill();
                        Destroy(lPlat.transform.gameObject);
                    }
                }
            }

            bridgeSegments.Clear();
        }

        private void BuildBridgePlatforms()
        {
            if (nodes.Count < 2)
                return;

            Transform lTemplate = nodes[0].GetPlatformTransform();
            if (lTemplate == null)
                return;

            if (lTemplate.TryGetComponent(out MeshRenderer lTemplateRenderer) && lTemplateRenderer.sharedMaterial != null)
                defaultStepPlatformColor = lTemplateRenderer.sharedMaterial.color;

            Vector3 lTemplateScale = lTemplate.localScale;
            Vector3 lStepScale = new Vector3(lTemplateScale.x * STEP_SCALE_XZ, lTemplateScale.y * STEP_SCALE_Y, lTemplateScale.z * STEP_SCALE_XZ);

            for (int lI = 0; lI < nodes.Count - 1; lI++)
            {
                Vector3 lPosA = nodes[lI].GetPlatformTransform().position;
                Vector3 lPosB = nodes[lI + 1].GetPlatformTransform().position;
                Vector3 lCubeA = nodes[lI].GetCubeWorldPosition();
                Vector3 lCubeB = nodes[lI + 1].GetCubeWorldPosition();

                SteppingPlatform[] lSegment = new SteppingPlatform[STEPPING_PLATFORMS_BETWEEN];

                for (int lS = 0; lS < STEPPING_PLATFORMS_BETWEEN; lS++)
                {
                    float lT = (float)(lS + 1) / (STEPPING_PLATFORMS_BETWEEN + 1);
                    Vector3 lWorldPos = Vector3.Lerp(lPosA, lPosB, lT);
                    Vector3 lCubeLanding = Vector3.Lerp(lCubeA, lCubeB, lT);

                    GameObject lStepObj = Instantiate(lTemplate.gameObject, lWorldPos, Quaternion.identity, transform);
                    lStepObj.name = string.Format(STEP_PLATFORM_NAME_FORMAT, lI, lS);
                    lStepObj.transform.localScale = lStepScale;
                    lStepObj.SetCollidersEnabled(false);
                    lStepObj.TryGetComponent(out MeshRenderer lRenderer);

                    lSegment[lS] = new SteppingPlatform
                    {
                        transform = lStepObj.transform,
                        renderer = lRenderer,
                        baseLocalPos = lStepObj.transform.localPosition,
                        baseScale = lStepScale,
                        cubeLandingWorldPos = lCubeLanding
                    };
                }

                bridgeSegments.Add(lSegment);
            }
        }

        private void ApplyCompletedPlatforms()
        {
            if (SceneLoaderManager.Instance == null)
                return;

            for (int lI = 0; lI < levels.Count && lI < nodes.Count; lI++)
            {
                bool lCompleted = SceneLoaderManager.Instance.HasCompletedLevel(levels[lI].levelName);

                if (lCompleted)
                    nodes[lI].SetPlatformColor(COMPLETED_PLATFORM_COLOR);
                else
                    nodes[lI].ResetPlatformColor();

                if (lI >= bridgeSegments.Count)
                    continue;

                Color lStepColor = lCompleted ? COMPLETED_PLATFORM_COLOR : defaultStepPlatformColor;
                SteppingPlatform[] lSegment = bridgeSegments[lI];
                for (int lS = 0; lS < lSegment.Length; lS++)
                {
                    if (lSegment[lS].renderer != null)
                        lSegment[lS].renderer.material.color = lStepColor;
                }
            }

            UpdateAllCompletedCelebration();
        }

        private bool AreAllLevelsCompleted()
        {
            if (SceneLoaderManager.Instance == null || levels.Count == 0)
                return false;

            for (int lI = 0; lI < levels.Count; lI++)
            {
                if (!SceneLoaderManager.Instance.HasCompletedLevel(levels[lI].levelName))
                    return false;
            }

            return true;
        }

        private void UpdateAllCompletedCelebration()
        {
            if (AreAllLevelsCompleted())
            {
                RenderSettings.skybox = allCompletedSkybox;
                StartCelebrationFireworks();
                return;
            }

            StopCelebrationFireworks();

            if (defaultSkybox != null)
                RenderSettings.skybox = defaultSkybox;
        }

        private void StartCelebrationFireworks()
        {
            if (celebrationFireworkSequence != null)
                return;

            celebrationFireworkSequence = DOTween.Sequence()
                .SetUpdate(true)
                .SetLink(gameObject)
                .AppendCallback(SpawnCelebrationFireworkOnNextNode)
                .AppendInterval(CELEBRATION_FIREWORK_INTERVAL)
                .SetLoops(INFINITE_LOOPS);
        }

        private void SpawnCelebrationFireworkOnNextNode()
        {
            if (nodes.Count == 0)
                return;

            LevelNode lNode = nodes[celebrationNodeCursor % nodes.Count];
            celebrationNodeCursor++;

            Vector3 lOffset = new Vector3(
                UnityEngine.Random.Range(-CELEBRATION_FIREWORK_SPREAD, CELEBRATION_FIREWORK_SPREAD),
                UnityEngine.Random.Range(CELEBRATION_FIREWORK_MIN_HEIGHT, CELEBRATION_FIREWORK_MAX_HEIGHT),
                UnityEngine.Random.Range(-CELEBRATION_FIREWORK_SPREAD, CELEBRATION_FIREWORK_SPREAD));

            Particule lBurst = Instantiate(celebrationFireworkPrefab, lNode.transform.position + lOffset, Quaternion.identity);
            if (lBurst.TryGetComponent(out ParticleSystem lPs))
            {
                lPs.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                ParticleSystem.MainModule lMain = lPs.main;
                lMain.startColor = CELEBRATION_COLORS[UnityEngine.Random.Range(0, CELEBRATION_COLORS.Length)];
                lPs.Play();
            }
        }

        private void StopCelebrationFireworks()
        {
            celebrationFireworkSequence?.Kill();
            celebrationFireworkSequence = null;
        }

        private void HandleProgressReset()
        {
            autoAdvanceTween?.Kill();
            ApplyCompletedPlatforms();
        }

        private void TryAutoAdvanceFromCompleted(string pJustCompleted)
        {
            if (string.IsNullOrEmpty(pJustCompleted))
                return;

            if (currentIndex < 0 || currentIndex >= levels.Count - 1)
                return;

            if (levels[currentIndex].levelName != pJustCompleted)
                return;

            if (currentIndex < bridgeSegments.Count)
            {
                SteppingPlatform[] lAhead = bridgeSegments[currentIndex];
                for (int lS = 0; lS < lAhead.Length; lS++)
                {
                    SteppingPlatform lPlat = lAhead[lS];
                    int lBounceIdx = lS;
                    DOVirtual.DelayedCall(lS * COMPLETED_BOUNCE_STAGGER, () =>
                    {
                        if (lPlat.transform != null)
                        {
                            EffectIG.PlayNoteBlockBounce(lPlat.transform, lPlat.baseLocalPos, lPlat.baseScale);
                            AudioManager.Instance?.Play(AudioManager.AudioType.LevelBounce, Mathf.Min(MAX_BOUNCE_PITCH, BASE_BOUNCE_PITCH + lBounceIdx * BOUNCE_PITCH_STEP));
                        }
                    })
                        .SetUpdate(true)
                        .SetTarget(this)
                        .SetLink(gameObject);
                }
            }

            int lNextIndex = currentIndex + 1;
            autoAdvanceTween?.Kill();
            autoAdvanceTween = DOVirtual.DelayedCall(AUTO_ADVANCE_DELAY, () => SelectLevel(lNextIndex))
                .SetUpdate(true)
                .SetTarget(this)
                .SetLink(gameObject);
        }

        private void SetupSelectorCube(LevelNode pFirstNode)
        {
            Transform lCubeVisual = pFirstNode.DetachCubeVisual();

            if (selectorCubeRoot == null)
            {
                GameObject lRoot = new GameObject(SELECTOR_CUBE);
                lRoot.transform.SetParent(transform, false);
                selectorCubeRoot = lRoot.transform;
            }

            selectorCubeRoot.position = pFirstNode.GetCubeWorldPosition();
            lCubeVisual.SetParent(selectorCubeRoot, false);
            lCubeVisual.localPosition = Vector3.zero;
            lCubeVisual.localRotation = Quaternion.identity;
            selectorCubeVisual = lCubeVisual;
        }

        public void HandleSwipe(Vector2 pDirection)
        {
            if (Mathf.Abs(pDirection.x) <= Mathf.Abs(pDirection.y))
                return;

            if (pDirection.x < 0f)
                NextLevel();
            else
                PreviousLevel();
        }

        public void NextLevel()
        {
            SelectLevel(currentIndex + 1);
        }

        public void PreviousLevel()
        {
            SelectLevel(currentIndex - 1);
        }

        public void SelectLevel(int pIndex)
        {
            if (selectorState == ESelectorState.EnteringLevel)
                return;

            autoAdvanceTween?.Kill();

            if (levels.Count == 0)
                return;

            if (pIndex < 0)
                return;

            if (pIndex >= levels.Count)
                return;

            if (pIndex == currentIndex)
                return;

            int lFromIndex = currentIndex;
            currentIndex = pIndex;
            AudioManager.Instance?.Play(AudioManager.AudioType.LevelSwipe);
            JumpToCurrentLevel(lFromIndex, currentIndex);
        }

        private void FocusOnCurrentLevel()
        {
            if (!ApplyLevelFocus(out LevelData lData))
                return;

            if (CameraManager.Instance != null)
            {
                CameraManager.Instance.SetSelectorSwipeOffset(ZERO_SWIPE_OFFSET);
                CameraManager.Instance.PlayFocusBump();
            }

            selectorCubeRoot.DOKill();
            selectorCubeVisual.DOKill();
            selectorCubeRoot.position = currentNode.GetCubeWorldPosition();
            selectorCubeVisual.localRotation = Quaternion.identity;
            EffectIG.PlaySpawnJump(selectorCubeVisual, DEFAULT_DURATION_SCALE);
            AudioManager.Instance?.Play(AudioManager.AudioType.CubeLand);

            OnLevelFocusChanged?.Invoke(lData.levelName);
        }

        private void JumpToCurrentLevel(int pFromIndex, int pToIndex)
        {
            if (!ApplyLevelFocus(out LevelData lData))
                return;

            if (CameraManager.Instance != null)
            {
                CameraManager.Instance.SetSelectorSwipeOffset(ZERO_SWIPE_OFFSET);
                CameraManager.Instance.PlayFocusBump();
            }

            selectorCubeRoot.DOKill();
            selectorCubeVisual.DOKill();
            selectorCubeVisual.localRotation = Quaternion.identity;

            List<Vector3> lWaypoints = new List<Vector3>();
            List<Action> lBounceActions = new List<Action>();

            int lStep = pToIndex > pFromIndex ? 1 : -1;
            for (int lCur = pFromIndex; lCur != pToIndex; lCur += lStep)
            {
                int lSegIndex = lStep > 0 ? lCur : lCur - 1;
                if (lSegIndex >= 0 && lSegIndex < bridgeSegments.Count)
                {
                    SteppingPlatform[] lSeg = bridgeSegments[lSegIndex];
                    if (lStep > 0)
                    {
                        for (int lS = 0; lS < lSeg.Length; lS++)
                        {
                            SteppingPlatform lPlat = lSeg[lS];
                            lWaypoints.Add(lPlat.cubeLandingWorldPos);
                            lBounceActions.Add(() => EffectIG.PlayNoteBlockBounce(lPlat.transform, lPlat.baseLocalPos, lPlat.baseScale));
                        }
                    }
                    else
                    {
                        for (int lS = lSeg.Length - 1; lS >= 0; lS--)
                        {
                            SteppingPlatform lPlat = lSeg[lS];
                            lWaypoints.Add(lPlat.cubeLandingWorldPos);
                            lBounceActions.Add(() => EffectIG.PlayNoteBlockBounce(lPlat.transform, lPlat.baseLocalPos, lPlat.baseScale));
                        }
                    }
                }

                LevelNode lNextNode = nodes[lCur + lStep];
                lWaypoints.Add(lNextNode.GetCubeWorldPosition());
                lBounceActions.Add(() =>
                {
                    if (lNextNode != null)
                        lNextNode.PlayPlatformBoing();
                });
            }

            EffectIG.PlaySelectorPlatformHopRoll(
                selectorCubeRoot,
                selectorCubeVisual,
                lWaypoints,
                pIdx =>
                {
                    if (pIdx >= 0 && pIdx < lBounceActions.Count)
                    {
                        lBounceActions[pIdx]?.Invoke();
                        AudioManager.Instance?.Play(AudioManager.AudioType.LevelBounce, Mathf.Min(MAX_BOUNCE_PITCH, BASE_BOUNCE_PITCH + pIdx * BOUNCE_PITCH_STEP));
                    }
                });

            OnLevelFocusChanged?.Invoke(lData.levelName);
        }

        private bool ApplyLevelFocus(out LevelData pData)
        {
            pData = null;

            if (levels.Count == 0)
                return false;

            if (currentNode != null && currentNode != nodes[currentIndex])
                currentNode.HidePreview();

            currentNode = nodes[currentIndex];
            pData = levels[currentIndex];

            currentNode.ShowPreview(pData);
            CameraManager.Instance.SetPivot(currentNode.transform);
            return true;
        }

        public void EnterCurrentLevel()
        {
            if (levels.Count == 0 || currentIndex < 0 || currentIndex >= levels.Count)
                return;

            EnterLevel(levels[currentIndex].levelName);
        }

        public void EnterLevel(string pLevelName)
        {
            if (selectorState == ESelectorState.EnteringLevel)
                return;

            autoAdvanceTween?.Kill();

            int lTargetIndex = levels.FindIndex(pL => pL.levelName == pLevelName);
            if (lTargetIndex == NOT_FOUND_INDEX)
                return;

            if (lTargetIndex != currentIndex)
            {
                SelectLevel(lTargetIndex);
                return;
            }

            selectorState = ESelectorState.EnteringLevel;
            AudioManager.Instance?.Play(AudioManager.AudioType.LevelEnter);
            OnLevelEntered?.Invoke();

            foreach (LevelNode lNode in nodes)
            {
                if (lNode != null && lNode != currentNode)
                    lNode.ClearPreview();
            }

            LevelNode lEnteredNode = currentNode;

            EffectIG.PlaySelectorEnterLevel(selectorCubeRoot, selectorCubeVisual, lEnteredNode.transform.position, () =>
            {
                lEnteredNode.PlayEnterBoing(() =>
                {
                    lEnteredNode.HidePreview();
                    AudioManager.Instance?.Play(AudioManager.AudioType.CameraWhoosh);
                    CameraManager.Instance.PlaySkyLift(() =>
                    {
                        ClearActivePreviewTweens();
                        SceneLoaderManager.Instance.LoadGameplayScene(pLevelName);
                    });
                });
            });
        }

        private void ClearActivePreviewTweens()
        {
            if (currentNode != null)
                currentNode.ClearPreview();

            if (selectorCubeRoot != null)
                selectorCubeRoot.DOKill();

            if (selectorCubeVisual != null)
                selectorCubeVisual.DOKill();
        }

        public void ExitCurrentLevel()
        {
            selectorState = ESelectorState.Idle;
            MapManager.Instance.ClearMap();
            LevelManager.Instance.ClearInventory();

            ApplyCompletedPlatforms();
            FocusOnCurrentLevel();
            OnReturnedToSelector?.Invoke();
        }
    }
}
