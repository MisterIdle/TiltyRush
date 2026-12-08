
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System;
using DG.Tweening;
using UnityEngine;

namespace Com.IsartDigital.Rush
{
    public abstract class BaseMenu : MonoBehaviour
    {
        private enum EMenuState
        {
            Hidden,
            Visible
        }

        private CanvasGroup canvasGroup;
        private RectTransform rectTransform;

        private bool canAnimateScale;
        private EMenuState menuState = EMenuState.Hidden;

        public bool IsVisible => menuState == EMenuState.Visible;

        protected virtual void Awake()
        {
            menuState = gameObject.activeSelf ? EMenuState.Visible : EMenuState.Hidden;
            rectTransform = transform as RectTransform;
            canAnimateScale = GetComponent<Canvas>() == null;

            if (!TryGetComponent(out canvasGroup))
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        protected virtual void OnDestroy()
        {
            if (rectTransform != null)
                rectTransform.DOKill();

            if (canvasGroup != null)
                canvasGroup.DOKill();
        }

        public virtual void Show() => Show(null);

        public virtual void Show(Action pOnComplete)
        {
            menuState = EMenuState.Visible;
            EffectUI.ShowMenu(rectTransform, canvasGroup, canAnimateScale, pOnComplete);
        }

        public virtual void Hide() => Hide(null);

        public virtual void Hide(Action pOnComplete)
        {
            menuState = EMenuState.Hidden;
            EffectUI.HideMenu(rectTransform, canvasGroup, canAnimateScale, pOnComplete);
        }
    }
}
