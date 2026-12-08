
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Com.IsartDigital.Rush
{
    public class UIButtonJuice : MonoBehaviour
    {
        [Header("Animation")]
        [SerializeField] private Vector3 pressedScale = new Vector3(1.1f, 0.9f, 1f);
        [SerializeField] private float pressDuration = 0.1f;
        [SerializeField] private float releaseDuration = 0.2f;
        [SerializeField] private bool playClickSound = true;

        [Header("Idle Pulse")]
        [SerializeField] private bool idlePulse = false;
        [SerializeField] private float idlePulseScale = 1.05f;
        [SerializeField] private float idlePulseDuration = 0.8f;

        private Button button;
        private Vector3 baseScale = Vector3.one;
        private Tween scaleTween;
        private Tween idleTween;

        private const float RELEASE_OVERSHOOT = 1.5f;
        private const int INFINITE_LOOPS = -1;

        private void Awake()
        {
            button = GetComponent<Button>();
            baseScale = transform.localScale;
        }

        private void OnEnable()
        {
            transform.localScale = baseScale;

            if (button != null)
                button.onClick.AddListener(PlayClick);

            if (idlePulse)
                StartIdlePulse();
        }

        private void OnDisable()
        {
            if (button != null)
                button.onClick.RemoveListener(PlayClick);

            KillTweens();
            transform.localScale = baseScale;
        }

        private void OnDestroy()
        {
            KillTweens();
        }

        public void SetBaseScale(Vector3 pScale)
        {
            baseScale = pScale;
        }

        private void PlayClick()
        {
            if (playClickSound && AudioManager.Instance != null)
                AudioManager.Instance.Play(AudioManager.AudioType.UiClick);

            StopIdlePulse();

            if (scaleTween != null)
                scaleTween.Kill();

            Sequence lSeq = DOTween.Sequence()
                .SetTarget(transform)
                .SetUpdate(true)
                .SetLink(gameObject);

            lSeq.Append(transform.DOScale(Vector3.Scale(baseScale, pressedScale), pressDuration)
                .SetEase(Ease.OutQuad));

            lSeq.Append(transform.DOScale(baseScale, releaseDuration)
                .SetEase(Ease.OutBack, RELEASE_OVERSHOOT));

            lSeq.OnComplete(() =>
            {
                scaleTween = null;
                if (idlePulse && gameObject.activeInHierarchy)
                    StartIdlePulse();
            });

            scaleTween = lSeq;
        }

        private void StartIdlePulse()
        {
            StopIdlePulse();
            idleTween = transform.DOScale(baseScale * idlePulseScale, idlePulseDuration)
                .SetEase(Ease.InOutSine)
                .SetLoops(INFINITE_LOOPS, LoopType.Yoyo)
                .SetUpdate(true)
                .SetLink(gameObject);
        }

        private void StopIdlePulse()
        {
            if (idleTween != null)
            {
                idleTween.Kill();
                idleTween = null;
            }
        }

        private void KillTweens()
        {
            if (scaleTween != null)
            {
                scaleTween.Kill();
                scaleTween = null;
            }

            StopIdlePulse();
        }
    }
}
