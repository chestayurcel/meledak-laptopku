using System;
using UnityEngine;

namespace Aetherfall
{
    [RequireComponent(typeof(SphereCollider), typeof(Rigidbody))]
    public sealed class Nexus : MonoBehaviour
    {
        public const int MaxHealth = 20;
        public int Health { get; private set; } = MaxHealth;
        public event Action<int> OnNexusHealthChanged;

        private void Awake()
        {
            // Body kinematik hanya untuk menerima trigger. Gerak musuh memakai waypoint.
            var body = GetComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            GetComponent<SphereCollider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent<Enemy>(out var enemy) && enemy.IsAlive && enemy.Spawner.Nexus == this)
                enemy.ReachBase();
        }

        public void TakeDamage(int amount)
        {
            if (amount <= 0 || Health == 0) return;
            Health = Mathf.Max(0, Health - amount);
            var audio = AudioManager.Instance;
            if (audio != null) audio.PlaySfx(audio.SFX_Nexus_Hit);
            OnNexusHealthChanged?.Invoke(Health);
        }
    }
}
