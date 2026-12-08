
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Com.IsartDigital.Rush
{
    public class SlotUI : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private Button button;
        [SerializeField] private GameObject levelObject;
        [SerializeField] private TMP_Text num;

        [Header("Card Visuals")]
        [SerializeField] private Image cardBackground;
        [SerializeField] private Sprite normalCardSprite;
        [SerializeField] private Sprite selectedCardSprite;
        [SerializeField] private Sprite emptyCardSprite;
        [SerializeField] private RectTransform numBadgeRect;
        [SerializeField] private Shader unlitShader;

        [Header("Config")]
        [SerializeField] private int scale = 64;
        [SerializeField] private int tiltAngleX = 90;
        [SerializeField] private Vector3 visualOffset = Vector3.zero;

        private BlockBehavior blockPrefab;
        private Transform visualTransform;
        private Transform cachedCameraTransform;
        private Quaternion storedBlockRotation = Quaternion.identity;
        private Quaternion inverseStoredRotation = Quaternion.identity;
        private CanvasGroup canvasGroup;
        private RectTransform rectTransform;

        private List<Material> visualMaterials = new List<Material>();
        private List<Color> visualBaseColors = new List<Color>();
        private List<Image> slotImages = new List<Image>();
        private List<Color> slotImageBaseColors = new List<Color>();

        private Color numBaseColor = Color.white;

        private enum ESlotState
        {
            Empty,
            Normal,
            Selected
        }

        private int blockIndex;
        private int lastQuantity = UNINITIALIZED_QUANTITY;
        private ESlotState slotState = ESlotState.Normal;

        private const string BASE_MAP_PROP = "_BaseMap";
        private const string BASE_COLOR_PROP = "_BaseColor";
        private const string SURFACE_PROP = "_Surface";
        private const string SRC_BLEND_PROP = "_SrcBlend";
        private const string DST_BLEND_PROP = "_DstBlend";
        private const string ZWRITE_PROP = "_ZWrite";
        private const string TRANSPARENT_KEYWORD = "_SURFACE_TYPE_TRANSPARENT";

        private const int UNINITIALIZED_QUANTITY = -1;
        private const float TRANSPARENT_SURFACE = 1f;
        private const int ZWRITE_OFF = 0;
        private const float ACTIVE_ALPHA = 1f;
        private const float INACTIVE_ALPHA = 0.5f;
        private const float SELECTED_SCALE = 1.1f;
        private const float SELECT_ANIM_DURATION = 0.2f;
        private const float SELECT_OVERSHOOT = 1.5f;
        private const float BADGE_PUNCH_SCALE = 0.35f;
        private const float BADGE_PUNCH_DURATION = 0.3f;
        private const int BADGE_PUNCH_VIBRATO = 4;
        private const float BADGE_PUNCH_ELASTICITY = 0.6f;

        private static Color INACTIVE_COLOR = new Color(0.75f, 0.8f, 0.85f, 1f);

        public Button Button
        {
            get => button;
            private set => button = value;
        }

        public GameObject LevelObject
        {
            get => levelObject;
            set => levelObject = value;
        }

        public TMP_Text Num
        {
            get => num;
            set => num = value;
        }

        public BlockBehavior BlockPrefab
        {
            get => blockPrefab;
            private set => blockPrefab = value;
        }

        private void Awake()
        {
            rectTransform = transform as RectTransform;
        }

        private void OnEnable()
        {
            if (isActiveAndEnabled && LevelManager.Instance != null)
            {
                LevelManager.Instance.OnSelectedBlockChanged -= HandleSelectedBlockChanged;
                LevelManager.Instance.OnSelectedBlockChanged += HandleSelectedBlockChanged;
            }
        }

        private void OnDisable()
        {
            Cleanup();
        }

        private void OnDestroy()
        {
            Cleanup();
            DestroyVisualMaterials();
        }

        private void DestroyVisualMaterials()
        {
            for (int lI = 0; lI < visualMaterials.Count; lI++)
            {
                if (visualMaterials[lI] != null)
                    Destroy(visualMaterials[lI]);
            }

            visualMaterials.Clear();
        }

        public void Cleanup()
        {
            if (rectTransform != null)
                rectTransform.DOKill();

            if (numBadgeRect != null)
                numBadgeRect.DOKill();

            if (LevelManager.Instance != null)
                LevelManager.Instance.OnSelectedBlockChanged -= HandleSelectedBlockChanged;
        }

        public void Initialize(InventoryItem pItem, int pIndex)
        {
            BlockPrefab = pItem.prefab;
            blockIndex = pIndex;
            lastQuantity = pItem.quantity;

            GameObject lVisual = Instantiate(pItem.prefab.gameObject, levelObject.transform);
            lVisual.SetActive(true);
            visualTransform = lVisual.transform;

            BlockBehavior lBehavior = lVisual.GetComponent<BlockBehavior>();
            if (lBehavior != null)
            {
                lBehavior.enabled = false;
                lBehavior.Visual.transform.localPosition = Vector3.zero;
                lBehavior.Visual.transform.localRotation = Quaternion.identity;
            }

            lVisual.SetCollidersEnabled(false);
            visualTransform.localScale = new Vector3(scale, scale, scale);
            visualTransform.localPosition = visualOffset;

            ApplyStoredRotation(pItem);
            ApplyItemColor(pItem, lVisual);
            SaveVisualState(lVisual);
            UpdateQuantity(pItem.quantity);
            WheelRotation();
            UpdateSelectionUI(false);

            if (isActiveAndEnabled && LevelManager.Instance != null)
            {
                LevelManager.Instance.OnSelectedBlockChanged -= HandleSelectedBlockChanged;
                LevelManager.Instance.OnSelectedBlockChanged += HandleSelectedBlockChanged;
            }
        }

        private void SaveVisualState(GameObject pVisual)
        {
            if (!TryGetComponent(out canvasGroup))
                canvasGroup = gameObject.AddComponent<CanvasGroup>();

            numBaseColor = num.color;

            slotImages.Clear();
            slotImageBaseColors.Clear();

            foreach (Image lImage in GetComponentsInChildren<Image>(true))
            {
                slotImages.Add(lImage);
                slotImageBaseColors.Add(lImage.color);
            }

            visualMaterials.Clear();
            visualBaseColors.Clear();

            foreach (Renderer lRenderer in pVisual.GetComponentsInChildren<Renderer>(true))
            {
                lRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                lRenderer.receiveShadows = false;

                foreach (Material lMat in lRenderer.materials)
                {
                    SetUnlitMaterial(lMat, unlitShader);
                    visualMaterials.Add(lMat);
                    visualBaseColors.Add(lMat.color);
                }
            }
        }

        private static void SetUnlitMaterial(Material pMat, Shader pUnlitShader)
        {
            if (pMat == null || pUnlitShader == null)
                return;

            Texture lBaseTex = pMat.HasProperty(BASE_MAP_PROP) ? pMat.GetTexture(BASE_MAP_PROP) : pMat.mainTexture;
            Color lBaseColor = pMat.HasProperty(BASE_COLOR_PROP) ? pMat.GetColor(BASE_COLOR_PROP) : pMat.color;

            pMat.shader = pUnlitShader;

            if (lBaseTex != null)
                pMat.SetTexture(BASE_MAP_PROP, lBaseTex);

            pMat.SetColor(BASE_COLOR_PROP, lBaseColor);
            pMat.SetFloat(SURFACE_PROP, TRANSPARENT_SURFACE);
            pMat.SetInt(SRC_BLEND_PROP, (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            pMat.SetInt(DST_BLEND_PROP, (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            pMat.SetInt(ZWRITE_PROP, ZWRITE_OFF);
            pMat.EnableKeyword(TRANSPARENT_KEYWORD);
            pMat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        }

        private void ApplyStoredRotation(InventoryItem pItem)
        {
            storedBlockRotation = Quaternion.identity;
            inverseStoredRotation = Quaternion.identity;

            if (pItem.prefab is not IRotatable)
                return;

            if (pItem.direction == Vector3Int.zero)
                return;

            storedBlockRotation = Quaternion.LookRotation(pItem.direction);
            inverseStoredRotation = Quaternion.Inverse(storedBlockRotation);
        }

        private void ApplyItemColor(InventoryItem pItem, GameObject pVisual)
        {
            if (pItem.prefab is not IColorable)
                return;

            foreach (IColorable lColorComp in pVisual.GetComponentsInChildren<IColorable>())
            {
                lColorComp.BlockColor = pItem.color;
                lColorComp.UpdateMaterialColor();
            }
        }

        private void Update()
        {
            WheelRotation();
        }

        private Transform GetCameraTransform()
        {
            if (CameraManager.Instance != null)
                return CameraManager.Instance.transform;

            if (cachedCameraTransform == null && Camera.main != null)
                cachedCameraTransform = Camera.main.transform;

            return cachedCameraTransform;
        }

        private void WheelRotation()
        {
            if (visualTransform == null)
                return;

            Transform lCamTransform = GetCameraTransform();
            float lCamRot = lCamTransform != null ? lCamTransform.eulerAngles.y : 0f;

            Quaternion lTilt = Quaternion.Euler(tiltAngleX, 0f, 0f);
            Quaternion lDir = Quaternion.Euler(0f, 0f, lCamRot);

            visualTransform.localRotation = lDir * lTilt * inverseStoredRotation;
            visualTransform.localPosition = visualOffset;
        }

        public void UpdateQuantity(int pQuantity)
        {
            bool lChanged = lastQuantity != UNINITIALIZED_QUANTITY && lastQuantity != pQuantity;
            lastQuantity = pQuantity;

            bool lAvailable = pQuantity > 0;
            slotState = lAvailable ? ESlotState.Normal : ESlotState.Empty;
            num.text = pQuantity.ToString();
            button.interactable = lAvailable;

            canvasGroup.alpha = lAvailable ? ACTIVE_ALPHA : INACTIVE_ALPHA;
            num.color = lAvailable ? numBaseColor : INACTIVE_COLOR;

            for (int lI = 0; lI < slotImages.Count; lI++)
            {
                Color lBase = slotImageBaseColors[lI];
                slotImages[lI].color = lAvailable ? lBase : new Color(INACTIVE_COLOR.r, INACTIVE_COLOR.g, INACTIVE_COLOR.b, lBase.a);
            }

            for (int lI = 0; lI < visualMaterials.Count; lI++)
            {
                Color lBase = visualBaseColors[lI];
                visualMaterials[lI].color = lAvailable ? lBase : new Color(INACTIVE_COLOR.r, INACTIVE_COLOR.g, INACTIVE_COLOR.b, INACTIVE_ALPHA);
            }

            if (lChanged)
            {
                numBadgeRect.DOKill();
                numBadgeRect.localScale = Vector3.one;
                numBadgeRect.DOPunchScale(Vector3.one * BADGE_PUNCH_SCALE, BADGE_PUNCH_DURATION, BADGE_PUNCH_VIBRATO, BADGE_PUNCH_ELASTICITY)
                    .SetUpdate(true)
                    .SetLink(numBadgeRect.gameObject);
            }

            UpdateSelectionUI(false);
        }

        private void HandleSelectedBlockChanged(InventoryItem pSelected)
        {
            UpdateSelectionUI(true);
        }

        private void UpdateSelectionUI(bool pAnimate)
        {
            if (slotState != ESlotState.Empty)
            {
                bool lNowSelected = LevelManager.Instance != null && LevelManager.Instance.SelectedBlockIndex == blockIndex;
                slotState = lNowSelected ? ESlotState.Selected : ESlotState.Normal;
            }

            bool lSelected = slotState == ESlotState.Selected;

            Sprite lSprite = normalCardSprite;
            if (slotState == ESlotState.Empty)
                lSprite = emptyCardSprite;
            else if (lSelected)
                lSprite = selectedCardSprite;

            if (lSprite != null)
                cardBackground.sprite = lSprite;

            if (rectTransform == null)
                return;

            Vector3 lTargetScale = lSelected ? Vector3.one * SELECTED_SCALE : Vector3.one;

            if (pAnimate)
            {
                rectTransform.DOKill();
                rectTransform.DOScale(lTargetScale, SELECT_ANIM_DURATION)
                    .SetEase(lSelected ? Ease.OutBack : Ease.OutQuad, SELECT_OVERSHOOT)
                    .SetUpdate(true)
                    .SetLink(gameObject);
            }
            else
                rectTransform.localScale = lTargetScale;
        }

        public void OnSlotClicked()
        {
            AudioManager.Instance?.Play(AudioManager.AudioType.SlotSelect);
            LevelManager.Instance.SetSelectedBlockIndex(blockIndex);
        }
    }
}
