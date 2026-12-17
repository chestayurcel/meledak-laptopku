using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Aetherfall
{
    public sealed class LevelSelectUI : MonoBehaviour
    {
        [Serializable]
        public class StageCard
        {
            public TMP_Text title, waves, stars, highScore;
            public Button play;
        }

        public TMP_Text totalStars;
        public StageCard[] cards = { new(), new(), new() };
        public Button back;

        private void Awake()
        {
            UIControls.ScaleCanvas(this);
            UIControls.Bind(back, "Back", SceneController.LoadMainMenu);
            for (int i = 0; i < cards.Length; i++)
            {
                int stage = i + 1;
                UIControls.Bind(cards[i].play, "Play", () => SceneController.LoadStage(stage));
            }
        }

        private void OnEnable()
        {
            var save = SaveSystem.Current;
            int total = 0;
            for (int i = 0; i < SaveData.StageCount; i++)
            {
                var best = save.Data.stages[i];
                total += best.stars;
                if (i >= cards.Length) continue;
                var card = cards[i];
                bool unlocked = save.IsUnlocked(i + 1);
                card.title.text = i switch { 0 => "Outer Courtyard", 1 => "Inner Sanctum", _ => "Abyssal Core" };
                card.waves.text = i == 2 ? "7 waves" : "5 waves";
                card.stars.text = $"Stars  {best.stars} / 3";
                card.highScore.text = $"High Score  {best.highScore:N0}";
                card.play.interactable = unlocked;
                UIControls.Caption(card.play, unlocked ? "Play" : "Locked");
            }
            totalStars.text = $"Stars  {total} / {SaveData.StageCount * 3}";
        }
    }
}
