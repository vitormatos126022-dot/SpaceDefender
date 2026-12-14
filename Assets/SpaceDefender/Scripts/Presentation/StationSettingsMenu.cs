using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceDefender
{
    public sealed class StationSettingsMenu : MonoBehaviour
    {
        private static readonly Vector2Int[] Resolutions = { new(1280, 720), new(1600, 900), new(1920, 1080), new(2560, 1440) };
        [SerializeField] private Button volumeButton, resolutionButton, fullscreenButton, backButton;
        private Action goBack;
        private int volume, resolution;
        private bool fullscreen;
        internal static string Key => MissionProgress.PreferenceKey("Settings.v1");

        [Serializable]
        private sealed class Settings
        {
            public int volume = 100;
            public int resolution = 2;
            public bool fullscreen = true;
        }

        private static Settings Read()
        {
            string value = PlayerPrefs.GetString(Key);
            if (string.IsNullOrEmpty(value)) return new Settings();
            try { return JsonUtility.FromJson<Settings>(value) ?? new Settings(); }
            catch (ArgumentException) { return new Settings(); }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void ApplySaved()
        {
            var saved = Read();
            AudioListener.volume = Mathf.Clamp01(saved.volume / 100f);
            // O Player também pode ser iniciado com os argumentos padrão de resolução do Unity.
            if (Array.Exists(Environment.GetCommandLineArgs(), argument =>
                argument == "-screen-width" || argument == "-screen-height" || argument == "-screen-fullscreen"))
                return;
            ApplyVideo(saved.resolution, saved.fullscreen);
        }

        private static void ApplyVideo(int selected, bool full)
        {
            // O Game View controla sua própria resolução. O Player aplica a configuração à janela.
            if (Application.isEditor) return;
            if (full)
            {
                // Em tela cheia sem bordas, use a resolução do monitor para evitar ampliar a UI.
                var desktop = Screen.currentResolution;
                Screen.SetResolution(desktop.width, desktop.height, FullScreenMode.FullScreenWindow);
                return;
            }
            var size = Resolutions[Mathf.Clamp(selected, 0, Resolutions.Length - 1)];
            Screen.SetResolution(size.x, size.y, FullScreenMode.Windowed);
        }

        public void Configure(Button volumeControl, Button resolutionControl, Button fullscreenControl, Button back)
        {
            volumeButton = volumeControl;
            resolutionButton = resolutionControl;
            fullscreenButton = fullscreenControl;
            backButton = back;
        }

        private void Awake()
        {
            volumeButton.onClick.AddListener(() => { volume = volume == 0 ? 100 : volume - 10; Save(); });
            resolutionButton.onClick.AddListener(() => { resolution = (resolution + 1) % Resolutions.Length; Save(true); });
            fullscreenButton.onClick.AddListener(() => { fullscreen = !fullscreen; Save(true); });
            backButton.onClick.AddListener(Close);
        }

        internal void Show(Action onBack)
        {
            goBack = onBack;
            var saved = Read();
            volume = Mathf.Clamp(saved.volume, 0, 100);
            resolution = Mathf.Clamp(saved.resolution, 0, Resolutions.Length - 1);
            fullscreen = saved.fullscreen;
            gameObject.SetActive(true);
            Refresh();
            volumeButton.Select();
        }

        internal void Close()
        {
            gameObject.SetActive(false);
            goBack?.Invoke();
        }

        private void Save(bool videoChanged = false)
        {
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(new Settings { volume = volume, resolution = resolution, fullscreen = fullscreen }));
            PlayerPrefs.Save();
            AudioListener.volume = volume / 100f;
            if (videoChanged) ApplyVideo(resolution, fullscreen);
            Refresh();
        }

        private void Refresh()
        {
            SetLabel(volumeButton, $"Volume geral   {volume}%");
            var size = Resolutions[resolution];
            SetLabel(resolutionButton, $"Resolução da janela   {size.x} × {size.y}");
            SetLabel(fullscreenButton, fullscreen ? "Tela cheia   ligada" : "Tela cheia   desligada");
        }

        internal static void SetLabel(Button button, string text) => button.GetComponentInChildren<TMP_Text>().text = text;
    }
}
