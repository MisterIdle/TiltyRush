
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Audio;

namespace Com.IsartDigital.Rush
{
    public class AudioManager : MonoBehaviour
    {
        public enum AudioType
        {
            None,

            CubeSpawn,
            CubeStep,
            CubeLand,
            CubeWallBump,
            CubeSaved,
            CubeFail,
            CubeTeleport,
            CubeTeleportOut,
            CubeSplit,
            CubeFall,
            CubeCollision,
            CubeDespawn,

            TilePlace,
            TileRemove,
            TileArrow,
            TileConveyor,
            TileStop,
            TileHover,

            SlotSelect,
            SolveStart,
            SolveStop,
            AlertPing,

            GameStart,
            LevelSwipe,
            LevelBounce,
            LevelEnter,
            LevelExit,
            LevelBoing,
            LevelBuildTick,
            LevelUnbuildTick,
            CameraWhoosh,
            LevelReset,
            LevelVictory,
            LevelLose,

            UiClick,
            UiOpen,
            UiClose,
            UiHover,
            SliderTick,
            UiError,
            UiConfirm,
            UiWarning
        }

        private static AudioManager instance;
        public static AudioManager Instance
        {
            get => instance;
            private set => instance = value;
        }

        [Header("Mixer")]
        [SerializeField] private AudioMixer audioMixer;
        [SerializeField] private string musicMixer = "Music";
        [SerializeField] private string sfxMixer = "SFX";
        [SerializeField] private string musicVolumeParam = "MusicVolume";
        [SerializeField] private string sfxVolumeParam = "SfxVolume";

        [Header("Cube")]
        [SerializeField] private AudioClip cubeSpawn;
        [SerializeField] private AudioClip[] cubeStep;
        [SerializeField] private AudioClip cubeLand;
        [SerializeField] private AudioClip cubeWallBump;
        [SerializeField] private AudioClip cubeSaved;
        [SerializeField] private AudioClip cubeFail;
        [SerializeField] private AudioClip cubeTeleport;
        [SerializeField] private AudioClip cubeTeleportOut;
        [SerializeField] private AudioClip cubeSplit;
        [SerializeField] private AudioClip cubeFall;
        [SerializeField] private AudioClip cubeCollision;
        [SerializeField] private AudioClip cubeDespawn;

        [Header("Tile")]
        [SerializeField] private AudioClip tilePlace;
        [SerializeField] private AudioClip tileRemove;
        [SerializeField] private AudioClip tileArrow;
        [SerializeField] private AudioClip tileConveyor;
        [SerializeField] private AudioClip tileStop;
        [SerializeField] private AudioClip tileHover;

        [Header("Gameplay")]
        [SerializeField] private AudioClip slotSelect;
        [SerializeField] private AudioClip solveStart;
        [SerializeField] private AudioClip solveStop;
        [SerializeField] private AudioClip alertPing;

        [Header("Level Selector & Flow")]
        [SerializeField] private AudioClip gameStart;
        [SerializeField] private AudioClip levelSwipe;
        [SerializeField] private AudioClip levelBounce;
        [SerializeField] private AudioClip levelEnter;
        [SerializeField] private AudioClip levelExit;
        [SerializeField] private AudioClip levelBoing;
        [SerializeField] private AudioClip levelBuildTick;
        [SerializeField] private AudioClip levelUnbuildTick;
        [SerializeField] private AudioClip cameraWhoosh;
        [SerializeField] private AudioClip levelReset;
        [SerializeField] private AudioClip levelVictory;
        [SerializeField] private AudioClip levelLose;

        [Header("UI")]
        [SerializeField] private AudioClip uiClick;
        [SerializeField] private AudioClip uiOpen;
        [SerializeField] private AudioClip uiClose;
        [SerializeField] private AudioClip uiHover;
        [SerializeField] private AudioClip sliderTick;
        [SerializeField] private AudioClip uiError;
        [SerializeField] private AudioClip uiConfirm;
        [SerializeField] private AudioClip uiWarning;

        [Header("Music")]
        [SerializeField] private AudioClip[] musicTracks;

        private struct AudioConfig
        {
            public float Cooldown;
            public float VolumeScale;
            public float PitchJitter;
            public bool IsGameplay;

