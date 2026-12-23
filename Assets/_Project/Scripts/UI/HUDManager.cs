using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Aetherfall
{
    public sealed class HUDManager : MonoBehaviour
    {
        public GameManager game;
        public TMP_Text health, mana, score, wave, countdown, reactions;
        public Image healthBar;
        public Button startEarly, speed, pause;
        public EnemyWorldUI enemyUIPrefab;
        public FloatingText textPrefab;

        private void Awake()
        {
            UIControls.ScaleCanvas(this);
            UIControls.Bind(startEarly, "Start Wave Early", () => game.spawner.StartWaveEarly());
            UIControls.Bind(speed, "1x", BuildNode.ToggleSpeed);
            UIControls.Bind(pause, "Pause", BuildNode.TogglePause);
            reactions.text = GuideUI.ReactionList(false);
            reactions.alpha = 0.85f;
            reactions.raycastTarget = false;
        }

        private void OnEnable()
        {
            var spawner = game.spawner;
            game.nexus.OnNexusHealthChanged += ShowHealth;
            game.economy.OnManaChanged += ShowMana;
            game.OnScoreChanged += ShowScore;
            game.OnGameEnded += EndStage;
            BuildNode.OnSpeedChanged += ShowSpeed;
            BuildNode.OnPauseChanged += SetPaused;
            spawner.OnWaveChanged += ShowWave;
            spawner.OnWaveCountdownChanged += ShowCountdown;
            spawner.OnEnemySpawned += AttachEnemyUI;
            spawner.OnEnemyKilled += ShowReward;
            spawner.OnReactionTriggered += ShowReaction;

            ShowHealth(game.nexus.Health);
            ShowMana(game.economy.Mana);
            ShowScore(game.Score);
            ShowSpeed(BuildNode.PlaySpeed);
            ShowWave(spawner.CurrentWave, spawner.waves.Length);
            SetPaused(BuildNode.IsPaused);
            foreach (var enemy in spawner.ActiveEnemies) AttachEnemyUI(enemy);
        }

        private void OnDisable()
        {
            BuildNode.OnSpeedChanged -= ShowSpeed;
            BuildNode.OnPauseChanged -= SetPaused;
            if (game == null) return;
            game.OnScoreChanged -= ShowScore;
            game.OnGameEnded -= EndStage;
            if (game.nexus != null) game.nexus.OnNexusHealthChanged -= ShowHealth;
            if (game.economy != null) game.economy.OnManaChanged -= ShowMana;
            var spawner = game.spawner;
            if (spawner == null) return;
            spawner.OnWaveChanged -= ShowWave;
            spawner.OnWaveCountdownChanged -= ShowCountdown;
            spawner.OnEnemySpawned -= AttachEnemyUI;
            spawner.OnEnemyKilled -= ShowReward;
            spawner.OnReactionTriggered -= ShowReaction;
        }

        public static string NexusHealthLabel(int hp) => $"Aether Nexus   {hp} / {Nexus.MaxHealth}";

        private void ShowHealth(int hp)
        {
            health.text = NexusHealthLabel(hp);
            UIControls.Fill(healthBar, hp, Nexus.MaxHealth);
            healthBar.color = healthBar.fillAmount <= 0.25f ? new Color32(255, 78, 76, 255) :
                healthBar.fillAmount < 0.5f ? new Color32(255, 199, 61, 255) : new Color32(65, 218, 168, 255);
        }

        private void ShowMana(int value) => mana.text = $"Mana  {value:N0}";
        private void ShowScore(int value) => score.text = $"Score  {value:N0}";
        private void ShowSpeed(int value) => UIControls.Caption(speed, $"{value}x");
        private void ShowWave(int current, int total) => wave.text = $"Wave {current} / {total}";

        private void ShowCountdown(int seconds)
        {
            countdown.text = seconds > 0 ? $"Starts in {seconds}s" : "";
            startEarly.gameObject.SetActive(seconds > 0);
            startEarly.interactable = seconds > 0 && !BuildNode.IsPaused && !game.IsFinished;
        }

        private void SetPaused(bool paused)
        {
            speed.interactable = pause.interactable = !paused && !game.IsFinished;
            ShowCountdown(game.spawner.SecondsRemaining);
        }

        private void EndStage(bool victory)
        {
            ShowSpeed(1);
            SetPaused(false);
        }

        private void AttachEnemyUI(Enemy enemy)
        {
            if (enemyUIPrefab == null || enemy.GetComponentInChildren<EnemyWorldUI>(true) != null) return;
            var ui = Instantiate(enemyUIPrefab, enemy.transform, false);
            ui.gameObject.SetActive(true);
        }

        private void ShowReward(Enemy enemy)
        {
            if (textPrefab == null || enemy.ManaReward <= 0) return;
            var position = enemy.transform.position + Vector3.up * 1.6f;
            Instantiate(textPrefab, position, Quaternion.identity)
                .Show($"+{enemy.ManaReward} Mana", new Color32(103, 235, 255, 255));
        }

        private void ShowReaction(Vector3 position, string label)
        {
            if (textPrefab == null) return;
            var color = label switch
            {
                "SHATTER!" => ElementType.Frost.GetColor(),
                "OVERLOAD!" => ElementType.Ember.GetColor(),
                _ => ElementType.Storm.GetColor()
            };
            Instantiate(textPrefab, position + Vector3.up * 2.4f, Quaternion.identity).Show(label, color);
        }
    }
}
