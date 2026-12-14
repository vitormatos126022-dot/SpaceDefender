using UnityEngine;
using UnityEngine.UI;

namespace SpaceDefender
{
    public sealed class StationPauseMenu : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private StationSettingsMenu settings;
        [SerializeField] private Button resume, restart, options, menu;
        public bool IsPaused { get; private set; }

        public void Configure(GameObject content, StationSettingsMenu settingsPanel,
            Button resumeButton, Button restartButton, Button settingsButton, Button menuButton)
        {
            panel = content;
            settings = settingsPanel;
            resume = resumeButton;
            restart = restartButton;
            options = settingsButton;
            menu = menuButton;
        }

        internal void Bind(System.Action restartPhase, System.Action mainMenu)
        {
            resume.onClick.AddListener(Resume);
            restart.onClick.AddListener(() => { Resume(); restartPhase(); });
            options.onClick.AddListener(() =>
            {
                panel.SetActive(false);
                settings.Show(() => { panel.SetActive(true); options.Select(); });
            });
            menu.onClick.AddListener(() => { Resume(); mainMenu(); });
        }

        internal void Toggle()
        {
            if (IsPaused)
            {
                if (settings.gameObject.activeSelf) settings.Close();
                else Resume();
                return;
            }
            IsPaused = true;
            Time.timeScale = 0;
            AudioListener.pause = true;
            panel.SetActive(true);
            resume.Select();
        }

        internal void Resume()
        {
            if (!IsPaused) return;
            IsPaused = false;
            settings.gameObject.SetActive(false);
            panel.SetActive(false);
            Time.timeScale = 1;
            AudioListener.pause = false;
        }

        private void OnDisable() => Resume();
    }
}
