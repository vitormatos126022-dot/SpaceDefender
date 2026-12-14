using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace SpaceDefender.Editor
{
    public static class SpaceDefenderBuild
    {
        private const string Destination = "Entrega/Windows-x64/SpaceDefender.exe";

        [MenuItem("Tools/SpaceDefender/Build Windows x64")]
        public static void BuildWindows()
        {
            string[] campaign = { SpaceDefenderSetup.MenuPath, "Assets/Scenes/Level01.unity", "Assets/Scenes/Level02.unity", "Assets/Scenes/Level03.unity" };
            string[] enabled = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray();
            if (!campaign.SequenceEqual(enabled.Take(campaign.Length)))
                throw new InvalidOperationException("Execute Setup Game para registrar a campanha em ordem antes do build.");

            Directory.CreateDirectory(Path.GetDirectoryName(Destination));
            var options = new BuildPlayerOptions
            {
                scenes = campaign,
                locationPathName = Destination,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException($"Build interrompido: {report.summary.result} ({report.summary.totalErrors} erros).");

            Debug.Log($"SpaceDefender: build Windows x64 concluído. {report.summary.totalSize:N0} bytes em {Destination}.");
        }
    }
}
