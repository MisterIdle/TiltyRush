
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Com.IsartDigital.Rush
{
    public class TutorialGuideUI : MonoBehaviour
    {
        private enum ETutorialStepType
        {
            Place,
            Explain,
            Ready
        }

        private enum ETutorialIcon
        {
            Wall,
            Arrow,
            Stop,
            Conveyor,
            Teleporter,
            Fractionator,
            Play,
            Controls
        }

        private enum EGuideState
        {
            Closed,
            Open
        }

        private static TutorialGuideUI instance;

        public static void AdvanceIfWaiting()
        {
            if (instance != null && GameState.Current == EGameState.TutorialExplain)
                instance.OnNextClicked();
        }

        private struct TutorialStep
        {
            public ETutorialStepType stepType;
            public ETutorialIcon iconType;
            public Color iconTint;
            public Vector3Int gridPos;
            public string requiredPrefab;
            public float cameraDist;
            public bool shouldFocus;
            public ETextKey titleKey;
            public ETextKey bodyKey;
        }

        [Header("UI")]
        [SerializeField] private GameObject guidePanel;
        [SerializeField] private RectTransform cardRect;
        [SerializeField] private Image badgeImage;
        [SerializeField] private TMP_Text badgeText;
        [SerializeField] private Image iconBadgeImage;
        [SerializeField] private RawImage tileIconImage;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text bodyText;
        [SerializeField] private TMP_Text stepText;
        [SerializeField] private Button nextButton;
        [SerializeField] private Image nextButtonImage;
        [SerializeField] private TMP_Text nextButtonLabel;
        [SerializeField] private GameObject actionHintObject;
        [SerializeField] private TMP_Text actionHintText;

        [Header("Icons")]
        [SerializeField] private Texture wallTexture;
        [SerializeField] private Texture arrowTexture;
        [SerializeField] private Texture stopTexture;
        [SerializeField] private Texture conveyorTexture;
        [SerializeField] private Texture teleporterTexture;
        [SerializeField] private Texture fractionatorTexture;
        [SerializeField] private Texture playTexture;
        [SerializeField] private Texture controlsTexture;

        [Header("Highlight")]
        [SerializeField] private ParticleSystem highlightPrefab;
        [SerializeField] private RectTransform playButtonRect;

        private CanvasGroup cardCanvasGroup;
        private CanvasGroup bodyCanvasGroup;
        private ParticleSystem highlightInstance;
        private Tween playButtonPulseTween;
        private List<TutorialStep> steps = new List<TutorialStep>();
        private TutorialStepsDatabase tutorialDatabase;
        private int currentIndex;
        private EGuideState guideState = EGuideState.Closed;
        private bool hasAutoOpenedTutorial;

        private const int TUTORIAL_LEVEL_ID = 0;
        private const int INFINITE_LOOPS = -1;
        private const float WALL_HIGHLIGHT_Y_OFFSET = 1.05f;
        private const float EXPLAIN_HIGHLIGHT_Y_OFFSET = 0.55f;
        private const float PLACE_HIGHLIGHT_Y_OFFSET = 0.08f;
        private const float PLACE_FOCUS_Y_OFFSET = 1f;
        private const float GRID_HALF_OFFSET = 0.5f;
        private const float TILE_ICON_SIZE = 56f;
        private const float BADGE_ICON_SIZE = 40f;
        private const float INSPECT_CAMERA_DIST = 6f;
        private const float INSPECT_TELEPORTER_CAMERA_DIST = 6.5f;
        private const float NO_CAMERA_DIST = 0f;
        private const float ACTION_HINT_PULSE_SCALE = 1.03f;
        private const float ACTION_HINT_PULSE_DURATION = 0.6f;
        private const float PLAY_PULSE_SCALE = 1.16f;
        private const float PLAY_PULSE_DURATION = 0.45f;
        private const string TUTORIAL_STEPS_MISSING_WARNING = "TutorialGuideUI: Tutorial steps JSON not found.";

        private static Color NEXT_BUTTON_COLOR = new Color(0.18f, 0.48f, 0.90f, 1f);
        private static Color DONE_BUTTON_COLOR = new Color(0.14f, 0.72f, 0.36f, 1f);
        private static Color BADGE_PLACE_COLOR = new Color(0.95f, 0.58f, 0.10f, 1f);
        private static Color BADGE_EXPLAIN_COLOR = new Color(0.18f, 0.48f, 0.90f, 1f);
        private static Color BADGE_READY_COLOR = new Color(0.14f, 0.72f, 0.36f, 1f);
        private static Color DEFAULT_TELEPORTER_COLOR = new Color(0.66f, 0.30f, 0.92f, 1f);

        private void Awake()
        {
            instance = this;

            if (!cardRect.TryGetComponent(out cardCanvasGroup))
                cardCanvasGroup = cardRect.gameObject.AddComponent<CanvasGroup>();

            if (!bodyText.TryGetComponent(out bodyCanvasGroup))
                bodyCanvasGroup = bodyText.gameObject.AddComponent<CanvasGroup>();

            guidePanel.SetActive(false);
        }

        private void OnEnable()
        {
            Subscribe();
        }

        private void OnDisable()
        {
            Unsubscribe();
            CleanupGuide(true);
        }

        private void Start()
        {
            Subscribe();
            TryAutoOpenForTutorial();
        }

        private void OnDestroy()
        {
            if (instance == this)
                instance = null;

            Unsubscribe();
            CleanupGuide(true);

            if (highlightInstance != null)
                Destroy(highlightInstance.gameObject);

            cardRect?.DOKill();
            cardCanvasGroup?.DOKill();
            iconBadgeImage?.rectTransform.DOKill();
            bodyCanvasGroup?.DOKill();
            actionHintObject?.transform.DOKill();
        }

        private void Subscribe()
        {
            if (LangManager.HasInstance)
            {
                LangManager.Instance.OnLangChanged -= RefreshCurrentStepText;
                LangManager.Instance.OnLangChanged += RefreshCurrentStepText;
            }

            if (MapManager.Instance != null)
            {
                MapManager.Instance.OnLevelGenerated -= HandleLevelGenerated;
                MapManager.Instance.OnLevelGenerated += HandleLevelGenerated;
            }

            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnBlockPlaced -= HandleBlockPlaced;
                LevelManager.Instance.OnBlockPlaced += HandleBlockPlaced;
                LevelManager.Instance.OnModeChanged -= HandleModeChanged;
                LevelManager.Instance.OnModeChanged += HandleModeChanged;
            }
        }

        private void Unsubscribe()
        {
            if (LangManager.HasInstance)
                LangManager.Instance.OnLangChanged -= RefreshCurrentStepText;

            if (MapManager.Instance != null)
                MapManager.Instance.OnLevelGenerated -= HandleLevelGenerated;

            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnBlockPlaced -= HandleBlockPlaced;
                LevelManager.Instance.OnModeChanged -= HandleModeChanged;
            }
        }

        private void HandleLevelGenerated()
        {
            if (guideState == EGuideState.Open)
                CloseGuide(false, true);

            TryAutoOpenForTutorial();
        }

        private void HandleModeChanged()
        {
            if (guideState != EGuideState.Open || LevelManager.Instance == null)
                return;

            if (LevelManager.Instance.CurrentMode != EMode.Reflection)
                CloseGuide(false, false);
        }

        private void TryAutoOpenForTutorial()
        {
            if (hasAutoOpenedTutorial || !CheckTutorialLevel())
                return;

            hasAutoOpenedTutorial = true;
            StartTour(false);
        }

        public void OpenGuide()
        {
            if (guideState == EGuideState.Open)
            {
                CloseGuide(true, false);
                return;
            }

            StartTour(true);
        }

        public void CloseGuide()
        {
            CloseGuide(true, false);
        }

        public void OnNextClicked()
        {
            if (guideState != EGuideState.Open || steps.Count == 0)
                return;

            if (currentIndex >= steps.Count - 1)
            {
                CloseGuide(true, false);
                return;
            }

            AudioManager.Instance?.Play(AudioManager.AudioType.UiClick);
            ShowStep(currentIndex + 1);
        }

        private void StartTour(bool pPlaySound)
        {
            BuildStepsForCurrentLevel();
            if (steps.Count == 0)
                return;

            guideState = EGuideState.Open;

            if (pPlaySound)
                AudioManager.Instance?.Play(AudioManager.AudioType.UiOpen);

            EffectUI.ShowMenu(cardRect, cardCanvasGroup, true);

            ShowStep(0);
        }

        private void CloseGuide(bool pPlaySound, bool pInstantFocusClear)
        {
            if (guideState != EGuideState.Open)
                return;

            guideState = EGuideState.Closed;
            GameState.SetGameplaySubState(EGameState.Gameplay);

            if (pPlaySound)
                AudioManager.Instance?.Play(AudioManager.AudioType.UiClose);

            CleanupGuide(pInstantFocusClear);

            if (guidePanel.activeSelf)
                EffectUI.HideMenu(cardRect, cardCanvasGroup, true);
        }

        private void CleanupGuide(bool pInstantFocusClear)
        {
            HideHighlight();
            StopPlayButtonPulse();
            actionHintObject?.transform.DOKill();
            LevelManager.Instance?.ClearTutorialRestriction();
            CameraManager.Instance?.ClearIncidentFocus(pInstantFocusClear);
        }

        private void HandleBlockPlaced(BlockBehavior pPlacedBlock)
        {
            if (guideState != EGuideState.Open || currentIndex >= steps.Count)
                return;

            if (steps[currentIndex].stepType == ETutorialStepType.Place)
                ShowStep(currentIndex + 1);
        }

        private void ShowStep(int pIndex)
        {
            if (pIndex < 0 || pIndex >= steps.Count)
            {
                CloseGuide(false, false);
                return;
            }

            currentIndex = pIndex;
            TutorialStep lStep = steps[currentIndex];

            if (lStep.stepType == ETutorialStepType.Place)
            {
                GameState.SetGameplaySubState(EGameState.TutorialPlace);
                LevelManager.Instance?.SetTutorialRestriction(lStep.gridPos, lStep.requiredPrefab);
                ShowHighlightAt(lStep.gridPos, PLACE_HIGHLIGHT_Y_OFFSET);
            }
            else
            {
                GameState.SetGameplaySubState(lStep.stepType == ETutorialStepType.Explain ? EGameState.TutorialExplain : EGameState.Gameplay);
                LevelManager.Instance?.ClearTutorialRestriction();

                if (lStep.shouldFocus)
                {
                    float lHighlightOffset = lStep.iconType == ETutorialIcon.Wall
                        ? WALL_HIGHLIGHT_Y_OFFSET
                        : EXPLAIN_HIGHLIGHT_Y_OFFSET;
                    ShowHighlightAt(lStep.gridPos, lHighlightOffset);
                }
                else
                    HideHighlight();
            }

            if (lStep.iconType == ETutorialIcon.Play)
                StartPlayButtonPulse();
            else
                StopPlayButtonPulse();

            if (CameraManager.Instance != null)
            {
                if (lStep.shouldFocus)
                {
                    float lFocusY = lStep.stepType == ETutorialStepType.Place ? lStep.gridPos.y - PLACE_FOCUS_Y_OFFSET : lStep.gridPos.y;
                    CameraManager.Instance.FocusOnPoint(new Vector3(lStep.gridPos.x, lFocusY, lStep.gridPos.z), lStep.cameraDist);
                }
                else
                    CameraManager.Instance.ClearIncidentFocus();
            }

            RefreshCurrentStepText();
            EffectUI.PlayTutorialStepTransition(iconBadgeImage.rectTransform, bodyCanvasGroup);
        }

        private void RefreshCurrentStepText()
        {
            if (steps.Count == 0 || currentIndex < 0 || currentIndex >= steps.Count || !LangManager.HasInstance)
                return;

            TutorialStep lStep = steps[currentIndex];

            titleText.text = LangManager.Instance.GetText(lStep.titleKey);
            bodyText.text = LangManager.Instance.GetText(lStep.bodyKey);
            stepText.text = $"{currentIndex + 1} / {steps.Count}";

            bool lShowNext = lStep.stepType != ETutorialStepType.Place;
            bool lLastStep = currentIndex >= steps.Count - 1;

            nextButton.gameObject.SetActive(lShowNext);
            nextButtonLabel.text = LangManager.Instance.GetText(lLastStep ? ETextKey.TutoGotIt : ETextKey.TutoNext);
            nextButtonImage.color = lLastStep ? DONE_BUTTON_COLOR : NEXT_BUTTON_COLOR;

            ApplyStepBadge(lStep);
            ApplyStepIcon(lStep);
            ApplyActionHint(lShowNext);
        }

        private void ApplyStepBadge(TutorialStep pStep)
        {
            Color lColor = BADGE_EXPLAIN_COLOR;
            ETextKey lKey = ETextKey.TutoBadgeExplain;

            if (pStep.stepType == ETutorialStepType.Place)
            {
                lColor = BADGE_PLACE_COLOR;
                lKey = ETextKey.TutoBadgePlace;
            }
            else if (pStep.stepType == ETutorialStepType.Ready)
            {
                lColor = BADGE_READY_COLOR;
                lKey = ETextKey.TutoBadgeReady;
            }

            badgeImage.color = lColor;
            badgeText.text = LangManager.Instance.GetText(lKey);
        }

        private void ApplyStepIcon(TutorialStep pStep)
        {
            Texture lTexture = ResolveIconTexture(pStep.iconType);
            Color lBadgeColor = Color.white;
            Color lIconColor = Color.white;
            float lSize = TILE_ICON_SIZE;

            if (pStep.iconType == ETutorialIcon.Teleporter)
                lIconColor = pStep.iconTint.a > 0f ? pStep.iconTint : DEFAULT_TELEPORTER_COLOR;
            else if (pStep.iconType == ETutorialIcon.Play)
            {
                lBadgeColor = BADGE_READY_COLOR;
                lSize = BADGE_ICON_SIZE;
            }
            else if (pStep.iconType == ETutorialIcon.Controls)
            {
                lBadgeColor = BADGE_EXPLAIN_COLOR;
                lSize = BADGE_ICON_SIZE;
            }

            iconBadgeImage.color = lBadgeColor;

            tileIconImage.texture = lTexture;
            tileIconImage.color = lIconColor;
            tileIconImage.enabled = lTexture != null;
            tileIconImage.rectTransform.sizeDelta = new Vector2(lSize, lSize);
        }

        private Texture ResolveIconTexture(ETutorialIcon pIcon)
        {
            switch (pIcon)
            {
                case ETutorialIcon.Wall:
                    return wallTexture;
                case ETutorialIcon.Arrow:
                    return arrowTexture;
                case ETutorialIcon.Stop:
                    return stopTexture;
                case ETutorialIcon.Conveyor:
                    return conveyorTexture;
                case ETutorialIcon.Teleporter:
                    return teleporterTexture;
                case ETutorialIcon.Fractionator:
                    return fractionatorTexture;
                case ETutorialIcon.Play:
                    return playTexture;
                default:
                    return controlsTexture;
            }
        }

        private void ApplyActionHint(bool pShowNext)
        {
            actionHintObject.transform.DOKill();
            actionHintObject.transform.localScale = Vector3.one;
            actionHintObject.SetActive(!pShowNext);

            if (pShowNext)
                return;

            actionHintText.text = LangManager.Instance.GetText(ETextKey.TutoActionHint);

            actionHintObject.transform.DOScale(Vector3.one * ACTION_HINT_PULSE_SCALE, ACTION_HINT_PULSE_DURATION)
                .SetEase(Ease.InOutSine)
                .SetLoops(INFINITE_LOOPS, LoopType.Yoyo)
                .SetUpdate(true)
                .SetLink(actionHintObject);
        }

        private void ShowHighlightAt(Vector3Int pGridPos, float pYOffset)
        {
            if (highlightInstance == null)
                highlightInstance = Instantiate(highlightPrefab);

            highlightInstance.transform.position = new Vector3(pGridPos.x, pGridPos.y - GRID_HALF_OFFSET + pYOffset, pGridPos.z);
            highlightInstance.gameObject.SetActive(true);
            highlightInstance.Play();
        }

        private void HideHighlight()
        {
            if (highlightInstance == null)
                return;

            highlightInstance.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            highlightInstance.gameObject.SetActive(false);
        }

        private void StartPlayButtonPulse()
        {
            StopPlayButtonPulse();

            playButtonPulseTween = playButtonRect.DOScale(Vector3.one * PLAY_PULSE_SCALE, PLAY_PULSE_DURATION)
                .SetEase(Ease.InOutSine)
                .SetLoops(INFINITE_LOOPS, LoopType.Yoyo)
                .SetUpdate(true)
                .SetLink(playButtonRect.gameObject);
        }

        private void StopPlayButtonPulse()
        {
            playButtonPulseTween?.Kill();
            playButtonPulseTween = null;

            if (playButtonRect != null)
                playButtonRect.localScale = Vector3.one;
        }

        private bool CheckTutorialLevel()
        {
            return MapManager.Instance != null
                && MapManager.Instance.CurrentLevelData != null
                && MapManager.Instance.CurrentLevelData.levelID == TUTORIAL_LEVEL_ID;
        }

        private void BuildStepsForCurrentLevel()
        {
            steps.Clear();

            if (CheckTutorialLevel())
                BuildInteractiveTutorialSteps();
            else
                BuildInspectStepsForCurrentLevel();
        }

        private TutorialStepsDatabase GetTutorialDatabase()
        {
            if (tutorialDatabase != null)
                return tutorialDatabase;

            TextAsset lFile = Resources.Load<TextAsset>(FileUtils.GetTutorialStepsResourcePath());
            if (lFile == null)
            {
                Debug.LogWarning(TUTORIAL_STEPS_MISSING_WARNING);
                return null;
            }

            tutorialDatabase = JsonUtility.FromJson<TutorialStepsDatabase>(lFile.text);
            return tutorialDatabase;
        }

        private void BuildInteractiveTutorialSteps()
        {
            TutorialStepsDatabase lDatabase = GetTutorialDatabase();
            if (lDatabase == null || lDatabase.steps == null)
                return;

            for (int lI = 0; lI < lDatabase.steps.Count; lI++)
            {
                TutorialStepConfig lConfig = lDatabase.steps[lI];
                if (lConfig == null || !Enum.TryParse(lConfig.iconType, out ETutorialIcon lIcon))
                    continue;

                Color lTint = lConfig.useDefaultTeleporterTint ? DEFAULT_TELEPORTER_COLOR : Color.clear;

                if (lConfig.isTilePair)
                {
                    if (Enum.TryParse(lConfig.placeTitleKey, out ETextKey lPlaceTitle)
                        && Enum.TryParse(lConfig.placeBodyKey, out ETextKey lPlaceBody)
                        && (MapManager.Instance == null || !MapManager.Instance.HasBlockAt(lConfig.gridPos)))
                    {
                        AddStep(ETutorialStepType.Place, lIcon, lTint, lConfig.gridPos, lConfig.requiredPrefab, lConfig.placeCameraDist, lConfig.shouldFocus, lPlaceTitle, lPlaceBody);
                    }

                    if (Enum.TryParse(lConfig.explainTitleKey, out ETextKey lPairExplainTitle)
                        && Enum.TryParse(lConfig.explainBodyKey, out ETextKey lPairExplainBody))
                    {
                        AddStep(ETutorialStepType.Explain, lIcon, lTint, lConfig.gridPos, null, lConfig.cameraDist, lConfig.shouldFocus, lPairExplainTitle, lPairExplainBody);
                    }

                    continue;
                }

                if (!Enum.TryParse(lConfig.stepType, out ETutorialStepType lStepType))
                    continue;

                if (!Enum.TryParse(lConfig.explainTitleKey, out ETextKey lTitleKey)
                    || !Enum.TryParse(lConfig.explainBodyKey, out ETextKey lBodyKey))
                    continue;

                AddStep(lStepType, lIcon, lTint, lConfig.gridPos, lConfig.requiredPrefab, lConfig.cameraDist, lConfig.shouldFocus, lTitleKey, lBodyKey);
            }
        }

        private void BuildInspectStepsForCurrentLevel()
        {
            if (MapManager.Instance == null)
                return;

            AddStep(ETutorialStepType.Explain, ETutorialIcon.Wall, Color.clear, Vector3Int.zero, null, NO_CAMERA_DIST, false, ETextKey.TutoWallExplainTitle, ETextKey.TutoWallExplainBody);

            HashSet<ETutorialIcon> lAdded = new HashSet<ETutorialIcon>();

            foreach (KeyValuePair<Vector3Int, BlockBehavior> lPair in MapManager.Instance.Grid)
            {
                BlockBehavior lBlock = lPair.Value;
                if (lBlock == null)
                    continue;

                if (lBlock is Arrow && lAdded.Add(ETutorialIcon.Arrow))
                    AddStep(ETutorialStepType.Explain, ETutorialIcon.Arrow, Color.clear, lPair.Key, null, INSPECT_CAMERA_DIST, true, ETextKey.TutoArrowExplainTitle, ETextKey.TutoArrowExplainBody);
                else if (lBlock is Stop && lAdded.Add(ETutorialIcon.Stop))
                    AddStep(ETutorialStepType.Explain, ETutorialIcon.Stop, Color.clear, lPair.Key, null, INSPECT_CAMERA_DIST, true, ETextKey.TutoStopExplainTitle, ETextKey.TutoStopExplainBody);
                else if (lBlock is Conveyor && lAdded.Add(ETutorialIcon.Conveyor))
                    AddStep(ETutorialStepType.Explain, ETutorialIcon.Conveyor, Color.clear, lPair.Key, null, INSPECT_CAMERA_DIST, true, ETextKey.TutoConveyorExplainTitle, ETextKey.TutoConveyorExplainBody);
                else if (lBlock is Teleporter lTeleporter && lAdded.Add(ETutorialIcon.Teleporter))
                    AddStep(ETutorialStepType.Explain, ETutorialIcon.Teleporter, lTeleporter.BlockColor.GetColor(), lPair.Key, null, INSPECT_TELEPORTER_CAMERA_DIST, true, ETextKey.TutoTeleporterExplainTitle, ETextKey.TutoTeleporterExplainBody);
                else if (lBlock is Fractionator && lAdded.Add(ETutorialIcon.Fractionator))
                    AddStep(ETutorialStepType.Explain, ETutorialIcon.Fractionator, Color.clear, lPair.Key, null, INSPECT_CAMERA_DIST, true, ETextKey.TutoFractionatorExplainTitle, ETextKey.TutoFractionatorExplainBody);
            }

            AddStep(ETutorialStepType.Ready, ETutorialIcon.Controls, Color.clear, Vector3Int.zero, null, NO_CAMERA_DIST, false, ETextKey.TutoControlsTitle, ETextKey.TutoControlsBody);
        }

        private void AddStep(ETutorialStepType pType, ETutorialIcon pIcon, Color pTint, Vector3Int pPos, string pPrefab, float pDist, bool pFocus, ETextKey pTitle, ETextKey pBody)
        {
            steps.Add(new TutorialStep
            {
                stepType = pType,
                iconType = pIcon,
                iconTint = pTint,
                gridPos = pPos,
                requiredPrefab = pPrefab,
                cameraDist = pDist,
                shouldFocus = pFocus,
                titleKey = pTitle,
                bodyKey = pBody
            });
        }
    }
}
