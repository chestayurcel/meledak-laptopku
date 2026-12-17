using System.Collections.Generic;
using UnityEngine;

namespace Aetherfall
{
    // Komponen pada root membersihkan target dan statusnya sendiri saat dikembalikan.
    public interface IPoolable
    {
        void ResetForPool();
    }

    public sealed class ObjectPool : MonoBehaviour
    {
        public GameObject prefab;

        private readonly Queue<GameObject> available = new();
        private readonly HashSet<GameObject> inUse = new();

        public GameObject Get(Vector3 position, Quaternion rotation)
        {
            if (prefab == null) return null;

            GameObject item = null;
            while (available.Count > 0 && item == null)
                item = available.Dequeue();

            if (item == null)
                item = Instantiate(prefab, position, rotation, transform);

            inUse.Add(item);
            item.transform.SetPositionAndRotation(position, rotation);
            item.transform.localScale = prefab.transform.localScale;
            item.SetActive(true);
            return item;
        }

        public void Release(GameObject item)
        {
            // Abaikan pengembalian ganda dan objek milik pool lain.
            if (item == null || !inUse.Remove(item)) return;

            item.SetActive(false);
            if (item.TryGetComponent<IPoolable>(out var state))
                state.ResetForPool();

            item.transform.SetParent(transform, false);
            item.transform.localPosition = Vector3.zero;
            item.transform.localRotation = Quaternion.identity;
            item.transform.localScale = prefab.transform.localScale;
            available.Enqueue(item);
        }
    }
}
