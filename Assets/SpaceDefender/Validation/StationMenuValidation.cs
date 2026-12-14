#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SpaceDefender
{
    public sealed partial class StationPlayValidation
    {
        private static readonly string[] PhaseButtons =
            { "01   Estação Espacial", "02   Laboratório Abandonado", "03   Reator Nuclear" };

        private static Button ButtonNamed(string name) => FindObjectsByType<Button>().Single(button => button.name == name);
        private static string ButtonText(string name) => ButtonNamed(name).GetComponentInChildren<TMP_Text>().text;

        private IEnumerator VerifyLockedLevels()
        {
            Require(!ButtonNamed("Continuar missão").interactable, "Continuar missão fica indisponível num perfil novo");
            yield return Click("Selecionar fase");
            Require(ButtonNamed(PhaseButtons[0]).interactable &&
                !ButtonNamed(PhaseButtons[1]).interactable && !ButtonNamed(PhaseButtons[2]).interactable &&
                ButtonText(PhaseButtons[2]).Contains("BLOQUEADA"), "perfil novo só permite selecionar a primeira fase");
            VerifyTypography("seleção de fase");
            photo = "selecao-de-fases";
            yield return Pause(.1f);
            yield return Click("Voltar");
        }

        private IEnumerator VerifyNewMenusAndSave()
        {
            yield return Click("Como jogar");
            Require(FindObjectsByType<TMP_Text>().Any(label => label.text.Contains("Caia sobre os robôs")), "Como jogar explica o pisão");
            VerifyTypography("Como jogar");
            photo = "como-jogar";
            yield return Pause(.1f);
            yield return Click("Voltar");

            yield return Click("Créditos");
            string[] credits = FindObjectsByType<TMP_Text>().Select(label => label.text).ToArray();
            Require(new[] { "Victor Mattos", "UNIFECAF", "Análise e Desenvolvimento de Sistemas", "Game Development", "Visual Studio Code", "2026" }
                .All(value => credits.Any(line => line.Contains(value))) &&
                !credits.Any(line => line.Contains("ChatGPT") || line.Contains("inteligência artificial")), "créditos exibem os dados acadêmicos solicitados");
            VerifyTypography("créditos");
            photo = "creditos";
            yield return Pause(.12f);
            yield return Click("Voltar");

            yield return Click("Configurações");
            yield return Click("Volume geral");
            yield return Click("Resolução");
            yield return Click("Tela cheia");
            Require(ButtonText("Volume geral").Contains("90%") && Mathf.Approximately(AudioListener.volume, .9f) &&
                ButtonText("Resolução").Contains("2560 × 1440") && ButtonText("Tela cheia").Contains("desligada"),
                "volume é aplicado e as três configurações foram alteradas");
            VerifyTypography("configurações");
            photo = "configuracoes";
            yield return Pause(.12f);
            yield return Click("Voltar");

            bool quit = false;
            MissionMenu.QuitForTest = () => quit = true;
            yield return Click("Sair");
            MissionMenu.QuitForTest = null;
            Require(quit, "Sair aciona o encerramento");

            for (int index = 1; index <= 3; index++)
                yield return VerifyRestartInSector(index, index == 2 ? 400 : index == 3 ? 900 : 0);
        }

        private IEnumerator VerifyRestartInSector(int level, int entry)
        {
            string scene = MissionProgress.SceneName(level);
            yield return Click("Selecionar fase");
            Require(PhaseButtons.All(name => ButtonNamed(name).interactable), "fases desbloqueadas continuam disponíveis no menu");
            yield return Click(PhaseButtons[level - 1]);
            ReadPlayer();
            Require(Scene(scene) && Hud($"PONTOS   {entry:0000}") && Hud("VIDAS   3"), $"seleção abre {scene} com o placar de entrada");
            int cellCount = FindObjectsByType<EnergyCell>().Length;
            int robotCount = FindObjectsByType<PatrolRobot>().Length;
            var initialRobot = FindObjectsByType<PatrolRobot>()[0];

            var cell = FindObjectsByType<EnergyCell>().OrderBy(item => item.transform.position.x).First();
            player.Respawn(cell.transform.position);
            yield return Pause(.12f);
            Require(Hud($"PONTOS   {entry + 100:0000}"), $"coleta vale 100 na tentativa de {scene}");
            player.Respawn(new Vector2(2, -6f));
            yield return Pause(.14f);
            Require(Scene(scene) && Hud("VIDAS   2") && Hud($"PONTOS   {entry + 100:0000}") &&
                body.position.x < 3 && !cell.gameObject.activeSelf, $"dano e respawn preservam a tentativa em {scene}");

            yield return OpenPause();
            Vector2 position = body.position;
            Keys(Key.D);
            yield return new WaitForSecondsRealtime(.12f);
            Keys();
            Require(Time.timeScale == 0 && AudioListener.pause && body.position == position, $"pausa congela áudio e física em {scene}");
            VerifyTypography($"pausa em {scene}");
            if (level == 1)
            {
                photo = "pausa";
                yield return new WaitForSecondsRealtime(.12f);
                yield return Click("Configurações");
                Require(ButtonText("Volume geral").Contains("90%") && ButtonText("Resolução").Contains("2560 × 1440"),
                    "configurações da pausa carregam os valores escolhidos no menu");
                yield return Click("Voltar");
                yield return Click("Continuar");
                Require(Time.timeScale == 1 && !AudioListener.pause, "Continuar volta ao jogo e restaura o áudio");
                yield return OpenPause();
            }
            if (level == 2)
            {
                yield return Click("Menu inicial");
                yield return Click("Continuar missão");
                ReadPlayer();
                Require(Scene(scene) && Hud("VIDAS   2") && Hud($"PONTOS   {entry:0000}") &&
                    Hud($"CÉLULAS   0/{cellCount}"), "Continuar carrega a fase salva com vidas restantes e placar de entrada");
                yield return OpenPause();
            }
            yield return Click("Reiniciar fase");
            ReadPlayer();
            Require(Scene(scene) && Hud("VIDAS   3") && Hud($"PONTOS   {entry:0000}") &&
                Hud($"CÉLULAS   0/{cellCount}") && Time.timeScale == 1, $"reinício da pausa restaura a entrada de {scene}");

            cell = FindObjectsByType<EnergyCell>().OrderBy(item => item.transform.position.x).First();
            player.Respawn(cell.transform.position);
            yield return Pause(.12f);
            Require(Hud($"PONTOS   {entry + 100:0000}"), $"recoleta de {scene} soma 100 uma única vez");
            for (int remaining = 2; remaining >= 0; remaining--)
            {
                player.Respawn(new Vector2(2, -6f));
                yield return Pause(.14f);
                Require(Scene(scene) && Hud($"VIDAS   {remaining}"), $"queda em {scene} deixa {remaining} vidas");
            }
            Require(Hud("Game Over"), $"Game Over abre em {scene}");
            yield return Click("Reiniciar");
            ReadPlayer();
            Require(Scene(scene) && Hud("VIDAS   3") && Hud($"PONTOS   {entry:0000}") &&
                Hud($"CÉLULAS   0/{cellCount}") && FindObjectsByType<PatrolRobot>().Length == robotCount &&
                initialRobot == null,
                $"Game Over reinicia {scene}, recarrega inimigos e células e restaura o placar");
            yield return OpenPause();
            yield return Click("Menu inicial");
            Require(Scene("MainMenu") && Time.timeScale == 1, $"menu da pausa sai de {scene}");
        }

        private IEnumerator OpenPause()
        {
            Keys(Key.Escape);
            yield return new WaitForSecondsRealtime(.12f);
            Keys();
            yield return new WaitForSecondsRealtime(.08f);
            Require(FindAnyObjectByType<StationPauseMenu>().IsPaused, "Esc abre a pausa");
        }

        private IEnumerator PreparePersistenceCheck()
        {
            Keys(Key.M);
            yield return Pause(.32f);
            Keys();
            yield return Click("Selecionar fase");
            yield return Click(PhaseButtons[2]);
            ReadPlayer();
            player.Respawn(new Vector2(2, -6));
            yield return Pause(.16f);
            Require(Scene("Level03") && Hud("VIDAS   2") && Hud("PONTOS   1700"),
                "checkpoint e configurações preparados para o teste em uma nova sessão");
        }

        private IEnumerator VerifySavedInNewSession()
        {
            Require(Scene("MainMenu") && ButtonNamed("Continuar missão").interactable, "nova sessão oferece continuar a missão gravada");
            yield return Click("Configurações");
            Require(ButtonText("Volume geral").Contains("90%") && ButtonText("Resolução").Contains("2560 × 1440") &&
                ButtonText("Tela cheia").Contains("desligada") && Mathf.Approximately(AudioListener.volume, .9f),
                "volume, resolução e tela cheia persistiram entre sessões");
            yield return Click("Voltar");
            yield return Click("Selecionar fase");
            Require(PhaseButtons.All(name => ButtonNamed(name).interactable), "as três fases permanecem desbloqueadas após recarregar");
            yield return Click("Voltar");
            yield return Click("Continuar missão");
            Require(Scene("Level03") && Hud("VIDAS   2") && Hud("PONTOS   1700") && Hud("CÉLULAS   0/6"),
                "nova sessão carrega Level03 com duas vidas, 1700 pontos de entrada e células reiniciadas");
        }
    }
}
#endif