            public AudioConfig(float pCooldown, float pVolumeScale, float pPitchJitter, bool pIsGameplay)
            {
                Cooldown = pCooldown;
                VolumeScale = pVolumeScale;
                PitchJitter = pPitchJitter;
                IsGameplay = pIsGameplay;
            }
        }

        private Dictionary<AudioType, float> lastPlayTimes = new Dictionary<AudioType, float>();
        private Dictionary<AudioType, AudioConfig> audioConfigs = new Dictionary<AudioType, AudioConfig>();

        private AudioSource musicSource;
        private AudioSource[] sfxPool;
        private Sequence buildCascadeSeq;
        private Tween musicResumeTween;
        private enum EMusicState
        {
            Stopped,
            Playing,
            PausedForJingle
        }

        private Tween musicFadeTween;
        private int sfxPoolIndex;
        private int currentMusicIndex;
        private EMusicState musicState = EMusicState.Stopped;
        private bool loopPlaylist = true;
        private bool musicUsesMixer;
        private bool sfxUsesMixer;

        private float musicVolume = DEFAULT_VOLUME;
        private float sfxVolume = DEFAULT_VOLUME;

        private const float DEFAULT_VOLUME = 1f;
        private const float ZERO_VOLUME = 0f;
        private const float DEFAULT_PITCH = 1f;
        private const float NO_PITCH_OVERRIDE = 0f;
        private const float NO_COOLDOWN = 0f;
        private const float NO_PITCH_JITTER = 0f;
        private const float MIN_LINEAR_VOLUME = 0.0001f;
        private const float DECIBEL_MULTIPLIER = 20f;
        private const float MUTED_DECIBELS = -80f;
        private const float JINGLE_RESUME_DELAY = 0.2f;
        private const float MUSIC_RESUME_FADE = 0.4f;
        private const int SFX_POOL_SIZE = 10;
        private const int BUILD_CASCADE_STEPS = 3;
        private const float BUILD_CASCADE_DURATION = 0.3f;
        private const float BUILD_PITCH_START = 0.9f;
        private const float BUILD_PITCH_END = 1.25f;
        private const float UNBUILD_PITCH_START = 1.2f;
        private const float UNBUILD_PITCH_END = 0.85f;
        private const float STEP_COOLDOWN = 0.2f;
        private const float TRIGGER_COOLDOWN = 0.15f;
        private const float CONVEYOR_COOLDOWN = 0.2f;
        private const float EVENT_COOLDOWN = 0.1f;
        private const float FAIL_COOLDOWN = 0.25f;
        private const float BOUNCE_COOLDOWN = 0.1f;
        private const float SPAWN_COOLDOWN = 0.15f;
        private const float HOVER_COOLDOWN = 0.1f;
        private const float UI_HOVER_COOLDOWN = 0.1f;
        private const float SLIDER_COOLDOWN = 0.1f;
        private const float CASCADE_TICK_COOLDOWN = 0.1f;
        private const float HOVER_VOLUME_SCALE = 0.12f;
        private const float UI_HOVER_VOLUME_SCALE = 0.15f;
        private const float SLIDER_VOLUME_SCALE = 0.2f;
        private const float STEP_VOLUME_SCALE = 0.15f;
        private const float BUILD_VOLUME_SCALE = 0.25f;
        private const float DESPAWN_VOLUME_SCALE = 0.25f;
        private const float CONVEYOR_VOLUME_SCALE = 0.3f;
        private const float FALL_VOLUME_SCALE = 0.35f;
        private const float ALERT_VOLUME_SCALE = 0.4f;
        private const float BOUNCE_VOLUME_SCALE = 0.4f;
        private const float SOFT_VOLUME_SCALE = 0.45f;
        private const float UI_CLICK_VOLUME_SCALE = 0.55f;
        private const float MEDIUM_VOLUME_SCALE = 0.6f;
        private const float COLLISION_VOLUME_SCALE = 0.7f;
        private const float INTERACT_VOLUME_SCALE = 0.7f;
        private const float JINGLE_VOLUME_SCALE = 0.8f;
        private const float HIGHLIGHT_VOLUME_SCALE = 0.8f;
        private const float PITCH_JITTER_SMALL = 0.04f;
        private const float PITCH_JITTER_MEDIUM = 0.06f;

