
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Com.IsartDigital.Rush
{
    public class LevelSlot : MonoBehaviour
    {
        private int levelIndex;

        [Header("UI")]
        [SerializeField] private Button button;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private TMP_Text numberText;

        [Header("Visuals")]
        [SerializeField] private Sprite idleSprite;
        [SerializeField] private Sprite activeSprite;
        [SerializeField] private float activeScale = 1.2f;
        [SerializeField] private float idleScale = 0.94f;
        [SerializeField] private Color activeTextColor = new Color(1f, 0.99f, 0.92f, 1f);
        [SerializeField] private Color idleTextColor = Color.white;

        private enum ECompletionState
        {
            Open,
            Completed
        }

        private RectTransform rectTransform;
        private ECompletionState completionState = ECompletionState.Open;

        private const float SCALE_DURATION = 0.25f;
        private const float SCALE_OVERSHOOT = 1.5f;
        private const string TUTORIAL_LABEL = "T";

        private static Color COMPLETED_IDLE_COLOR = new Color(1f, 0.8f, 0f, 1f);

        private void Awake()
        {
            rectTransform = transform as RectTransform;
        }

        private void OnDestroy()
        {
            if (rectTransform != null)
                rectTransform.DOKill();
        }

        public void Initialize(LevelData pData, int pIndex)
        {
            levelIndex = pIndex;

            if (pData.levelID == 0)
                numberText.text = TUTORIAL_LABEL;
            else
                numberText.text = pData.levelID.ToString();
        }

        public void SetCompleted(bool pCompleted)
        {
            completionState = pCompleted ? ECompletionState.Completed : ECompletionState.Open;
        }

        public void UpdateSelection(int pCurrentIndex)
        {
            bool lIsSelected = levelIndex == pCurrentIndex;

            button.interactable = true;

            Sprite lSprite = lIsSelected ? activeSprite : idleSprite;
            if (lSprite != null)
                backgroundImage.sprite = lSprite;

            backgroundImage.color = !lIsSelected && completionState == ECompletionState.Completed ? COMPLETED_IDLE_COLOR : Color.white;
            numberText.color = lIsSelected ? activeTextColor : idleTextColor;

            if (rectTransform != null)
            {
                rectTransform.DOKill();
                float lTargetScale = lIsSelected ? activeScale : idleScale;
                rectTransform.DOScale(Vector3.one * lTargetScale, SCALE_DURATION)
                    .SetEase(lIsSelected ? Ease.OutBack : Ease.OutQuad, SCALE_OVERSHOOT)
                    .SetUpdate(true)
                    .SetLink(gameObject);
            }
        }

        public void OnSlotClicked()
        {
            if (LevelSelector.Instance == null)
                return;

            if (levelIndex == LevelSelector.Instance.CurrentIndex)
                LevelSelector.Instance.EnterCurrentLevel();
            else
                LevelSelector.Instance.SelectLevel(levelIndex);
        }
    }
}
