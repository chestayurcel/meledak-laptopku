using System;
using UnityEngine;

namespace Aetherfall
{
    [RequireComponent(typeof(SphereCollider), typeof(ElementalHandler))]
    public class Enemy : MonoBehaviour
    {
        public enum Kind { VoidWisp, CorruptedSentinel, ObsidianGolem }
        public Kind kind;

        public WaveSpawner Spawner { get; private set; }
        public ElementalHandler Elements { get; private set; }
        public int WaypointIndex { get; private set; }
        public int MaxHealth { get; protected set; }
        public int Health { get; private set; }
        public int NexusDamage { get; protected set; }
        public int ManaReward { get; protected set; }
        public int ScoreReward { get; protected set; }
        public bool IsAlive { get; private set; }
        public event Action<int, int> OnHealthChanged;

        protected float baseSpeed;
        protected float speedMultiplier = 1f;
        public virtual float ControlMultiplier => 1f;
        public float Speed => !IsAlive || Elements.IsStunned ? 0f :
            baseSpeed * speedMultiplier * (1f - Elements.SlowFraction);

        internal void Initialize(WaveSpawner spawner, int waypointIndex, bool summoned)
        {
            Spawner = spawner;
            WaypointIndex = waypointIndex;
            Elements = GetComponent<ElementalHandler>();
            Elements.Initialize(this, spawner.reactions);
            Configure(spawner.Stage);
            if (summoned) ManaReward = 0;
            Health = MaxHealth;
            IsAlive = true;
            OnSpawn();
        }

        protected virtual void Configure(int stage)
        {
            // Hadiah per musuh lebih kecil pada stage dengan lebih banyak musuh.
            var (wispMana, sentinelMana, golemMana) = stage switch
            {
                1 => (8, 12, 30),
                2 => (7, 10, 25),
                _ => (5, 8, 18)
            };
            (baseSpeed, MaxHealth, NexusDamage, ManaReward, ScoreReward) = kind switch
            {
                Kind.VoidWisp => (3.2f, stage == 1 ? 48 : stage == 2 ? 65 : 80, 1, wispMana, 15),
                Kind.CorruptedSentinel => (2f, stage == 1 ? 120 : stage == 2 ? 160 : 200, 1, sentinelMana, 25),
                _ => (1.2f, stage == 1 ? 450 : stage == 2 ? 600 : 750, 2, golemMana, 75)
            };

            // BossEnemy mengatur HP dan kecepatannya sendiri melalui override Configure.
            var wave = Spawner.CurrentWaveData;
            MaxHealth = Mathf.Max(1, (MaxHealth * wave.enemyHealthPercent + 50) / 100);
            baseSpeed = baseSpeed * wave.enemySpeedPercent / 100f;
        }

        protected virtual void OnSpawn() { }
        protected virtual void OnSurvivedHit() { }

        protected void Update()
        {
            if (!IsAlive) return;
            float distance = Speed * Time.deltaTime;
            var points = Spawner.path.points;

            // Sisa jarak diteruskan ke segmen berikutnya, termasuk saat kecepatan 2x.
            while (distance > 0f)
            {
                Vector3 target = points[WaypointIndex].position;
                Vector3 delta = target - transform.position;
                if (delta.sqrMagnitude > 0.000001f)
                    transform.rotation = Quaternion.LookRotation(delta);

                transform.position = Vector3.MoveTowards(transform.position, target, distance);
                distance -= delta.magnitude;
                if (transform.position != target) break;
                if (++WaypointIndex == points.Length)
                {
                    // Cadangan bila trigger terlewati saat frame lambat.
                    ReachBase();
                    break;
                }
            }
        }

        public void ReceiveHit(TowerDataSO tower, int level)
        {
            if (!IsAlive || tower == null) return;
            var stats = tower.GetLevel(level);
            Elements.ApplyHit(tower.element, level, stats);
            TakeDamage(stats.damage);
        }

        // Damage reaksi dan Burn tidak memasang aura baru.
        public void TakeDamage(int amount)
        {
            if (!IsAlive || amount <= 0) return;
            Health = Mathf.Max(0, Health - amount);
            OnHealthChanged?.Invoke(Health, MaxHealth);
            if (!IsAlive) return;
            if (Health == 0) Resolve(true);
            else OnSurvivedHit();
        }

        internal void ReachBase() => Resolve(false);

        private void Resolve(bool killed)
        {
            if (!IsAlive) return;
            Despawn();
            Spawner.Resolve(this, killed);
        }

        internal void Despawn()
        {
            IsAlive = false;
            StopAllCoroutines();
            Elements.ClearEffects();
            GetComponent<Collider>().enabled = false;
            Destroy(gameObject);
        }
    }
}
