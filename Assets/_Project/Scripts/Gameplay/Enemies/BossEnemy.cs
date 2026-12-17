using System.Collections;
using UnityEngine;

namespace Aetherfall
{
    public sealed class BossEnemy : Enemy
    {
        public override float ControlMultiplier => 0.5f;
        private WaveDataSO.BossConfig config;
        private bool hasSummoned;

        protected override void Configure(int stage)
        {
            config = Spawner.CurrentWaveData.boss;
            baseSpeed = 1f;
            MaxHealth = config.maxHealth;
            NexusDamage = config.nexusDamage;
            ManaReward = 150;
            ScoreReward = 500;
        }

        protected override void OnSpawn() => StartCoroutine(ArcaneSurge());

        private IEnumerator ArcaneSurge()
        {
            const float duration = 2.5f;
            yield return new WaitForSeconds(config.surgeInterval);
            while (IsAlive)
            {
                Elements.ClearEffects();
                speedMultiplier = 1.5f;
                var audio = AudioManager.Instance;
                if (audio != null) audio.PlaySfx(audio.SFX_Boss_Surge);
                yield return new WaitForSeconds(duration);
                speedMultiplier = 1f;
                // Interval dihitung dari awal Surge sebelumnya.
                yield return new WaitForSeconds(Mathf.Max(0f, config.surgeInterval - duration));
            }
        }

        protected override void OnSurvivedHit()
        {
            if (hasSummoned || Health * 2 >= MaxHealth) return;
            hasSummoned = true;
            var audio = AudioManager.Instance;
            if (audio != null) audio.PlaySfx(audio.SFX_Boss_Summon);

            for (int i = 0; i < config.summonCount; i++)
            {
                float angle = i * Mathf.PI * 2f / config.summonCount;
                Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * 0.35f;
                Spawner.SpawnSummon(config.summonPrefab, transform.position + offset, WaypointIndex);
            }
        }
    }
}
