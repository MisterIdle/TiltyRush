
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System;
using DG.Tweening;
using UnityEngine;

namespace Com.IsartDigital.Rush
{
    public class Block : BlockBehavior, IColorable
    {
        public static Action<Block> OnBlockFailed;

        private BrainState brain;
        private MoveState stateMove;
        private WaitState stateWait;
        private FallState stateFall;
        private SlideState stateSlide;
        private LockState stateLock;

        [Header("Animation")]
        [SerializeField] private GameObject model;
        [SerializeField] private MeshRenderer modelRenderer;

        [SerializeField] private float rotationAngle = 90f;
        [SerializeField] private float waveAnimation = 0.2f;
        [SerializeField] private float failHeight = -10f;

        protected Quaternion fromRotation;
        protected Quaternion toRotation;

        protected Vector3Int fromPosition;
        protected Vector3Int toPosition;
        protected Vector3Int facingDirection;
        protected Vector3Int movingDirection;

        private EColor blockColor;

        private RaycastHit currentHit;

        public EColor BlockColor
        {
            get => blockColor;
            set => blockColor = value;
        }

        public MeshRenderer ModelRenderer
        {
            get => modelRenderer;
            set => modelRenderer = value;
        }

        public Vector3Int FacingDirection
        {
            get => facingDirection;
            set => facingDirection = value;
        }

        public Vector3Int MovingDirection
        {
            get => movingDirection;
            set => movingDirection = value;
        }

        private const uint MAX_FACING_TEST = 4;
        private const uint BLOCK_SIZE = 1;

        public void Initialize(EColor pColor)
        {
            BlockColor = pColor;

            StateRegister();
            UpdateMaterialColor();

            FacingDirection = Vector3Int.RoundToInt(transform.forward);
            MovingDirection = FacingDirection;

            toRotation = model.transform.rotation;

            TickManager.Instance.OnTick += TickUpdate;
            TickManager.Instance.OnReset += Despawn;

            TriggerWait();
            UpdatePosition();

            EffectIG.PlaySpawnJump(model.transform, TickManager.DurationScale);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            transform.DOKill();
            model.transform.DOKill();

            if (TickManager.Instance == null)
                return;

            TickManager.Instance.OnTick -= TickUpdate;
            TickManager.Instance.OnReset -= Despawn;
        }

        private void Update() => brain?.Update();

        private void TickUpdate()
        {
            fromPosition = toPosition;
            transform.position = fromPosition;

            brain?.TickUpdate();

            UpdatePosition();
        }

        private void StateRegister()
        {
            brain = new BrainState();

            stateMove = new MoveState(this);
            stateWait = new WaitState(this);
            stateFall = new FallState(this);
            stateSlide = new SlideState(this);
            stateLock = new LockState(this);
        }

        private void UpdatePosition()
        {
            fromPosition = Vector3Int.RoundToInt(transform.position);
            toPosition = fromPosition + MovingDirection;

            fromRotation = toRotation;

            if (MovingDirection == Vector3Int.zero)
                return;

            Vector3 lRotAxis = Vector3.Cross(Vector3.up, FacingDirection);
            toRotation = Quaternion.AngleAxis(rotationAngle, lRotAxis) * fromRotation;
        }

        public void Despawn()
        {
            if (TickManager.Instance != null)
            {
                TickManager.Instance.OnTick -= TickUpdate;
                TickManager.Instance.OnReset -= Despawn;
            }

            gameObject.SetCollidersEnabled(false);

            MovingDirection = Vector3Int.zero;
            brain?.ChangeState(stateLock);
            AudioManager.Instance?.Play(AudioManager.AudioType.CubeDespawn);

            EffectIG.PlayBlockDespawn(transform, model.transform, () => Destroy(gameObject));
        }

        public void Movement()
        {
            transform.position = Vector3.Lerp(fromPosition, toPosition, TickManager.Instance.Ratio);
        }

        public void Rotation()
        {
            model.transform.rotation = Quaternion.Lerp(fromRotation, toRotation, TickManager.Instance.Ratio);
            model.transform.localPosition = new Vector3(0f, waveAnimation * Mathf.Sin(Mathf.PI * TickManager.Instance.Ratio), 0f);
        }

        public void TriggerDirection(Vector3Int pDirection, bool pPlayStepSound = true)
        {
            if (pDirection != FacingDirection)
                EffectIG.PlayDirectionChange(model.transform, TickManager.DurationScale);
            else
                EffectIG.PlayRollStep(model.transform, TickManager.DurationScale);

            if (pPlayStepSound)
                AudioManager.Instance?.Play(AudioManager.AudioType.CubeStep);

            FacingDirection = pDirection;
            MovingDirection = pDirection;

            brain?.ChangeState(stateMove);
        }

        public void TriggerFall()
        {
            if (brain?.currentState != stateFall)
                AudioManager.Instance?.Play(AudioManager.AudioType.CubeFall);

            brain?.ChangeState(stateFall);
        }

