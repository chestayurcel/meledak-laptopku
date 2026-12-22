using System;
using UnityEngine;

namespace Aetherfall
{
    public sealed class GameManager : MonoBehaviour
    {
        [Range(1, SaveData.StageCount)] public int stage = 1;
        public EconomyManager economy;
        public Nexus nexus;
        public WaveSpawner spawner;

        public int Score { get; private set; }
        public int Stars { get; private set; }
        public bool IsFinished { get; private set; }
        public bool IsVictory { get; private set; }
        public bool IsNewHighScore { get; private set; }

        public event Action<int> OnScoreChanged;
        public event Action<bool> OnGameEnded;

        private void Start()
        {
            if (economy == null || nexus == null || spawner == null)
            {
                Debug.LogError("Hubungkan EconomyManager, Nexus, dan WaveSpawner di GameManager.", this);
                return;
            }

            nexus.OnNexusHealthChanged += CheckNexus;
            spawner.OnEnemyKilled += RewardKill;
            spawner.OnEnemyReachedBase += DamageNexus;
            spawner.OnAllWavesCleared += Win;

            economy.Initialize(stage switch { 1 => 200, 2 => 240, _ => 280 });
            OnScoreChanged?.Invoke(Score);
            if (!spawner.Begin(stage, nexus, economy))
                Debug.LogError("Periksa waypoint, reaksi, dan prefab tiap wave di WaveSpawner.", spawner);
        }

        private void OnDestroy()
        {
            if (nexus != null) nexus.OnNexusHealthChanged -= CheckNexus;
            if (spawner == null) return;
            spawner.OnEnemyKilled -= RewardKill;
            spawner.OnEnemyReachedBase -= DamageNexus;
            spawner.OnAllWavesCleared -= Win;
        }

        private void RewardKill(Enemy enemy)
        {
            if (IsFinished) return;
            economy.AddMana(enemy.ManaReward);
            Score += enemy.ScoreReward;
            OnScoreChanged?.Invoke(Score);
            var audio = AudioManager.Instance;
            if (audio != null)
                audio.PlaySfx(enemy is BossEnemy ? audio.SFX_Boss_Death : audio.SFX_Enemy_Death);
        }

        private void DamageNexus(Enemy enemy) => nexus.TakeDamage(enemy.NexusDamage);

        private void CheckNexus(int hp)
        {
            if (hp == 0) Finish(false);
        }

        private void Win() => Finish(nexus.Health > 0);

        public static int CalculateStars(int health) =>
            health <= 0 ? 0 : health == Nexus.MaxHealth ? 3 : health >= 11 ? 2 : 1;

        private void Finish(bool victory)
        {
            if (IsFinished) return;
            IsFinished = true;
            IsVictory = victory;
            SceneController.ResetTimeScale();
            spawner.StopStage();

            if (victory)
            {
                Stars = CalculateStars(nexus.Health);
                IsNewHighScore = SaveSystem.Current.RecordVictory(stage, Score, Stars);
            }

            var audio = AudioManager.Instance;
            if (audio != null)
                audio.PlaySfx(victory ? audio.SFX_Stage_Victory : audio.SFX_Stage_GameOver);
            OnGameEnded?.Invoke(victory);
        }
    }
}
