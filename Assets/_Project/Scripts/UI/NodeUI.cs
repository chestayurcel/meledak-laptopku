using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Aetherfall
{
    // Pengendali tetap aktif. Hanya panel anak yang dibuka saat node dipilih.
    public sealed class NodeUI : MonoBehaviour
    {
        public GameObject panel, buildPanel, towerPanel;
        public Button frost, ember, storm, upgrade, sell, close;
        public TMP_Text title, stats;
        private BuildNode node;

        private void Awake()
        {
            BindBuild(frost, ElementType.Frost);
            BindBuild(ember, ElementType.Ember);
            BindBuild(storm, ElementType.Storm);
            UIControls.Bind(close, "X", BuildNode.ClearSelection);
            UIControls.Bind(upgrade, "Upgrade", () => node.TryUpgrade());
            UIControls.Bind(sell, "Sell", () => node.TrySell());
        }

        private void BindBuild(Button button, ElementType element)
        {
            UIControls.Bind(button, element.ToString(), () => node.TryBuild(element));
            if (!button.TryGetComponent<EventTrigger>(out var trigger))
                trigger = button.gameObject.AddComponent<EventTrigger>();
            var enter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
            var exit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
            enter.callback.AddListener(_ => { if (node != null) node.ShowRange(element); });
            exit.callback.AddListener(_ => { if (node != null) node.ShowRange(); });
            trigger.triggers.Add(enter);
            trigger.triggers.Add(exit);
        }

        private void OnEnable()
        {
            BuildNode.OnNodeSelected += Select;
            BuildNode.OnSelectionCleared += Hide;
            if (BuildNode.Selected != null) Select(BuildNode.Selected);
            else Hide();
        }

        private void OnDisable()
        {
            BuildNode.OnNodeSelected -= Select;
            BuildNode.OnSelectionCleared -= Hide;
            Hide();
        }

        private void Select(BuildNode selected)
        {
            Hide();
            node = selected;
            node.OnTowerChanged += Refresh;
            node.game.economy.OnManaChanged += UpdateCost;
            panel.SetActive(true);
            Refresh();
        }

        private void Hide()
        {
            if (node != null)
            {
                node.OnTowerChanged -= Refresh;
                if (node.game != null && node.game.economy != null)
                    node.game.economy.OnManaChanged -= UpdateCost;
                node.ShowRange();
            }
            node = null;
            if (panel != null) panel.SetActive(false);
        }

        private void UpdateCost(int mana) => Refresh();

        private void Refresh()
        {
            var tower = node.Tower;
            buildPanel.SetActive(tower == null);
            towerPanel.SetActive(tower != null);
            if (tower == null)
            {
                title.text = "Build a tower";
                ShowOption(frost, ElementType.Frost, "Slow");
                ShowOption(ember, ElementType.Ember, "Area burn");
                ShowOption(storm, ElementType.Storm, "Heavy hit");
                return;
            }

            title.text = $"{tower.data.displayName}   Lv. {tower.Level}";
            var current = tower.Stats;
            UIControls.Caption(sell, $"Sell  (+{current.sellValue} Mana)");
            if (tower.IsMaxLevel)
            {
                stats.text = $"Damage {current.damage}    Interval {current.fireInterval:0.##}s    Range {current.range:0.#}";
                upgrade.interactable = false;
                UIControls.Caption(upgrade, "MAX");
                return;
            }

            var next = tower.data.GetLevel(tower.Level + 1);
            stats.text = $"Damage {current.damage} > {next.damage}    Range {current.range:0.#} > {next.range:0.#}\n" +
                         $"Interval {current.fireInterval:0.##}s > {next.fireInterval:0.##}s";
            upgrade.interactable = node.game.economy.CanAfford(next.cost);
            UIControls.Caption(upgrade, $"Upgrade  ({next.cost} Mana)");
        }

        private void ShowOption(Button button, ElementType element, string role)
        {
            var prefab = node.GetPrefab(element);
            if (prefab == null || prefab.data == null)
            {
                button.interactable = false;
                UIControls.Caption(button, $"{element}\nUnavailable");
                return;
            }
            var data = prefab.data;
            int cost = data.level1.cost;
            button.interactable = node.game.economy.CanAfford(cost);
            string hex = ColorUtility.ToHtmlStringRGB(element.GetColor());
            UIControls.Caption(button, $"<color=#{hex}>{data.displayName}</color>\n{role}  ·  {cost} Mana");
        }
    }
}