        private static AudioConfig DEFAULT_AUDIO_CONFIG = new AudioConfig(NO_COOLDOWN, HIGHLIGHT_VOLUME_SCALE, NO_PITCH_JITTER, false);

        public float MusicVolume => musicVolume;
        public float SfxVolume => sfxVolume;

        private void Awake()
        {
            if (instance != null)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);

            musicVolume = SaveManager.GetMusicVolume();
            sfxVolume = SaveManager.GetSfxVolume();

            BuildAudioConfigs();
            SetupAudioSources();
            ApplyVolumes();

            if (musicTracks != null && musicTracks.Length > 0)
                PlayMusic();
        }

        private void BuildAudioConfigs()
        {
            audioConfigs.Clear();

            audioConfigs[AudioType.CubeSpawn] = new AudioConfig(SPAWN_COOLDOWN, SOFT_VOLUME_SCALE, PITCH_JITTER_SMALL, true);
            audioConfigs[AudioType.CubeStep] = new AudioConfig(STEP_COOLDOWN, STEP_VOLUME_SCALE, PITCH_JITTER_MEDIUM, true);
            audioConfigs[AudioType.CubeLand] = new AudioConfig(TRIGGER_COOLDOWN, SOFT_VOLUME_SCALE, PITCH_JITTER_SMALL, true);
            audioConfigs[AudioType.CubeWallBump] = new AudioConfig(TRIGGER_COOLDOWN, MEDIUM_VOLUME_SCALE, PITCH_JITTER_MEDIUM, true);
            audioConfigs[AudioType.CubeSaved] = new AudioConfig(EVENT_COOLDOWN, HIGHLIGHT_VOLUME_SCALE, NO_PITCH_JITTER, true);
            audioConfigs[AudioType.CubeFail] = new AudioConfig(FAIL_COOLDOWN, HIGHLIGHT_VOLUME_SCALE, NO_PITCH_JITTER, true);
            audioConfigs[AudioType.CubeTeleport] = new AudioConfig(EVENT_COOLDOWN, HIGHLIGHT_VOLUME_SCALE, NO_PITCH_JITTER, true);
            audioConfigs[AudioType.CubeTeleportOut] = new AudioConfig(EVENT_COOLDOWN, HIGHLIGHT_VOLUME_SCALE, NO_PITCH_JITTER, true);
            audioConfigs[AudioType.CubeSplit] = new AudioConfig(EVENT_COOLDOWN, INTERACT_VOLUME_SCALE, PITCH_JITTER_SMALL, true);
            audioConfigs[AudioType.CubeFall] = new AudioConfig(TRIGGER_COOLDOWN, FALL_VOLUME_SCALE, NO_PITCH_JITTER, true);
            audioConfigs[AudioType.CubeCollision] = new AudioConfig(TRIGGER_COOLDOWN, COLLISION_VOLUME_SCALE, NO_PITCH_JITTER, true);
            audioConfigs[AudioType.CubeDespawn] = new AudioConfig(TRIGGER_COOLDOWN, DESPAWN_VOLUME_SCALE, NO_PITCH_JITTER, true);

            audioConfigs[AudioType.TilePlace] = new AudioConfig(NO_COOLDOWN, INTERACT_VOLUME_SCALE, PITCH_JITTER_SMALL, true);
            audioConfigs[AudioType.TileRemove] = new AudioConfig(NO_COOLDOWN, INTERACT_VOLUME_SCALE, PITCH_JITTER_SMALL, true);
            audioConfigs[AudioType.TileArrow] = new AudioConfig(TRIGGER_COOLDOWN, MEDIUM_VOLUME_SCALE, PITCH_JITTER_SMALL, true);
            audioConfigs[AudioType.TileConveyor] = new AudioConfig(CONVEYOR_COOLDOWN, CONVEYOR_VOLUME_SCALE, PITCH_JITTER_SMALL, true);
            audioConfigs[AudioType.TileStop] = new AudioConfig(TRIGGER_COOLDOWN, MEDIUM_VOLUME_SCALE, PITCH_JITTER_SMALL, true);
            audioConfigs[AudioType.TileHover] = new AudioConfig(HOVER_COOLDOWN, HOVER_VOLUME_SCALE, NO_PITCH_JITTER, true);

            audioConfigs[AudioType.SlotSelect] = new AudioConfig(NO_COOLDOWN, INTERACT_VOLUME_SCALE, PITCH_JITTER_SMALL, true);
            audioConfigs[AudioType.SolveStart] = new AudioConfig(NO_COOLDOWN, HIGHLIGHT_VOLUME_SCALE, NO_PITCH_JITTER, true);
            audioConfigs[AudioType.SolveStop] = new AudioConfig(NO_COOLDOWN, HIGHLIGHT_VOLUME_SCALE, NO_PITCH_JITTER, true);
            audioConfigs[AudioType.AlertPing] = new AudioConfig(FAIL_COOLDOWN, ALERT_VOLUME_SCALE, NO_PITCH_JITTER, true);

            audioConfigs[AudioType.GameStart] = new AudioConfig(NO_COOLDOWN, JINGLE_VOLUME_SCALE, NO_PITCH_JITTER, false);
            audioConfigs[AudioType.LevelSwipe] = new AudioConfig(NO_COOLDOWN, HIGHLIGHT_VOLUME_SCALE, NO_PITCH_JITTER, false);
            audioConfigs[AudioType.LevelBounce] = new AudioConfig(BOUNCE_COOLDOWN, BOUNCE_VOLUME_SCALE, NO_PITCH_JITTER, false);
            audioConfigs[AudioType.LevelEnter] = new AudioConfig(NO_COOLDOWN, MEDIUM_VOLUME_SCALE, NO_PITCH_JITTER, false);
            audioConfigs[AudioType.LevelExit] = new AudioConfig(NO_COOLDOWN, MEDIUM_VOLUME_SCALE, NO_PITCH_JITTER, false);
            audioConfigs[AudioType.LevelBoing] = new AudioConfig(NO_COOLDOWN, JINGLE_VOLUME_SCALE, NO_PITCH_JITTER, false);
            audioConfigs[AudioType.LevelBuildTick] = new AudioConfig(CASCADE_TICK_COOLDOWN, BUILD_VOLUME_SCALE, NO_PITCH_JITTER, false);
            audioConfigs[AudioType.LevelUnbuildTick] = new AudioConfig(CASCADE_TICK_COOLDOWN, BUILD_VOLUME_SCALE, NO_PITCH_JITTER, false);
            audioConfigs[AudioType.CameraWhoosh] = new AudioConfig(NO_COOLDOWN, JINGLE_VOLUME_SCALE, NO_PITCH_JITTER, false);
            audioConfigs[AudioType.LevelReset] = new AudioConfig(NO_COOLDOWN, JINGLE_VOLUME_SCALE, NO_PITCH_JITTER, false);
            audioConfigs[AudioType.LevelVictory] = new AudioConfig(NO_COOLDOWN, JINGLE_VOLUME_SCALE, NO_PITCH_JITTER, false);
            audioConfigs[AudioType.LevelLose] = new AudioConfig(NO_COOLDOWN, JINGLE_VOLUME_SCALE, NO_PITCH_JITTER, false);

            audioConfigs[AudioType.UiClick] = new AudioConfig(NO_COOLDOWN, UI_CLICK_VOLUME_SCALE, NO_PITCH_JITTER, false);
            audioConfigs[AudioType.UiOpen] = new AudioConfig(NO_COOLDOWN, UI_CLICK_VOLUME_SCALE, NO_PITCH_JITTER, false);
            audioConfigs[AudioType.UiClose] = new AudioConfig(NO_COOLDOWN, UI_CLICK_VOLUME_SCALE, NO_PITCH_JITTER, false);
            audioConfigs[AudioType.UiHover] = new AudioConfig(UI_HOVER_COOLDOWN, UI_HOVER_VOLUME_SCALE, NO_PITCH_JITTER, false);
            audioConfigs[AudioType.SliderTick] = new AudioConfig(SLIDER_COOLDOWN, SLIDER_VOLUME_SCALE, NO_PITCH_JITTER, false);
            audioConfigs[AudioType.UiError] = new AudioConfig(NO_COOLDOWN, JINGLE_VOLUME_SCALE, NO_PITCH_JITTER, false);
            audioConfigs[AudioType.UiConfirm] = new AudioConfig(NO_COOLDOWN, JINGLE_VOLUME_SCALE, NO_PITCH_JITTER, false);
            audioConfigs[AudioType.UiWarning] = new AudioConfig(NO_COOLDOWN, JINGLE_VOLUME_SCALE, NO_PITCH_JITTER, false);
        }

