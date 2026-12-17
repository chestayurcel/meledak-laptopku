using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Aetherfall
{
    [RequireComponent(typeof(SphereCollider), typeof(Rigidbody))]
    public abstract class BaseTower : MonoBehaviour
    {
        public TowerDataSO data;
        [Tooltip("Opsional. Jika kosong, child Visual akan menghadap target.")]
        public Transform turret;
        public Transform muzzle;

        public int Level { get; private set; } = 1;
        public TowerDataSO.LevelStats Stats => data.GetLevel(Level);
        public bool IsMaxLevel => Level >= TowerDataSO.MaxLevel;
        public Enemy Target { get; private set; }

        private readonly HashSet<Enemy> candidates = new();
        private BuildNode node;
        private SphereCollider sensor;
        private Transform visual;
        private Vector3 originalScale;
        private float nextShot;
        private Coroutine pulse;

        internal void Initialize(BuildNode owner)
        {
            node = owner;
            // Kinematik hanya untuk event trigger, tanpa gaya atau gravitasi.
            var body = GetComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            sensor = GetComponent<SphereCollider>();
            sensor.isTrigger = true;

            visual = transform.Find("Visual");
            if (visual != null) originalScale = visual.localScale;
            if (turret == null) turret = visual;
            ApplyLevel();
        }

        internal void Upgrade()
        {
            if (IsMaxLevel) return;
            Level++;
            ApplyLevel();
        }

        private void ApplyLevel()
        {
            sensor.radius = Stats.range;
            if (visual == null) return;
            if (pulse != null) StopCoroutine(pulse);
            pulse = StartCoroutine(ScaleVisual());
        }

        private IEnumerator ScaleVisual()
        {
            const float duration = 0.18f;
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                if (visual == null) yield break;
                visual.localScale = originalScale * Mathf.Lerp(0.8f, 1f, t / duration);
                yield return null;
            }
            if (visual != null) visual.localScale = originalScale;
            pulse = null;
        }

        // Gunakan sensor utama di root Enemy agar collider tambahan tidak menggandakan deteksi.
        protected void OnTriggerEnter(Collider other)
        {
            if (other is SphereCollider && other.TryGetComponent<Enemy>(out var enemy)) candidates.Add(enemy);
        }

        protected void OnTriggerExit(Collider other)
        {
            if (other is SphereCollider && other.TryGetComponent<Enemy>(out var enemy)) candidates.Remove(enemy);
        }

        protected void Update()
        {
            if (node == null || node.game == null || node.game.IsFinished || Time.timeScale == 0f) return;

            Target = PickTarget();
            if (Target == null) return;

            if (turret != null)
            {
                Vector3 direction = Target.transform.position - turret.position;
                direction.y = 0f;
                if (direction.sqrMagnitude > 0.000001f)
                    turret.rotation = Quaternion.Slerp(turret.rotation, Quaternion.LookRotation(direction),
                        1f - Mathf.Exp(-12f * Time.deltaTime));
            }

            if (Time.time < nextShot) return;
            nextShot = Time.time + Stats.fireInterval;
            Attack();
        }

        private Enemy PickTarget()
        {
            // Musuh yang dihancurkan bisa hilang tanpa mengirim OnTriggerExit.
            candidates.RemoveWhere(static e => e == null || !e.IsAlive);
            Enemy best = null;
            float remaining = float.PositiveInfinity;
            float range = sensor.radius;
            foreach (var enemy in candidates)
            {
                if (enemy.Spawner != node.game.spawner ||
                    (enemy.transform.position - transform.position).sqrMagnitude > range * range) continue;

                // Dahulukan segmen terjauh, lalu jarak tersisa terpendek ke waypoint berikutnya.
                int index = enemy.WaypointIndex;
                Vector3 next = enemy.Spawner.path.points[index].position;
                float distance = (next - enemy.transform.position).sqrMagnitude;
                if (best != null && (index < best.WaypointIndex ||
                    (index == best.WaypointIndex && distance >= remaining))) continue;
                best = enemy;
                remaining = distance;
            }
            return best;
        }

        protected abstract void Attack();

        protected void Fire(AudioClip clip, float splashRadius = 0f)
        {
            var pool = node.projectilePool;
            if (pool == null) return;
            Vector3 origin = muzzle != null ? muzzle.position : transform.position + Vector3.up;
            var shot = pool.Get(origin, Quaternion.identity);
            if (shot == null) return;
            shot.GetComponent<Projectile>().Launch(pool, Target, data, Level, splashRadius);
            var audio = AudioManager.Instance;
            if (audio != null) audio.PlaySfx(clip);
        }
    }
}
