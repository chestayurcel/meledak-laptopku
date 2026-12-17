using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Aetherfall
{
    public sealed class WaveSpawner : MonoBehaviour
    {
        public const int EarlyBonus = 15;
        public const int CountdownSeconds = 10;

        public WaypointPath path;
        public WaveDataSO[] waves = Array.Empty<WaveDataSO>();
        public ReactionConfigSO reactions;
        [Header("Efek opsional")]
        public ParticleSystem shatterPrefab;
        public LineRenderer lightningPrefab;

        public int Stage { get; private set; }
        public Nexus Nexus { get; private set; }
        public int CurrentWave { get; private set; }
        public WaveDataSO CurrentWaveData => CurrentWave > 0 ? waves[CurrentWave - 1] : null;
        public int SecondsRemaining { get; private set; }
        public bool CanStartEarly => SecondsRemaining > 0;
        public BossEnemy CurrentBoss { get; private set; }
        public bool BossWarning { get; private set; }
        public IReadOnlyCollection<Enemy> ActiveEnemies => active;

        public event Action<int, int> OnWaveChanged;
        public event Action<int> OnWaveCountdownChanged;
        public event Action<bool> OnBossWarningChanged;
        public event Action<BossEnemy> OnBossSpawned;
        public event Action<int, int> OnBossHealthChanged;
        public event Action OnBossRemoved;
        public event Action<Enemy> OnEnemySpawned, OnEnemyKilled, OnEnemyReachedBase;
        public event Action<Vector3, string> OnReactionTriggered;
        public event Action OnAllWavesCleared;

        private readonly HashSet<Enemy> active = new();
        private EconomyManager economy;
        private Coroutine sequence;

        internal bool Begin(int stage, Nexus nexus, EconomyManager wallet)
        {
            if (sequence != null || path == null || !path.IsValid || reactions == null ||
                waves == null || waves.Length == 0 || !Array.TrueForAll(waves, ValidWave))
                return false;

            Stage = stage;
            Nexus = nexus;
            economy = wallet;
            sequence = StartCoroutine(RunWaves());
            return true;
        }

        private static bool ValidWave(WaveDataSO wave)
        {
            if (wave == null || wave.groups == null || (!wave.HasBoss && wave.groups.Length == 0))
                return false;
            foreach (var group in wave.groups)
            {
                if (group.count < 1 || group.prefab == null ||
                    !group.prefab.TryGetComponent<Enemy>(out var enemy) || enemy is BossEnemy)
                    return false;
            }

            if (!wave.HasBoss) return true;
            var boss = wave.boss;
            return boss.prefab.TryGetComponent<BossEnemy>(out _) && boss.maxHealth > 0 &&
                   (boss.summonCount == 0 || (boss.summonPrefab != null &&
                    boss.summonPrefab.TryGetComponent<Enemy>(out var wisp) &&
                    wisp is not BossEnemy && wisp.kind == Enemy.Kind.VoidWisp));
        }

        public bool StartWaveEarly()
        {
            if (!CanStartEarly || Time.timeScale == 0f) return false;
            SecondsRemaining = 0;
            economy.AddMana(EarlyBonus);
            OnWaveCountdownChanged?.Invoke(0);
            return true;
        }

        private IEnumerator RunWaves()
        {
            for (int i = 0; i < waves.Length; i++)
            {
                CurrentWave = i + 1;
                var wave = waves[i];
                OnWaveChanged?.Invoke(CurrentWave, waves.Length);
                yield return Countdown();
                var audio = AudioManager.Instance;
                if (audio != null) audio.PlaySfx(audio.SFX_UI_WaveStart);

                // Jeda hanya di antara dua musuh. Warning dimulai segera setelah spawn terakhir.
                bool first = true;
                var interval = new WaitForSeconds(wave.spawnInterval);
                foreach (var group in wave.groups)
                {
                    for (int j = 0; j < group.count; j++)
                    {
                        if (!first) yield return interval;
                        Spawn(group.prefab, path.SpawnPosition, 1, false);
                        first = false;
                    }
                }

                if (wave.HasBoss)
                {
                    SetWarning(true);
                    if (audio != null) audio.PlaySfx(audio.SFX_Boss_Warning);
                    yield return new WaitForSeconds(Mathf.Clamp(wave.boss.spawnDelay, 2.5f, 3f));
                    SetWarning(false);
                    Spawn(wave.boss.prefab, path.SpawnPosition, 1, false);
                }

                // Summon ikut terhitung, termasuk setelah Boss mati.
                while (active.Count > 0) yield return null;
                economy.AddMana(wave.manaBonus);
            }

            sequence = null;
            OnAllWavesCleared?.Invoke();
        }

        private IEnumerator Countdown()
        {
            float end = Time.time + CountdownSeconds;
            SecondsRemaining = CountdownSeconds;
            OnWaveCountdownChanged?.Invoke(SecondsRemaining);
            while (SecondsRemaining > 0)
            {
                yield return null;
                if (!CanStartEarly) break;
                int seconds = Mathf.Max(0, Mathf.CeilToInt(end - Time.time));
                if (seconds == SecondsRemaining) continue;
                SecondsRemaining = seconds;
                OnWaveCountdownChanged?.Invoke(seconds);
            }
        }

        private void SetWarning(bool visible)
        {
            BossWarning = visible;
            OnBossWarningChanged?.Invoke(visible);
        }

        internal void SpawnSummon(GameObject prefab, Vector3 position, int waypointIndex) =>
            Spawn(prefab, position, waypointIndex, true);

        private void Spawn(GameObject prefab, Vector3 position, int waypointIndex, bool summoned)
        {
            var enemy = Instantiate(prefab, position, Quaternion.identity).GetComponent<Enemy>();
            enemy.gameObject.SetActive(true);
            enemy.Initialize(this, waypointIndex, summoned);
            active.Add(enemy);
            if (enemy is BossEnemy boss)
            {
                CurrentBoss = boss;
                boss.OnHealthChanged += BossHealthChanged;
                var audio = AudioManager.Instance;
                if (audio != null) audio.SetBossMusic(true);
                OnBossSpawned?.Invoke(boss);
            }
            OnEnemySpawned?.Invoke(enemy);
        }

        internal void ShowReaction(Enemy enemy, string label) =>
            OnReactionTriggered?.Invoke(enemy.transform.position, label);

        private void BossHealthChanged(int hp, int max) => OnBossHealthChanged?.Invoke(hp, max);

        private void RemoveBoss()
        {
            CurrentBoss.OnHealthChanged -= BossHealthChanged;
            CurrentBoss = null;
            var audio = AudioManager.Instance;
            if (audio != null) audio.SetBossMusic(false);
            OnBossRemoved?.Invoke();
        }

        internal void Resolve(Enemy enemy, bool killed)
        {
            if (!active.Remove(enemy)) return;
            if (enemy == CurrentBoss) RemoveBoss();
            if (killed) OnEnemyKilled?.Invoke(enemy);
            else OnEnemyReachedBase?.Invoke(enemy);
        }

        internal void StopStage()
        {
            if (sequence != null) StopCoroutine(sequence);
            sequence = null;
            if (BossWarning) SetWarning(false);
            SecondsRemaining = 0;
            OnWaveCountdownChanged?.Invoke(0);
            if (CurrentBoss != null) RemoveBoss();
            foreach (var enemy in active) enemy.Despawn();
            active.Clear();
        }
    }
}
