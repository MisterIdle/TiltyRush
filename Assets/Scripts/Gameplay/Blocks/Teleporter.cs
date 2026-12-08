
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Com.IsartDigital.Rush
{
    public class Teleporter : BlockBehavior, IColorable
    {
        [Header("Color")]
        [SerializeField] private EColor blockColor;
        [SerializeField] private MeshRenderer modelRenderer;

        [Header("Beacon")]
        [SerializeField] private Transform beaconTransform;
        [SerializeField] private MeshRenderer beaconRenderer;

        private static Dictionary<EColor, List<Teleporter>> teleporters = new Dictionary<EColor, List<Teleporter>>();

        private Teleporter linkedTeleporter;
        private Vector3 baseVisualScale = Vector3.one;
        private Vector3 baseVisualPos = Vector3.zero;
        private Vector3 baseBeaconPos = Vector3.zero;
        private Vector3 baseBeaconScale = Vector3.one;
        private float beaconPhase;
        private bool isBeaconBouncing;
        private Tween idlePulseTween;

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

        private const int PAIR_COUNT = 2;
        private const int INFINITE_LOOPS = -1;
        private const float IDLE_PULSE_SCALE = 1.05f;
        private const float IDLE_PULSE_DURATION = 0.9f;
        private const float BEACON_SPIN_SPEED = 70f;
        private const float BEACON_FLOAT_SPEED = 2.5f;
        private const float BEACON_FLOAT_AMPLITUDE = 0.04f;
        private const float WARP_IN_STEP1 = 0.1f;
        private const float WARP_IN_STEP2 = 0.1f;
        private const float WARP_OUT_STEP1 = 0.1f;
        private const float WARP_OUT_STEP2 = 0.1f;
        private const float WARP_END_DURATION = 0.15f;
        private const float SWALLOW_WIDE_SCALE = 1.25f;
        private const float SWALLOW_FLAT_SCALE = 0.8f;
        private const float SWALLOW_NARROW_SCALE = 0.9f;
        private const float SWALLOW_TALL_SCALE = 1.15f;
        private const float EJECT_WIDE_SCALE = 1.25f;
        private const float EJECT_TALL_SCALE = 1.2f;
        private const float EJECT_SETTLE_XZ = 0.9f;
        private const float EJECT_SETTLE_Y = 1.05f;
        private const float EJECT_PARTICLE_Y = 0.15f;

        public static void ClearAll()
        {
            teleporters.Clear();
        }

        private void Start()
        {
            baseBeaconPos = beaconTransform.localPosition;
            baseBeaconScale = beaconTransform.localScale;

            baseVisualScale = Visual.transform.localScale;
            baseVisualPos = Visual.transform.localPosition;
            StartIdlePulse();

            UpdateMaterialColor();

            if (BlockState != EBlockState.Preview)
                RegisterTeleporter();
        }

        private void Update()
        {
            if (BlockState == EBlockState.Preview)
                return;

            beaconTransform.Rotate(Vector3.up, BEACON_SPIN_SPEED * Time.deltaTime, Space.Self);
            beaconPhase += Time.deltaTime * BEACON_FLOAT_SPEED;

            if (isBeaconBouncing)
                return;

            Vector3 lPos = beaconTransform.localPosition;
            lPos.y = baseBeaconPos.y + Mathf.Sin(beaconPhase) * BEACON_FLOAT_AMPLITUDE;
            beaconTransform.localPosition = lPos;
        }

        private void OnValidate()
        {
            modelRenderer.ApplyPreviewColor(blockColor);
            beaconRenderer.ApplyPreviewColor(blockColor);
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            UnregisterTeleporter();
        }

        protected override void OnDestroy()
        {
            idlePulseTween?.Kill();
            base.OnDestroy();
            UnregisterTeleporter();
        }

        private void StartIdlePulse()
        {
            if (idlePulseTween != null)
                idlePulseTween.Kill();

            Visual.transform.localScale = baseVisualScale;
            idlePulseTween = Visual.transform.DOScale(baseVisualScale * IDLE_PULSE_SCALE, IDLE_PULSE_DURATION)
                .SetEase(Ease.InOutSine)
                .SetLoops(INFINITE_LOOPS, LoopType.Yoyo)
                .SetUpdate(false)
                .SetLink(Visual);
        }

        private void PlayBeaconBounce(float pDurationScale)
        {
            isBeaconBouncing = true;
            EffectIG.PlayTeleporterBeaconBounce(
                beaconTransform,
                baseBeaconPos,
                baseBeaconScale,
                pDurationScale,
                () => isBeaconBouncing = false);
        }

        public void PlayWarpSwallow(float pDurationScale)
        {
            if (idlePulseTween != null)
                idlePulseTween.Kill();

            Visual.transform.DOKill();
            Visual.transform.localScale = baseVisualScale;
            Visual.transform.localPosition = baseVisualPos;

            SpawnStepParticle(transform.position);
            PlayBeaconBounce(pDurationScale);

            Sequence lSeq = DOTween.Sequence()
                .SetTarget(Visual.transform)
                .SetUpdate(false)
                .SetLink(Visual);

            lSeq.Append(Visual.transform.DOScale(new Vector3(baseVisualScale.x * SWALLOW_WIDE_SCALE, baseVisualScale.y * SWALLOW_FLAT_SCALE, baseVisualScale.z * SWALLOW_WIDE_SCALE), WARP_IN_STEP1 * pDurationScale)
                .SetEase(Ease.OutQuad));

            lSeq.Append(Visual.transform.DOScale(new Vector3(baseVisualScale.x * SWALLOW_NARROW_SCALE, baseVisualScale.y * SWALLOW_TALL_SCALE, baseVisualScale.z * SWALLOW_NARROW_SCALE), WARP_IN_STEP2 * pDurationScale)
                .SetEase(Ease.OutQuad));

            lSeq.Append(Visual.transform.DOScale(baseVisualScale, WARP_END_DURATION * pDurationScale)
                .SetEase(Ease.OutBack));

            lSeq.OnComplete(StartIdlePulse);
        }

        public void PlayWarpEject(float pDurationScale)
        {
            if (idlePulseTween != null)
                idlePulseTween.Kill();

            Visual.transform.DOKill();
            Visual.transform.localScale = baseVisualScale;
            Visual.transform.localPosition = baseVisualPos;

            Vector3 lEjectPos = transform.position + Vector3.up * EJECT_PARTICLE_Y;
            SpawnStepParticle(lEjectPos);
            PlayBeaconBounce(pDurationScale);

            Sequence lSeq = DOTween.Sequence()
                .SetTarget(Visual.transform)
                .SetUpdate(false)
                .SetLink(Visual);

            lSeq.Append(Visual.transform.DOScale(new Vector3(baseVisualScale.x * EJECT_WIDE_SCALE, baseVisualScale.y * EJECT_TALL_SCALE, baseVisualScale.z * EJECT_WIDE_SCALE), WARP_OUT_STEP1 * pDurationScale)
                .SetEase(Ease.OutQuad));

            lSeq.Append(Visual.transform.DOScale(new Vector3(baseVisualScale.x * EJECT_SETTLE_XZ, baseVisualScale.y * EJECT_SETTLE_Y, baseVisualScale.z * EJECT_SETTLE_XZ), WARP_OUT_STEP2 * pDurationScale)
                .SetEase(Ease.InOutQuad));

            lSeq.Append(Visual.transform.DOScale(baseVisualScale, WARP_END_DURATION * pDurationScale)
                .SetEase(Ease.OutBack));

            lSeq.OnComplete(StartIdlePulse);
        }

        private void RegisterTeleporter()
        {
            if (!teleporters.TryGetValue(blockColor, out List<Teleporter> lGroup))
            {
                lGroup = new List<Teleporter>();
                teleporters.Add(blockColor, lGroup);
            }

            lGroup.RemoveAll(pTp => pTp == null);

            if (lGroup.Contains(this))
                return;

            lGroup.Add(this);

            if (lGroup.Count == PAIR_COUNT)
            {
                lGroup[0].linkedTeleporter = lGroup[1];
                lGroup[1].linkedTeleporter = lGroup[0];
            }
        }

        private void UnregisterTeleporter()
        {
            if (!teleporters.TryGetValue(blockColor, out List<Teleporter> lGroup))
                return;

            lGroup.Remove(this);

            if (linkedTeleporter != null)
            {
                linkedTeleporter.linkedTeleporter = null;
                linkedTeleporter = null;
            }

            if (lGroup.Count == 0)
                teleporters.Remove(blockColor);
        }

        public static bool AreAllPairsValid()
        {
            foreach (KeyValuePair<EColor, List<Teleporter>> lPair in teleporters)
            {
                if (lPair.Value.Count == PAIR_COUNT)
                    continue;

                return false;
            }

            return true;
        }

        public override bool DoAction(Block pBlock)
        {
            if (linkedTeleporter == null)
                return false;

            PlayTileStepEffect(pBlock, false);
            AudioManager.Instance?.Play(AudioManager.AudioType.CubeTeleport);

            pBlock.TriggerTeleportTo(this, linkedTeleporter);
            return true;
        }

        public void UpdateMaterialColor()
        {
            ModelRenderer.ApplyPreviewColor(blockColor);
            beaconRenderer.ApplyPreviewColor(blockColor);
        }
    }
}
