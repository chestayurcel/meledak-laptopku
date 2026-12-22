using System;
using UnityEngine;

namespace Aetherfall
{
    [CreateAssetMenu(menuName = "Aetherfall/Wave Data")]
    public sealed class WaveDataSO : ScriptableObject
    {
        [Serializable]
        public struct EnemyGroup
        {
            public GameObject prefab;
            [Min(1)] public int count;
        }

        [Serializable]
        public struct BossConfig
        {
            [Tooltip("Kosongkan bila wave ini tidak memiliki Boss.")]
            public GameObject prefab;
            [Min(1)] public int maxHealth;
            [Min(1)] public int nexusDamage;
            [Range(2.5f, 3f)] public float spawnDelay;
            [Min(0.1f)] public float surgeInterval;
            public GameObject summonPrefab;
            [Min(0)] public int summonCount;
        }

        public EnemyGroup[] groups = Array.Empty<EnemyGroup>();
        [Min(0.01f)] public float spawnInterval = 1f;
        [Min(0)] public int manaBonus;
        [Header("Musuh reguler dan Wisp panggilan (100 = nilai dasar)")]
        [Min(1)] public int enemyHealthPercent = 100;
        [Min(1)] public int enemySpeedPercent = 100;
        public BossConfig boss = new()
        {
            maxHealth = 2600, nexusDamage = 5, spawnDelay = 2.5f, surgeInterval = 8f, summonCount = 3
        };

        public bool HasBoss => boss.prefab != null;
    }
}
