using UnityEngine;
using UnityEngine.UI;

namespace Aetherfall
{
    [RequireComponent(typeof(Canvas))]
    public sealed class EnemyWorldUI : MonoBehaviour
    {
        public GameObject healthPanel;
        public Image healthBar, aura;
        private Enemy enemy;
        private Camera view;

        private void Start()
        {
            if (enemy == null) Bind();
        }

        private void OnEnable() => Bind();

        private void Bind()
        {
            var owner = GetComponentInParent<Enemy>();
            if (owner == null || owner.Elements == null) return;
            enemy = owner;
            view = Camera.main;
            var canvas = GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = view;
            enemy.OnHealthChanged += ShowHealth;
            enemy.Elements.OnAuraChanged += ShowAura;
            Canvas.willRenderCanvases += FaceCamera;
            ShowHealth(enemy.Health, enemy.MaxHealth);
            ShowAura(enemy.Elements.Aura);
        }

        private void OnDisable()
        {
            Canvas.willRenderCanvases -= FaceCamera;
            if (enemy == null) return;
            enemy.OnHealthChanged -= ShowHealth;
            if (enemy.Elements != null) enemy.Elements.OnAuraChanged -= ShowAura;
            enemy = null;
        }

        private void FaceCamera()
        {
            if (view != null) transform.rotation = view.transform.rotation;
        }

        private void ShowHealth(int hp, int max)
        {
            healthPanel.SetActive(hp > 0 && hp < max);
            UIControls.Fill(healthBar, hp, max);
        }

        private void ShowAura(ElementType element)
        {
            aura.enabled = element != ElementType.None;
            aura.color = element.GetColor();
        }
    }
}
