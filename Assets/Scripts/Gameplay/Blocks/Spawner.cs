
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using DG.Tweening;
using UnityEngine;

namespace Com.IsartDigital.Rush
{
    public class Spawner : BlockBehavior, IColorable, IRotatable, ISpawnable
    {
        [Header("Ticks")]
        [SerializeField] private uint startTick = 0;
        [SerializeField, Min(1)] private uint ticksBetweenSpawn = 2;
        [SerializeField, Range(1, 99)] private uint cubeSpawn = 3;
        [SerializeField] private bool infiniteSpawn = false;

        [Header("Color")]
        [SerializeField] private Block blockPrefab;
        [SerializeField] private MeshRenderer modelRenderer;
        [SerializeField] private EColor blockColor;

        private uint currentTick = 0;
        private uint spawnCount = 0;
        private uint nextSpawnTick;

        private Block previewBlock;

        private const float PREVIEW_SCALE = 0.5f;
        private const int IGNORE_RAYCAST_LAYER = 2;

        private bool hasStarted;

        public Vector3Int CurrentDirection
        {
            get => Vector3Int.RoundToInt(transform.forward);
        }

        public EColor BlockColor
        {
            get => blockColor;
            set => blockColor = value;
        }

        public MeshRenderer ModelRenderer
        {
            get => modelRenderer;
            private set => modelRenderer = value;
        }

        public uint StartTick
        {
            get => startTick;
            set => startTick = value;
        }

        public uint TicksBetweenSpawn
        {
            get => ticksBetweenSpawn;
            set => ticksBetweenSpawn = value;
        }

        public uint CubeSpawn
        {
            get => cubeSpawn;
            set => cubeSpawn = value;
        }

        private void Start()
        {
            hasStarted = true;
            UpdateMaterialColor();
            nextSpawnTick = startTick;

            Subscribe();

            if (TickManager.Instance != null)
                TickManager.Instance.RegisterPreviewCycleEnd(GetLastSpawnTick());

            RefreshPreview();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            Subscribe();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            Unsubscribe();
            HidePreview();
        }

        private void Subscribe()
        {
            if (TickManager.Instance != null)
            {
                TickManager.Instance.OnTick -= TickUpdate;
                TickManager.Instance.OnPreviewTick -= HandlePreviewTick;
                TickManager.Instance.OnReset -= ResetTick;

                TickManager.Instance.OnTick += TickUpdate;
                TickManager.Instance.OnPreviewTick += HandlePreviewTick;
                TickManager.Instance.OnReset += ResetTick;
            }

            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnModeChanged -= RefreshPreview;
                LevelManager.Instance.OnModeChanged += RefreshPreview;
            }
        }

        private void Unsubscribe()
        {
            if (TickManager.Instance != null)
            {
                TickManager.Instance.OnTick -= TickUpdate;
                TickManager.Instance.OnPreviewTick -= HandlePreviewTick;
                TickManager.Instance.OnReset -= ResetTick;
            }

            if (LevelManager.Instance != null)
                LevelManager.Instance.OnModeChanged -= RefreshPreview;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            if (previewBlock != null)
                previewBlock.transform.DOKill();
        }

        private void RefreshPreview()
        {
            if (LevelManager.Instance == null || LevelManager.Instance.CurrentMode != EMode.Reflection)
                HidePreview();
        }

        private void HandlePreviewTick(uint pTick)
        {
            if (!hasStarted || LevelManager.Instance == null || LevelManager.Instance.CurrentMode != EMode.Reflection)
                return;

            if (pTick < startTick)
                return;

            uint lTick = pTick - startTick;
            
            if (lTick % ticksBetweenSpawn != 0)
                return;

            uint lSpawnIndex = lTick / ticksBetweenSpawn;
            if (lSpawnIndex >= cubeSpawn)
                return;

            PlayPreviewStep();
        }

        private uint GetLastSpawnTick()
        {
            if (cubeSpawn == 0)
                return startTick;

            return startTick + (cubeSpawn - 1) * ticksBetweenSpawn;
        }

        private void PlayPreviewStep()
        {
            if (previewBlock == null)
            {
                previewBlock = Instantiate(blockPrefab, transform);
                previewBlock.BlockColor = blockColor;

                previewBlock.transform.localScale = Vector3.one * PREVIEW_SCALE;

                previewBlock.UpdateMaterialColor();
                previewBlock.enabled = false;

                previewBlock.SetAsPreview();
                previewBlock.gameObject.SetLayerRecursive(IGNORE_RAYCAST_LAYER);
            }

            previewBlock.gameObject.SetActive(true);

            float lTickDuration = TickManager.Instance.PreviewTimeBetweenTick;
            float lPreviewDuration = lTickDuration * Mathf.Max(1u, ticksBetweenSpawn);

            EffectIG.PlaySpawnerPreview(previewBlock.transform, lPreviewDuration, () =>
            {
                previewBlock.gameObject.SetActive(false);
            });
        }

        private void HidePreview()
        {
            if (previewBlock == null)
                return;

            previewBlock.transform.DOKill();
            previewBlock.gameObject.SetActive(false);
        }

        private void TickUpdate()
        {
            if (!infiniteSpawn && spawnCount >= cubeSpawn)
                return;

            if (currentTick >= nextSpawnTick)
            {
                SpawnCube();
                nextSpawnTick += ticksBetweenSpawn;
            }

            currentTick++;
        }

        private void ResetTick()
        {
            spawnCount = 0;
            nextSpawnTick = startTick;
            currentTick = 0;
        }

        private void SpawnCube()
        {
            Block lBlock = Instantiate(blockPrefab, transform.position, transform.rotation, transform.parent);
            lBlock.Initialize(blockColor);

            PlayTileStepEffect(lBlock, false);
            AudioManager.Instance?.Play(AudioManager.AudioType.CubeSpawn);

            spawnCount++;
        }

        public void SetDirection(Vector3Int pDirection)
        {
            transform.forward = pDirection;
        }

        private void OnValidate()
        {
            modelRenderer.ApplyPreviewColor(blockColor);
        }

        public void UpdateMaterialColor()
        {
            ModelRenderer.ApplyPreviewColor(blockColor);
        }
    }
}
