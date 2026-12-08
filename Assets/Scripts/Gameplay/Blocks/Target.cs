
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System;
using UnityEngine;

namespace Com.IsartDigital.Rush
{
    public class Target : BlockBehavior, IColorable
    {
        public static Action<Block> OnCubeSaved;

        [Header("Color")]
        [SerializeField] private MeshRenderer modelRenderer;
        [SerializeField] private EColor blockColor;

        private const float BUMP_STRENGTH = 0.42f;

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

        private void Start()
        {
            UpdateMaterialColor();
        }

        private void OnValidate()
        {
            modelRenderer.ApplyPreviewColor(blockColor);
        }

        public override bool DoAction(Block pBlock)
        {
            PlayTileStepEffect(pBlock);

            if (pBlock.BlockColor != blockColor)
                return false;

            if (CameraManager.Instance != null)
                CameraManager.Instance.PlayMicroBump(BUMP_STRENGTH);

            AudioManager.Instance?.Play(AudioManager.AudioType.CubeSaved);

            OnCubeSaved?.Invoke(pBlock);

            pBlock.TriggerSaved(transform.position);
            return true;
        }

        public void UpdateMaterialColor()
        {
            ModelRenderer.ApplyPreviewColor(blockColor);
        }
    }
}
