
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System;
using DG.Tweening;
using UnityEngine;

namespace Com.IsartDigital.Rush
{
    [RequireComponent(typeof(BoxCollider))]
    public class LevelNode : MonoBehaviour, IInteractable
    {
        [Header("Preview")]
        [SerializeField] private GameObject cube;
        [SerializeField] private Transform platformTransform;
        [SerializeField] private float previewRotationSpeed = 15f;

        private Transform previewContainer;
        private Transform cubeTransform;
        private MeshRenderer platformRenderer;

        private Vector3 cubeWorldPos;
        private Vector3 platformBaseScale = Vector3.one;
        private Vector3 platformBasePos = Vector3.zero;
        private Color platformDefaultColor = Color.white;

        private LevelSelector selector;

        private enum ENodeState
        {
            Idle,
            Exiting
        }

        private string levelName;

        private ENodeState nodeState = ENodeState.Idle;
        private Tween previewTween;

        private const string PREVIEW_CONTAINER = "Preview";

        private void Update()
        {
            if (nodeState == ENodeState.Exiting || previewContainer == null || !previewContainer.gameObject.activeSelf)
                return;

            previewContainer.Rotate(Vector3.up, previewRotationSpeed * Time.deltaTime);
        }

        private void OnDestroy()
        {
            platformTransform.DOKill();
            ClearPreview();
        }

        public void Initialize(string pLevelName, LevelSelector pSelector)
        {
            levelName = pLevelName;
            selector = pSelector;

            if (previewContainer == null)
            {
                GameObject lContainer = new GameObject(PREVIEW_CONTAINER);
                lContainer.transform.SetParent(transform, false);
                previewContainer = lContainer.transform;
            }

            cubeTransform = cube.transform;
            cubeWorldPos = cubeTransform.position;

            platformBaseScale = platformTransform.localScale;
            platformBasePos = platformTransform.localPosition;
            if (platformTransform.TryGetComponent(out platformRenderer) && platformRenderer.sharedMaterial != null)
                platformDefaultColor = platformRenderer.sharedMaterial.color;
        }

        public void SetPlatformColor(Color pColor)
        {
            if (platformRenderer == null)
                return;

            platformRenderer.material.color = pColor;
        }

        public void ResetPlatformColor()
        {
            SetPlatformColor(platformDefaultColor);
        }

        public Transform GetPlatformTransform() => platformTransform;

        public void PlayPlatformBoing()
        {
            EffectIG.PlayNoteBlockBounce(platformTransform, platformBasePos, platformBaseScale);
        }

        public Vector3 GetCubeWorldPosition() => cubeWorldPos;

        public Transform DetachCubeVisual()
        {
            Transform lCube = cubeTransform;
            cubeTransform = null;
            return lCube;
        }

        public void HideCube()
        {
            cubeTransform.gameObject.SetActive(false);
        }

        public void ShowPreview(LevelData pData)
        {
            ClearPreview();
            nodeState = ENodeState.Idle;

            previewContainer.localRotation = Quaternion.identity;
            previewContainer.localScale = Vector3.one;
            previewContainer.localPosition = Vector3.zero;
            previewContainer.gameObject.SetActive(true);

            MapManager.Instance.BuildPreview(pData, previewContainer);
            previewTween = EffectIG.PlayPreviewArrive(previewContainer);
        }

        public void PlayEnterBoing(Action pOnComplete = null)
        {
            if (previewContainer == null)
            {
                pOnComplete?.Invoke();
                return;
            }

            nodeState = ENodeState.Exiting;
            previewTween?.Kill();
            previewTween = EffectIG.PlayPreviewEnterBoing(previewContainer, pOnComplete);
        }

        public void HidePreview(Action pOnComplete = null)
        {
            if (previewContainer == null || !previewContainer.gameObject.activeSelf || previewContainer.childCount == 0)
            {
                ClearPreview();
                pOnComplete?.Invoke();
                return;
            }

            nodeState = ENodeState.Exiting;
            previewTween?.Kill();
            previewTween = EffectIG.PlayPreviewExit(previewContainer, () =>
            {
                ClearPreview();
                pOnComplete?.Invoke();
            });
        }

        public void ClearPreview()
        {
            nodeState = ENodeState.Idle;
            previewTween?.Kill();
            previewTween = null;

            if (previewContainer == null)
                return;

            previewContainer.DOKill();

            for (int lI = previewContainer.childCount - 1; lI >= 0; lI--)
            {
                Transform lChild = previewContainer.GetChild(lI);
                lChild.DOKill();
                lChild.SetParent(null);
                Destroy(lChild.gameObject);
            }

            previewContainer.gameObject.SetActive(false);
        }

        public void OnHold(RaycastHit pHit) { }
        public void OnHover(RaycastHit pHit) { }
        public void OnHoverExit() { }

        public void OnInteract(RaycastHit pHit)
        {
            selector.EnterLevel(levelName);
        }

        public void OnSwipe(Vector2 pDirection)
        {
            selector.HandleSwipe(pDirection);
        }
    }
}
