using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Aetherfall
{
    [DisallowMultipleComponent]
    public sealed class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Musik")]
        public AudioClip BGM_Menu, BGM_Gameplay, BGM_Boss;

        [Header("Antarmuka dan menara")]
        public AudioClip SFX_UI_Click, SFX_UI_Error, SFX_UI_WaveStart;
        public AudioClip SFX_Tower_Build, SFX_Tower_Upgrade, SFX_Tower_Sell;
        public AudioClip SFX_Atk_Frost, SFX_Atk_Ember, SFX_Atk_Storm;

        [Header("Reaksi dan pertempuran")]
        public AudioClip SFX_React_Shatter, SFX_React_Superconduct, SFX_React_Overload;
        public AudioClip SFX_Enemy_Death, SFX_Nexus_Hit;
        public AudioClip SFX_Boss_Warning, SFX_Boss_Surge, SFX_Boss_Summon, SFX_Boss_Death;
        public AudioClip SFX_Stage_Victory, SFX_Stage_GameOver;

        private AudioSource bgm;
        private AudioSource sfx;
        private Coroutine pendingSave;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            bgm = gameObject.AddComponent<AudioSource>();
            sfx = gameObject.AddComponent<AudioSource>();
            bgm.playOnAwake = sfx.playOnAwake = false;
            bgm.loop = true;
            var settings = SaveSystem.Current.Data;
            bgm.volume = settings.bgmVolume;
            sfx.volume = settings.sfxVolume;
            bgm.mute = sfx.mute = settings.muted;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy()
        {
            if (Instance != this) return;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            if (pendingSave != null) SaveSystem.Current.Save();
            Instance = null;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            bool menu = scene.name == SceneController.MainMenu || scene.name == SceneController.LevelSelect;
            PlayBgm(menu ? BGM_Menu : BGM_Gameplay);
        }

        public void PlayBgm(AudioClip clip)
        {
            if (bgm.clip == clip && bgm.isPlaying) return;
            bgm.Stop();
            bgm.clip = clip;
            if (clip != null) bgm.Play();
        }

        public void SetBossMusic(bool active) =>
            PlayBgm(active && BGM_Boss != null ? BGM_Boss : BGM_Gameplay);

        public void PlaySfx(AudioClip clip)
        {
            if (clip != null && !sfx.mute) sfx.PlayOneShot(clip);
        }

        public void SetBgmVolume(float value)
        {
            SaveSystem.Current.Data.bgmVolume = bgm.volume = Mathf.Clamp01(value);
            ScheduleSave();
        }

        public void SetSfxVolume(float value)
        {
            SaveSystem.Current.Data.sfxVolume = sfx.volume = Mathf.Clamp01(value);
            ScheduleSave();
        }

        public void SetMuted(bool muted)
        {
            SaveSystem.Current.Data.muted = bgm.mute = sfx.mute = muted;
            ScheduleSave();
        }

        // Tunggu slider berhenti bergerak. Tetap bekerja saat game dijeda.
        private void ScheduleSave()
        {
            if (pendingSave != null) StopCoroutine(pendingSave);
            pendingSave = StartCoroutine(SaveAfterDelay());
        }

        private IEnumerator SaveAfterDelay()
        {
            yield return new WaitForSecondsRealtime(0.4f);
            SaveSystem.Current.Save();
            pendingSave = null;
        }
    }
}
