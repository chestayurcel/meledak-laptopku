using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Aetherfall
{
    public sealed class SettingsUI : MonoBehaviour
    {
        public Slider bgm, sfx;
        public Toggle mute, fullscreen;
        public Button close, reset, confirm, cancel;
        public GameObject confirmation;
        public TMP_Text confirmationText;

        private bool fromMainMenu;

        private void Awake()
        {
            UIControls.Bind(close, "Back", Close);
            UIControls.Bind(reset, "Reset Progress", () => confirmation.SetActive(fromMainMenu));
            UIControls.Bind(confirm, "Reset", ConfirmReset);
            UIControls.Bind(cancel, "Cancel", () => confirmation.SetActive(false));
            confirmationText.text = "Reset all stages, stars and high scores? This cannot be undone.";
            bgm.minValue = sfx.minValue = 0f;
            bgm.maxValue = sfx.maxValue = 1f;
            bgm.onValueChanged.AddListener(value => { if (AudioManager.Instance != null) AudioManager.Instance.SetBgmVolume(value); });
            sfx.onValueChanged.AddListener(value => { if (AudioManager.Instance != null) AudioManager.Instance.SetSfxVolume(value); });
            mute.onValueChanged.AddListener(value => { if (AudioManager.Instance != null) AudioManager.Instance.SetMuted(value); });
            fullscreen.onValueChanged.AddListener(SceneController.SetFullscreen);
        }

        public void Open(bool mainMenu)
        {
            fromMainMenu = mainMenu;
            gameObject.SetActive(true);
            var data = SaveSystem.Current.Data;
            bgm.SetValueWithoutNotify(data.bgmVolume);
            sfx.SetValueWithoutNotify(data.sfxVolume);
            mute.SetIsOnWithoutNotify(data.muted);
            fullscreen.SetIsOnWithoutNotify(data.fullscreen);
            bgm.interactable = sfx.interactable = mute.interactable = AudioManager.Instance != null;
            reset.gameObject.SetActive(fromMainMenu);
            confirmation.SetActive(false);
        }

        private void ConfirmReset()
        {
            if (!fromMainMenu || !confirmation.activeInHierarchy) return;
            SaveSystem.Current.ResetProgress();
            confirmation.SetActive(false);
        }

        public void Close()
        {
            confirmation.SetActive(false);
            gameObject.SetActive(false);
        }
    }
}
