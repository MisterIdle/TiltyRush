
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
    public static class EffectIG
    {
        private const float PREVIEW_OFFSET_Y = 3f;
        private const float PREVIEW_DURATION = 0.3f;
        private const float PREVIEW_STAGGER = 0.03f;
        private const float PREVIEW_MAX_STAGGER = 0.7f;
        private const int PREVIEW_SOUND_STEPS = 3;
        private const float ROLL_ANGLE = 90f;
        private const float HALF_TURN_ANGLE = 180f;
        private const float BOUNCE_OVERSHOOT = 2f;
        private const float LAND_OVERSHOOT = 2f;
        private const float LAND_DURATION = 0.2f;
        private const float AIR_STRETCH_HOP = 0.1f;
        private const float HALF = 0.5f;

        private const float SPAWN_START_SCALE = 0.85f;
        private const float SPAWN_JUMP_Y = 0.3f;
        private const float SPAWN_REST_Y = 0f;
        private const float SPAWN_UP_DURATION = 0.15f;
        private const float SPAWN_SCALE_DURATION = 0.2f;
        private const float SPAWN_DOWN_DURATION = 0.15f;

        private const float NOTE_DIP_Y = 0.3f;
        private const float NOTE_DIP_DURATION = 0.08f;
        private const float NOTE_DIP_SCALE_XZ = 1.12f;
        private const float NOTE_DIP_SCALE_Y = 0.78f;
        private const float NOTE_UP_Y = 0.15f;
        private const float NOTE_UP_DURATION = 0.1f;
        private const float NOTE_UP_SCALE_XZ = 0.94f;
        private const float NOTE_UP_SCALE_Y = 1.14f;
        private const float NOTE_END_DURATION = 0.2f;

        private const int SHORT_HOP_LIMIT = 3;
        private const float SHORT_HOP_DURATION = 0.16f;
        private const float LONG_HOP_BASE = 0.7f;
        private const float LONG_HOP_MIN = 0.09f;
        private const float LONG_HOP_MAX = 0.15f;
        private const float SHORT_HOP_HEIGHT = 1.15f;
        private const float LONG_HOP_HEIGHT = 0.85f;
        private const float HOP_END_PROGRESS = 1f;

        private const float DESPAWN_LIFT_Y = 0.3f;
        private const float DESPAWN_MOVE_DURATION = 0.2f;
        private const float DESPAWN_SCALE_DURATION = 0.22f;

        private const float ROLL_STEP_DURATION = 0.18f;
        private const float DIRECTION_CHANGE_DURATION = 0.2f;
        private const int PUNCH_VIBRATO = 2;
        private const float PUNCH_ELASTICITY = 0.5f;

        private const float CONVEYOR_DIP_Y = -0.04f;
        private const float CONVEYOR_REST_Y = 0f;
        private const float CONVEYOR_MOVE_DURATION = 0.14f;
        private const float CONVEYOR_HOLD_INTERVAL = 0.22f;

        private const float WALL_BUMP_DISTANCE = 0.12f;
        private const float WALL_BUMP_DURATION = 0.22f;

        private const float TP_UP_Y = 0.22f;
        private const float TP_UP_DURATION = 0.07f;
        private const float TP_BEACON_Y = 0.08f;
        private const float TP_ENTER_DURATION = 0.13f;
        private const float TP_INSIDE_SCALE = 0.32f;
        private const float TP_HOLD_DIP_Y = 0.04f;
        private const float TP_HOLD_SQUASH_DURATION = 0.08f;
        private const float TP_HOLD_POP_Y = 0.08f;
        private const float TP_HOLD_BOUNCE_DURATION = 0.10f;
        private const float TP_VANISH_DURATION = 0.07f;
        private const float TP_OUT_PEAK_Y = 0.34f;
        private const float TP_OUT_DURATION = 0.17f;
        private const float TP_SETTLE_DURATION = 0.10f;

        private const float BEACON_SQUASH_Y = 0.06f;
        private const float BEACON_SQUASH_DURATION = 0.08f;
        private const float BEACON_POP_Y = 0.14f;
        private const float BEACON_POP_DURATION = 0.10f;
        private const float BEACON_SETTLE_DURATION = 0.14f;
        private const float BEACON_SQUASH_XZ = 1.28f;
        private const float BEACON_SQUASH_SCALE_Y = 0.72f;
        private const float BEACON_POP_XZ = 0.86f;
        private const float BEACON_POP_SCALE_Y = 1.24f;

        private const float ENTER_CROUCH_DURATION = 0.08f;
        private const float ENTER_JUMP_OFFSET_Y = 0.25f;
        private const float ENTER_JUMP_POWER = 3.2f;
        private const int ENTER_JUMP_COUNT = 1;
        private const float ENTER_JUMP_DURATION = 0.35f;
        private const float ENTER_STRETCH_DURATION = 0.15f;
        private const float ENTER_DIVE_Y = -0.5f;
        private const float ENTER_DIVE_DURATION = 0.12f;

        private const float FLIP_SCALE_X = 1.2f;
        private const float FLIP_SCALE_Y = 0.85f;
        private const float FLIP_SCALE_Z = 1.2f;
        private const float FLIP_POP_DURATION = 0.08f;
        private const float FLIP_SETTLE_DURATION = 0.12f;
        private const float FLIP_ROT_DURATION = 0.16f;
        private const float TARGET_ENTER_MOVE_DUR = 0.15f;
        private const float TARGET_ENTER_POP_Y = 0.35f;
        private const float TARGET_ENTER_POP_SCALE = 1.15f;
        private const float TARGET_ENTER_POP_DUR = 0.1f;
        private const float TARGET_ENTER_DIVE_Y = -0.3f;
        private const float TARGET_ENTER_DIVE_DUR = 0.2f;

        private const float TILE_PLACE_LIFT_Y = 0.35f;
        private const float TILE_PLACE_START_SCALE = 0.7f;
        private const float TILE_PLACE_MOVE_DURATION = 0.14f;
        private const float TILE_PLACE_SCALE_DURATION = 0.22f;
        private const float TILE_REMOVE_LIFT_Y = 0.45f;
        private const float TILE_REMOVE_DURATION = 0.22f;
        private const float TILE_SQUISH_DEPTH = 0.08f;
        private const float TILE_SQUISH_DURATION = 0.2f;
        private const int TILE_SQUISH_VIBRATO = 2;
        private const float TILE_SQUISH_ELASTICITY = 0.4f;

        private const float SPAWNER_PREVIEW_DURATION_RATIO = 0.85f;
        private const float DEATH_SHAKE_DURATION = 0.22f;
        private const float DEATH_SHAKE_STRENGTH = 0.14f;
        private const int DEATH_SHAKE_VIBRATO = 12;

        private const float BOING_STEP1_Y = -0.36f;
        private const float BOING_STEP1_DURATION = 0.11f;
        private const float BOING_STEP2_Y = 0.34f;
        private const float BOING_STEP2_DURATION = 0.14f;
        private const float BOING_STEP3_Y = -0.12f;
        private const float BOING_STEP3_DURATION = 0.11f;
        private const float BOING_REST_Y = 0f;
        private const float BOING_SETTLE_DURATION = 0.16f;

        private static Vector3 HOP_LAND_SCALE = new Vector3(1.14f, 0.84f, 1.14f);
        private static Vector3 HOP_FINAL_LAND_SCALE = new Vector3(1.16f, 0.82f, 1.16f);
        private static Vector3 ROLL_STEP_PUNCH = new Vector3(0.05f, -0.06f, 0.05f);
        private static Vector3 DIRECTION_CHANGE_PUNCH = new Vector3(0.1f, -0.1f, 0.1f);
        private static Vector3 TP_UP_SCALE = new Vector3(0.86f, 1.16f, 0.86f);
        private static Vector3 TP_HOLD_SQUASH_SCALE = new Vector3(0.38f, 0.24f, 0.38f);
        private static Vector3 TP_HOLD_POP_SCALE = new Vector3(0.28f, 0.4f, 0.28f);
        private static Vector3 TP_OUT_SCALE = new Vector3(0.84f, 1.22f, 0.84f);
        private static Vector3 TP_SETTLE_SCALE = new Vector3(1.12f, 0.88f, 1.12f);
        private static Vector3 BOING_STEP1_SCALE = new Vector3(1.18f, 0.72f, 1.18f);
        private static Vector3 BOING_STEP2_SCALE = new Vector3(0.88f, 1.22f, 0.88f);
        private static Vector3 BOING_STEP3_SCALE = new Vector3(1.09f, 0.90f, 1.09f);
        private static Vector3 ENTER_CROUCH_SCALE = new Vector3(1.20f, 0.76f, 1.20f);
        private static Vector3 ENTER_STRETCH_SCALE = new Vector3(0.86f, 1.18f, 0.86f);

        public static void PlayFractionatorFlip(
            Transform pVisual,
            Vector3 pBaseScale,
            Quaternion pBaseRotation,
            float pStepAngle,
            float pDurationScale,
            Action pOnComplete = null)
        {
            if (pVisual == null)
            {
                pOnComplete?.Invoke();
                return;
            }

            pVisual.DOKill();
            pVisual.localScale = pBaseScale;
            Quaternion lFlipRot = Quaternion.AngleAxis(pStepAngle, Vector3.up) * pBaseRotation;

            Sequence lSeq = DOTween.Sequence()
                .SetTarget(pVisual)
                .SetUpdate(false)
                .SetLink(pVisual.gameObject);

            lSeq.Append(pVisual.DOLocalRotateQuaternion(lFlipRot, FLIP_ROT_DURATION * pDurationScale)
                .SetEase(Ease.OutBack));

            lSeq.Join(pVisual.DOScale(
                new Vector3(pBaseScale.x * FLIP_SCALE_X, pBaseScale.y * FLIP_SCALE_Y, pBaseScale.z * FLIP_SCALE_Z),
                FLIP_POP_DURATION * pDurationScale)
                .SetEase(Ease.OutQuad));

            lSeq.Append(pVisual.DOScale(pBaseScale, FLIP_SETTLE_DURATION * pDurationScale)
                .SetEase(Ease.OutBack));

            lSeq.OnComplete(() => pOnComplete?.Invoke());
        }

        public static void PlaySpawnJump(Transform pVisual, float pDurationScale)
        {
            pVisual.DOKill();
            pVisual.localPosition = Vector3.zero;
            pVisual.localScale = Vector3.one * SPAWN_START_SCALE;

            Sequence lSeq = DOTween.Sequence()
                .SetTarget(pVisual)
                .SetUpdate(false)
                .SetLink(pVisual.gameObject);

            lSeq.Append(pVisual.DOLocalMoveY(SPAWN_JUMP_Y, SPAWN_UP_DURATION * pDurationScale)
                .SetEase(Ease.OutQuad));

            lSeq.Join(pVisual.DOScale(Vector3.one, SPAWN_SCALE_DURATION * pDurationScale)
                .SetEase(Ease.OutBack));

            lSeq.Append(pVisual.DOLocalMoveY(SPAWN_REST_Y, SPAWN_DOWN_DURATION * pDurationScale)
                .SetEase(Ease.InQuad));
        }

        public static void PlayNoteBlockBounce(Transform pPlatform, Vector3 pBasePos, Vector3 pBaseScale)
        {
            if (pPlatform == null)
                return;

            pPlatform.DOKill();
            pPlatform.localPosition = pBasePos;
            pPlatform.localScale = pBaseScale;

            Sequence lSeq = DOTween.Sequence()
                .SetTarget(pPlatform)
                .SetUpdate(true)
                .SetLink(pPlatform.gameObject);

            lSeq.Append(pPlatform.DOLocalMoveY(pBasePos.y - NOTE_DIP_Y, NOTE_DIP_DURATION)
                .SetEase(Ease.OutQuad));

            lSeq.Join(pPlatform.DOScale(new Vector3(pBaseScale.x * NOTE_DIP_SCALE_XZ, pBaseScale.y * NOTE_DIP_SCALE_Y, pBaseScale.z * NOTE_DIP_SCALE_XZ), NOTE_DIP_DURATION)
                .SetEase(Ease.OutQuad));

            lSeq.Append(pPlatform.DOLocalMoveY(pBasePos.y + NOTE_UP_Y, NOTE_UP_DURATION)
                .SetEase(Ease.OutQuad));

            lSeq.Join(pPlatform.DOScale(new Vector3(pBaseScale.x * NOTE_UP_SCALE_XZ, pBaseScale.y * NOTE_UP_SCALE_Y, pBaseScale.z * NOTE_UP_SCALE_XZ), NOTE_UP_DURATION)
                .SetEase(Ease.OutQuad));

            lSeq.Append(pPlatform.DOLocalMoveY(pBasePos.y, NOTE_END_DURATION)
                .SetEase(Ease.OutBack, BOUNCE_OVERSHOOT));

            lSeq.Join(pPlatform.DOScale(pBaseScale, NOTE_END_DURATION)
                .SetEase(Ease.OutBack, BOUNCE_OVERSHOOT));
        }

        public static void PlaySelectorPlatformHopRoll(
            Transform pRoot,
            Transform pVisual,
            List<Vector3> pWaypoints,
            Action<int> pOnWaypointLanded = null)
        {
            if (pRoot == null || pVisual == null || pWaypoints == null || pWaypoints.Count == 0)
                return;

            pRoot.DOKill();
            pVisual.DOKill();
            pVisual.localPosition = Vector3.zero;
            pVisual.localScale = Vector3.one;
            pVisual.localRotation = Quaternion.identity;

            int lHopCount = pWaypoints.Count;
            float lHopDuration = lHopCount <= SHORT_HOP_LIMIT
                ? SHORT_HOP_DURATION
                : Mathf.Clamp(LONG_HOP_BASE / lHopCount, LONG_HOP_MIN, LONG_HOP_MAX);
            float lHopHeight = lHopCount <= SHORT_HOP_LIMIT ? SHORT_HOP_HEIGHT : LONG_HOP_HEIGHT;

            Sequence lSeq = DOTween.Sequence()
                .SetTarget(pRoot)
                .SetUpdate(true)
                .SetLink(pRoot.gameObject);

            Vector3 lPrevPos = pRoot.position;
            Quaternion lCurrentRot = Quaternion.identity;

            for (int lI = 0; lI < lHopCount; lI++)
            {
                int lIdx = lI;
                Vector3 lFrom = lPrevPos;
                Vector3 lTo = pWaypoints[lI];
                lPrevPos = lTo;

                Vector3 lDelta = lTo - lFrom;
                Vector3 lHoriz = new Vector3(lDelta.x, 0f, lDelta.z).normalized;
                if (lHoriz == Vector3.zero)
                    lHoriz = Vector3.right;

                Vector3 lRollAxis = Vector3.Cross(Vector3.up, lHoriz);
                Quaternion lRotFrom = lCurrentRot;
                Quaternion lRotTo = Quaternion.AngleAxis(ROLL_ANGLE, lRollAxis) * lRotFrom;
                lCurrentRot = lRotTo;

                float lProgress = 0f;
                Tween lHopTween = DOTween.To(() => lProgress, pT =>
                {
                    lProgress = pT;
                    Vector3 lPos = Vector3.Lerp(lFrom, lTo, pT);
                    lPos.y += lHopHeight * Mathf.Sin(Mathf.PI * pT);
                    pRoot.position = lPos;

                    pVisual.localRotation = Quaternion.Slerp(lRotFrom, lRotTo, pT);

                    float lAirStretch = Mathf.Sin(Mathf.PI * pT) * AIR_STRETCH_HOP;
                    pVisual.localScale = new Vector3(1f - lAirStretch * HALF, 1f + lAirStretch, 1f - lAirStretch * HALF);
                }, HOP_END_PROGRESS, lHopDuration)
                    .SetEase(Ease.InOutSine);

                lSeq.Append(lHopTween);
                lSeq.AppendCallback(() =>
                {
                    pRoot.position = lTo;
                    pVisual.localRotation = lRotTo;
                    pVisual.localScale = HOP_LAND_SCALE;
                    pOnWaypointLanded?.Invoke(lIdx);
                });
            }

            lSeq.OnComplete(() =>
            {
                pRoot.position = pWaypoints[lHopCount - 1];
                pVisual.localPosition = Vector3.zero;
                pVisual.localRotation = Quaternion.identity;
                pVisual.localScale = HOP_FINAL_LAND_SCALE;

                pVisual.DOScale(Vector3.one, LAND_DURATION)
                    .SetEase(Ease.OutBack, LAND_OVERSHOOT)
                    .SetUpdate(true)
                    .SetTarget(pVisual)
                    .SetLink(pVisual.gameObject);
            });
        }

        public static void PlayBlockDespawn(Transform pRoot, Transform pVisual, Action pOnComplete)
        {
            pVisual.DOKill();

            Sequence lSeq = DOTween.Sequence()
                .SetTarget(pVisual)
                .SetUpdate(false)
                .SetLink(pRoot.gameObject);

            lSeq.Append(pVisual.DOLocalMoveY(DESPAWN_LIFT_Y, DESPAWN_MOVE_DURATION)
                .SetEase(Ease.OutQuad));

            lSeq.Join(pVisual.DOScale(Vector3.zero, DESPAWN_SCALE_DURATION)
                .SetEase(Ease.InBack));

            lSeq.OnComplete(() => pOnComplete?.Invoke());
        }

        public static void PlayRollStep(Transform pVisual, float pDurationScale)
        {
            pVisual.DOKill();
            pVisual.localScale = Vector3.one;

            pVisual.DOPunchScale(ROLL_STEP_PUNCH, ROLL_STEP_DURATION * pDurationScale, PUNCH_VIBRATO, PUNCH_ELASTICITY)
                .SetUpdate(false)
                .SetTarget(pVisual)
                .SetLink(pVisual.gameObject);
        }

        public static void PlayDirectionChange(Transform pVisual, float pDurationScale)
        {
            pVisual.DOKill();
            pVisual.localScale = Vector3.one;

            pVisual.DOPunchScale(DIRECTION_CHANGE_PUNCH, DIRECTION_CHANGE_DURATION * pDurationScale, PUNCH_VIBRATO, PUNCH_ELASTICITY)
                .SetUpdate(false)
                .SetTarget(pVisual)
                .SetLink(pVisual.gameObject);
        }

        public static void PlayConveyorSlide(Transform pVisual, float pDurationScale)
        {
            pVisual.DOKill();
            pVisual.localPosition = Vector3.zero;
            pVisual.localScale = Vector3.one;

            Sequence lSeq = DOTween.Sequence()
                .SetTarget(pVisual)
                .SetUpdate(false)
                .SetLink(pVisual.gameObject);

            lSeq.Append(pVisual.DOLocalMoveY(CONVEYOR_DIP_Y, CONVEYOR_MOVE_DURATION * pDurationScale)
                .SetEase(Ease.OutQuad));

            lSeq.AppendInterval(CONVEYOR_HOLD_INTERVAL * pDurationScale);

            lSeq.Append(pVisual.DOLocalMoveY(CONVEYOR_REST_Y, CONVEYOR_MOVE_DURATION * pDurationScale)
                .SetEase(Ease.OutQuad));
        }

        public static void PlayWallBump(Transform pVisual, Vector3 pLocalWallDirection, float pDurationScale)
        {
            pVisual.DOKill();
            pVisual.localPosition = Vector3.zero;
            pVisual.localScale = Vector3.one;

            pVisual.DOPunchPosition(pLocalWallDirection * WALL_BUMP_DISTANCE, WALL_BUMP_DURATION * pDurationScale, PUNCH_VIBRATO, PUNCH_ELASTICITY)
                .SetUpdate(false)
                .SetTarget(pVisual)
                .SetLink(pVisual.gameObject);
        }

        public static void PlayTeleport(Transform pRoot, Transform pVisual, Vector3 pSourcePos, float pDurationScale, Action pOnSwallow = null, Action pOnEject = null)
        {
            pVisual.DOKill();

            Vector3 lSourceLocal = pRoot.InverseTransformPoint(pSourcePos);
            Vector3 lBeaconLocal = lSourceLocal + Vector3.up * TP_BEACON_Y;
            pVisual.localPosition = lSourceLocal;
            pVisual.localScale = Vector3.one;

            Sequence lSeq = DOTween.Sequence()
                .SetTarget(pVisual)
                .SetUpdate(false)
                .SetLink(pRoot.gameObject);

            lSeq.Append(pVisual.DOLocalMove(lSourceLocal + Vector3.up * TP_UP_Y, TP_UP_DURATION * pDurationScale)
                .SetEase(Ease.OutQuad));

            lSeq.Join(pVisual.DOScale(TP_UP_SCALE, TP_UP_DURATION * pDurationScale)
                .SetEase(Ease.OutQuad));

            lSeq.Append(pVisual.DOLocalMove(lBeaconLocal, TP_ENTER_DURATION * pDurationScale)
                .SetEase(Ease.InOutQuad));

            lSeq.Join(pVisual.DOScale(Vector3.one * TP_INSIDE_SCALE, TP_ENTER_DURATION * pDurationScale)
                .SetEase(Ease.InOutQuad));

            lSeq.Join(pVisual.DOLocalRotate(Vector3.up * HALF_TURN_ANGLE, TP_ENTER_DURATION * pDurationScale, RotateMode.LocalAxisAdd)
                .SetEase(Ease.OutQuad));

            lSeq.AppendCallback(() => pOnSwallow?.Invoke());

            lSeq.Append(pVisual.DOLocalMove(lBeaconLocal + Vector3.down * TP_HOLD_DIP_Y, TP_HOLD_SQUASH_DURATION * pDurationScale)
                .SetEase(Ease.OutQuad));

            lSeq.Join(pVisual.DOScale(TP_HOLD_SQUASH_SCALE, TP_HOLD_SQUASH_DURATION * pDurationScale)
                .SetEase(Ease.OutQuad));

            lSeq.Append(pVisual.DOLocalMove(lBeaconLocal + Vector3.up * TP_HOLD_POP_Y, TP_HOLD_BOUNCE_DURATION * pDurationScale)
                .SetEase(Ease.OutQuad));

            lSeq.Join(pVisual.DOScale(TP_HOLD_POP_SCALE, TP_HOLD_BOUNCE_DURATION * pDurationScale)
                .SetEase(Ease.OutQuad));

            lSeq.Join(pVisual.DOLocalRotate(Vector3.up * HALF_TURN_ANGLE, TP_HOLD_BOUNCE_DURATION * pDurationScale, RotateMode.LocalAxisAdd)
                .SetEase(Ease.InOutQuad));

            lSeq.Append(pVisual.DOScale(Vector3.zero, TP_VANISH_DURATION * pDurationScale)
                .SetEase(Ease.InBack));

            lSeq.AppendCallback(() =>
            {
                pVisual.localPosition = Vector3.up * TP_BEACON_Y;
                pVisual.localScale = Vector3.one * TP_INSIDE_SCALE;
                pOnEject?.Invoke();
            });

            lSeq.Append(pVisual.DOLocalMove(Vector3.up * TP_OUT_PEAK_Y, TP_OUT_DURATION * pDurationScale)
                .SetEase(Ease.OutBack));

            lSeq.Join(pVisual.DOScale(TP_OUT_SCALE, TP_OUT_DURATION * pDurationScale)
                .SetEase(Ease.OutQuad));

            lSeq.Append(pVisual.DOLocalMove(Vector3.zero, TP_SETTLE_DURATION * pDurationScale)
                .SetEase(Ease.InQuad));

            lSeq.Join(pVisual.DOScale(TP_SETTLE_SCALE, TP_SETTLE_DURATION * pDurationScale)
                .SetEase(Ease.OutQuad));

            lSeq.Append(pVisual.DOScale(Vector3.one, TP_SETTLE_DURATION * pDurationScale)
                .SetEase(Ease.OutBack));
        }

        public static void PlayTeleporterBeaconBounce(
            Transform pBeacon,
            Vector3 pBasePos,
            Vector3 pBaseScale,
            float pDurationScale,
            Action pOnComplete = null)
        {
            if (pBeacon == null)
            {
                pOnComplete?.Invoke();
                return;
            }

            pBeacon.DOKill();
            pBeacon.localPosition = pBasePos;
            pBeacon.localScale = pBaseScale;

            Sequence lSeq = DOTween.Sequence()
                .SetTarget(pBeacon)
                .SetUpdate(false)
                .SetLink(pBeacon.gameObject);

            lSeq.Append(pBeacon.DOLocalMoveY(pBasePos.y - BEACON_SQUASH_Y, BEACON_SQUASH_DURATION * pDurationScale)
                .SetEase(Ease.OutQuad));

            lSeq.Join(pBeacon.DOScale(
                new Vector3(pBaseScale.x * BEACON_SQUASH_XZ, pBaseScale.y * BEACON_SQUASH_SCALE_Y, pBaseScale.z * BEACON_SQUASH_XZ),
                BEACON_SQUASH_DURATION * pDurationScale)
                .SetEase(Ease.OutQuad));

            lSeq.Append(pBeacon.DOLocalMoveY(pBasePos.y + BEACON_POP_Y, BEACON_POP_DURATION * pDurationScale)
                .SetEase(Ease.OutQuad));

            lSeq.Join(pBeacon.DOScale(
                new Vector3(pBaseScale.x * BEACON_POP_XZ, pBaseScale.y * BEACON_POP_SCALE_Y, pBaseScale.z * BEACON_POP_XZ),
                BEACON_POP_DURATION * pDurationScale)
                .SetEase(Ease.OutQuad));

            lSeq.Append(pBeacon.DOLocalMoveY(pBasePos.y, BEACON_SETTLE_DURATION * pDurationScale)
                .SetEase(Ease.OutBack, BOUNCE_OVERSHOOT));

            lSeq.Join(pBeacon.DOScale(pBaseScale, BEACON_SETTLE_DURATION * pDurationScale)
                .SetEase(Ease.OutBack, BOUNCE_OVERSHOOT));

            lSeq.OnComplete(() => pOnComplete?.Invoke());
        }

        public static void PlayTargetEnter(Transform pRoot, Transform pVisual, Vector3 pTargetPosition, float pDurationScale, Action pOnComplete)
        {
            pVisual.DOKill();
            pRoot.DOKill();

            Sequence lSeq = DOTween.Sequence()
                .SetTarget(pVisual)
                .SetUpdate(false)
                .SetLink(pRoot.gameObject);

            lSeq.Append(pRoot.DOMove(pTargetPosition, TARGET_ENTER_MOVE_DUR * pDurationScale)
                .SetEase(Ease.OutQuad));

            lSeq.Append(pVisual.DOLocalMoveY(TARGET_ENTER_POP_Y, TARGET_ENTER_POP_DUR * pDurationScale)
                .SetEase(Ease.OutQuad));

            lSeq.Join(pVisual.DOScale(Vector3.one * TARGET_ENTER_POP_SCALE, TARGET_ENTER_POP_DUR * pDurationScale)
                .SetEase(Ease.OutBack));

            lSeq.Join(pVisual.DOLocalRotate(Vector3.up * HALF_TURN_ANGLE, TARGET_ENTER_POP_DUR * pDurationScale, RotateMode.LocalAxisAdd)
                .SetEase(Ease.OutQuad));

            lSeq.Append(pVisual.DOLocalMoveY(TARGET_ENTER_DIVE_Y, TARGET_ENTER_DIVE_DUR * pDurationScale)
                .SetEase(Ease.InBack));

            lSeq.Join(pVisual.DOScale(Vector3.zero, TARGET_ENTER_DIVE_DUR * pDurationScale)
                .SetEase(Ease.InBack));

            lSeq.OnComplete(() => pOnComplete?.Invoke());
        }

        public static void PlayTilePlace(Transform pVisual, Vector3 pBaseScale, Vector3 pBasePosition, Action pOnComplete = null)
        {
            pVisual.DOKill();
            pVisual.localPosition = pBasePosition + Vector3.up * TILE_PLACE_LIFT_Y;
            pVisual.localScale = pBaseScale * TILE_PLACE_START_SCALE;

            Sequence lSeq = DOTween.Sequence()
                .SetTarget(pVisual)
                .SetUpdate(false)
                .SetLink(pVisual.gameObject);

            lSeq.Append(pVisual.DOLocalMove(pBasePosition, TILE_PLACE_MOVE_DURATION)
                .SetEase(Ease.OutQuad));

            lSeq.Join(pVisual.DOScale(pBaseScale, TILE_PLACE_SCALE_DURATION)
                .SetEase(Ease.OutBack));

            lSeq.OnComplete(() => pOnComplete?.Invoke());
        }

        public static void PlayTileRemove(Transform pRoot, Transform pVisual, Vector3 pBaseScale, Vector3 pBasePosition, Action pOnComplete)
        {
            pVisual.DOKill();

            Sequence lSeq = DOTween.Sequence()
                .SetTarget(pVisual)
                .SetUpdate(false)
                .SetLink(pRoot.gameObject);

            lSeq.Append(pVisual.DOLocalMoveY(pBasePosition.y + TILE_REMOVE_LIFT_Y, TILE_REMOVE_DURATION)
                .SetEase(Ease.InQuad));

            lSeq.Join(pVisual.DOScale(Vector3.zero, TILE_REMOVE_DURATION)
                .SetEase(Ease.InBack));

            lSeq.OnComplete(() => pOnComplete?.Invoke());
        }

        public static void PlayTileSquish(Transform pVisual, Vector3 pBaseScale, Vector3 pBasePosition, float pDurationScale, Action pOnComplete = null)
        {
            pVisual.DOKill();
            pVisual.localScale = pBaseScale;
            pVisual.localPosition = pBasePosition;

            pVisual.DOPunchPosition(Vector3.down * TILE_SQUISH_DEPTH, TILE_SQUISH_DURATION * pDurationScale, TILE_SQUISH_VIBRATO, TILE_SQUISH_ELASTICITY)
                .SetUpdate(false)
                .SetTarget(pVisual)
                .SetLink(pVisual.gameObject)
                .OnComplete(() => pOnComplete?.Invoke());
        }

        public static void PlaySpawnerPreview(Transform pPreview, float pTickDuration, Action pOnComplete = null)
        {
            pPreview.DOKill();
            pPreview.localPosition = Vector3.zero;
            pPreview.localRotation = Quaternion.identity;

            float lDuration = pTickDuration * SPAWNER_PREVIEW_DURATION_RATIO;

            Sequence lSeq = DOTween.Sequence()
                .SetTarget(pPreview)
                .SetUpdate(false)
                .SetLink(pPreview.gameObject);

            lSeq.Append(pPreview.DOLocalMove(Vector3.forward, lDuration)
                .SetEase(Ease.InOutSine));

            lSeq.Join(pPreview.DOLocalRotate(Vector3.right * ROLL_ANGLE, lDuration, RotateMode.FastBeyond360)
                .SetEase(Ease.InOutSine));

            lSeq.OnComplete(() => pOnComplete?.Invoke());
        }

        public static void PlayBlockDeath(Transform pRoot, Transform pVisual)
        {
            pRoot.DOKill();
            pVisual.DOKill();

            pVisual.DOShakePosition(DEATH_SHAKE_DURATION, DEATH_SHAKE_STRENGTH, DEATH_SHAKE_VIBRATO)
                .SetUpdate(false)
                .SetTarget(pVisual)
                .SetLink(pRoot.gameObject);
        }

        public static Tween PlayPreviewArrive(Transform pContainer)
        {
            if (pContainer == null || pContainer.childCount == 0)
                return null;

            pContainer.DOKill();

            int lCount = pContainer.childCount;
            float lStagger = Mathf.Min(PREVIEW_STAGGER, PREVIEW_MAX_STAGGER / lCount);
            float lCascadeDuration = Mathf.Max(PREVIEW_DURATION, (lCount - 1) * lStagger + PREVIEW_DURATION * HALF);
            AudioManager.Instance?.PlayBuildCascade(true, PREVIEW_SOUND_STEPS, lCascadeDuration);

            Sequence lSeq = DOTween.Sequence()
                .SetTarget(pContainer)
                .SetUpdate(true)
                .SetLink(pContainer.gameObject);

            for (int lI = 0; lI < lCount; lI++)
            {
                Transform lTile = pContainer.GetChild(lI);
                Vector3 lTargetScale = lTile.localScale;

                float lTargetY = lTile.localPosition.y;
                float lDelay = lI * lStagger;

                lTile.localPosition += Vector3.up * PREVIEW_OFFSET_Y;
                lTile.localScale = Vector3.zero;

                lSeq.Insert(lDelay, lTile.DOLocalMoveY(lTargetY, PREVIEW_DURATION)
                    .SetEase(Ease.OutQuad));

                lSeq.Insert(lDelay, lTile.DOScale(lTargetScale, PREVIEW_DURATION)
                    .SetEase(Ease.OutBack));
            }

            return lSeq;
        }

        public static Tween PlayPreviewEnterBoing(Transform pContainer, Action pOnComplete)
        {
            if (pContainer == null)
            {
                pOnComplete?.Invoke();
                return null;
            }

            pContainer.DOKill();
            pContainer.localScale = Vector3.one;
            pContainer.localPosition = Vector3.zero;
            AudioManager.Instance?.Play(AudioManager.AudioType.LevelBoing);

            Sequence lSeq = DOTween.Sequence()
                .SetTarget(pContainer)
                .SetUpdate(true)
                .SetLink(pContainer.gameObject);

            lSeq.Append(pContainer.DOScale(BOING_STEP1_SCALE, BOING_STEP1_DURATION)
                .SetEase(Ease.OutQuad));

            lSeq.Join(pContainer.DOLocalMoveY(BOING_STEP1_Y, BOING_STEP1_DURATION)
                .SetEase(Ease.OutQuad));

            lSeq.Append(pContainer.DOScale(BOING_STEP2_SCALE, BOING_STEP2_DURATION)
                .SetEase(Ease.OutQuad));

            lSeq.Join(pContainer.DOLocalMoveY(BOING_STEP2_Y, BOING_STEP2_DURATION)
                .SetEase(Ease.OutQuad));

            lSeq.Append(pContainer.DOScale(BOING_STEP3_SCALE, BOING_STEP3_DURATION)
                .SetEase(Ease.InOutQuad));

            lSeq.Join(pContainer.DOLocalMoveY(BOING_STEP3_Y, BOING_STEP3_DURATION)
                .SetEase(Ease.InOutQuad));

            lSeq.Append(pContainer.DOScale(Vector3.one, BOING_SETTLE_DURATION)
                .SetEase(Ease.OutBack, BOUNCE_OVERSHOOT));

            lSeq.Join(pContainer.DOLocalMoveY(BOING_REST_Y, BOING_SETTLE_DURATION)
                .SetEase(Ease.OutQuad));

            lSeq.OnComplete(() => pOnComplete?.Invoke());
            return lSeq;
        }

        public static void PlaySelectorEnterLevel(Transform pRoot, Transform pVisual, Vector3 pLevelCenter, Action pOnImpact = null)
        {
            if (pRoot == null || pVisual == null)
            {
                pOnImpact?.Invoke();
                return;
            }

            pRoot.DOKill();
            pVisual.DOKill();
            pVisual.localPosition = Vector3.zero;
            pVisual.localScale = Vector3.one;
            pVisual.localRotation = Quaternion.identity;

            Sequence lSeq = DOTween.Sequence()
                .SetTarget(pRoot)
                .SetUpdate(true)
                .SetLink(pRoot.gameObject);

            lSeq.Append(pVisual.DOScale(ENTER_CROUCH_SCALE, ENTER_CROUCH_DURATION)
                .SetEase(Ease.OutQuad));

            lSeq.Append(pRoot.DOJump(pLevelCenter + Vector3.up * ENTER_JUMP_OFFSET_Y, ENTER_JUMP_POWER, ENTER_JUMP_COUNT, ENTER_JUMP_DURATION)
                .SetEase(Ease.InOutQuad));

            lSeq.Join(pVisual.DOScale(ENTER_STRETCH_SCALE, ENTER_STRETCH_DURATION)
                .SetEase(Ease.OutQuad));

            lSeq.Join(pVisual.DOLocalRotate(Vector3.left * HALF_TURN_ANGLE, ENTER_JUMP_DURATION, RotateMode.FastBeyond360)
                .SetEase(Ease.InOutSine));

            lSeq.AppendCallback(() => pOnImpact?.Invoke());

            lSeq.Append(pVisual.DOLocalMoveY(ENTER_DIVE_Y, ENTER_DIVE_DURATION)
                .SetEase(Ease.InQuad));

            lSeq.Join(pVisual.DOScale(Vector3.zero, ENTER_DIVE_DURATION)
                .SetEase(Ease.InBack));
        }

        public static Tween PlayPreviewExit(Transform pContainer, Action pOnComplete)
        {
            if (pContainer == null || pContainer.childCount == 0)
            {
                pOnComplete?.Invoke();
                return null;
            }

            List<Transform> lTiles = new List<Transform>();
            for (int lI = pContainer.childCount - 1; lI >= 0; lI--)
            {
                Transform lTile = pContainer.GetChild(lI);
                if (lTile.GetComponentInChildren<Renderer>(true) != null)
                    lTiles.Add(lTile);
            }

            int lCount = lTiles.Count;

            if (lCount == 0)
            {
                pOnComplete?.Invoke();
                return null;
            }

            pContainer.DOKill();

            float lStagger = Mathf.Min(PREVIEW_STAGGER, PREVIEW_MAX_STAGGER / lCount);

            Sequence lSeq = DOTween.Sequence()
                .SetTarget(pContainer)
                .SetUpdate(true)
                .SetLink(pContainer.gameObject);

            for (int lI = 0; lI < lCount; lI++)
            {
                Transform lTile = lTiles[lI];
                float lExitY = lTile.localPosition.y + PREVIEW_OFFSET_Y;
                float lDelay = lI * lStagger;

                lSeq.Insert(lDelay, lTile.DOLocalMoveY(lExitY, PREVIEW_DURATION)
                    .SetEase(Ease.InQuad));

                lSeq.Insert(lDelay, lTile.DOScale(Vector3.zero, PREVIEW_DURATION)
                    .SetEase(Ease.InQuad));
            }

            lSeq.OnComplete(() => pOnComplete?.Invoke());
            return lSeq;
        }
    }
}
