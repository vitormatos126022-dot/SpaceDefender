using System.IO;
using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SpaceDefender.Editor
{
    [InitializeOnLoad]
    public static class StationValidation
    {
        static StationValidation()
        {
            EditorApplication.update += CheckLocalRequest;
            EditorApplication.playModeStateChanged += OnPlayState;
        }

        [MenuItem("Tools/SpaceDefender/Validate Campaign")]
        private static void ValidateFromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(SpaceDefenderSetup.MenuPath) == null)
            {
                EditorUtility.DisplayDialog("SpaceDefender", "Execute Setup Game antes de validar a campanha.", "OK");
                return;
            }
            SessionState.SetBool("StationValidation.Capture", false);
            SessionState.SetBool("StationValidation.RouteOnly", false);
            Begin(false);
        }

        [MenuItem("Tools/SpaceDefender/Validate Campaign", true)]
        private static bool CanValidate() => !EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isCompiling;

        public static void SetupAndValidate()
        {
            Directory.CreateDirectory("Logs/Auditoria");
            string previous = EditorSceneManager.GetActiveScene().path;
            try { SpaceDefenderSetup.SetupGame(); }
            catch
            {
                if (!string.IsNullOrEmpty(previous)) EditorSceneManager.OpenScene(previous);
                throw;
            }
            SessionState.SetBool("StationValidation.Capture", true);
            SessionState.SetBool("StationValidation.RouteOnly", false);
            Begin(false);
        }

        private static void CheckLocalRequest()
        {
            const string marker = "Logs/Auditoria/executar.txt";
            if (EditorApplication.isCompiling || EditorApplication.isPlayingOrWillChangePlaymode || !File.Exists(marker))
                return;
            if (EditorSceneManager.sceneCount != 1)
                return;
            string job = File.ReadAllText(marker).Trim();
            var active = EditorSceneManager.GetActiveScene();
            bool incompleteSetup = job == "setup" && string.IsNullOrEmpty(active.path) &&
                GameObject.Find("Level01 · Estação Espacial") != null;
            if (active.isDirty && !incompleteSetup) return;
            File.Delete(marker);
            try
            {
                if (job == "build") { SpaceDefenderBuild.BuildWindows(); return; }
                if (job == "setup") SpaceDefenderSetup.SetupGame();
                SessionState.SetBool("StationValidation.Capture", job != "baseline" && job != "route" && job != "reload");
                SessionState.SetBool("StationValidation.RouteOnly", job == "route");
                Begin(job == "baseline", job == "reload");
            }
            catch (System.Exception error)
            {
                File.WriteAllText("Logs/Auditoria/erro.txt", error.ToString());
                Debug.LogException(error);
            }
        }

        private static void Begin(bool baseline, bool reloadSave = false)
        {
            string scene = baseline ? "Level01" : "MainMenu";
            EditorSceneManager.OpenScene($"Assets/Scenes/{scene}.unity");
            SessionState.SetBool("StationValidation.Active", true);
            SessionState.SetBool("StationValidation.Baseline", baseline);
            SessionState.SetBool("StationValidation.ReloadSave", reloadSave);
            if (!reloadSave)
            {
                PlayerPrefs.DeleteKey("SpaceDefender.Validation.Progress.v1");
                PlayerPrefs.DeleteKey("SpaceDefender.Validation.Settings.v1");
            }
            var gameView = typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");
            if (gameView != null)
            {
                var view = EditorWindow.GetWindow(gameView);
                if (SessionState.GetBool("StationValidation.Capture", false))
                    SetFullHdGameView(view, gameView);
                view.Focus();
            }
            EditorApplication.EnterPlaymode();
        }

        private static void SetFullHdGameView(EditorWindow view, Type gameView)
        {
            // A captura lê o Game View. O Canvas permanece em Screen Space Overlay.
            const BindingFlags members = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
            var editor = gameView.Assembly;
            var sizesType = editor.GetType("UnityEditor.GameViewSizes");
            var groupType = editor.GetType("UnityEditor.GameViewSizeGroupType");
            if (sizesType == null || groupType == null) return;
            var sizes = typeof(ScriptableSingleton<>).MakeGenericType(sizesType)
                .GetProperty("instance", BindingFlags.Public | BindingFlags.Static)?.GetValue(null);
            if (sizes == null) return;
            var activeGroup = gameView.GetProperty("currentSizeGroupType", members)?.GetValue(view) ??
                Enum.Parse(groupType, "Standalone");
            var group = sizesType.GetMethod("GetGroup", members, null, new[] { groupType }, null)
                ?.Invoke(sizes, new[] { activeGroup });
            var groupClass = group?.GetType();
            var sizeType = editor.GetType("UnityEditor.GameViewSize");
            var kind = editor.GetType("UnityEditor.GameViewSizeType");
            var count = groupClass?.GetMethod("GetTotalCount", members)?.Invoke(group, null) as int?;
            var getSize = groupClass?.GetMethod("GetGameViewSize", members);
            if (sizeType == null || kind == null || count == null || getSize == null) return;
            var readWidth = sizeType.GetProperty("width", members);
            var readHeight = sizeType.GetProperty("height", members);
            var readKind = sizeType.GetProperty("sizeType", members);
            var fixedResolution = Enum.Parse(kind, "FixedResolution");
            for (int index = 0; index < count.Value; index++)
            {
                var existing = getSize.Invoke(group, new object[] { index });
                if ((int)readWidth.GetValue(existing) != 1920 || (int)readHeight.GetValue(existing) != 1080 ||
                    !fixedResolution.Equals(readKind.GetValue(existing))) continue;
                SelectGameViewSize(view, gameView, index, existing, members);
                return;
            }

            var constructor = sizeType.GetConstructor(members, null, new[] { kind, typeof(int), typeof(int), typeof(string) }, null);
            var add = groupClass.GetMethod("AddCustomSize", members);
            if (constructor == null || add == null) return;
            var fullHd = constructor.Invoke(new[] { fixedResolution, (object)1920, 1080, "SpaceDefender Full HD" });
            add.Invoke(group, new[] { fullHd });
            SelectGameViewSize(view, gameView, count.Value, fullHd, members);
        }

        private static void SelectGameViewSize(EditorWindow view, Type gameView, int index, object size, BindingFlags members)
        {
            gameView.GetMethod("SizeSelectionCallback", members)?.Invoke(view, new[] { (object)index, size });
            view.Repaint();
        }

        private static void OnPlayState(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("StationValidation.Active", false))
                new GameObject("Auditoria de jogabilidade").AddComponent<StationPlayValidation>();
        }
    }
}
