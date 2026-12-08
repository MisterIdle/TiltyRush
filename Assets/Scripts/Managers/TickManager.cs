
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System;
using UnityEngine;

namespace Com.IsartDigital.Rush
{
    public class TickManager : MonoBehaviour
    {
        private static TickManager instance;
        public static TickManager Instance
        {
            get => instance;
            private set => instance = value;
        }

        public Action OnTick;
        public Action<uint> OnPreviewTick;
        public Action OnReset;

        [Header("Timing")]
        [SerializeField] private float timeBetweenTick = 1f;
        [SerializeField] private float previewTimeBetweenTick = 0.35f;
        [SerializeField] private float defaultTimeScale = 1f;

        private float timeScale = 1f;
        private float elapsedTime;
        private float previewElapsedTime;
        private float ratio;

        private uint currentPreviewTick;
        private uint maxPreviewCycleTick;

        private bool paused = true;
        private bool menuPaused = false;

        private const uint PREVIEW_CYCLE_PAUSE_TICKS = 2;
        private const float MIN_TIME_SCALE = 0.01f;
        private const float DEFAULT_DURATION_SCALE = 1f;

        public static float DurationScale => instance != null ? instance.GetDurationScale() : DEFAULT_DURATION_SCALE;

        public float Ratio
        {
            get => ratio;
            private set => ratio = value;
        }

        public float TimeScale => timeScale;
        public float TimeBetweenTick => timeBetweenTick;
        public float PreviewTimeBetweenTick => previewTimeBetweenTick;

        private void Awake()
        {
            if (instance != null)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            timeScale = defaultTimeScale;
        }

        private void OnEnable()
        {
            Subscribe();
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        private void Start()
        {
            Subscribe();
        }

        private void OnDestroy()
        {
            Unsubscribe();

            if (instance == this)
                instance = null;
        }

        private void Subscribe()
        {
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnModeChanged -= HandleModeChanged;
                LevelManager.Instance.OnModeChanged += HandleModeChanged;
            }

            if (MapManager.Instance != null)
            {
                MapManager.Instance.OnMapCleared -= ResetPreviewCycleBounds;
                MapManager.Instance.OnMapCleared += ResetPreviewCycleBounds;
            }
        }

        private void Unsubscribe()
        {
            if (LevelManager.Instance != null)
                LevelManager.Instance.OnModeChanged -= HandleModeChanged;

            if (MapManager.Instance != null)
                MapManager.Instance.OnMapCleared -= ResetPreviewCycleBounds;
        }

        private void Update()
        {
            if (menuPaused)
                return;

            if (paused)
            {
                UpdatePreviewTick();
                return;
            }

            elapsedTime += Time.deltaTime * timeScale;

            if (elapsedTime >= timeBetweenTick)
            {
                OnTick?.Invoke();
                elapsedTime = 0f;
            }

            Ratio = elapsedTime / timeBetweenTick;
        }

        private void UpdatePreviewTick()
        {
            if (LevelManager.Instance == null || LevelManager.Instance.CurrentMode != EMode.Reflection)
                return;

            previewElapsedTime += Time.deltaTime;

            if (previewElapsedTime < previewTimeBetweenTick)
                return;

            previewElapsedTime = 0f;
            OnPreviewTick?.Invoke(currentPreviewTick);

            currentPreviewTick++;
            if (currentPreviewTick > maxPreviewCycleTick)
                currentPreviewTick = 0;
        }

        public void RegisterPreviewCycleEnd(uint pLastSpawnTick)
        {
            uint lCycleEnd = pLastSpawnTick + PREVIEW_CYCLE_PAUSE_TICKS;
            if (lCycleEnd > maxPreviewCycleTick)
                maxPreviewCycleTick = lCycleEnd;
        }

        private void ResetPreviewCycleBounds()
        {
            currentPreviewTick = 0;
            maxPreviewCycleTick = 0;
        }

        private void HandleModeChanged()
        {
            switch (LevelManager.Instance.CurrentMode)
            {
                case EMode.Reflection:
                    ResetTime();
                    break;

                case EMode.Solve:
                    PlayTime();
                    break;

                case EMode.Fail:
                case EMode.Victory:
                    PauseTime();
                    break;
            }
        }

        public float GetDurationScale() => DEFAULT_DURATION_SCALE / Mathf.Max(MIN_TIME_SCALE, timeScale);

        public void PlayTime() => paused = false;

        public void PauseTime() => paused = true;

        public void SetMenuPaused(bool pPaused) => menuPaused = pPaused;

        public void ResetTime()
        {
            elapsedTime = 0f;
            previewElapsedTime = 0f;
            currentPreviewTick = 0;
            ratio = 0f;
            timeScale = defaultTimeScale;
            paused = true;

            OnReset?.Invoke();
        }

        public void SetTimeScale(float pTimeScale)
        {
            timeScale = Mathf.Max(0f, pTimeScale);
        }
    }
}
