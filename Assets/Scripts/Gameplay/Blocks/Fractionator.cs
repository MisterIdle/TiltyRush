
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using UnityEngine;

namespace Com.IsartDigital.Rush
{
    public class Fractionator : BlockBehavior
    {
        private Vector3 initialForward;

        private float currentAngle = RIGHT_ANGLE;
        private const float RIGHT_ANGLE = 90f;

        public Vector3Int CurrentDirection
        {
            get => Vector3Int.RoundToInt(transform.forward);
        }

        private void Awake()
        {
            initialForward = Vector3.right;
            transform.forward = initialForward;
        }

        private void Start()
        {
            if (TickManager.Instance == null)
                return;

            TickManager.Instance.OnReset -= ResetFractionator;
            TickManager.Instance.OnReset += ResetFractionator;
        }

        protected override void OnEnable()
        {
            base.OnEnable();

            if (TickManager.Instance == null)
                return;

            TickManager.Instance.OnReset -= ResetFractionator;
            TickManager.Instance.OnReset += ResetFractionator;
        }

        protected override void OnDisable()
        {
            base.OnDisable();

            if (TickManager.Instance != null)
                TickManager.Instance.OnReset -= ResetFractionator;
        }

        public void SetDirection(Vector3Int pDirection)
        {
            transform.forward = pDirection;
            initialForward = pDirection;
        }

        private void ResetFractionator()
        {
            currentAngle = RIGHT_ANGLE;
            transform.forward = initialForward;
            ResetTileVisual();
        }

        public override bool DoAction(Block pBlock)
        {
            float lFlipAngle = currentAngle;
            Vector3 lOutputDirection = Quaternion.Euler(0f, lFlipAngle, 0f) * pBlock.FacingDirection;
            currentAngle = -currentAngle;

            PlayTileStepEffect(pBlock, true, false);
            AudioManager.Instance?.Play(AudioManager.AudioType.CubeSplit);

            EnsureTileVisualSaved();
            EffectIG.PlayFractionatorFlip(Visual.transform, InitialVisualScale, InitialVisualRotation, lFlipAngle, TickManager.DurationScale);

            pBlock.TriggerDirection(Vector3Int.RoundToInt(lOutputDirection), false);
            pBlock.CheckEnvironment(true);

            return true;
        }
    }
}
