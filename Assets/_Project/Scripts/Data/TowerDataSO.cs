using System;
using UnityEngine;

namespace Aetherfall
{
    [CreateAssetMenu(menuName = "Aetherfall/Tower Data")]
    public sealed class TowerDataSO : ScriptableObject
    {
        public const int MaxLevel = 3;

        [Serializable]
        public struct LevelStats
        {
            [Tooltip("Biaya membangun atau naik satu level, bukan biaya kumulatif.")]
            [Min(1)] public int cost;
            [Min(0)] public int sellValue;
            [Min(1)] public int damage;
            [Min(0.01f)] public float fireInterval;
            [Min(0.1f)] public float range;

            [Header("Frost")]
            [Range(0f, 1f)] public float slowFraction;
            [Min(0f)] public float slowDuration;

            [Header("Ember")]
            [Min(0)] public int burnDamagePerSecond;
            [Min(0f)] public float burnDuration;
            [Min(0f)] public float splashRadius;

            [Header("Storm")]
            [Tooltip("Termasuk target utama, mengikuti level Storm yang terlibat.")]
            [Min(0)] public int superconductTargets;

            public LevelStats(int cost, int sellValue, int damage, float fireInterval, float range) : this()
            {
                this.cost = cost;
                this.sellValue = sellValue;
                this.damage = damage;
                this.fireInterval = fireInterval;
                this.range = range;
            }
        }

        [Tooltip("Pilih elemen lalu gunakan menu Terapkan nilai awal untuk mengisi statistik.")]
        public ElementType element = ElementType.Frost;
        public string displayName;
        public LevelStats level1, level2, level3;

        private void OnEnable()
        {
            if (string.IsNullOrEmpty(displayName) && level1.cost == 0)
                ApplyDefaults();
        }

        // Hanya untuk data baru atau atas permintaan. Perubahan Inspector tetap tersimpan.
        [ContextMenu("Terapkan nilai awal")]
        public void ApplyDefaults()
        {
            switch (element)
            {
                case ElementType.Frost:
                    displayName = "Frost Spire";
                    level1 = new(70, 49, 10, 0.65f, 5.5f) { slowFraction = 0.25f, slowDuration = 3f };
                    level2 = new(85, 109, 18, 0.55f, 6.2f) { slowFraction = 0.35f, slowDuration = 3.5f };
                    level3 = new(130, 200, 28, 0.45f, 7f) { slowFraction = 0.45f, slowDuration = 4f };
                    break;
                case ElementType.Ember:
                    displayName = "Ember Mortar";
                    level1 = new(100, 70, 22, 1.5f, 6f) { burnDamagePerSecond = 6, burnDuration = 4f, splashRadius = 2.2f };
                    level2 = new(120, 154, 38, 1.4f, 6.7f) { burnDamagePerSecond = 10, burnDuration = 4f, splashRadius = 2.7f };
                    level3 = new(180, 280, 62, 1.25f, 7.5f) { burnDamagePerSecond = 16, burnDuration = 4.5f, splashRadius = 3.3f };
                    break;
                case ElementType.Storm:
                    displayName = "Storm Obelisk";
                    level1 = new(110, 77, 40, 1.65f, 6.5f) { superconductTargets = 3 };
                    level2 = new(135, 172, 72, 1.5f, 7.3f) { superconductTargets = 4 };
                    level3 = new(200, 312, 125, 1.35f, 8.2f) { superconductTargets = 5 };
                    break;
            }
        }

        public LevelStats GetLevel(int level) => level switch
        {
            1 => level1,
            2 => level2,
            3 => level3,
            _ => throw new ArgumentOutOfRangeException(nameof(level))
        };
    }
}