        public void TriggerWait(int pTicks = 1)
        {
            stateWait.SetWaitTicks(pTicks);
            brain?.ChangeState(stateWait);
        }

        public void TriggerSlide(Vector3Int pDirection)
        {
            MovingDirection = pDirection;
            brain?.ChangeState(stateSlide);

            EffectIG.PlayConveyorSlide(model.transform, TickManager.DurationScale);
        }

        public void TriggerTeleportTo(Teleporter pSource, Teleporter pDestination)
        {
            Vector3Int lDestPos = Vector3Int.RoundToInt(pDestination.transform.position);
            TriggerTeleportTo(pSource, pDestination, lDestPos);
        }

        private void TriggerTeleportTo(Teleporter pSource, Teleporter pDestination, Vector3Int pPosition)
        {
            transform.DOKill();
            model.transform.DOKill();
            model.transform.localPosition = Vector3.zero;

            Vector3 lSourcePos = pSource.transform.position;

            TriggerWait();
            fromPosition = pPosition;
            toPosition = pPosition;
            transform.position = pPosition;

            float lDurScale = TickManager.DurationScale;
            EffectIG.PlayTeleport(
                transform,
                model.transform,
                lSourcePos,
                lDurScale,
                () => pSource.PlayWarpSwallow(lDurScale),
                () =>
                {
                    AudioManager.Instance?.Play(AudioManager.AudioType.CubeTeleportOut);
                    pDestination.PlayWarpEject(lDurScale);
                });
        }

        public void TriggerSaved(Vector3 pTargetPosition)
        {
            TickManager.Instance.OnTick -= TickUpdate;

            gameObject.SetCollidersEnabled(false);

            MovingDirection = Vector3Int.zero;
            brain?.ChangeState(stateLock);

            EffectIG.PlayTargetEnter(transform, model.transform, pTargetPosition, TickManager.DurationScale, () => Destroy(gameObject));
        }

        public void TriggerLock(bool pPlayFailSound = true)
        {
            if (brain?.currentState == stateLock)
                return;

            if (TickManager.Instance != null)
                TickManager.Instance.OnTick -= TickUpdate;

            gameObject.SetCollidersEnabled(false);

            MovingDirection = Vector3Int.zero;
            
            brain?.ChangeState(stateLock);
            EffectIG.PlayBlockDeath(transform, model.transform);

            if (pPlayFailSound)
                AudioManager.Instance?.Play(AudioManager.AudioType.CubeFail);

            OnBlockFailed?.Invoke(this);
        }

        public bool HasFloor() => Physics.Raycast(fromPosition, Vector3.down, out currentHit, BLOCK_SIZE);
        public bool HasWall(Vector3Int pDirection) => Physics.Raycast(fromPosition, pDirection, BLOCK_SIZE);
        public bool OutOfBounds() => transform.position.y <= failHeight;

        public void CheckEnvironment(bool pSameBlock = false)
        {
            if (CheckFloor(pSameBlock))
                return;

            CheckWalls();
        }

        public void CheckWalls()
        {
            if (!HasWall(FacingDirection))
            {
                TriggerDirection(FacingDirection);
                return;
            }

            int lCount = 0;

            EffectIG.PlayWallBump(model.transform, transform.InverseTransformDirection(FacingDirection), TickManager.DurationScale);
            AudioManager.Instance?.Play(AudioManager.AudioType.CubeWallBump);
            TriggerWait();

            while (HasWall(FacingDirection) && lCount < MAX_FACING_TEST)
            {
                Vector3 lRotation = Quaternion.Euler(0f, rotationAngle, 0f) * FacingDirection;
                FacingDirection = Vector3Int.RoundToInt(lRotation);
                lCount++;

                if (lCount == MAX_FACING_TEST)
                {
                    TriggerLock();
                    return;
                }
            }
        }

        public bool CheckFloor(bool pSameBlock = false)
        {
            if (!HasFloor())
            {
                TriggerFall();
                return true;
            }

            if (MovingDirection == Vector3Int.down)
            {
                AudioManager.Instance?.Play(AudioManager.AudioType.CubeLand);
                TriggerDirection(FacingDirection, false);
            }

            if (pSameBlock)
                return false;

            if (currentHit.collider.TryGetComponent(out BlockBehavior lBlock))
                return lBlock.DoAction(this);

            return false;
        }

        public void UpdateMaterialColor()
        {
            ModelRenderer.ApplyPreviewColor(blockColor);
        }

        private void OnValidate()
        {
            modelRenderer.ApplyPreviewColor(blockColor);
        }

        public void OnTriggerEnter(Collider pOther)
        {
            if (!pOther.TryGetComponent(out Block lOtherBlock))
                return;

            AudioManager.Instance?.Play(AudioManager.AudioType.CubeCollision);
            TriggerLock(false);
            lOtherBlock.TriggerLock(false);
        }
    }
}
