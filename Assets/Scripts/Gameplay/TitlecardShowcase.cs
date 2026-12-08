
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using UnityEngine;

namespace Com.IsartDigital.Rush
{
    public class TitlecardShowcase : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private TickManager tickManager;

        [Header("Orbit")]
        [SerializeField] private float startYaw = -35f;
        [SerializeField] private float orbitSpeed = 7f;

        private void OnEnable()
        {
            GameState.SetBase(EGameState.Titlecard);
        }

        private void Start()
        {
            if (CameraManager.Instance != null)
            {
                CameraManager.Instance.SetPivot(cameraPivot);
                CameraManager.Instance.SetYaw(startYaw);
            }

            tickManager.PlayTime();
        }

        private void Update()
        {
            if (CameraManager.Instance == null || GameState.Current == EGameState.Settings || GameState.Current == EGameState.Credits)
                return;

            if (Interactor.Instance != null && Interactor.Instance.PressState != EPressState.None)
                return;

            CameraManager.Instance.AddYaw(orbitSpeed * Time.deltaTime);
        }
    }
}
