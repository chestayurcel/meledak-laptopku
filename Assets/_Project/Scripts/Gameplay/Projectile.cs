using System.Collections.Generic;
using UnityEngine;

namespace Aetherfall
{
    [RequireComponent(typeof(SphereCollider))]
    public sealed class Projectile : MonoBehaviour, IPoolable
    {
        [Min(1f)] public float speed = 18f;
        public Enemy Target { get; private set; }

        private ObjectPool pool;
        private TowerDataSO data;
        private int level;
        private float splashRadius;
        private readonly HashSet<Enemy> victims = new();
        private Renderer visual;
        private MaterialPropertyBlock tint;

        private void Awake()
        {
            GetComponent<SphereCollider>().isTrigger = true;
            var model = transform.Find("Visual");
            if (model != null) visual = model.GetComponentInChildren<Renderer>();
        }

        // Simpan level saat ditembakkan agar upgrade atau penjualan tidak mengubah peluru.
        public void Launch(ObjectPool source, Enemy target, TowerDataSO tower, int shotLevel, float radius)
        {
            pool = source;
            Target = target;
            data = tower;
            level = shotLevel;
            splashRadius = radius;

            if (visual == null) return;
            tint ??= new MaterialPropertyBlock();
            visual.GetPropertyBlock(tint);
            var color = data.element.GetColor();
            tint.SetColor("_Color", color);
            tint.SetColor("_BaseColor", color);
            visual.SetPropertyBlock(tint);
        }

        private void Update()
        {
            if (pool == null) return;
            if (Target == null || !Target.IsAlive)
            {
                pool.Release(gameObject);
                return;
            }

            if (Time.timeScale == 0f) return;
            Vector3 destination = Target.transform.position;
            Vector3 direction = destination - transform.position;
            if (direction.sqrMagnitude > 0.000001f)
                transform.rotation = Quaternion.LookRotation(direction);

            transform.position = Vector3.MoveTowards(transform.position, destination, speed * Time.deltaTime);
            if (transform.position != destination) return;

            if (splashRadius > 0f) Explode(destination);
            else Target.ReceiveHit(data, level);
            pool.Release(gameObject);
        }

        private void Explode(Vector3 center)
        {
            // Ambil daftar korban sebelum damage agar satu musuh dengan dua collider hanya terkena sekali.
            victims.Add(Target);
            foreach (var other in Physics.OverlapSphere(center, splashRadius))
            {
                if (other.TryGetComponent<Enemy>(out var enemy) && enemy.IsAlive &&
                    enemy.Spawner == Target.Spawner &&
                    (enemy.transform.position - center).sqrMagnitude <= splashRadius * splashRadius)
                    victims.Add(enemy);
            }

            foreach (var enemy in victims)
                if (enemy != null && enemy.IsAlive) enemy.ReceiveHit(data, level);
        }

        public void ResetForPool()
        {
            Target = null;
            pool = null;
            data = null;
            level = 0;
            splashRadius = 0f;
            victims.Clear();
        }
    }
}
