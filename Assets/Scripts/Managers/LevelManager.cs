
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Com.IsartDigital.Rush
{
    public class LevelManager : MonoBehaviour
    {
        private static LevelManager instance;
        public static LevelManager Instance
        {
            get => instance;
            private set => instance = value;
        }

        public Action OnModeChanged;
        public Action OnQuantityChanged;
        public Action OnLevelWon;
        public Action OnLevelFailed;
        public Action<uint, uint> OnCubeProgressChanged;

        public Action<InventoryItem> OnSelectedBlockChanged;
        public Action<BlockBehavior> OnBlockPlaced;

        [Header("Inventory")]
        [SerializeField] private int selectedBlockIndex = NO_SELECTION_INDEX;

        [Header("Incident")]
        [SerializeField] private Sprite incidentMarkerSprite;

        [Header("VFX")]
        [SerializeField] private Particule victoryFireworkPrefab;

        private List<InventoryItem> inventory = new List<InventoryItem>();
        private List<Vector3> failedPositions = new List<Vector3>();
        private HashSet<Block> failedBlocks = new HashSet<Block>();

        private EMode currentMode = EMode.Reflection;

        private uint totalCubes = 0;
        private uint cubesSave = 0;

        private GameObject currentPreview;
        private Vector3 lastPreviewWorldPos;
        private bool hasPreviewPos;
        private bool hasTutorialRestriction;
        private Vector3Int tutorialAllowedPos;
        private string tutorialAllowedPrefab;
        private Sequence victoryFireworkSequence;

        public uint TotalCubes => totalCubes;
        public uint CubesSaved => cubesSave;
        public int SelectedBlockIndex => selectedBlockIndex;

        public EMode CurrentMode
        {
            get => currentMode;
            private set => currentMode = value;
        }

        private const string PREVIEW_SUFFIX = "_Preview";

        private const int IGNORE_RAYCAST_LAYER = 2;
        private const int NO_SELECTION_INDEX = -1;
        private const int SINGLE_ITEM_QUANTITY = 1;
        private const int SCROLL_NEXT_STEP = 1;
        private const int SCROLL_PREV_STEP = -1;
        private const float WIN_CAMERA_BUMP_STRENGTH = 0.85f;
        private const int FIREWORK_COUNT = 6;
        private const float FIREWORK_STAGGER = 0.28f;
        private const float FIREWORK_MIN_RADIUS = 2.0f;
        private const float FIREWORK_MAX_RADIUS = 4.2f;
        private const float FIREWORK_MIN_HEIGHT = 2.2f;
        private const float FIREWORK_MAX_HEIGHT = 4.5f;
        private const float FULL_CIRCLE_RAD = Mathf.PI * 2f;
        private const float FIREWORK_ANGLE_JITTER = 0.35f;

        private static Color[] FIREWORK_COLORS =
        {
            new Color(0.95f, 0.2f, 0.25f, 1f),
            new Color(0.2f, 0.55f, 1f, 1f),
            new Color(1f, 0.85f, 0.1f, 1f),
            new Color(0.2f, 0.85f, 0.4f, 1f),
            new Color(1f, 0.55f, 0.1f, 1f),
            new Color(0.72f, 0.32f, 1f, 1f)
        };

        private void Awake()
        {
            if (instance != null)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
        }

        private void OnEnable()
        {
            GameState.SetBase(EGameState.Gameplay);

            BlockBehavior.OnBlockClicked += HandleInteraction;
            BlockBehavior.OnBlockHovered += UpdatePreview;
            BlockBehavior.OnBlockHoverExited += HidePreview;
            
            Interactor.OnEmptyTap += HandleEmptyTap;
            Interactor.OnScroll += HandleScroll;

            Target.OnCubeSaved += HandleCubeSaved;
            
            Block.OnBlockFailed += HandleBlockFailed;

            MapManager.Instance.OnMapCleared += ClearInventory;
            MapManager.Instance.OnReflectionBlockLoaded += HandleReflectionBlockLoaded;
            MapManager.Instance.OnCubesRegistered += RegisterCubes;
            MapManager.Instance.OnLevelGenerated += HandleLevelGenerated;
        }

        private void OnDisable()
        {
            BlockBehavior.OnBlockClicked -= HandleInteraction;
            BlockBehavior.OnBlockHovered -= UpdatePreview;
            BlockBehavior.OnBlockHoverExited -= HidePreview;

            Interactor.OnEmptyTap -= HandleEmptyTap;
            Interactor.OnScroll -= HandleScroll;

            Target.OnCubeSaved -= HandleCubeSaved;

            Block.OnBlockFailed -= HandleBlockFailed;

            if (MapManager.Instance != null)
            {
                MapManager.Instance.OnMapCleared -= ClearInventory;
                MapManager.Instance.OnReflectionBlockLoaded -= HandleReflectionBlockLoaded;
                MapManager.Instance.OnCubesRegistered -= RegisterCubes;
                MapManager.Instance.OnLevelGenerated -= HandleLevelGenerated;
            }

            ClearFailState();
        }

        private void OnDestroy()
        {
            StopVictoryFireworks();

            if (instance == this)
                instance = null;
        }

        private void HandleReflectionBlockLoaded(BlockBehavior pPrefab, BlockData pData)
        {
            AddBlockToInventory(pPrefab, pData.direction, pData.color, SINGLE_ITEM_QUANTITY);
        }

        private void HandleLevelGenerated()
        {
            GameState.SetBase(EGameState.Gameplay);
            EnsureValidSelection();
            TriggerReflection();
            OnCubeProgressChanged?.Invoke(cubesSave, totalCubes);
        }

        public void RegisterCubes(uint pCount)
        {
            totalCubes += pCount;
            OnCubeProgressChanged?.Invoke(cubesSave, totalCubes);
        }

        private void HandleCubeSaved(Block pBlock)
        {
            if (currentMode != EMode.Solve)
                return;

            cubesSave++;
            OnCubeProgressChanged?.Invoke(cubesSave, totalCubes);

            if (totalCubes == 0)
                return;

            if (cubesSave >= totalCubes)
                HandleLevelWon();
        }

        private void HandleBlockFailed(Block pBlock)
        {
            if (currentMode != EMode.Solve && currentMode != EMode.Fail)
                return;

            if (pBlock != null && failedBlocks.Add(pBlock))
            {
                IncidentMarker.Spawn(pBlock.transform, incidentMarkerSprite);
                failedPositions.Add(pBlock.transform.position);

                if (CameraManager.Instance != null)
                    CameraManager.Instance.FocusOnIncident(GetIncidentCenter());
            }

            if (currentMode == EMode.Solve)
                TriggerFail();
        }

        private Vector3 GetIncidentCenter()
        {
            if (failedPositions.Count == 0)
                return Vector3.zero;

            Vector3 lSum = Vector3.zero;
            for (int lI = 0; lI < failedPositions.Count; lI++)
                lSum += failedPositions[lI];

            return lSum / failedPositions.Count;
        }

        private void ClearFailState()
        {
            failedPositions.Clear();
            failedBlocks.Clear();
            IncidentMarker.ClearAll();
            StopVictoryFireworks();

            if (CameraManager.Instance != null)
                CameraManager.Instance.ClearIncidentFocus();
        }

        public void ResetLevel()
        {
            if (MapManager.Instance == null)
                return;

            AudioManager.Instance?.Play(AudioManager.AudioType.LevelReset);
            MapManager.Instance.GenerateLevel(MapManager.Instance.CurrentLevelData);
        }

        public void HandleLevelWon()
        {
            if (currentMode == EMode.Victory)
                return;

            CurrentMode = EMode.Victory;
            TriggerVibration();
            PlayVictoryFireworks();

            if (SceneLoaderManager.Instance != null && MapManager.Instance != null && MapManager.Instance.CurrentLevelData != null)
                SceneLoaderManager.Instance.MarkLevelCompleted(MapManager.Instance.CurrentLevelData.levelName);

            if (CameraManager.Instance != null)
                CameraManager.Instance.PlayMicroBump(WIN_CAMERA_BUMP_STRENGTH);

            AudioManager.Instance?.Play(AudioManager.AudioType.LevelVictory);

            OnModeChanged?.Invoke();
            OnLevelWon?.Invoke();
        }

        private void PlayVictoryFireworks()
        {
            StopVictoryFireworks();

            Vector3 lCenter = MapManager.Instance.MapContainer.position;

            victoryFireworkSequence = DOTween.Sequence()
                .SetUpdate(true)
                .SetLink(gameObject);

            for (int lI = 0; lI < FIREWORK_COUNT; lI++)
            {
                int lIndex = lI;
                if (lI > 0)
                    victoryFireworkSequence.AppendInterval(FIREWORK_STAGGER);

                victoryFireworkSequence.AppendCallback(() => SpawnFireworkAt(lCenter, lIndex));
            }
        }

        private void SpawnFireworkAt(Vector3 pCenter, int pIndex)
        {
            float lAngle = (FULL_CIRCLE_RAD / FIREWORK_COUNT) * pIndex + UnityEngine.Random.Range(-FIREWORK_ANGLE_JITTER, FIREWORK_ANGLE_JITTER);
            float lRadius = UnityEngine.Random.Range(FIREWORK_MIN_RADIUS, FIREWORK_MAX_RADIUS);
            float lHeight = UnityEngine.Random.Range(FIREWORK_MIN_HEIGHT, FIREWORK_MAX_HEIGHT);
            Vector3 lPos = pCenter + new Vector3(Mathf.Cos(lAngle) * lRadius, lHeight, Mathf.Sin(lAngle) * lRadius);

            Particule lBurst = Instantiate(victoryFireworkPrefab, lPos, Quaternion.identity);
            if (lBurst.TryGetComponent(out ParticleSystem lPs))
            {
                lPs.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                ParticleSystem.MainModule lMain = lPs.main;
                lMain.startColor = FIREWORK_COLORS[pIndex % FIREWORK_COLORS.Length];
                lPs.Play();
            }
        }

        private void StopVictoryFireworks()
        {
            victoryFireworkSequence?.Kill();
            victoryFireworkSequence = null;
        }

        public void TriggerFail()
        {
            if (currentMode == EMode.Fail)
                return;

            CurrentMode = EMode.Fail;
            TriggerVibration();
            AudioManager.Instance?.Play(AudioManager.AudioType.LevelLose);
            OnModeChanged?.Invoke();
            OnLevelFailed?.Invoke();
        }

        private void TriggerVibration()
        {
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
            Handheld.Vibrate();
#endif
        }

        public void TriggerReflection()
        {
            if (currentMode == EMode.Solve || currentMode == EMode.Fail)
                AudioManager.Instance?.Play(AudioManager.AudioType.SolveStop);

            ClearFailState();
            cubesSave = 0;
            CurrentMode = EMode.Reflection;
            OnCubeProgressChanged?.Invoke(cubesSave, totalCubes);
            OnModeChanged?.Invoke();
        }

        public void TriggerSolve()
        {
            if (hasTutorialRestriction)
            {
                AudioManager.Instance?.Play(AudioManager.AudioType.UiError);
                return;
            }

            if (!Teleporter.AreAllPairsValid())
            {
                AudioManager.Instance?.Play(AudioManager.AudioType.UiError);
                return;
            }

            ClearFailState();
            cubesSave = 0;

            HidePreview();

            CurrentMode = EMode.Solve;
            AudioManager.Instance?.Play(AudioManager.AudioType.SolveStart);
            OnCubeProgressChanged?.Invoke(cubesSave, totalCubes);
            OnModeChanged?.Invoke();
        }

        private bool TryHandleNonReflectionTap()
        {
            if (GameState.Current == EGameState.TutorialExplain)
            {
                TutorialGuideUI.AdvanceIfWaiting();
                return true;
            }

            if (currentMode == EMode.Victory)
            {
                SceneLoaderManager.Instance.LoadSelectorScene();
                return true;
            }

            if (currentMode == EMode.Solve || currentMode == EMode.Fail)
            {
                TriggerReflection();
                return true;
            }

            return false;
        }

        private void HandleEmptyTap()
        {
            TryHandleNonReflectionTap();
        }

        public void HandleInteraction(BlockBehavior pTarget, Vector3Int pNormal)
        {
            if (TryHandleNonReflectionTap())
                return;

            if (currentMode != EMode.Reflection)
                return;

            if (pTarget.Category == ECategory.Reflection)
                ExecuteRemove(pTarget);
            else if (pTarget is IStackable)
                ExecutePlacement(pTarget, pNormal);
        }

        public void SetTutorialRestriction(Vector3Int pAllowedPos, string pPrefabName)
        {
            hasTutorialRestriction = true;
            tutorialAllowedPos = pAllowedPos;
            tutorialAllowedPrefab = pPrefabName;
            SelectInventoryByName(pPrefabName);
            HidePreview();
        }

        public void ClearTutorialRestriction()
        {
            hasTutorialRestriction = false;
            tutorialAllowedPrefab = null;
        }

        public void SelectInventoryByName(string pPrefabName)
        {
            if (string.IsNullOrEmpty(pPrefabName))
                return;

            for (int lI = 0; lI < inventory.Count; lI++)
            {
                InventoryItem lItem = inventory[lI];
                if (lItem != null && lItem.prefab != null && lItem.prefab.name == pPrefabName && lItem.quantity > 0)
                {
                    SetSelectedBlockIndex(lI);
                    return;
                }
            }
        }

        private void ExecutePlacement(BlockBehavior pSupport, Vector3Int pNormal)
        {
            EnsureValidSelection();

            InventoryItem lItem = GetSelectedItem();

            if (lItem == null)
                return;

            if (lItem.quantity <= 0)
                return;

            if (lItem.prefab.Category != ECategory.Reflection)
                return;

            if (hasTutorialRestriction)
            {
                if (!MapManager.Instance.TryGetPlacementPosition(lItem.prefab, pSupport, pNormal, out Vector3Int lTargetPos, out _)
                    || lTargetPos != tutorialAllowedPos
                    || lItem.prefab.name != tutorialAllowedPrefab)
                {
                    AudioManager.Instance?.Play(AudioManager.AudioType.UiError);
                    return;
                }
            }

            if (!MapManager.Instance.TryPlaceBlock(lItem.prefab, pSupport, pNormal, out BlockBehavior lPlacedBlock))
                return;

            lPlacedBlock.ApplyConfiguration(lItem.direction, lItem.color);
            lPlacedBlock.PlayPlaceEffect();
            AudioManager.Instance?.Play(AudioManager.AudioType.TilePlace);
            lItem.quantity--;

            EnsureValidSelection();
            OnQuantityChanged?.Invoke();
            HidePreview();
            OnBlockPlaced?.Invoke(lPlacedBlock);
        }

        private void ExecuteRemove(BlockBehavior pBlock)
        {
            if (hasTutorialRestriction)
                return;

            if (pBlock.Category != ECategory.Reflection)
                return;

            BlockBehavior lPrefab = MapManager.Instance.GetPrefabByName(pBlock.name);
            Vector3Int lDirection = pBlock.GetBlockDirection();
            EColor lColor = pBlock.GetBlockColor();

            if (!MapManager.Instance.TryRemoveBlock(pBlock))
                return;

            AudioManager.Instance?.Play(AudioManager.AudioType.TileRemove);
            AddBlockToInventory(lPrefab, lDirection, lColor, SINGLE_ITEM_QUANTITY);
            SelectMatchingInventoryItem(lPrefab, lDirection, lColor);
            HidePreview();
        }

        public void UpdatePreview(BlockBehavior pSupportBlock, Vector3Int pHitNormal)
        {
            if (currentMode != EMode.Reflection)
            {
                HidePreview();
                return;
            }

            if (pSupportBlock is not IStackable)
            {
                HidePreview();
                return;
            }

            EnsureValidSelection();

            InventoryItem lItem = GetSelectedItem();

            if (lItem == null)
            {
                HidePreview();
                return;
            }

            if (lItem.quantity <= 0)
            {
                HidePreview();
                return;
            }

            if (MapManager.Instance.TryGetPlacementPosition(lItem.prefab, pSupportBlock, pHitNormal, out Vector3Int lTargetPos, out Vector3 lTargetWorldPosition))
            {
                if (hasTutorialRestriction && (lTargetPos != tutorialAllowedPos || lItem.prefab.name != tutorialAllowedPrefab))
                {
                    HidePreview();
                    return;
                }

                ShowPreview(lItem, lTargetWorldPosition);
            }
            else
                HidePreview();
        }

        private void ShowPreview(InventoryItem pItem, Vector3 pPosition)
        {
            string lExpectedName = $"{pItem.prefab.name}{PREVIEW_SUFFIX}";

            if (currentPreview != null)
            {
                if (currentPreview.name != lExpectedName)
                    HidePreview();
            }

            if (currentPreview == null)
            {
                BlockBehavior lPreviewBlock = Instantiate(pItem.prefab, pPosition, pItem.prefab.transform.rotation);
                currentPreview = lPreviewBlock.gameObject;
                currentPreview.SetActive(true);
                currentPreview.name = lExpectedName;
                currentPreview.SetLayerRecursive(IGNORE_RAYCAST_LAYER);

                lPreviewBlock.ApplyConfiguration(pItem.direction, pItem.color);
                lPreviewBlock.SetAsPreview();
            }

            else if (currentPreview.TryGetComponent(out BlockBehavior lExistingPreview))
                lExistingPreview.ApplyConfiguration(pItem.direction, pItem.color);

            if (!hasPreviewPos || pPosition != lastPreviewWorldPos)
            {
                lastPreviewWorldPos = pPosition;
                hasPreviewPos = true;
                AudioManager.Instance?.Play(AudioManager.AudioType.TileHover);
            }

            currentPreview.transform.position = pPosition;
        }

        public void HidePreview()
        {
            hasPreviewPos = false;

            if (currentPreview == null)
                return;

            Destroy(currentPreview);
            currentPreview = null;
        }

        public List<InventoryItem> GetInventoryList() => inventory;

        private void SelectMatchingInventoryItem(BlockBehavior pPrefab, Vector3Int pDirection, EColor pColor)
        {
            InventoryItem lItem = FindMatchingInventoryItem(pPrefab, pDirection, pColor);
            if (lItem == null)
                return;

            int lIndex = inventory.IndexOf(lItem);
            if (lIndex != NO_SELECTION_INDEX)
                SetSelectedBlockIndex(lIndex);
        }

        private InventoryItem FindMatchingInventoryItem(BlockBehavior pPrefab, Vector3Int pDirection, EColor pColor)
        {
            foreach (InventoryItem lItem in inventory)
            {
                if (lItem.prefab.GetType() != pPrefab.GetType())
                    continue;

                if (pPrefab is IRotatable)
                {
                    if (lItem.direction != pDirection)
                        continue;
                }

                if (pPrefab is IColorable)
                {
                    if (lItem.color != pColor)
                        continue;
                }

                return lItem;
            }

            return null;
        }

        public void AddBlockToInventory(BlockBehavior pPrefab, Vector3Int pDirection, EColor pColor, int pQuantity)
        {
            if (pQuantity == 0)
                return;

            InventoryItem lExisting = FindMatchingInventoryItem(pPrefab, pDirection, pColor);

            if (lExisting != null)
            {
                lExisting.quantity = Mathf.Max(0, lExisting.quantity + pQuantity);
                EnsureValidSelection();
                OnQuantityChanged?.Invoke();
                return;
            }

            if (pQuantity <= 0)
                return;

            inventory.Add(new InventoryItem(pPrefab, pDirection, pColor, pQuantity));
            EnsureValidSelection();
            OnQuantityChanged?.Invoke();
        }

        public void ClearInventory()
        {
            ClearFailState();
            ClearTutorialRestriction();
            inventory.Clear();
            selectedBlockIndex = NO_SELECTION_INDEX;
            totalCubes = 0;
            cubesSave = 0;

            HidePreview();
            OnCubeProgressChanged?.Invoke(cubesSave, totalCubes);
            OnQuantityChanged?.Invoke();
            OnSelectedBlockChanged?.Invoke(null);
        }

        private void EnsureValidSelection()
        {
            if (inventory.Count == 0)
            {
                ClearSelection();
                return;
            }

            if (SelectedIndexValid())
                return;

            for (int lI = 0; lI < inventory.Count; lI++)
            {
                if (inventory[lI].quantity > 0)
                {
                    SetSelectedBlockIndex(lI);
                    return;
                }
            }

            ClearSelection();
        }

        private bool SelectedIndexValid()
        {
            if (selectedBlockIndex < 0)
                return false;

            if (selectedBlockIndex >= inventory.Count)
                return false;

            return inventory[selectedBlockIndex].quantity > 0;
        }

        private void ClearSelection()
        {
            selectedBlockIndex = NO_SELECTION_INDEX;
            HidePreview();
            OnSelectedBlockChanged?.Invoke(null);
        }

        public void SetSelectedBlockIndex(int pIndex)
        {
            if (inventory.Count == 0 || pIndex < 0 || pIndex >= inventory.Count || inventory[pIndex].quantity <= 0)
            {
                EnsureValidSelection();
                return;
            }

            selectedBlockIndex = pIndex;
            HidePreview();
            OnSelectedBlockChanged?.Invoke(GetSelectedItem());
        }

        private void HandleScroll(float pScrollY)
        {
            if (currentMode != EMode.Reflection)
                return;

            if (inventory.Count == 0)
                return;

            int lStep = pScrollY < 0f ? SCROLL_NEXT_STEP : SCROLL_PREV_STEP;
            SelectAdjacentSlot(lStep);
        }

        private void SelectAdjacentSlot(int pStep)
        {
            EnsureValidSelection();

            if (selectedBlockIndex < 0 || inventory.Count <= 1)
                return;

            for (int lI = 1; lI <= inventory.Count; lI++)
            {
                int lCandidate = (selectedBlockIndex + pStep * lI % inventory.Count + inventory.Count) % inventory.Count;
                if (inventory[lCandidate].quantity > 0)
                {
                    SetSelectedBlockIndex(lCandidate);
                    AudioManager.Instance?.Play(AudioManager.AudioType.SlotSelect);
                    return;
                }
            }
        }

        public InventoryItem GetSelectedItem()
        {
            if (selectedBlockIndex < 0)
                return null;

            if (selectedBlockIndex >= inventory.Count)
                return null;

            return inventory[selectedBlockIndex];
        }
    }
}
