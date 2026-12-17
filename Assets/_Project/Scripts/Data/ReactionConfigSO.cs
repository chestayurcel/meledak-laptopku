using System;
using UnityEngine;

namespace Aetherfall
{
    [CreateAssetMenu(menuName = "Aetherfall/Reaction Config")]
    public sealed class ReactionConfigSO : ScriptableObject
    {
        [Serializable]
        public struct ReactionStats
        {
            [Min(0)] public int thermalShatterDamage;
            [Min(0)] public int superconductDamage;
            [Min(0)] public int overloadDamage;
            [Min(0f)] public float stunDuration;

            public ReactionStats(int shatter, int chain, int overload, float stun)
            {
                thermalShatterDamage = shatter;
                superconductDamage = chain;
                overloadDamage = overload;
                stunDuration = stun;
            }
        }

        [Min(0.01f)] public float auraDuration = 4f;
        [Min(0f)] public float reactionCooldown = 1.2f;
        [Min(0f)] public float chainRadius = 3.2f;
        [Min(0f)] public float chainVisualDuration = 0.15f;
        [Min(0f)] public float overloadRadius = 2.6f;

        [Header("Level menara pemicu")]
        public ReactionStats level1 = new(75, 35, 30, 0.5f);
        public ReactionStats level2 = new(130, 60, 55, 0.65f);
        public ReactionStats level3 = new(210, 95, 90, 0.8f);

        public ReactionStats GetLevel(int triggeringLevel) => triggeringLevel switch
        {
            1 => level1,
            2 => level2,
            3 => level3,
            _ => throw new ArgumentOutOfRangeException(nameof(triggeringLevel))
        };
    }
}
