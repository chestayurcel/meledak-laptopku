using System;
using UnityEngine;

namespace Aetherfall
{
    public sealed class EconomyManager : MonoBehaviour
    {
        public int Mana { get; private set; }
        public event Action<int> OnManaChanged;

        public void Initialize(int startingMana)
        {
            Mana = Mathf.Max(0, startingMana);
            OnManaChanged?.Invoke(Mana);
        }

        public bool CanAfford(int cost) => cost > 0 && Mana >= cost;

        public bool TrySpend(int cost)
        {
            if (!CanAfford(cost)) return false;
            Mana -= cost;
            OnManaChanged?.Invoke(Mana);
            return true;
        }

        public void AddMana(int amount)
        {
            if (amount <= 0) return;
            Mana += amount;
            OnManaChanged?.Invoke(Mana);
        }
    }
}
