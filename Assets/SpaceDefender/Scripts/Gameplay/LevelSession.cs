using UnityEngine;
using UnityEngine.InputSystem;

namespace SpaceDefender
{
    public sealed class LevelSession : MonoBehaviour
    {
        public const string MenuScene = "MainMenu";
        public const string FinalScene = "Level03";
        [SerializeField] private Astronaut astronaut;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private StationHud hud;
        [SerializeField] private ExitDoor exit;
        [SerializeField] private StationAudio audioFeedback;
        [SerializeField] private StationPauseMenu pauseMenu;
        [SerializeField] private string briefing;
        [SerializeField, Min(1)] private int requiredCells = 4;
        [SerializeField] private float fallLimit = -5f;
        [SerializeField, Min(0)] private float invulnerabilitySeconds = 1.15f;
        [SerializeField] private string nextScene;

        private int lives;
        private int cells;
        private int score;
        private int entryScore;
        private int level;
        private float invulnerableUntil;
        private bool invulnerable;
        private bool ended;
        private bool leaving;
        private InputAction restart;
        private InputAction showMenu;
        private InputAction pauseAction;

        public void Configure(Astronaut player, Transform spawn, StationHud display, ExitDoor door,
            StationAudio sound, StationPauseMenu pause, int cellsToOpen, string followingScene, string message)
        {
            astronaut = player;
            spawnPoint = spawn;
            hud = display;
            exit = door;
            audioFeedback = sound;
            pauseMenu = pause;
            requiredCells = cellsToOpen;
            nextScene = followingScene;
            briefing = message;
        }

        private void Awake()
        {
            var entry = MissionProgress.ReadEntry(gameObject.scene.name);
            level = entry.Level;
            lives = entry.Lives;
            score = entryScore = entry.Score;
            restart = new InputAction("Restart", InputActionType.Button, "<Keyboard>/r");
            showMenu = new InputAction("Menu", InputActionType.Button, "<Keyboard>/m");
            pauseAction = new InputAction("Pausa", InputActionType.Button, "<Keyboard>/escape");
        }

        private void OnEnable()
        {
            restart.Enable();
            showMenu.Enable();
            pauseAction.Enable();
        }

        private void OnDisable()
        {
            restart.Disable();
            showMenu.Disable();
            pauseAction.Disable();
        }

        private void OnDestroy()
        {
            restart.Dispose();
            showMenu.Dispose();
            pauseAction.Dispose();
        }

        private void Start()
        {
            exit.SetUnlocked(false);
            hud.BindResultActions(RestartFromLevel, ReturnToMenu);
            pauseMenu.Bind(RestartFromLevel, ReturnToMenu);
            RefreshHud();
            if (!string.IsNullOrEmpty(briefing))
                hud.Notify(briefing, 4.5f);
        }

        private void Update()
        {
            if (leaving) return;
            if (!ended && pauseAction.WasPressedThisFrame())
            {
                pauseMenu.Toggle();
                return;
            }
            if (pauseMenu.IsPaused) return;
            if (showMenu.WasPressedThisFrame())
            {
                ReturnToMenu();
                return;
            }
            if (restart.WasPressedThisFrame())
            {
                RestartFromLevel();
                return;
            }

            if (ended)
                return;

            if (invulnerable && Time.time >= invulnerableUntil)
            {
                invulnerable = false;
                astronaut.SetInvulnerable(false);
            }

            if (astronaut.transform.position.y < fallLimit)
                TakeDamage(astronaut, true);
        }

        public bool Collect(Astronaut player, int points)
        {
            if (ended || pauseMenu.IsPaused || player != astronaut)
                return false;

            cells++;
            score += points;
            audioFeedback.Collect();
            exit.SetUnlocked(cells >= requiredCells);
            if (cells == requiredCells)
            {
                audioFeedback.Open();
                hud.Notify("Saída liberada");
            }
            else
                hud.Notify($"+{points} pontos · célula recuperada", 1.5f);
            RefreshHud();
            return true;
        }

        public void PlayJump() => audioFeedback.Jump();

        public bool RewardStomp(Astronaut player)
        {
            if (ended || leaving || player != astronaut) return false;
            score += 200;
            player.BounceFromStomp();
            audioFeedback.Defeat();
            RefreshHud();
            hud.Notify("+200 pontos · robô derrotado", 1.25f);
            return true;
        }

        public void TakeDamage(Astronaut player, bool fell = false, bool enemy = false)
        {
            if (ended || player != astronaut || (invulnerable && !fell))
                return;

            lives--;
            MissionProgress.RecordLives(level, lives);
            audioFeedback.Damage(enemy);
            RefreshHud();
            if (lives == 0)
            {
                ended = true;
                astronaut.Stop();
                hud.ShowResult("Game Over", $"Traje sem energia · {score} pontos");
                return;
            }

            // As células e os pontos permanecem após o respawn.
            astronaut.Respawn(spawnPoint.position);
            invulnerableUntil = Time.time + invulnerabilitySeconds;
            invulnerable = true;
            astronaut.SetInvulnerable(true);
            hud.Notify("Traje danificado · retorno ao ponto inicial");
        }

        public void TryExit(Astronaut player)
        {
            if (ended || player != astronaut)
                return;

            if (cells < requiredCells)
            {
                audioFeedback.Denied();
                hud.Notify($"Saída bloqueada · faltam {requiredCells - cells} células");
                return;
            }

            ended = true;
            astronaut.Stop();
            // Uma fase com próxima cena registrada pode avançar pela mesma porta.
            if (gameObject.scene.name != FinalScene)
            {
                if (string.IsNullOrWhiteSpace(nextScene) || !Application.CanStreamedLevelBeLoaded(nextScene))
                {
                    Debug.LogError($"Registre a próxima fase {nextScene} no Build Profile.");
                    hud.ShowResult("Acesso indisponível", "O próximo setor precisa ser registrado no Unity.");
                    return;
                }
                // A nova cena consome a transferência uma única vez. As células são locais.
                leaving = true;
                MissionProgress.Load(MissionProgress.LevelNumber(nextScene), score, lives);
                return;
            }

            MissionProgress.Finish(level);
            hud.ShowResult("Missão concluída", $"Reator estabilizado · {score} pontos");
        }

        private void RestartFromLevel()
        {
            if (leaving) return;
            leaving = true;
            MissionProgress.Load(level, entryScore, MissionProgress.FullLives);
        }

        private void ReturnToMenu()
        {
            if (leaving) return;
            leaving = true;
            MissionProgress.OpenMenu();
        }

        private void RefreshHud() => hud.SetCounters(lives, score, cells, requiredCells);
    }
}