        private AudioConfig GetAudioConfig(AudioType pType)
        {
            if (audioConfigs.TryGetValue(pType, out AudioConfig lConfig))
                return lConfig;

            return DEFAULT_AUDIO_CONFIG;
        }

        private void Start()
        {
            ApplyVolumes();
        }

        private void Update()
        {
            if (musicState != EMusicState.Playing || musicSource == null || musicSource.isPlaying)
                return;

            if (musicTracks == null || musicTracks.Length <= 1)
            {
                musicState = EMusicState.Stopped;
                return;
            }

            int lNextIndex = currentMusicIndex + 1;
            if (lNextIndex >= musicTracks.Length)
            {
                if (!loopPlaylist)
                {
                    musicState = EMusicState.Stopped;
                    return;
                }

                lNextIndex = 0;
            }

            PlayTrackAt(lNextIndex);
        }

        private void OnApplicationPause(bool pPaused)
        {
            if (pPaused)
                SaveManager.SaveIfDirty();
        }

        private void OnApplicationQuit()
        {
            SaveManager.SaveIfDirty();
        }

        private void OnDestroy()
        {
            SaveManager.SaveIfDirty();

            if (instance == this)
                instance = null;

            buildCascadeSeq?.Kill();
            buildCascadeSeq = null;
            musicResumeTween?.Kill();
            musicResumeTween = null;
            musicFadeTween?.Kill();
            musicFadeTween = null;
        }

