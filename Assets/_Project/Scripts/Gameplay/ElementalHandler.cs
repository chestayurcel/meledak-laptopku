using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Aetherfall
{
    public sealed class ElementalHandler : MonoBehaviour
    {
        public ElementType Aura { get; private set; }
        public float SlowFraction { get; private set; }
        public bool IsStunned => stun != null;
        public bool IsBurning => burn != null;
        public bool OnCooldown => cooldown != null;
        public event Action<ElementType> OnAuraChanged;

        private Enemy owner;
        private ReactionConfigSO config;
        private Coroutine auraTimer, chill, burn, stun, cooldown;
        private int stormTargets;
        private int reactionFrame = -1;
        private int burnDamage;
        private float burnUntil, stunUntil;

        internal void Initialize(Enemy enemy, ReactionConfigSO settings)
        {
            owner = enemy;
            config = settings;
        }

        internal void ApplyHit(ElementType element, int level, TowerDataSO.LevelStats stats)
        {
            if (element == ElementType.None || !owner.IsAlive) return;

            if (element == ElementType.Frost)
            {
                StopTimer(ref chill);
                SlowFraction = stats.slowFraction * owner.ControlMultiplier;
                chill = StartCoroutine(Chill(stats.slowDuration));
            }
            else if (element == ElementType.Ember)
            {
                // Refresh durasi tanpa menunda tick berikutnya.
                burnDamage = stats.burnDamagePerSecond;
                burnUntil = Time.time + stats.burnDuration;
                burn ??= StartCoroutine(Burn());
            }

            // Selama cooldown, damage dan efek dasar tetap berlaku tanpa memasang aura baru.
            if (OnCooldown || reactionFrame == Time.frameCount) return;
            if (element == ElementType.Storm) stormTargets = stats.superconductTargets;

            StopTimer(ref auraTimer);
            if (Aura == ElementType.None || Aura == element)
            {
                auraTimer = StartCoroutine(ExpireAura());
                SetAura(element);
                return;
            }

            // Kunci reaksi sebelum event atau damage lain dapat memicu hit kedua.
            reactionFrame = Time.frameCount;
            cooldown = StartCoroutine(ReactionCooldown());
            ElementType previous = Aura;
            SetAura(ElementType.None);
            var reaction = config.GetLevel(level);
            var audio = AudioManager.Instance;

            // Dengan tiga elemen berbeda, pasangan ditentukan oleh elemen yang absen.
            if (previous != ElementType.Storm && element != ElementType.Storm)
            {
                ClearChill();
                if (audio != null) audio.PlaySfx(audio.SFX_React_Shatter);
                owner.Spawner.ShowReaction(owner, "SHATTER!");
                if (owner.Spawner.shatterPrefab != null)
                {
                    var fx = Instantiate(owner.Spawner.shatterPrefab, transform.position, Quaternion.identity);
                    fx.Play();
                    Destroy(fx.gameObject, fx.main.duration + fx.main.startLifetime.constantMax);
                }
                owner.TakeDamage(reaction.thermalShatterDamage);
            }
            else if (previous != ElementType.Ember && element != ElementType.Ember)
            {
                if (audio != null) audio.PlaySfx(audio.SFX_React_Superconduct);
                owner.Spawner.ShowReaction(owner, "SUPERCONDUCT!");
                Superconduct(reaction.superconductDamage);
            }
            else
            {
                if (audio != null) audio.PlaySfx(audio.SFX_React_Overload);
                owner.Spawner.ShowReaction(owner, "OVERLOAD!");
                Overload(reaction);
            }
        }

        private void Superconduct(int damage)
        {
            // Setiap lompatan mencari tetangga terdekat dari target terakhir.
            var targets = new List<Enemy> { owner };
            while (targets.Count < stormTargets)
            {
                Vector3 center = targets[targets.Count - 1].transform.position;
                Enemy nearest = null;
                float best = config.chainRadius * config.chainRadius;
                foreach (var other in Physics.OverlapSphere(center, config.chainRadius))
                {
                    if (!IsCandidate(other, targets, out var candidate)) continue;
                    float distance = (candidate.transform.position - center).sqrMagnitude;
                    if (distance > best) continue;
                    nearest = candidate;
                    best = distance;
                }
                if (nearest == null) break;
                targets.Add(nearest);
            }

            // Gambar di spawner agar garis tetap terlihat bila musuh utama mati.
            if (targets.Count > 1 && owner.Spawner.lightningPrefab != null)
                owner.Spawner.StartCoroutine(ShowLightning(targets));
            foreach (var target in targets) target.TakeDamage(damage);
        }

        private IEnumerator ShowLightning(List<Enemy> targets)
        {
            var line = Instantiate(owner.Spawner.lightningPrefab);
            line.useWorldSpace = true;
            line.positionCount = targets.Count;
            for (int i = 0; i < targets.Count; i++)
                line.SetPosition(i, targets[i].transform.position);
            yield return new WaitForSeconds(config.chainVisualDuration);
            if (line != null) Destroy(line.gameObject);
        }

        private void Overload(ReactionConfigSO.ReactionStats reaction)
        {
            var targets = new List<Enemy> { owner };
            foreach (var other in Physics.OverlapSphere(transform.position, config.overloadRadius))
            {
                if (IsCandidate(other, targets, out var candidate) &&
                    (candidate.transform.position - transform.position).sqrMagnitude <=
                    config.overloadRadius * config.overloadRadius)
                    targets.Add(candidate);
            }

            foreach (var target in targets)
            {
                target.Elements.Stun(reaction.stunDuration * target.ControlMultiplier);
                target.TakeDamage(reaction.overloadDamage);
            }
        }

        private bool IsCandidate(Collider other, List<Enemy> targets, out Enemy candidate) =>
            other.TryGetComponent(out candidate) && candidate.IsAlive &&
            candidate.Spawner == owner.Spawner && !targets.Contains(candidate);

        private void Stun(float duration)
        {
            stunUntil = Mathf.Max(stunUntil, Time.time + duration);
            stun ??= StartCoroutine(MicroStun());
        }

        private IEnumerator MicroStun()
        {
            do { yield return null; } while (Time.time < stunUntil);
            stun = null;
        }

        private IEnumerator Burn()
        {
            float nextTick = Time.time + 1f;
            while (owner.IsAlive)
            {
                if (Time.time >= nextTick && nextTick <= burnUntil)
                {
                    owner.TakeDamage(burnDamage);
                    nextTick += 1f;
                }
                if (Time.time >= burnUntil) break;
                yield return null;
            }
            burn = null;
        }

        private IEnumerator Chill(float duration)
        {
            yield return new WaitForSeconds(duration);
            SlowFraction = 0f;
            chill = null;
        }

        private IEnumerator ExpireAura()
        {
            yield return new WaitForSeconds(config.auraDuration);
            auraTimer = null;
            SetAura(ElementType.None);
        }

        private IEnumerator ReactionCooldown()
        {
            yield return new WaitForSeconds(config.reactionCooldown);
            cooldown = null;
        }

        private void SetAura(ElementType element)
        {
            if (Aura == element) return;
            Aura = element;
            OnAuraChanged?.Invoke(element);
        }

        private void StopTimer(ref Coroutine timer)
        {
            if (timer != null) StopCoroutine(timer);
            timer = null;
        }

        private void ClearChill()
        {
            StopTimer(ref chill);
            SlowFraction = 0f;
        }

        internal void ClearEffects()
        {
            StopTimer(ref auraTimer);
            StopTimer(ref burn);
            StopTimer(ref stun);
            stunUntil = 0f;
            ClearChill();
            SetAura(ElementType.None);
            // Arcane Surge membersihkan efek, tetapi tidak mempersingkat cooldown reaksi.
            if (!owner.IsAlive) StopTimer(ref cooldown);
        }
    }
}
