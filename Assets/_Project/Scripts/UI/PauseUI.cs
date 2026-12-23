using UnityEngine;
using UnityEngine.UI;

namespace Aetherfall
{
    public sealed class PauseUI : MonoBehaviour
    {
        public GameManager game;
        public GameObject panel;
        public Button resume, restart, guide, settings, levelSelect;
        public GuideUI guidePanel;
        public SettingsUI settingsPanel;

        private void Awake()
        {
            UIControls.Bind(resume, "Resume", BuildNode.TogglePause);
            UIControls.Bind(restart, "Restart Stage", SceneController.RestartStage);
            UIControls.Bind(guide, GuideUI.MenuLabel, guidePanel.Open);
            UIControls.Bind(settings, "Settings", () => settingsPanel.Open(false));
            UIControls.Bind(levelSelect, "Level Select", SceneController.LoadLevelSelect);
        }

        private void OnEnable()
        {
            BuildNode.OnPauseChanged += Show;
            game.OnGameEnded += EndStage;
            Show(BuildNode.IsPaused);
        }

        private void OnDisable()
        {
            BuildNode.OnPauseChanged -= Show;
            if (game != null) game.OnGameEnded -= EndStage;
        }

        private void EndStage(bool victory) => Show(false);

        private void Show(bool paused)
        {
            guidePanel.Close();
            settingsPanel.Close();
            panel.SetActive(paused && !game.IsFinished);
        }
    }
}