        private void SetupAudioSources()
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.outputAudioMixerGroup = FindMixerGroup(musicMixer);

            AudioMixerGroup lSfxGroup = FindMixerGroup(sfxMixer);
            sfxPool = new AudioSource[SFX_POOL_SIZE];
            for (int lI = 0; lI < SFX_POOL_SIZE; lI++)
            {
                AudioSource lSource = gameObject.AddComponent<AudioSource>();
                lSource.playOnAwake = false;
                lSource.loop = false;
                lSource.outputAudioMixerGroup = lSfxGroup;
                sfxPool[lI] = lSource;
            }
        }

        private AudioMixerGroup FindMixerGroup(string pGroupName)
        {
            if (audioMixer == null || string.IsNullOrEmpty(pGroupName))
                return null;

            AudioMixerGroup[] lGroups = audioMixer.FindMatchingGroups(pGroupName);
            return lGroups.Length > 0 ? lGroups[0] : null;
        }

        public void Play(AudioType pType)
        {
            Play(pType, NO_PITCH_OVERRIDE);
        }

        public void Play(AudioType pType, float pPitchOverride)
        {
            if (pType == AudioType.None || sfxPool == null || sfxPool.Length == 0)
                return;

            AudioConfig lConfig = GetAudioConfig(pType);

            if (GameState.BaseState == EGameState.Titlecard && lConfig.IsGameplay)
                return;

            float lNow = Time.unscaledTime;
            if (lConfig.Cooldown > NO_COOLDOWN && lastPlayTimes.TryGetValue(pType, out float lLastTime) && lNow - lLastTime < lConfig.Cooldown)
                return;

            AudioClip lClip = GetClip(pType);
            if (lClip == null)
                return;

            lastPlayTimes[pType] = lNow;

            if (pType == AudioType.LevelVictory || pType == AudioType.LevelLose)
                PauseMusicForJingle(lClip.length);

            AudioSource lSource = sfxPool[sfxPoolIndex];
            sfxPoolIndex = (sfxPoolIndex + 1) % sfxPool.Length;

            float lPitch = pPitchOverride > NO_PITCH_OVERRIDE
                ? pPitchOverride
                : (lConfig.PitchJitter > NO_PITCH_JITTER ? DEFAULT_PITCH + Random.Range(-lConfig.PitchJitter, lConfig.PitchJitter) : DEFAULT_PITCH);

            lSource.pitch = lPitch;
            lSource.PlayOneShot(lClip, lConfig.VolumeScale);
        }

        private void PauseMusicForJingle(float pJingleLength)
        {
            if (musicSource == null)
                return;

            if (!musicSource.isPlaying && musicState != EMusicState.PausedForJingle)
                return;

            musicResumeTween?.Kill();
            musicFadeTween?.Kill();

            if (musicSource.isPlaying)
                musicSource.Pause();

            musicState = EMusicState.PausedForJingle;
            musicResumeTween = DOVirtual.DelayedCall(pJingleLength + JINGLE_RESUME_DELAY, ResumeMusicAfterJingle)
                .SetUpdate(true)
                .SetLink(gameObject);
        }

        private void ResumeMusicAfterJingle()
        {
            musicResumeTween = null;

            if (musicSource == null)
            {
                musicState = EMusicState.Stopped;
                return;
            }

            musicState = EMusicState.Playing;
            musicFadeTween?.Kill();
            musicSource.volume = ZERO_VOLUME;
            musicSource.UnPause();
            musicFadeTween = musicSource.DOFade(musicUsesMixer ? DEFAULT_VOLUME : musicVolume, MUSIC_RESUME_FADE)
                .SetEase(Ease.OutQuad)
                .SetUpdate(true)
                .SetLink(gameObject);
        }

        public void PlayBuildCascade(bool pAscending, int pSteps = BUILD_CASCADE_STEPS, float pDuration = BUILD_CASCADE_DURATION)
        {
            if (pSteps <= 0)
                return;

            buildCascadeSeq?.Kill();
            buildCascadeSeq = DOTween.Sequence()
                .SetUpdate(true)
                .SetLink(gameObject);

            AudioType lType = pAscending ? AudioType.LevelBuildTick : AudioType.LevelUnbuildTick;
            float lStartPitch = pAscending ? BUILD_PITCH_START : UNBUILD_PITCH_START;
            float lEndPitch = pAscending ? BUILD_PITCH_END : UNBUILD_PITCH_END;
            float lInterval = pSteps > 1 ? pDuration / pSteps : 0f;

            for (int lI = 0; lI < pSteps; lI++)
            {
                float lT = pSteps > 1 ? (float)lI / (pSteps - 1) : 0f;
                float lPitch = Mathf.Lerp(lStartPitch, lEndPitch, lT);

                buildCascadeSeq.InsertCallback(lI * lInterval, () => Play(lType, lPitch));
            }
        }

        private AudioClip GetClip(AudioType pType)
        {
            switch (pType)
            {
                case AudioType.CubeSpawn:
                    return cubeSpawn;

                case AudioType.CubeStep:
                    return Pick(cubeStep);

                case AudioType.CubeLand:
                    return cubeLand;

                case AudioType.CubeWallBump:
                    return cubeWallBump;

                case AudioType.CubeSaved:
                    return cubeSaved;

                case AudioType.CubeFail:
                    return cubeFail;

                case AudioType.CubeTeleport:
                    return cubeTeleport;

                case AudioType.CubeTeleportOut:
                    return cubeTeleportOut;

                case AudioType.CubeSplit:
                    return cubeSplit;

                case AudioType.CubeFall:
                    return cubeFall;

                case AudioType.CubeCollision:
                    return cubeCollision;

                case AudioType.CubeDespawn:
                    return cubeDespawn;

                case AudioType.TilePlace:
                    return tilePlace;

                case AudioType.TileRemove:
                    return tileRemove;

                case AudioType.TileArrow:
                    return tileArrow;

                case AudioType.TileConveyor:
                    return tileConveyor;

                case AudioType.TileStop:
                    return tileStop;

                case AudioType.TileHover:
                    return tileHover;

                case AudioType.SlotSelect:
                    return slotSelect;

                case AudioType.SolveStart:
                    return solveStart;

                case AudioType.SolveStop:
                    return solveStop;

                case AudioType.AlertPing:
                    return alertPing;

                case AudioType.GameStart:
                    return gameStart;

                case AudioType.LevelSwipe:
                    return levelSwipe;

                case AudioType.LevelBounce:
                    return levelBounce;

                case AudioType.LevelEnter:
                    return levelEnter;

                case AudioType.LevelExit:
                    return levelExit;

                case AudioType.LevelBoing:
                    return levelBoing;

                case AudioType.LevelBuildTick:
                    return levelBuildTick;

                case AudioType.LevelUnbuildTick:
                    return levelUnbuildTick;

                case AudioType.CameraWhoosh:
                    return cameraWhoosh;

                case AudioType.LevelReset:
                    return levelReset;

                case AudioType.LevelVictory:
                    return levelVictory;

                case AudioType.LevelLose:
                    return levelLose;

                case AudioType.UiClick:
                    return uiClick;

                case AudioType.UiOpen:
                    return uiOpen;

                case AudioType.UiClose:
                    return uiClose;

                case AudioType.UiHover:
                    return uiHover;

                case AudioType.SliderTick:
                    return sliderTick;

                case AudioType.UiError:
                    return uiError;

                case AudioType.UiConfirm:
                    return uiConfirm;

                case AudioType.UiWarning:
                    return uiWarning;

                default:
                    return null;
            }
        }

        private AudioClip Pick(AudioClip[] pList)
        {
            if (pList != null && pList.Length > 0)
                return pList[Random.Range(0, pList.Length)];

            return null;
        }

        public void PlayMusic(bool pLoop = true)
        {
            if (musicTracks == null || musicTracks.Length == 0)
                return;

            loopPlaylist = pLoop;

            if (musicSource != null && musicSource.isPlaying)
            {
                musicSource.loop = loopPlaylist && musicTracks.Length == 1;
                return;
            }

            PlayTrackAt(currentMusicIndex);
        }

        private void PlayTrackAt(int pStartIndex)
        {
            if (musicTracks == null || musicTracks.Length == 0 || musicSource == null)
                return;

            for (int lOffset = 0; lOffset < musicTracks.Length; lOffset++)
            {
                int lIndex = (pStartIndex + lOffset) % musicTracks.Length;
                AudioClip lClip = musicTracks[lIndex];
                if (lClip == null)
                    continue;

                currentMusicIndex = lIndex;
                musicSource.clip = lClip;
                musicSource.loop = loopPlaylist && musicTracks.Length == 1;
                musicSource.Play();
                musicState = EMusicState.Playing;
                return;
            }

            musicState = EMusicState.Stopped;
        }

        public void SetMusicVolume(float pVolume)
        {
            musicFadeTween?.Kill();
            musicVolume = Mathf.Clamp01(pVolume);
            SaveManager.SetMusicVolume(musicVolume, false);
            ApplyMusicVolume();
        }

        public void SetSfxVolume(float pVolume)
        {
            sfxVolume = Mathf.Clamp01(pVolume);
            SaveManager.SetSfxVolume(sfxVolume, false);
            ApplySfxVolume();
        }

        public void ResetVolumes()
        {
            SetMusicVolume(DEFAULT_VOLUME);
            SetSfxVolume(DEFAULT_VOLUME);
            SaveManager.Save();
        }

        private float LinearToDecibels(float pLinear)
        {
            if (pLinear <= MIN_LINEAR_VOLUME)
                return MUTED_DECIBELS;

            return Mathf.Log10(pLinear) * DECIBEL_MULTIPLIER;
        }

        private void ApplyVolumes()
        {
            ApplyMusicVolume();
            ApplySfxVolume();
        }

        private void ApplyMusicVolume()
        {
            musicUsesMixer = audioMixer != null
                && !string.IsNullOrEmpty(musicVolumeParam)
                && audioMixer.SetFloat(musicVolumeParam, LinearToDecibels(musicVolume));

            if (musicSource != null)
                musicSource.volume = musicUsesMixer ? DEFAULT_VOLUME : musicVolume;
        }

        private void ApplySfxVolume()
        {
            sfxUsesMixer = audioMixer != null
                && !string.IsNullOrEmpty(sfxVolumeParam)
                && audioMixer.SetFloat(sfxVolumeParam, LinearToDecibels(sfxVolume));

            if (sfxPool == null)
                return;

            float lSourceVolume = sfxUsesMixer ? DEFAULT_VOLUME : sfxVolume;
            for (int lI = 0; lI < sfxPool.Length; lI++)
            {
                if (sfxPool[lI] != null)
                    sfxPool[lI].volume = lSourceVolume;
            }
        }
    }
}
