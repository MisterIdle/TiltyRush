
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

namespace Com.IsartDigital.Rush
{
    public enum EGameState
    {
        Titlecard,
        LevelSelector,
        Gameplay,
        TutorialPlace,
        TutorialExplain,
        Settings,
        Credits
    }

    public static class GameState
    {
        public static EGameState Current { get; private set; } = EGameState.Titlecard;
        public static EGameState BaseState { get; private set; } = EGameState.Titlecard;

        private static EGameState stateBeforeMenu = EGameState.Titlecard;

        public static void SetBase(EGameState pState)
        {
            BaseState = pState;

            if (Current != EGameState.Settings && Current != EGameState.Credits)
                Current = pState;
            else
                stateBeforeMenu = pState;
        }

        public static void SetGameplaySubState(EGameState pState)
        {
            if (Current != EGameState.Settings && Current != EGameState.Credits)
                Current = pState;
            else
                stateBeforeMenu = pState;
        }

        public static void OpenMenu(EGameState pMenuState)
        {
            if (Current != EGameState.Settings && Current != EGameState.Credits)
                stateBeforeMenu = Current;

            Current = pMenuState;
        }

        public static void CloseMenu()
        {
            Current = stateBeforeMenu;
        }
    }
}
