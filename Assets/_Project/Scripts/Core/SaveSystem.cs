using System;
using System.IO;
using UnityEngine;

namespace Aetherfall
{
    public sealed class SaveSystem
    {
        private static SaveSystem current;
        public static SaveSystem Current => current ??= new SaveSystem(
            Path.Combine(Application.persistentDataPath, "aetherfall.json"));

        private readonly string filePath;
        public SaveData Data { get; private set; } = new();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSession() => current = null;

        public SaveSystem(string filePath)
        {
            this.filePath = filePath;
            if (!File.Exists(filePath)) return;

            try
            {
                JsonUtility.FromJsonOverwrite(File.ReadAllText(filePath), Data);
                Array.Resize(ref Data.stages, SaveData.StageCount);
                for (int i = 0; i < Data.stages.Length; i++)
                {
                    Data.stages[i].highScore = Mathf.Max(0, Data.stages[i].highScore);
                    Data.stages[i].stars = Mathf.Clamp(Data.stages[i].stars, 0, 3);
                }

                Data.highestUnlockedStage = Mathf.Clamp(Data.highestUnlockedStage, 1, SaveData.StageCount);
                Data.bgmVolume = Mathf.Clamp01(Data.bgmVolume);
                Data.sfxVolume = Mathf.Clamp01(Data.sfxVolume);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException)
            {
                Data = new SaveData();
                Debug.LogWarning($"Gagal membaca progres Aetherfall. Memakai data awal. {e.Message}");
            }
        }

        public bool IsUnlocked(int stage) => stage >= 1 && stage <= Data.highestUnlockedStage;

        // Skor tertinggi dan bintang terbanyak bisa berasal dari dua permainan berbeda.
        public bool RecordVictory(int stage, int score, int stars)
        {
            if (!IsUnlocked(stage) || stars < 1 || stars > 3 || score < 0) return false;

            ref StageSaveData best = ref Data.stages[stage - 1];
            bool newHighScore = score > best.highScore;
            best.highScore = Mathf.Max(best.highScore, score);
            best.stars = Mathf.Max(best.stars, stars);
            int nextStage = Mathf.Min(stage + 1, SaveData.StageCount);
            Data.highestUnlockedStage = Mathf.Max(Data.highestUnlockedStage, nextStage);
            Save();
            return newHighScore;
        }

        public void ResetProgress()
        {
            Data.highestUnlockedStage = 1;
            Data.stages = new StageSaveData[SaveData.StageCount];
            Save();
        }

        public bool Save()
        {
            try
            {
                // Tulis sampai selesai sebelum mengganti berkas progres sebelumnya.
                string temp = filePath + ".tmp";
                File.WriteAllText(temp, JsonUtility.ToJson(Data, true));
                if (File.Exists(filePath))
                    File.Replace(temp, filePath, null);
                else
                    File.Move(temp, filePath);
                return true;
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                Debug.LogWarning($"Progres Aetherfall belum tersimpan. {e.Message}");
                return false;
            }
        }
    }
}
