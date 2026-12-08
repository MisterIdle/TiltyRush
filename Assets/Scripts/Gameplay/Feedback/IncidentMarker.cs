
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Com.IsartDigital.Rush
{
    public class IncidentMarker : MonoBehaviour
    {
        private static List<IncidentMarker> activeMarkers = new List<IncidentMarker>();

        private Transform targetTransform;
        private Camera mainCamera;
        private Vector3 anchorPosition;
        private float bobOffset;
        private Tween popTween;
        private Tween bobTween;
        private Tween pulseTween;

        private const string MARKER_OBJECT_NAME = "IncidentMarker";
        private const int SORTING_ORDER = 10;
        private const int INFINITE_LOOPS = -1;
        private const float BASE_HEIGHT_OFFSET = 0.9f;
        private const float CAMERA_PULL_OFFSET = 0.9f;
        private const float MARKER_SCALE = 0.5f;
        private const float POP_DURATION = 0.35f;
        private const float POP_OVERSHOOT = 2f;
        private const float BOB_HEIGHT = 0.25f;
        private const float BOB_DURATION = 0.5f;
        private const float PULSE_SCALE_MULT = 1.1f;
        private const float PULSE_DURATION = 0.45f;

        public static IncidentMarker Spawn(Transform pTarget, Sprite pSprite)
        {
            if (pTarget == null)
                return null;

            for (int lI = 0; lI < activeMarkers.Count; lI++)
            {
                if (activeMarkers[lI] != null && activeMarkers[lI].targetTransform == pTarget)
                    return activeMarkers[lI];
            }

            GameObject lMarkerObject = new GameObject(MARKER_OBJECT_NAME);
            IncidentMarker lMarker = lMarkerObject.AddComponent<IncidentMarker>();
            lMarker.Initialize(pTarget, pSprite);
            activeMarkers.Add(lMarker);

            return lMarker;
        }

        public static void ClearAll()
        {
            for (int lI = activeMarkers.Count - 1; lI >= 0; lI--)
            {
                if (activeMarkers[lI] != null)
                    Destroy(activeMarkers[lI].gameObject);
            }

            activeMarkers.Clear();
        }

        private void Initialize(Transform pTarget, Sprite pSprite)
        {
            targetTransform = pTarget;
            anchorPosition = pTarget.position;
            transform.localScale = Vector3.zero;

            SpriteRenderer lRenderer = gameObject.AddComponent<SpriteRenderer>();
            lRenderer.sprite = pSprite;
            lRenderer.sortingOrder = SORTING_ORDER;

            UpdateMarkerTransform();
            PlayEnterAnimation();
        }

        private void PlayEnterAnimation()
        {
            AudioManager.Instance?.Play(AudioManager.AudioType.AlertPing);
            Vector3 lBaseScale = Vector3.one * MARKER_SCALE;

            popTween = transform.DOScale(lBaseScale, POP_DURATION)
                .SetEase(Ease.OutBack, POP_OVERSHOOT)
                .SetUpdate(false)
                .SetLink(gameObject)
                .OnComplete(() =>
                {
                    pulseTween = transform.DOScale(lBaseScale * PULSE_SCALE_MULT, PULSE_DURATION)
                        .SetEase(Ease.InOutSine)
                        .SetLoops(INFINITE_LOOPS, LoopType.Yoyo)
                        .SetUpdate(false)
                        .SetLink(gameObject);
                });

            bobTween = DOTween.To(() => bobOffset, pValue => bobOffset = pValue, BOB_HEIGHT, BOB_DURATION)
                .SetEase(Ease.InOutSine)
                .SetLoops(INFINITE_LOOPS, LoopType.Yoyo)
                .SetUpdate(false)
                .SetLink(gameObject);
        }

        private void LateUpdate()
        {
            if (targetTransform != null)
                anchorPosition = targetTransform.position;

            UpdateMarkerTransform();
        }

        private void UpdateMarkerTransform()
        {
            Vector3 lPosition = anchorPosition + Vector3.up * (BASE_HEIGHT_OFFSET + bobOffset);

            if (mainCamera == null)
                mainCamera = Camera.main;

            if (mainCamera != null)
            {
                lPosition -= mainCamera.transform.forward * CAMERA_PULL_OFFSET;
                transform.rotation = mainCamera.transform.rotation;
            }

            transform.position = lPosition;
        }

        private void OnDestroy()
        {
            popTween?.Kill();
            bobTween?.Kill();
            pulseTween?.Kill();
            activeMarkers.Remove(this);
        }
    }
}
