using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Aetherfall
{
    // Pasang pengendali di HUD yang tetap aktif saat bar dan banner disembunyikan.
    public sealed class BossHealthBarUI : MonoBehaviour
    {
        public WaveSpawner spawner;
        public GameObject panel;
        public TMP_Text health, warning;
        public Image bar;
        public RectTransform halfMarker;

        private void Awake()
        {
            halfMarker.anchorMin = new Vector2(0.5f, 0f);
            halfMarker.anchorMax = new Vector2(0.5f, 1f);
            halfMarker.anchoredPosition = Vector2.zero;
            warning.text = "Abyssal Archon approaches!";
        }

        private void OnEnable()
        {
            spawner.OnBossWarningChanged += ShowWarning;
            spawner.OnBossSpawned += ShowBoss;
            spawner.OnBossHealthChanged += ShowHealth;
            spawner.OnBossRemoved += HideBoss;
            ShowWarning(spawner.BossWarning);
            if (spawner.CurrentBoss != null) ShowBoss(spawner.CurrentBoss);
            else HideBoss();
        }

        private void OnDisable()
        {
            if (spawner == null) return;
            spawner.OnBossWarningChanged -= ShowWarning;
            spawner.OnBossSpawned -= ShowBoss;
            spawner.OnBossHealthChanged -= ShowHealth;
            spawner.OnBossRemoved -= HideBoss;
        }

        private void ShowWarning(bool visible) => warning.gameObject.SetActive(visible);
        private void HideBoss() => panel.SetActive(false);

        private void ShowBoss(BossEnemy boss)
        {
            panel.SetActive(true);
            ShowHealth(boss.Health, boss.MaxHealth);
        }

        private void ShowHealth(int hp, int max)
        {
            health.text = $"Abyssal Archon   {hp:N0} / {max:N0}";
            UIControls.Fill(bar, hp, max);
        }
    }
}
