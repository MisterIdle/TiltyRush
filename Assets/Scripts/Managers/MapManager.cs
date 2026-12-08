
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
    public class MapManager : MonoBehaviour
    {
        private static MapManager instance;
        public static MapManager Instance
        {
            get => instance;
            private set => instance = value;
        }

        public Action OnMapCleared;
        public Action<BlockBehavior, BlockData> OnReflectionBlockLoaded;
        public Action<uint> OnCubesRegistered;
        public Action<Transform> OnPivotChanged;
        public Action OnLevelGenerated;

        [Header("Prefabs Library")]
        [SerializeField] private List<BlockBehavior> blockPrefabs = new List<BlockBehavior>();

        [Header("Map")]
        [SerializeField] private Transform mapContainer;

        private Dictionary<string, BlockBehavior> prefabDictionary;
        private Dictionary<Vector3Int, BlockBehavior> grid = new Dictionary<Vector3Int, BlockBehavior>();

        private Transform gameplayPivot;
        private LevelData currentLevelData;

        public Transform MapContainer
        {
            get => mapContainer;
            set => mapContainer = value;
        }

        public Dictionary<Vector3Int, BlockBehavior> Grid
        {
            get => grid;
            private set => grid = value;
        }

        public LevelData CurrentLevelData => currentLevelData;

        private const string GAMEPLAY_PIVOT_NAME = "GameplayCameraPivot";
        private const string MAP_CONTAINER_NAME = "Map";

        private void Awake()
        {
            if (instance != null)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeDictionary();
        }

        private void OnDestroy()
        {
            if (instance == this)
                instance = null;
        }

        private void InitializeDictionary()
        {
            prefabDictionary = new Dictionary<string, BlockBehavior>();

            foreach (BlockBehavior lPrefab in blockPrefabs)
            {
                if (lPrefab == null)
                    continue;

                if (prefabDictionary.ContainsKey(lPrefab.name))
                    continue;

                prefabDictionary.Add(lPrefab.name, lPrefab);
            }
        }

        public BlockBehavior GetPrefabByName(string pName)
        {
            if (string.IsNullOrEmpty(pName))
                return null;

            if (prefabDictionary == null)
                InitializeDictionary();

            string lCleanName = pName.CleanCloneName();

            if (prefabDictionary.TryGetValue(lCleanName, out BlockBehavior lPrefab))
                return lPrefab;

            return null;
        }

        public void GenerateLevel(string pLevelName)
        {
            LevelData lData = LevelSerializer.LoadLevel(pLevelName);

            if (lData == null)
                return;

            GenerateLevel(lData);
        }

        public void GenerateLevel(LevelData pData)
        {
            if (pData == null)
                return;

            ClearMap();
            EnsureMapContainer();
            currentLevelData = pData;

            Vector3 lCenter = GetLevelCenter(pData);

            foreach (BlockData lBlockData in pData.blocks)
            {
                BlockBehavior lPrefab = GetPrefabByName(lBlockData.prefabName);
                if (lPrefab == null)
                    continue;

                if (lBlockData.category == ECategory.Reflection)
                {
                    OnReflectionBlockLoaded?.Invoke(lPrefab, lBlockData);
                    continue;
                }

                BlockBehavior lNewBlock = Instantiate(lPrefab, lBlockData.gridPosition, Quaternion.identity, mapContainer);
                LevelBuilder.ApplyDataToBlock(lNewBlock, lBlockData);

                RegisterBlock(lBlockData.gridPosition, lNewBlock);

                if (lNewBlock is ISpawnable lSpawnable)
                    OnCubesRegistered?.Invoke(lSpawnable.CubeSpawn);
            }

            if (gameplayPivot == null)
                gameplayPivot = new GameObject(GAMEPLAY_PIVOT_NAME).transform;

            gameplayPivot.SetParent(mapContainer, false);
            gameplayPivot.position = lCenter;

            OnPivotChanged?.Invoke(gameplayPivot);
            OnLevelGenerated?.Invoke();
            AudioManager.Instance?.PlayBuildCascade(true);
        }

        public void BuildPreview(LevelData pData, Transform pParentNode)
        {
            Vector3 lCenter = GetLevelCenter(pData);

            foreach (BlockData lBlockData in pData.blocks)
            {
                if (lBlockData.category == ECategory.Reflection)
                    continue;

                BlockBehavior lPrefab = GetPrefabByName(lBlockData.prefabName);

                if (lPrefab == null)
                    continue;

                BlockBehavior lBlock = Instantiate(lPrefab, pParentNode);
                lBlock.transform.localPosition = (Vector3)lBlockData.gridPosition - lCenter;

                LevelBuilder.ApplyDataToBlock(lBlock, lBlockData);
                lBlock.gameObject.SetCollidersEnabled(false);

                Destroy(lBlock);
            }

            OnPivotChanged?.Invoke(pParentNode);
        }

        private void EnsureMapContainer()
        {
            if (mapContainer == null)
                mapContainer = new GameObject(MAP_CONTAINER_NAME).transform;
        }

        private Vector3 GetLevelCenter(LevelData pData)
        {
            List<Vector3Int> lPositions = new List<Vector3Int>();

            foreach (BlockData lBlockData in pData.blocks)
            {
                if (lBlockData.category != ECategory.Reflection)
                    lPositions.Add(lBlockData.gridPosition);
            }

            return MathR.GetBoundsCenter(lPositions);
        }

        public void ClearMap()
        {
            if (mapContainer != null)
            {
                mapContainer.DOKill();

                for (int lI = mapContainer.childCount - 1; lI >= 0; lI--)
                    mapContainer.GetChild(lI).DOKill();
            }

            foreach (BlockBehavior lBlock in grid.Values)
            {
                if (lBlock != null)
                {
                    lBlock.gameObject.SetActive(false);
                    Destroy(lBlock.gameObject);
                }
            }

            Teleporter.ClearAll();
            grid.Clear();
            OnMapCleared?.Invoke();
        }

        public void RegisterBlock(Vector3Int pPosition, BlockBehavior pBlock)
        {
            if (!grid.ContainsKey(pPosition))
                grid.Add(pPosition, pBlock);
        }

        public void UnregisterBlock(Vector3Int pPosition)
        {
            grid.Remove(pPosition);
        }

        public bool HasBlockAt(Vector3Int pPosition) => grid.ContainsKey(pPosition);

        public BlockBehavior GetBlockAt(Vector3Int pPosition)
        {
            if (grid.TryGetValue(pPosition, out BlockBehavior lBlock))
                return lBlock;

            return null;
        }

        public bool TryGetPlacementPosition(BlockBehavior pPrefab, BlockBehavior pSupport, Vector3Int pNormal, out Vector3Int pGridPosition, out Vector3 pWorldPosition)
        {
            Vector3Int lOffset = pPrefab.GetPlacementDirection(pNormal);
            pGridPosition = pSupport.GridPosition + lOffset;
            pWorldPosition = pSupport.transform.position + (Vector3)lOffset;

            return !HasBlockAt(pGridPosition);
        }

        public bool TryPlaceBlock(BlockBehavior pPrefab, BlockBehavior pSupport, Vector3Int pNormal, out BlockBehavior pPlacedBlock)
        {
            pPlacedBlock = null;

            if (!TryGetPlacementPosition(pPrefab, pSupport, pNormal, out Vector3Int lTargetGridPos, out Vector3 lTargetWorldPos))
                return false;

            pPlacedBlock = Instantiate(pPrefab, lTargetWorldPos, pPrefab.transform.rotation, mapContainer);
            pPlacedBlock.gameObject.SetActive(true);

            RegisterBlock(lTargetGridPos, pPlacedBlock);
            return true;
        }

        public bool TryRemoveBlock(BlockBehavior pBlock)
        {
            if (!HasBlockAt(pBlock.GridPosition))
                return false;

            UnregisterBlock(pBlock.GridPosition);
            pBlock.gameObject.SetCollidersEnabled(false);
            pBlock.PlayRemoveEffect(() => Destroy(pBlock.gameObject));
            return true;
        }
    }
}
