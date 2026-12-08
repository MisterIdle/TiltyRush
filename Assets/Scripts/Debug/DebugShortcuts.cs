
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Com.IsartDigital.Rush
{
    public class DebugShortcuts
    {
        private Action<int> onCompleteLevel;

        private InputAction[] levelActions;
        private InputAction phoneToggleAction;
        private bool isPhoneMode;

        private const string LEVEL_ACTION_FORMAT = "DebugCompleteLevel_{0}";
        private const string LEVEL_BINDING_FORMAT = "<Keyboard>/{0}";
        private const string NUMPAD_BINDING_FORMAT = "<Keyboard>/numpad{0}";
        private const string PHONE_ACTION_NAME = "DebugTogglePhoneSize";
        private const string PHONE_BINDING = "<Keyboard>/p";
        private const int LEVEL_KEY_COUNT = 7;
        private const int PHONE_DEBUG_WIDTH = 540;
        private const int PHONE_DEBUG_HEIGHT = 960;
        private const int FALLBACK_PC_WIDTH = 1920;
        private const int FALLBACK_PC_HEIGHT = 1080;

        public DebugShortcuts(Action<int> pOnCompleteLevel)
        {
            onCompleteLevel = pOnCompleteLevel;
        }

        public void Initialize()
        {
            if (levelActions != null)
                return;

            levelActions = new InputAction[LEVEL_KEY_COUNT];

            for (int lI = 0; lI < LEVEL_KEY_COUNT; lI++)
            {
                int lLevelId = lI;
                InputAction lAction = new InputAction(string.Format(LEVEL_ACTION_FORMAT, lI), InputActionType.Button);
                lAction.AddBinding(string.Format(LEVEL_BINDING_FORMAT, lI));
                lAction.AddBinding(string.Format(NUMPAD_BINDING_FORMAT, lI));
                lAction.performed += pContext => onCompleteLevel?.Invoke(lLevelId);
                lAction.Enable();
                levelActions[lI] = lAction;
            }

            phoneToggleAction = new InputAction(PHONE_ACTION_NAME, InputActionType.Button, PHONE_BINDING);
            phoneToggleAction.performed += pContext => TogglePhoneResolution();
            phoneToggleAction.Enable();
        }

        public void Dispose()
        {
            if (levelActions != null)
            {
                for (int lI = 0; lI < levelActions.Length; lI++)
                {
                    if (levelActions[lI] == null)
                        continue;

                    levelActions[lI].Disable();
                    levelActions[lI].Dispose();
                }

                levelActions = null;
            }

            if (phoneToggleAction != null)
            {
                phoneToggleAction.Disable();
                phoneToggleAction.Dispose();
                phoneToggleAction = null;
            }

            isPhoneMode = false;
            ResponsiveUI.SetDebugPhoneMode(false);
        }

        public static void ApplyDesktopFullscreen()
        {
#if !UNITY_EDITOR && UNITY_STANDALONE
            int lWidth = Display.main.systemWidth > 0 ? Display.main.systemWidth : Screen.currentResolution.width;
            int lHeight = Display.main.systemHeight > 0 ? Display.main.systemHeight : Screen.currentResolution.height;

            if (lWidth <= 0 || lHeight <= 0)
            {
                lWidth = FALLBACK_PC_WIDTH;
                lHeight = FALLBACK_PC_HEIGHT;
            }

            Screen.SetResolution(lWidth, lHeight, FullScreenMode.FullScreenWindow);
#endif
        }

        private void TogglePhoneResolution()
        {
            isPhoneMode = !isPhoneMode;

#if UNITY_EDITOR
            ResponsiveUI.SetDebugPhoneMode(isPhoneMode);
#else
            if (isPhoneMode)
                Screen.SetResolution(PHONE_DEBUG_WIDTH, PHONE_DEBUG_HEIGHT, FullScreenMode.Windowed);
            else
                ApplyDesktopFullscreen();
#endif
        }
    }
}
