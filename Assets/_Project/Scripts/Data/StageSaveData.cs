using System;

namespace Aetherfall
{
    [Serializable]
    public struct StageSaveData
    {
        public int highScore;
        public int stars;
    }

    [Serializable]
    public sealed class SaveData
    {
        public const int StageCount = 3;

        // Nomor stage dimulai dari 1. Stage sebelumnya tetap terbuka.
        public int highestUnlockedStage = 1;
        public StageSaveData[] stages = new StageSaveData[StageCount];
        public float bgmVolume = 0.7f;
        public float sfxVolume = 1f;
        public bool muted;
        public bool fullscreen = true;
    }
}
