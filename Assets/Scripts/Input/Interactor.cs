
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Com.IsartDigital.Rush
{
    [RequireComponent(typeof(PlayerInput))]
    public class Interactor : MonoBehaviour
    {
        private static Interactor instance;
        public static Interactor Instance
        {
            get => instance;
            private set => instance = value;
        }

        public static Action<Vector2> OnPressStarted;
        public static Action OnPressEnded;
        public static Action<Vector2> OnAnyPressStarted;
        public static Action OnAnyPressEnded;
        public static Action OnEmptyTap;
        public static Action<Vector2> OnEmptySwipe;
        public static Action<Vector2> OnDrag;
        public static Action<Vector2> OnMovePerformed;
        public static Action OnSpacePressed;
        public static Action<float> OnScroll;
        public static Action<float> OnZoom;

        [Header("Input Settings")]
        [SerializeField] private float holdDuration = 0.4f;
        [SerializeField] private float maxTapDrift = 15f;
        [SerializeField] private float minSwipeDistance = 60f;
        [SerializeField] private float scrollCooldown = 0.05f;
        [SerializeField] private float pinchZoomSensitivity = 0.015f;
        [SerializeField] private float scrollZoomStep = 1.2f;
        [SerializeField] private float keyZoomSpeed = 10f;

        private IInteractable currentHovered;
        private IInteractable initialTarget;
        private IInteractable heldTarget;

        private EPressState pressState = EPressState.None;

        private Vector2 pressPosition;

        private float pressTime;
        private float nextScrollTime;
        private float lastPinchDistance;

        private bool pendingPress;
        private bool pendingRelease;
        private bool pinching;

        private Camera mainCamera;
        private PlayerInput playerInput;
        private InputAction pointAction;
        private InputAction lookAction;
        private InputAction scrollAction;
        private InputAction zoomModifierAction;
        private InputAction zoomAction;
        private InputAction primaryTouchPosAction;
        private InputAction secondaryTouchContactAction;
        private InputAction secondaryTouchPosAction;

        private const string PLAYER_ACTION_MAP = "Player";
        private const string UI_ACTION_MAP = "UI";
        private const string POINT_ACTION = "Point";
        private const string LOOK_ACTION = "Look";
        private const string SCROLL_ACTION = "Scroll";
        private const string UI_SCROLL_ACTION = "ScrollWheel";
        private const string ZOOM_MODIFIER_ACTION = "ZoomModifier";
        private const string ZOOM_ACTION = "Zoom";
        private const string PRIMARY_TOUCH_POS_ACTION = "PrimaryTouchPosition";
        private const string SECONDARY_TOUCH_CONTACT_ACTION = "SecondaryTouchContact";
        private const string SECONDARY_TOUCH_POS_ACTION = "SecondaryTouchPosition";

        private const float SCROLL_THRESHOLD = 0.01f;
        private const float ZOOM_AXIS_THRESHOLD = 0.01f;
        private const float PINCH_DELTA_THRESHOLD = 0.01f;

        public EPressState PressState => pressState;
        public Vector2 PointerPosition { get; private set; }

        private void Awake()
        {
            if (instance != null)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeInputActions();
        }

        private void OnDestroy()
        {
            if (instance == this)
                instance = null;
        }

        private void InitializeInputActions()
        {
            playerInput = GetComponent<PlayerInput>();
            InputActionAsset lAsset = playerInput != null ? playerInput.actions : null;
            if (lAsset == null)
                return;

            InputActionMap lPlayerMap = lAsset.FindActionMap(PLAYER_ACTION_MAP, false);
            InputActionMap lUiMap = lAsset.FindActionMap(UI_ACTION_MAP, false);

            pointAction = GetAction(lPlayerMap, lUiMap, POINT_ACTION, POINT_ACTION);
            lookAction = GetAction(lPlayerMap, null, LOOK_ACTION, null);
            scrollAction = GetAction(lPlayerMap, lUiMap, SCROLL_ACTION, UI_SCROLL_ACTION);
            zoomModifierAction = GetAction(lPlayerMap, null, ZOOM_MODIFIER_ACTION, null);
            zoomAction = GetAction(lPlayerMap, null, ZOOM_ACTION, null);
            primaryTouchPosAction = GetAction(lPlayerMap, null, PRIMARY_TOUCH_POS_ACTION, null);
            secondaryTouchContactAction = GetAction(lPlayerMap, null, SECONDARY_TOUCH_CONTACT_ACTION, null);
            secondaryTouchPosAction = GetAction(lPlayerMap, null, SECONDARY_TOUCH_POS_ACTION, null);

            EnableActionIfNeeded(pointAction);
            EnableActionIfNeeded(lookAction);
            EnableActionIfNeeded(scrollAction);
            EnableActionIfNeeded(zoomModifierAction);
            EnableActionIfNeeded(zoomAction);
            EnableActionIfNeeded(primaryTouchPosAction);
            EnableActionIfNeeded(secondaryTouchContactAction);
            EnableActionIfNeeded(secondaryTouchPosAction);
        }

        private static InputAction GetAction(InputActionMap pPlayerMap, InputActionMap pUiMap, string pActionName, string pUiActionName)
        {
            InputAction lAction = pPlayerMap?.FindAction(pActionName, false);

            if (lAction == null && pUiMap != null && !string.IsNullOrEmpty(pUiActionName))
                lAction = pUiMap.FindAction(pUiActionName, false);

            return lAction;
        }

        private static void EnableActionIfNeeded(InputAction pAction)
        {
            if (pAction != null && !pAction.enabled)
                pAction.Enable();
        }

        private void Update()
        {
            PointerPosition = pointAction != null ? pointAction.ReadValue<Vector2>() : Vector2.zero;
            bool lInModalMenu = GameState.Current == EGameState.Settings || GameState.Current == EGameState.Credits;

            if (pendingPress)
                OnAnyPressStarted?.Invoke(PointerPosition);

            if (pendingRelease)
                OnAnyPressEnded?.Invoke();

            if (lInModalMenu)
            {
                ClearHover();
                if (pressState != EPressState.None)
                    ResetPressState();

                pendingPress = false;
                pendingRelease = false;
                pinching = false;
                return;
            }

            HandleScrollInput();
            HandleKeyboardZoom();

            if (HandlePinchInput())
                return;

            Vector2 lScreenPosition = PointerPosition;

            if (pendingPress)
            {
                pendingPress = false;

                if (!PointerOverUI() && pressState == EPressState.None)
                    BeginPress(lScreenPosition);
            }

            if (PointerOverUI())
            {
                ClearHover();
                pendingRelease = false;
                return;
            }

            if (pressState != EPressState.Holding)
                HandleHover(lScreenPosition);

            if (pressState != EPressState.None && lookAction != null)
            {
                Vector2 lDelta = lookAction.ReadValue<Vector2>();
                if (lDelta != Vector2.zero)
                    OnDrag?.Invoke(lDelta);
            }

            if (pressState == EPressState.Pressing)
                TryStartHold(lScreenPosition);

            if (pendingRelease)
            {
                pendingRelease = false;

                if (pressState != EPressState.None)
                {
                    if (pressState != EPressState.Holding)
                        HandleShortRelease(lScreenPosition);

                    ResetPressState();
                }
            }
        }

        private void HandleScrollInput()
        {
            if (scrollAction == null)
                return;

            float lScrollY = scrollAction.ReadValue<Vector2>().y;

            if (Mathf.Abs(lScrollY) <= SCROLL_THRESHOLD)
                return;

            if (zoomModifierAction != null && zoomModifierAction.IsPressed())
            {
                OnZoom?.Invoke(Mathf.Sign(lScrollY) * scrollZoomStep);
                return;
            }

            if (Time.unscaledTime < nextScrollTime)
                return;

            nextScrollTime = Time.unscaledTime + scrollCooldown;
            OnScroll?.Invoke(lScrollY);
        }

        private void HandleKeyboardZoom()
        {
            if (zoomAction == null)
                return;

            float lAxis = zoomAction.ReadValue<float>();
            if (Mathf.Abs(lAxis) <= ZOOM_AXIS_THRESHOLD)
                return;

            OnZoom?.Invoke(lAxis * keyZoomSpeed * Time.unscaledDeltaTime);
        }

        private bool HandlePinchInput()
        {
            if (secondaryTouchContactAction == null || !secondaryTouchContactAction.IsPressed())
            {
                pinching = false;
                return false;
            }

            Vector2 lFirstPos = primaryTouchPosAction != null ? primaryTouchPosAction.ReadValue<Vector2>() : Vector2.zero;
            Vector2 lSecondPos = secondaryTouchPosAction != null ? secondaryTouchPosAction.ReadValue<Vector2>() : Vector2.zero;
            float lDist = Vector2.Distance(lFirstPos, lSecondPos);

            if (!pinching)
            {
                pinching = true;
                lastPinchDistance = lDist;
                pendingPress = false;
                pendingRelease = false;

                ClearHover();

                if (pressState != EPressState.None)
                    ResetPressState();

                return true;
            }

            float lDelta = lDist - lastPinchDistance;
            lastPinchDistance = lDist;

            if (Mathf.Abs(lDelta) > PINCH_DELTA_THRESHOLD)
                OnZoom?.Invoke(lDelta * pinchZoomSensitivity);

            return true;
        }

        private bool PointerOverUI()
        {
            if (pressState != EPressState.None)
                return false;

            if (EventSystem.current == null)
                return false;

            return EventSystem.current.IsPointerOverGameObject();
        }

        private void HandleHover(Vector2 pScreenPosition)
        {
            IInteractable lInteractable = GetInteractableAtCursor(pScreenPosition, out RaycastHit lHit);

            if (lInteractable == null)
            {
                ClearHover();
                return;
            }

            if (currentHovered != lInteractable)
            {
                currentHovered?.OnHoverExit();
                currentHovered = lInteractable;
            }

            currentHovered.OnHover(lHit);
        }

        private void BeginPress(Vector2 pScreenPosition)
        {
            pressState = EPressState.Pressing;
            heldTarget = null;
            pressTime = Time.time;
            pressPosition = pScreenPosition;
            initialTarget = GetInteractableAtCursor(pScreenPosition, out _);

            OnPressStarted?.Invoke(pScreenPosition);
        }

        private void TryStartHold(Vector2 pScreenPosition)
        {
            if (pressState == EPressState.Holding)
                return;

            if (Time.time - pressTime < holdDuration)
                return;

            if (Vector2.Distance(pressPosition, pScreenPosition) >= minSwipeDistance)
                return;

            pressState = EPressState.Holding;

            IInteractable lTarget = GetInteractableAtCursor(pScreenPosition, out RaycastHit lHit);
            if (lTarget == null)
                return;

            if (lTarget != initialTarget)
                return;

            ClearHover();

            heldTarget = lTarget;
            heldTarget.OnHold(lHit);
        }

        private void HandleShortRelease(Vector2 pScreenPosition)
        {
            Vector2 lSwipeDelta = pScreenPosition - pressPosition;
            float lDistance = lSwipeDelta.magnitude;

            if (lDistance <= maxTapDrift)
            {
                ExecuteTap(pScreenPosition);
                return;
            }

            if (lDistance >= minSwipeDistance)
                ExecuteSwipe(lSwipeDelta.normalized);
        }

        private void ResetPressState()
        {
            pressState = EPressState.None;
            initialTarget = null;
            heldTarget = null;

            OnPressEnded?.Invoke();
        }

        private void ExecuteTap(Vector2 pScreenPosition)
        {
            IInteractable lTarget = GetInteractableAtCursor(pScreenPosition, out RaycastHit lHit);

            if (lTarget != null)
            {
                if (lTarget == initialTarget)
                    lTarget.OnInteract(lHit);

                return;
            }

            if (lHit.collider != null)
                return;

            if (initialTarget != null)
                return;

            OnEmptyTap?.Invoke();
        }

        private void ExecuteSwipe(Vector2 pDirection)
        {
            if (initialTarget != null)
            {
                initialTarget.OnSwipe(pDirection);
                return;
            }

            OnEmptySwipe?.Invoke(pDirection);
        }

        private void ClearHover()
        {
            currentHovered?.OnHoverExit();
            currentHovered = null;
        }

        private IInteractable GetInteractableAtCursor(Vector2 pScreenPosition, out RaycastHit pHit)
        {
            if (mainCamera == null)
                mainCamera = Camera.main;

            if (mainCamera == null)
            {
                pHit = default;
                return null;
            }

            Ray lRay = mainCamera.ScreenPointToRay(pScreenPosition);

            if (!Physics.Raycast(lRay, out pHit))
                return null;

            pHit.collider.TryGetComponent(out IInteractable lInteractable);
            return lInteractable;
        }

        public void OnClick(InputAction.CallbackContext pContext)
        {
            if (pContext.started)
                pendingPress = true;
            else if (pContext.canceled)
                pendingRelease = true;
        }

        public void OnMove(InputAction.CallbackContext pContext)
        {
            if (GameState.Current == EGameState.Settings || GameState.Current == EGameState.Credits || !pContext.performed)
                return;

            OnMovePerformed?.Invoke(pContext.ReadValue<Vector2>());
        }

        public void OnSpace(InputAction.CallbackContext pContext)
        {
            if (GameState.Current == EGameState.Settings || GameState.Current == EGameState.Credits || !pContext.performed)
                return;

            OnSpacePressed?.Invoke();
        }
    }
}
