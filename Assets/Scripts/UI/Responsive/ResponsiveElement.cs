
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using UnityEngine;
using UnityEngine.UI;

namespace Com.IsartDigital.Rush
{
    public enum EScreenLayout
    {
        PC,
        Phone
    }

    [RequireComponent(typeof(RectTransform))]
    public class ResponsiveElement : MonoBehaviour
    {
        [Header("PC Layout")]
        [SerializeField] private Vector2 pcAnchorMin = new Vector2(0.5f, 0.5f);
        [SerializeField] private Vector2 pcAnchorMax = new Vector2(0.5f, 0.5f);
        [SerializeField] private Vector2 pcPivot = new Vector2(0.5f, 0.5f);
        [SerializeField] private Vector2 pcAnchoredPosition;
        [SerializeField] private Vector2 pcSizeDelta;

        [Header("Phone Layout")]
        [SerializeField] private Vector2 phoneAnchorMin = new Vector2(0.5f, 0.5f);
        [SerializeField] private Vector2 phoneAnchorMax = new Vector2(0.5f, 0.5f);
        [SerializeField] private Vector2 phonePivot = new Vector2(0.5f, 0.5f);
        [SerializeField] private Vector2 phoneAnchoredPosition;
        [SerializeField] private Vector2 phoneSizeDelta;

        [Header("Stacking")]
        [SerializeField] private bool stackChildrenVerticallyOnPhone;
        [SerializeField] private float pcButtonSize = 94f;
        [SerializeField] private float phoneButtonSize = 96f;
        [SerializeField] private float phoneButtonSpacing = 16f;

        [Header("Actions")]
        [SerializeField] private bool saveCurrentAsPC;
        [SerializeField] private bool saveCurrentAsPhone;

        private RectTransform rectTransform;

        private static Vector2 TOP_CENTER_ANCHOR = new Vector2(0.5f, 1f);
        private static Vector2 CENTER_ANCHOR = new Vector2(0.5f, 0.5f);

        private void OnValidate()
        {
            if (saveCurrentAsPC)
            {
                SaveCurrentAsPC();
                saveCurrentAsPC = false;
            }

            if (saveCurrentAsPhone)
            {
                SaveCurrentAsPhone();
                saveCurrentAsPhone = false;
            }
        }

        [ContextMenu("Save Current As PC")]
        public void SaveCurrentAsPC()
        {
            RectTransform lRect = GetComponent<RectTransform>();
            pcAnchorMin = lRect.anchorMin;
            pcAnchorMax = lRect.anchorMax;
            pcPivot = lRect.pivot;
            pcAnchoredPosition = lRect.anchoredPosition;
            pcSizeDelta = lRect.sizeDelta;
        }

        [ContextMenu("Save Current As Phone")]
        public void SaveCurrentAsPhone()
        {
            RectTransform lRect = GetComponent<RectTransform>();
            phoneAnchorMin = lRect.anchorMin;
            phoneAnchorMax = lRect.anchorMax;
            phonePivot = lRect.pivot;
            phoneAnchoredPosition = lRect.anchoredPosition;
            phoneSizeDelta = lRect.sizeDelta;
        }

        [ContextMenu("Preview PC Layout")]
        private void PreviewPCLayout()
        {
            ApplyLayout(EScreenLayout.PC);
        }

        [ContextMenu("Preview Phone Layout")]
        private void PreviewPhoneLayout()
        {
            ApplyLayout(EScreenLayout.Phone);
        }

        public Vector2 GetAnchoredPosition(EScreenLayout pLayout)
        {
            return pLayout == EScreenLayout.Phone ? phoneAnchoredPosition : pcAnchoredPosition;
        }

        public void ApplyLayout(EScreenLayout pLayout)
        {
            if (rectTransform == null)
                rectTransform = GetComponent<RectTransform>();

            if (pLayout == EScreenLayout.Phone)
                ApplyRect(phoneAnchorMin, phoneAnchorMax, phonePivot, phoneAnchoredPosition, phoneSizeDelta);
            else
                ApplyRect(pcAnchorMin, pcAnchorMax, pcPivot, pcAnchoredPosition, pcSizeDelta);

            if (stackChildrenVerticallyOnPhone)
                ArrangeChildren(pLayout == EScreenLayout.Phone);
        }

        private void ApplyRect(Vector2 pAnchorMin, Vector2 pAnchorMax, Vector2 pPivot, Vector2 pPosition, Vector2 pSize)
        {
            rectTransform.anchorMin = pAnchorMin;
            rectTransform.anchorMax = pAnchorMax;
            rectTransform.pivot = pPivot;
            rectTransform.anchoredPosition = pPosition;
            rectTransform.sizeDelta = pSize;
        }

        private void ArrangeChildren(bool pVertical)
        {
            if (TryGetComponent(out HorizontalLayoutGroup lLayout))
                lLayout.enabled = !pVertical;

            float lSize = pVertical ? phoneButtonSize : pcButtonSize;
            Vector2 lButtonSize = new Vector2(lSize, lSize);

            for (int lI = 0; lI < rectTransform.childCount; lI++)
            {
                if (rectTransform.GetChild(lI) is not RectTransform lChild)
                    continue;

                lChild.sizeDelta = lButtonSize;

                if (pVertical)
                {
                    lChild.anchorMin = TOP_CENTER_ANCHOR;
                    lChild.anchorMax = TOP_CENTER_ANCHOR;
                    lChild.pivot = TOP_CENTER_ANCHOR;
                    lChild.anchoredPosition = new Vector2(0f, -lI * (phoneButtonSize + phoneButtonSpacing));
                }
                else
                {
                    lChild.anchorMin = CENTER_ANCHOR;
                    lChild.anchorMax = CENTER_ANCHOR;
                    lChild.pivot = CENTER_ANCHOR;
                }
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
        }
    }
}
