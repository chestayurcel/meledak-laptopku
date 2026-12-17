using System.Collections;
using TMPro;
using UnityEngine;

namespace Aetherfall
{
    public sealed class FloatingText : MonoBehaviour
    {
        public TMP_Text label;
        [Min(0.1f)] public float duration = 1f;
        [Min(0f)] public float rise = 1.4f;

        public void Show(string message, Color color)
        {
            gameObject.SetActive(true);
            label.text = message;
            label.color = color;
            label.raycastTarget = false;
            var view = Camera.main;
            if (view != null) transform.rotation = view.transform.rotation;
            StartCoroutine(FloatUp());
        }

        private IEnumerator FloatUp()
        {
            Vector3 start = transform.position;
            for (float elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
            {
                float progress = elapsed / duration;
                transform.position = start + Vector3.up * (progress * rise);
                label.alpha = 1f - Mathf.InverseLerp(0.35f, 1f, progress);
                yield return null;
            }
            Destroy(gameObject);
        }
    }
}
