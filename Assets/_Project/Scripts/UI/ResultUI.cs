using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Aetherfall
{
    public sealed class ResultUI : MonoBehaviour
    {
        public GameManager game;
        public GameObject panel;
        public TMP_Text title, score, details, criteria, newRecord;
        public Button next, replay, levelSelect, mainMenu;

        private void Awake()
        {
            UIControls.Bind(next, "Next Stage", () => SceneController.LoadStage(game.stage + 1));
            UIControls.Bind(replay, "Replay", SceneController.RestartStage);
            UIControls.Bind(levelSelect, "Level Select", SceneController.LoadLevelSelect);
            UIControls.Bind(mainMenu, "Main Menu", SceneController.LoadMainMenu);
        }

        private void OnEnable()
        {
            game.OnGameEnded += Show;
            if (game.IsFinished) Show(game.IsVictory);
            else panel.SetActive(false);
        }

        private void OnDisable()
        {
            if (game != null) game.OnGameEnded -= Show;
        }

        private void Show(bool victory)
        {
            title.text = victory ? "STAGE CLEAR" : "NEXUS FALLEN";
            score.text = $"Score  {game.Score:N0}";
            details.text = victory ? $"Stars  {game.Stars} / 3" : $"Wave reached  {game.spawner.CurrentWave}";
            criteria.text = "Nexus HP     3 stars  20     2 stars  11-19     1 star  1-10";
            criteria.gameObject.SetActive(victory);
            newRecord.text = "New High Score!";
            newRecord.gameObject.SetActive(victory && game.IsNewHighScore);
            next.gameObject.SetActive(victory && game.stage < SaveData.StageCount);
            mainMenu.gameObject.SetActive(!victory);
            UIControls.Caption(replay, victory ? "Replay" : "Retry");
            panel.SetActive(true);
        }
    }
}
