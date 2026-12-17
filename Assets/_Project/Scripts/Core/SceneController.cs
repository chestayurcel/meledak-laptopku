using UnityEngine;
using UnityEngine.SceneManagement;

namespace Aetherfall
{
    public static class SceneController
    {
        public const string MainMenu = "MainMenu";
        public const string LevelSelect = "LevelSelect";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            ResetTimeScale();
            if (!Application.isEditor)
                Screen.fullScreen = SaveSystem.Current.Data.fullscreen;
        }

        public static void SetFullscreen(bool fullscreen)
        {
            if (!Application.isEditor) Screen.fullScreen = fullscreen;
            SaveSystem.Current.Data.fullscreen = fullscreen;
            SaveSystem.Current.Save();
        }

        public static void ResetTimeScale() => Time.timeScale = 1f;

        public static void LoadMainMenu() => Load(MainMenu);
        public static void LoadLevelSelect() => Load(LevelSelect);
        public static void RestartStage() => Load(SceneManager.GetActiveScene().name);

        public static bool LoadStage(int stage)
        {
            if (!SaveSystem.Current.IsUnlocked(stage)) return false;
            return Load($"Stage{stage:00}");
        }

        private static bool Load(string scene)
        {
            if (!Application.CanStreamedLevelBeLoaded(scene))
            {
                Debug.LogWarning($"Scene {scene} belum terdaftar di Build Settings.");
                return false;
            }

            ResetTimeScale();
            SceneManager.LoadScene(scene);
            return true;
        }

        public static void Quit()
        {
            ResetTimeScale();
            Application.Quit();
        }
    }
}
