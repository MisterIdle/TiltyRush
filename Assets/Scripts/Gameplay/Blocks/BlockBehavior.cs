
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System;
using DG.Tweening;
using UnityEngine;

namespace Com.IsartDigital.Rush
{
    public abstract class BlockBehavior : MonoBehaviour, IInteractable
    {
        public static Action<BlockBehavior, Vector3Int> OnBlockClicked;
        public static Action<BlockBehavior, Vector3Int> OnBlockHovered;
        public static Action OnBlockHoverExited;

        [Header("Config")]
        [SerializeField] private ECategory category;
        [SerializeField] private GameObject visual;

        [Header("Preview")]
        [SerializeField] private float previewAlpha = 0.4f;

        [Header("VFX")]
        [SerializeField] private Particule stepParticle;

        private Vector3 initialVisualScale = Vector3.one;
        private Vector3 initialVisualPos = Vector3.zero;
        private Quaternion initialVisualRot = Quaternion.identity;

        protected enum EBlockState
        {
            Placed,
            Preview
        }

        private bool hasSavedTileVisual;
        private EBlockState blockState = EBlockState.Placed;

        private const float STEP_PARTICLE_Y_OFFSET = 0.42f;

        protected EBlockState BlockState => blockState;
        protected Vector3 InitialVisualScale => initialVisualScale;
        protected Vector3 InitialVisualPos => initialVisualPos;
        protected Quaternion InitialVisualRotation => initialVisualRot;

        public ECategory Category
        {
            get => category;
            protected set => category = value;
        }

        public GameObject Visual
        {
            get => visual;
            set => visual = value;
        }

        public Vector3Int GridPosition
        {
            get => Vector3Int.RoundToInt(transform.position);
            private set => transform.position = value;
        }

        protected virtual void OnEnable()
        {
            if (TickManager.Instance != null)
                TickManager.Instance.OnReset += ResetTileVisual;
        }

        protected virtual void OnDisable()
        {
            if (TickManager.Instance != null)
                TickManager.Instance.OnReset -= ResetTileVisual;
        }

        protected virtual void OnDestroy()
        {
            visual.transform.DOKill();
        }

        public virtual void SetAsPreview()
        {
            blockState = EBlockState.Preview;
            visual.transform.DOKill();
            gameObject.SetCollidersEnabled(false);

            foreach (Renderer lRenderer in GetComponentsInChildren<Renderer>())
            {
                foreach (Material lMat in lRenderer.materials)
                {
                    Color lColor = lMat.color;
                    lColor.a = previewAlpha;
                    lMat.color = lColor;
                }
            }
        }

        public void PlayPlaceEffect()
        {
            if (blockState == EBlockState.Preview)
                return;

            EnsureTileVisualSaved();
            EffectIG.PlayTilePlace(visual.transform, initialVisualScale, initialVisualPos);
            SpawnStepParticle(transform.position + Vector3.down * STEP_PARTICLE_Y_OFFSET);
        }

        public void PlayRemoveEffect(Action pOnComplete)
        {
            if (blockState == EBlockState.Preview)
            {
                pOnComplete?.Invoke();
                return;
            }

            EnsureTileVisualSaved();
            EffectIG.PlayTileRemove(transform, visual.transform, initialVisualScale, initialVisualPos, pOnComplete);
        }

        protected void PlayTileStepEffect(Block pBlock, bool pSpawnParticle = true, bool pPlaySquish = true)
        {
            if (blockState == EBlockState.Preview)
                return;

            if (pPlaySquish)
            {
                EnsureTileVisualSaved();
                EffectIG.PlayTileSquish(visual.transform, initialVisualScale, initialVisualPos, TickManager.DurationScale);
            }

            if (pSpawnParticle)
            {
                Vector3 lSpawnBase = pBlock != null ? pBlock.transform.position : transform.position;
                SpawnStepParticle(lSpawnBase + Vector3.down * STEP_PARTICLE_Y_OFFSET);
            }
            NotifyUnderBrick(pBlock);
        }

        protected void SpawnStepParticle()
        {
            SpawnStepParticle(transform.position + Vector3.down * STEP_PARTICLE_Y_OFFSET);
        }

        protected void SpawnStepParticle(Vector3 pWorldPosition)
        {
            if (stepParticle == null || GameState.BaseState == EGameState.Titlecard)
                return;

            Instantiate(stepParticle, pWorldPosition, Quaternion.identity);
        }

        private void NotifyUnderBrick(Block pBlock)
        {
            if (this is Brick)
                return;

            BlockBehavior lUnderBlock = MapManager.Instance.GetBlockAt(GridPosition + Vector3Int.down);

            if (lUnderBlock is Brick lBrick)
                lBrick.PlayUnderBounce(pBlock);
        }

        protected void EnsureTileVisualSaved()
        {
            if (hasSavedTileVisual)
                return;

            initialVisualScale = visual.transform.localScale;
            initialVisualPos = visual.transform.localPosition;
            initialVisualRot = visual.transform.localRotation;
            hasSavedTileVisual = true;
        }

        protected void ResetTileVisual()
        {
            if (!hasSavedTileVisual || blockState == EBlockState.Preview)
                return;

            visual.transform.DOKill();
            visual.transform.localScale = initialVisualScale;
            visual.transform.localPosition = initialVisualPos;
            visual.transform.localRotation = initialVisualRot;
        }

        public virtual bool DoAction(Block pBlock) => false;

        public Vector3Int GetPlacementDirection(Vector3Int pHitNormal) => Vector3Int.up;
        public Vector3 GetPlacementOffset(Vector3Int pHitNormal) => Vector3.zero;

        public virtual void OnInteract(RaycastHit pHit)
        {
            OnBlockClicked?.Invoke(this, Vector3Int.RoundToInt(pHit.normal));
        }

        public virtual void OnHold(RaycastHit pHit) { }

        public virtual void OnHover(RaycastHit pHit)
        {
            OnBlockHovered?.Invoke(this, Vector3Int.RoundToInt(pHit.normal));
        }

        public virtual void OnHoverExit()
        {
            OnBlockHoverExited?.Invoke();
        }

        public virtual void OnSwipe(Vector2 pDirection) { }
    }
}
