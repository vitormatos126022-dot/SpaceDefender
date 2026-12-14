using System.Collections;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SpaceDefender
{
    // O perfil de auditoria registra o framebuffer final do Player, sem mudar a câmera ou o Canvas.
    internal sealed class StationRenderAudit : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Begin()
        {
            if (Application.isEditor || !MissionProgress.VisualAudit) return;
            var audit = new GameObject("Auditoria de renderização");
            DontDestroyOnLoad(audit);
            audit.AddComponent<StationRenderAudit>();
        }

        private IEnumerator Start()
        {
            string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "RenderAudit"));
            Directory.CreateDirectory(folder);
            string request = Path.Combine(folder, "capturar.txt");
            while (true)
            {
                yield return new WaitForSecondsRealtime(.07f);
                if (!File.Exists(request)) continue;
                string name = File.ReadAllText(request).Trim();
                File.Delete(request);
                if (name.Length == 0 || name != Path.GetFileName(name) || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                    continue;

                yield return new WaitForEndOfFrame();
                Texture2D frame = ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(folder, name + ".png"), frame.EncodeToPNG());
                var labels = FindObjectsByType<TextMeshProUGUI>();
                File.AppendAllText(Path.Combine(folder, "capturas.txt"),
                    $"{name} | {SceneManager.GetActiveScene().name} | {frame.width} × {frame.height} | {Screen.fullScreenMode}\n");
                foreach (var label in labels)
                    if (!string.IsNullOrEmpty(label.text))
                        File.AppendAllText(Path.Combine(folder, "capturas.txt"), "  " + label.text + "\n");
                Destroy(frame);
            }
        }
    }
}
