using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Aetherfall
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class BuildNode : MonoBehaviour
    {
        public GameManager game;
        [Tooltip("Pool proyektil milik stage, dipakai bersama oleh semua menara.")]
        public ObjectPool projectilePool;
        public FrostSpireTower frostPrefab;
        public EmberMortarTower emberPrefab;
        public StormObeliskTower stormPrefab;
        public LineRenderer rangeIndicator;

        public BaseTower Tower { get; private set; }
        public static BuildNode Selected { get; private set; }
        public static int PlaySpeed { get; private set; } = 1;
        public static bool IsPaused => Time.timeScale == 0f;
        public static event Action<BuildNode> OnNodeSelected;
        public static event Action OnSelectionCleared;
        public static event Action<bool> OnPauseChanged;
        public static event Action<int> OnSpeedChanged;
        public event Action OnTowerChanged;

        // Satu pembaca input per stage agar satu klik tidak diproses oleh semua node.
        private static readonly List<BuildNode> nodes = new();
        private static bool Playing => nodes.Count > 0 && nodes[0].game != null && !nodes[0].game.IsFinished;
        private bool CanInteract => isActiveAndEnabled && game != null && game.economy != null && !game.IsFinished && !IsPaused;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSession()
        {
            nodes.Clear();
            Selected = null;
            PlaySpeed = 1;
            OnNodeSelected = null;
            OnSelectionCleared = null;
            OnPauseChanged = null;
            OnSpeedChanged = null;
        }

        private void OnEnable()
        {
            nodes.Add(this);
            if (rangeIndicator != null) rangeIndicator.enabled = false;
            if (game != null) game.OnGameEnded += HandleGameEnded;
        }

        private void OnDisable()
        {
            if (game != null) game.OnGameEnded -= HandleGameEnded;
            if (Selected == this) ClearSelection();
            nodes.Remove(this);
            if (nodes.Count == 0) PlaySpeed = 1;
        }

        private void HandleGameEnded(bool victory)
        {
            if (nodes.Count == 0 || nodes[0] != this) return;
            ClearSelection();
            PlaySpeed = 1;
        }

        private void LateUpdate()
        {
            if (!Playing || nodes[0] != this) return;
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            {
                if (Selected != null) ClearSelection();
                else TogglePause();
                return;
            }

            if (IsPaused) return;
            if (keyboard != null)
            {
                if (keyboard.spaceKey.wasPressedThisFrame) ToggleSpeed();
                if (Selected != null && Selected.Tower == null)
                {
                    if (keyboard.digit1Key.wasPressedThisFrame) Selected.TryBuild(ElementType.Frost);
                    else if (keyboard.digit2Key.wasPressedThisFrame) Selected.TryBuild(ElementType.Ember);
                    else if (keyboard.digit3Key.wasPressedThisFrame) Selected.TryBuild(ElementType.Storm);
                }
            }

            // LateUpdate berjalan setelah EventSystem memproses posisi kursor.
            var mouse = Mouse.current;
            if (mouse == null || !mouse.leftButton.wasPressedThisFrame) return;
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
            var camera = Camera.main;
            if (camera == null) return;
            SelectAt(camera.ScreenPointToRay(mouse.position.ReadValue()));
        }

        private static void SelectAt(Ray ray)
        {
            BuildNode nearest = null;
            float distance = float.PositiveInfinity;
            foreach (var hit in Physics.RaycastAll(ray, Mathf.Infinity, Physics.DefaultRaycastLayers,
                         QueryTriggerInteraction.Ignore))
            {
                if (hit.distance >= distance || !hit.collider.TryGetComponent<BuildNode>(out var node)) continue;
                nearest = node;
                distance = hit.distance;
            }
            if (nearest == null) ClearSelection();
            else nearest.Select();
        }

        public static void TogglePause()
        {
            if (!Playing) return;
            ClearSelection();
            Time.timeScale = IsPaused ? PlaySpeed : 0f;
            OnPauseChanged?.Invoke(IsPaused);
        }

        public static void ToggleSpeed()
        {
            if (!Playing || IsPaused) return;
            PlaySpeed = PlaySpeed == 1 ? 2 : 1;
            Time.timeScale = PlaySpeed;
            OnSpeedChanged?.Invoke(PlaySpeed);
        }

        public void Select()
        {
            if (!CanInteract || Selected == this) return;
            ClearSelection();
            Selected = this;
            ShowRange();
            OnNodeSelected?.Invoke(this);
        }

        public static void ClearSelection()
        {
            if (Selected == null) return;
            var previous = Selected;
            Selected = null;
            previous.ShowRange();
            OnSelectionCleared?.Invoke();
        }

        public BaseTower GetPrefab(ElementType element) => element switch
        {
            ElementType.Frost => frostPrefab,
            ElementType.Ember => emberPrefab,
            ElementType.Storm => stormPrefab,
            _ => null
        };

        public bool TryBuild(ElementType element)
        {
            if (!CanInteract || Selected != this || Tower != null) return false;
            var prefab = GetPrefab(element);
            if (prefab == null || prefab.data == null || prefab.data.element != element ||
                projectilePool == null || projectilePool.prefab == null ||
                !projectilePool.prefab.TryGetComponent<Projectile>(out _)) return false;

            if (!game.economy.TrySpend(prefab.data.level1.cost)) return Reject();
            Tower = Instantiate(prefab, transform.position, Quaternion.identity, transform);
            Tower.gameObject.SetActive(true);
            Tower.Initialize(this);
            var audio = AudioManager.Instance;
            if (audio != null) audio.PlaySfx(audio.SFX_Tower_Build);
            NotifyChange();
            return true;
        }

        public bool TryUpgrade()
        {
            if (!CanInteract || Selected != this || Tower == null || Tower.IsMaxLevel) return false;
            if (!game.economy.TrySpend(Tower.data.GetLevel(Tower.Level + 1).cost)) return Reject();
            Tower.Upgrade();
            var audio = AudioManager.Instance;
            if (audio != null) audio.PlaySfx(audio.SFX_Tower_Upgrade);
            NotifyChange();
            return true;
        }

        public bool TrySell()
        {
            if (!CanInteract || Selected != this || Tower == null) return false;
            int refund = Tower.Stats.sellValue;
            Tower.gameObject.SetActive(false);
            Destroy(Tower.gameObject);
            Tower = null;
            game.economy.AddMana(refund);
            var audio = AudioManager.Instance;
            if (audio != null) audio.PlaySfx(audio.SFX_Tower_Sell);
            NotifyChange();
            return true;
        }

        private static bool Reject()
        {
            var audio = AudioManager.Instance;
            if (audio != null) audio.PlaySfx(audio.SFX_UI_Error);
            return false;
        }

        private void NotifyChange()
        {
            // Bangunan menggantikan fondasi kosong. Collider dan lingkaran jangkauan tetap aktif.
            var foundation = transform.Find("Visual");
            if (foundation != null) foundation.gameObject.SetActive(Tower == null);
            ShowRange();
            OnTowerChanged?.Invoke();
        }

        // Node kosong dapat menampilkan pratinjau jangkauan dari pilihan menara.
        public void ShowRange(ElementType preview = ElementType.None)
        {
            if (rangeIndicator == null) return;
            var tower = Tower != null ? Tower : GetPrefab(preview);
            rangeIndicator.enabled = Selected == this && tower != null && tower.data != null;
            if (!rangeIndicator.enabled) return;

            const int segments = 64;
            float radius = tower == Tower ? tower.Stats.range : tower.data.level1.range;
            rangeIndicator.useWorldSpace = true;
            rangeIndicator.loop = true;
            rangeIndicator.positionCount = segments;
            for (int i = 0; i < segments; i++)
            {
                float angle = i * 2f * Mathf.PI / segments;
                var offset = new Vector3(Mathf.Cos(angle) * radius, 0.04f, Mathf.Sin(angle) * radius);
                rangeIndicator.SetPosition(i, transform.position + offset);
            }
        }
    }
}
