using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SpaceDefender
{
    public sealed class MissionMenu : MonoBehaviour
    {
        [SerializeField] private GameObject home, levels, guide, credits;
        [SerializeField] private StationSettingsMenu settings;
        [SerializeField] private Button newMission, resume, select, help, options, about, quit;
        [SerializeField] private Button[] phases;
        [SerializeField] private Button levelsBack, helpBack, creditsBack;
        private GameObject open;
        private bool leaving;

#if UNITY_EDITOR
        internal static System.Action QuitForTest;
#endif

        public void Configure(GameObject main, GameObject levelPanel, GameObject guidePanel, GameObject creditsPanel,
            StationSettingsMenu settingsPanel, Button[] mainButtons, Button[] levelButtons,
            Button backFromLevels, Button backFromGuide, Button backFromCredits)
        {
            home = main;
            levels = levelPanel;
            guide = guidePanel;
            credits = creditsPanel;
            settings = settingsPanel;
            newMission = mainButtons[0];
            resume = mainButtons[1];
            select = mainButtons[2];
            help = mainButtons[3];
            options = mainButtons[4];
            about = mainButtons[5];
            quit = mainButtons[6];
            phases = levelButtons;
            levelsBack = backFromLevels;
            helpBack = backFromGuide;
            creditsBack = backFromCredits;
        }

        private void Awake()
        {
            newMission.onClick.AddListener(() => Begin(MissionProgress.StartNew));
            resume.onClick.AddListener(() => Begin(MissionProgress.Continue));
            select.onClick.AddListener(ShowLevels);
            help.onClick.AddListener(() => Show(guide, helpBack));
            options.onClick.AddListener(() =>
            {
                Show(settings.gameObject, null);
                settings.Show(() => ShowHome(options));
            });
            about.onClick.AddListener(() => Show(credits, creditsBack));
            quit.onClick.AddListener(Quit);
            for (int index = 0; index < phases.Length; index++)
            {
                int level = index + 1;
                phases[index].onClick.AddListener(() => Begin(() => MissionProgress.SelectLevel(level)));
            }
            levelsBack.onClick.AddListener(() => ShowHome(select));
            helpBack.onClick.AddListener(() => ShowHome(help));
            creditsBack.onClick.AddListener(() => ShowHome(about));
        }

        private void Start() => ShowHome(newMission);

        private void Update()
        {
            if (open != home && Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            {
                if (open == settings.gameObject) settings.Close();
                else ShowHome(newMission);
            }
        }

        private void ShowHome(Button focus)
        {
            resume.interactable = MissionProgress.Read().current > 0;
            Show(home, focus);
        }

        private void ShowLevels()
        {
            int unlocked = MissionProgress.Read().unlocked;
            for (int index = 0; index < phases.Length; index++)
            {
                bool available = index < unlocked;
                phases[index].interactable = available;
                string name = phases[index].gameObject.name;
                StationSettingsMenu.SetLabel(phases[index], available ? name : name + "   ·   BLOQUEADA");
            }
            Show(levels, phases[0]);
        }

        private void Show(GameObject panel, Button focus)
        {
            if (open != null) open.SetActive(false);
            else home.SetActive(false);
            open = panel;
            panel.SetActive(true);
            if (focus != null) focus.Select();
        }

        private void Begin(System.Func<bool> load)
        {
            if (!leaving) leaving = load();
        }

        private static void Quit()
        {
#if UNITY_EDITOR
            if (QuitForTest != null) QuitForTest();
            else UnityEditor.EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
        }
    }
}
