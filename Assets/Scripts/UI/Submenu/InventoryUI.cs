
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Com.IsartDigital.Rush
{
    public class InventoryUI : BaseMenu
    {
        [Header("UI")]
        [SerializeField] private SlotUI slotPrefab;
        [SerializeField] private Transform slotContainer;

        [Header("Layout")]
        [SerializeField] private GridLayoutGroup gridLayout;
        [SerializeField] private Vector2 pcCellSize = new Vector2(116f, 116f);
        [SerializeField] private Vector2 compactCellSize = new Vector2(106f, 106f);
        [SerializeField] private float pcWidth = 258f;
        [SerializeField] private float compactWidth = 238f;
        [SerializeField] private Vector2 pcPosition = new Vector2(-24f, -124f);
        [SerializeField] private Vector2 phonePosition = new Vector2(18f, 16f);
        [SerializeField] private float phoneMaxWidth = 460f;

        private List<SlotUI> activeSlots = new List<SlotUI>();
        private RectTransform inventoryRect;
        private ResponsiveUI responsiveUI;

        private const int PC_COLUMNS = 2;
        private const int PHONE_SINGLE_ROW_MAX = 3;
        private const int PHONE_SINGLE_ROWS = 1;
        private const int PHONE_DOUBLE_ROWS = 2;
        private const float DOUBLE_PADDING = 2f;
        private const float PC_PADDING = 22f;
        private const float PC_SPACING = 12f;
        private const float PHONE_PADDING = 8f;
        private const float PHONE_SPACING = 8f;
        private const float PHONE_MIN_CELL = 84f;
        private const float PHONE_MAX_CELL = 104f;
        private const float DEFAULT_WIDE_ASPECT_THRESHOLD = 1.85f;

        private static Vector2 BOTTOM_CENTER_ANCHOR = new Vector2(0.5f, 0f);

        protected override void Awake()
        {
            base.Awake();
            inventoryRect = transform as RectTransform;
            responsiveUI = GetComponentInParent<ResponsiveUI>();
        }

        private void Start()
        {
            LevelManager.Instance.OnModeChanged += RefreshInventory;
            LevelManager.Instance.OnQuantityChanged += UpdateSlotQuantity;

            if (responsiveUI != null)
                responsiveUI.OnLayoutChanged += ApplyInventoryLayout;

            RefreshInventory();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            if (responsiveUI != null)
                responsiveUI.OnLayoutChanged -= ApplyInventoryLayout;

            if (LevelManager.Instance == null)
                return;

            LevelManager.Instance.OnModeChanged -= RefreshInventory;
            LevelManager.Instance.OnQuantityChanged -= UpdateSlotQuantity;
        }

        public override void Show()
        {
            base.Show();
            RefreshInventory();
        }

        private void RefreshInventory()
        {
            GenerateInventory();
        }

        private void GenerateInventory()
        {
            foreach (SlotUI lSlot in activeSlots)
            {
                if (lSlot == null)
                    continue;

                lSlot.Cleanup();
                lSlot.gameObject.SetActive(false);
                lSlot.transform.SetParent(null, false);
                Destroy(lSlot.gameObject);
            }

            activeSlots.Clear();

            List<InventoryItem> lItems = LevelManager.Instance.GetInventoryList();

            for (int lI = 0; lI < lItems.Count; lI++)
            {
                SlotUI lNewSlot = Instantiate(slotPrefab, slotContainer);
                lNewSlot.Initialize(lItems[lI], lI);
                activeSlots.Add(lNewSlot);
            }

            if (slotContainer is RectTransform lContainerRect)
                LayoutRebuilder.ForceRebuildLayoutImmediate(lContainerRect);

            EScreenLayout lLayout = responsiveUI != null ? responsiveUI.CurrentLayout : ResponsiveUI.GetScreenLayout();
            ApplyInventoryLayout(lLayout);
        }

        private void ApplyInventoryLayout(EScreenLayout pLayout)
        {
            if (inventoryRect == null || Screen.width <= 0 || Screen.height <= 0)
                return;

            if (pLayout == EScreenLayout.Phone)
            {
                ApplyPhoneLayout();
                return;
            }

            ApplyPCLayout();
        }

        private void ApplyPhoneLayout()
        {
            int lSlotCount = Mathf.Max(1, gridLayout.transform.childCount);
            int lRows = lSlotCount > PHONE_SINGLE_ROW_MAX ? PHONE_DOUBLE_ROWS : PHONE_SINGLE_ROWS;
            int lCols = Mathf.CeilToInt((float)lSlotCount / lRows);

            float lAvailableW = phoneMaxWidth - PHONE_PADDING * DOUBLE_PADDING - PHONE_SPACING * Mathf.Max(0, lCols - 1);
            float lCell = Mathf.Clamp(Mathf.Floor(lAvailableW / lCols), PHONE_MIN_CELL, PHONE_MAX_CELL);

            gridLayout.startAxis = GridLayoutGroup.Axis.Horizontal;
            gridLayout.childAlignment = TextAnchor.LowerCenter;
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedRowCount;
            gridLayout.constraintCount = lRows;
            gridLayout.cellSize = new Vector2(lCell, lCell);
            gridLayout.spacing = new Vector2(PHONE_SPACING, PHONE_SPACING);

            float lTotalW = lCols * lCell + Mathf.Max(0, lCols - 1) * PHONE_SPACING + PHONE_PADDING * DOUBLE_PADDING;
            float lTotalH = lRows * lCell + Mathf.Max(0, lRows - 1) * PHONE_SPACING + PHONE_PADDING * DOUBLE_PADDING;

            inventoryRect.anchorMin = BOTTOM_CENTER_ANCHOR;
            inventoryRect.anchorMax = BOTTOM_CENTER_ANCHOR;
            inventoryRect.pivot = BOTTOM_CENTER_ANCHOR;
            inventoryRect.anchoredPosition = phonePosition;
            inventoryRect.sizeDelta = new Vector2(lTotalW, lTotalH);

            LayoutRebuilder.ForceRebuildLayoutImmediate(inventoryRect);
        }

        private void ApplyPCLayout()
        {
            float lRatio = (float)Screen.width / Screen.height;
            float lWideThreshold = responsiveUI != null ? responsiveUI.WideAspectThreshold : DEFAULT_WIDE_ASPECT_THRESHOLD;
            bool lCompact = Application.isMobilePlatform || lRatio >= lWideThreshold;

            Vector2 lCell = lCompact ? compactCellSize : pcCellSize;
            int lSlotCount = Mathf.Max(1, gridLayout.transform.childCount);
            int lCols = PC_COLUMNS;
            int lRows = Mathf.CeilToInt((float)lSlotCount / lCols);

            gridLayout.startAxis = GridLayoutGroup.Axis.Horizontal;
            gridLayout.childAlignment = TextAnchor.UpperCenter;
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = lCols;
            gridLayout.cellSize = lCell;
            gridLayout.spacing = new Vector2(PC_SPACING, PC_SPACING);

            float lTotalW = lCompact ? compactWidth : pcWidth;
            float lTotalH = Mathf.Max(lCell.y + PC_PADDING * DOUBLE_PADDING, lRows * lCell.y + Mathf.Max(0, lRows - 1) * PC_SPACING + PC_PADDING * DOUBLE_PADDING);

            inventoryRect.anchorMin = Vector2.one;
            inventoryRect.anchorMax = Vector2.one;
            inventoryRect.pivot = Vector2.one;
            inventoryRect.anchoredPosition = pcPosition;
            inventoryRect.sizeDelta = new Vector2(lTotalW, lTotalH);

            LayoutRebuilder.ForceRebuildLayoutImmediate(inventoryRect);
        }

        private void UpdateSlotQuantity()
        {
            List<InventoryItem> lItems = LevelManager.Instance.GetInventoryList();

            if (activeSlots.Count != lItems.Count)
            {
                RefreshInventory();
                return;
            }

            for (int lI = 0; lI < activeSlots.Count; lI++)
                activeSlots[lI].UpdateQuantity(lItems[lI].quantity);
        }
    }
}
