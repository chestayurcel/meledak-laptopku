using UnityEngine;

namespace Aetherfall
{
    // Gerakan mengikuti kecepatan di jalur, termasuk saat terkena Chill atau stun.
    [RequireComponent(typeof(Animation))]
    public sealed class EnemyMotion : MonoBehaviour
    {
        [Min(0.01f)] public float speedAtNormalPlayback = 1f;
        private Enemy enemy;
        private AnimationState movement;

        private void Start()
        {
            enemy = GetComponentInParent<Enemy>();
            var animationSource = GetComponent<Animation>();
            if (animationSource.clip != null)
                movement = animationSource[animationSource.clip.name];
        }

        private void LateUpdate()
        {
            if (movement != null && enemy != null && enemy.IsAlive)
                movement.speed = enemy.Speed / Mathf.Max(0.01f, speedAtNormalPlayback);
        }
    }
}
