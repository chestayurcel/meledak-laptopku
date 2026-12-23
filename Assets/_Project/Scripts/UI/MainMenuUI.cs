using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Aetherfall
{
    public sealed class MainMenuUI : MonoBehaviour
    {
        public TMP_Text title, tagline;
        public Button play, guide, settings, quit;
        public GuideUI guidePanel;
        public SettingsUI settingsPanel;

        private void Awake()
        {
            UIControls.ScaleCanvas(this);
            title.text = "Aetherfall";
            tagline.text = "Combine Elements. Hold the Nexus.";
            guidePanel.Close();
            settingsPanel.Close();
            UIControls.Bind(play, "Play", SceneController.LoadLevelSelect);
            UIControls.Bind(guide, GuideUI.MenuLabel, guidePanel.Open);
            UIControls.Bind(settings, "Settings", () => settingsPanel.Open(true));
            UIControls.Bind(quit, "Quit", SceneController.Quit);
        }
    }

    // Tombol anak dan pengendalinya dibuat bersama. Pasang aksinya sekali di Awake.
    internal static class UIControls
    {
        public static void ScaleCanvas(Component owner)
        {
            var scaler = owner.GetComponentInParent<CanvasScaler>();
            if (scaler == null) return;
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
        }

        public static void Bind(Button button, string caption, UnityAction action)
        {
            Caption(button, caption);
            button.onClick.AddListener(ClickSound);
            button.onClick.AddListener(action);
        }

        public static void Caption(Button button, string caption)
        {
            var label = button.GetComponentInChildren<TMP_Text>(true);
            if (label != null) label.text = caption;
        }

        private static void ClickSound()
        {
            var audio = AudioManager.Instance;
            if (audio != null) audio.PlaySfx(audio.SFX_UI_Click);
        }

        public static void Fill(Image bar, int current, int maximum)
        {
            bar.type = Image.Type.Filled;
            bar.fillMethod = Image.FillMethod.Horizontal;
            bar.fillOrigin = (int)Image.OriginHorizontal.Left;
            bar.fillAmount = maximum > 0 ? Mathf.Clamp01((float)current / maximum) : 0f;
        }
    }
}
