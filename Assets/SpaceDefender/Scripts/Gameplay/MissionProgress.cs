using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SpaceDefender
{
    // O progresso gravado é uma fotografia da entrada da fase, sem os itens recolhidos na tentativa.
    internal static class MissionProgress
    {
        internal const int LastLevel = 3;
        internal const int FullLives = 3;
        internal static string SceneName(int level) => $"Level{level:00}";
        internal static int LevelNumber(string scene) =>
            scene == "Level01" ? 1 : scene == "Level02" ? 2 : scene == "Level03" ? 3 : 0;

        [Serializable]
        internal sealed class Save
        {
            public int unlocked = 1;
            public int current;
            public int lives = FullLives;
            public int[] entryScores = new int[LastLevel];
        }

        internal readonly struct Entry
        {
            internal readonly int Level, Score, Lives;
            internal Entry(int level, int score, int lives)
            {
                Level = level;
                Score = score;
                Lives = lives;
            }
        }

        private static Entry pending;
        internal static readonly bool VisualAudit = Array.IndexOf(Environment.GetCommandLineArgs(), "-station-audit-profile") >= 0;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetPending() => pending = default;

        internal static string PreferenceKey(string name)
        {
#if UNITY_EDITOR
            if (UnityEditor.SessionState.GetBool("StationValidation.Active", false))
                return "SpaceDefender.Validation." + name;
#endif
            if (VisualAudit) return "SpaceDefender.RenderAudit." + name;
            return "SpaceDefender." + name;
        }

        internal static Save Read()
        {
            string value = PlayerPrefs.GetString(PreferenceKey("Progress.v1"));
            if (string.IsNullOrEmpty(value)) return new Save();
            try
            {
                var save = JsonUtility.FromJson<Save>(value);
                if (save == null || save.entryScores?.Length != LastLevel) return new Save();
                save.unlocked = Mathf.Clamp(save.unlocked, 1, LastLevel);
                save.current = Mathf.Clamp(save.current, 0, save.unlocked);
                save.lives = Mathf.Clamp(save.lives, 1, FullLives);
                return save;
            }
            catch (ArgumentException) { return new Save(); }
        }

        private static void Write(Save save)
        {
            PlayerPrefs.SetString(PreferenceKey("Progress.v1"), JsonUtility.ToJson(save));
            PlayerPrefs.Save();
        }

        internal static bool StartNew() => Load(1, 0, FullLives);

        internal static bool Continue()
        {
            var save = Read();
            return save.current > 0 && Load(save.current, save.entryScores[save.current - 1], save.lives);
        }

        internal static bool SelectLevel(int level)
        {
            var save = Read();
            return level > 0 && level <= save.unlocked && Load(level, save.entryScores[level - 1], FullLives);
        }

        internal static bool Load(int level, int score, int lives)
        {
            string scene = SceneName(level);
            if (level < 1 || level > LastLevel || !Application.CanStreamedLevelBeLoaded(scene)) return false;
            var save = Read();
            save.unlocked = Mathf.Max(level, save.unlocked);
            save.current = level;
            save.lives = lives;
            save.entryScores[level - 1] = score;
            Write(save);
            pending = new Entry(level, score, lives);
            Time.timeScale = 1;
            AudioListener.pause = false;
            SceneManager.LoadScene(scene);
            return true;
        }

        internal static Entry ReadEntry(string scene)
        {
            int level = LevelNumber(scene);
            Entry entry = pending.Level == level ? pending : new Entry(level, 0, FullLives);
            pending = default;
            return entry;
        }

        internal static void RecordLives(int level, int lives)
        {
            var save = Read();
            if (save.current != level) return;
            save.lives = lives > 0 ? lives : FullLives;
            Write(save);
        }

        internal static void Finish(int level)
        {
            var save = Read();
            if (save.current != level) return;
            save.current = 0;
            Write(save);
        }

        internal static void OpenMenu()
        {
            pending = default;
            Time.timeScale = 1;
            AudioListener.pause = false;
            SceneManager.LoadScene(LevelSession.MenuScene);
        }
    }
}
