#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEditor;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SpaceDefender
{
    public sealed partial class StationPlayValidation : MonoBehaviour
    {
        private Keyboard keyboard;
        private Mouse mouse;
        private float previousCapture;
        private bool previousBackground;
        private InputSettings.BackgroundBehavior previousInputBackground;
        private InputSettings.EditorInputBehaviorInPlayMode previousInputEditor;
        private string report;
        private Astronaut player;
        private Rigidbody2D body;
        private Animator animator;
        private string photo;

        private IEnumerator Start()
        {
            DontDestroyOnLoad(gameObject);
            Directory.CreateDirectory("Logs/Auditoria");
            report = SessionState.GetBool("StationValidation.ReloadSave", false) ? "Logs/Auditoria/retomada.txt" :
                SessionState.GetBool("StationValidation.RouteOnly", false) ? "Logs/Auditoria/campanha-continua.txt" :
                SessionState.GetBool("StationValidation.Baseline", false)
                    ? "Logs/Auditoria/baseline.txt" : "Logs/Auditoria/jogabilidade.txt";
            File.WriteAllText(report, $"Unity {Application.unityVersion} - {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n");
            previousBackground = Application.runInBackground;
            previousCapture = Time.captureDeltaTime;
            previousInputBackground = InputSystem.settings.backgroundBehavior;
            previousInputEditor = InputSystem.settings.editorInputBehaviorInPlayMode;
            Application.runInBackground = true;
            Time.captureDeltaTime = .02f;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            keyboard = InputSystem.AddDevice<Keyboard>();
            mouse = InputSystem.AddDevice<Mouse>();
            if (SessionState.GetBool("StationValidation.Capture", false))
                StartCoroutine(CaptureStill());

            var frames = new System.Collections.Generic.Stack<IEnumerator>();
            frames.Push(Verify());
            while (frames.Count > 0)
            {
                object wait = null;
                try
                {
                    var routine = frames.Peek();
                    if (!routine.MoveNext()) { frames.Pop(); continue; }
                    wait = routine.Current;
                }
                catch (Exception error)
                {
                    Write("FALHA " + error);
                    Debug.LogException(error);
                    Stop();
                    yield break;
                }
                if (wait is IEnumerator nested) frames.Push(nested);
                else yield return wait;
            }
            Write("PASS");
            Stop();
        }

        private void Stop()
        {
            SessionState.SetBool("StationValidation.Active", false);
            EditorApplication.ExitPlaymode();
        }

        private void OnDestroy()
        {
            MissionMenu.QuitForTest = null;
            if (keyboard == null) return;
            InputSystem.RemoveDevice(keyboard);
            InputSystem.RemoveDevice(mouse);
            Application.runInBackground = previousBackground;
            Time.captureDeltaTime = previousCapture;
            InputSystem.settings.backgroundBehavior = previousInputBackground;
            InputSystem.settings.editorInputBehaviorInPlayMode = previousInputEditor;
        }

        private IEnumerator Verify()
        {
            yield return Pause(.24f);
            if (SessionState.GetBool("StationValidation.ReloadSave", false))
            {
                yield return VerifySavedInNewSession();
                yield break;
            }
            if (SessionState.GetBool("StationValidation.RouteOnly", false))
            {
                yield return VerifyContinuousCampaign();
                yield break;
            }
            bool baseline = SessionState.GetBool("StationValidation.Baseline", false);
            if (!baseline)
            {
                Require(Scene("MainMenu") && FindAnyObjectByType<MissionMenu>() != null, "menu é a primeira cena");
                VerifyTypography("menu inicial");
                photo = "menu-inicial";
                yield return Pause(.12f);
                yield return VerifyLockedLevels();
                Keys(Key.UpArrow);
                yield return Pause(.10f);
                Require(EventSystem.current.currentSelectedGameObject?.name == "Nova missão", "seta sobe e ignora Continuar missão desativado");
                Keys(Key.DownArrow);
                yield return Pause(.10f);
                Require(EventSystem.current.currentSelectedGameObject?.name == "Selecionar fase", "seta navega para Selecionar fase");
                Keys(Key.UpArrow);
                yield return Pause(.10f);
                Keys(Key.Enter);
                yield return Pause(.5f);
                Keys();
                Require(Scene("Level01"), "Enter no menu inicia a Estação Espacial");
            }
            ReadPlayer();
            Require(Scene("Level01") && Hud("VIDAS   3"), "cenário inicial e HUD");
            yield return VerifyMovement();
            yield return VerifyGameOver(baseline);
            if (baseline) yield break;

            const string station = "ESTAÇÃO ESPACIAL";
            const string laboratory = "LABORATÓRIO ABANDONADO";
            const string reactor = "REATOR NUCLEAR";
            ReadPlayer();
            player.Respawn(new Vector2(8.05f, .77f));
            yield return Pause(.22f);
            Require(Hud("VIDAS   2"), "perigo de piso retira uma vida");
            yield return VerifySector(1, station, 4, 19.54f, 23.76f, 0, "level01-estacao-espacial");
            yield return VerifySector(2, laboratory, 5, 13.71f, 18.16f, 400, "level02-laboratorio-abandonado");
            yield return VerifySector(3, reactor, 6, 29.15f, 34.13f, 900, "level03-reator-nuclear");

            Require(Hud("Missão concluída") && Hud("1500 pontos") && !body.simulated,
                "vitória bloqueia o movimento e mostra 1500 pontos");
            VerifyTypography("tela de vitória");
            yield return Pause(.15f);
            yield return Click("Reiniciar");
            Require(Scene("Level03") && Hud("PONTOS   0900") && Hud("VIDAS   3"), "botão da vitória reinicia a terceira fase no placar de entrada");
            Keys(Key.M);
            yield return Pause(.24f);
            Keys();
            Require(Scene("MainMenu"), "M retorna ao menu durante a campanha");
            yield return VerifyNewMenusAndSave();
            yield return VerifyContinuousCampaign();
            yield return PreparePersistenceCheck();
        }

        private IEnumerator VerifyMovement()
        {
            Keys(Key.RightArrow);
            yield return Pause(.18f);
            Require(body.linearVelocity.x > 4f && body.linearVelocity.x < 5f, "andar pelas setas");
            Require(Playing("Astronauta_Andar"), "Animator reproduz o clipe de caminhada");
            Keys(Key.D, Key.LeftShift);
            yield return Pause(.16f);
            Require(body.linearVelocity.x > 7f, "correr com Shift e WASD");
            Require(Playing("Astronauta_Correr"), "Animator reproduz o clipe de corrida");
            Keys(Key.Space);
            yield return Pause(.16f);
            Require(body.position.y > 1.5f && Playing("Astronauta_Pulo"), "pulo e clipe no ar");
            Require(PlayingEffects(), "efeito de pulo disparado");

            Keys();
            player.Respawn(new Vector2(10.7f, .77f));
            yield return Pause(.14f);
            Keys(Key.W);
            yield return Pause(.72f);
            Require(body.position.y > 2.5f && Playing("Astronauta_Escalar"), "escalada e clipe de escalada");
            if (!SessionState.GetBool("StationValidation.Baseline", false))
            {
                float ladderY = body.position.y;
                Keys(Key.W, Key.Space);
                yield return Pause(.16f);
                Require(body.position.y > ladderY + .85f && Playing("Astronauta_Pulo"),
                    "pulo solta a escada mesmo com W pressionado");
            }
            Keys();
            yield return Pause(.12f);
        }

        private IEnumerator VerifyGameOver(bool baseline)
        {
            if (!baseline)
            {
                var robot = FindObjectsByType<PatrolRobot>().OrderBy(r => r.transform.position.x).First();
                var robotAnimator = robot.GetComponent<Animator>();
                var image = robot.GetComponent<SpriteRenderer>();
                Sprite initialFrame = image.sprite;
                float initialX = robot.transform.position.x;
                yield return Pause(.15f);
                Require(robotAnimator.GetCurrentAnimatorClipInfo(0).Any(c => c.clip.name == "Robo_Patrulhar") &&
                    image.sprite != initialFrame && Mathf.Abs(robot.transform.position.x - initialX) > .15f,
                    "patrulha desloca o robô e troca o quadro da esteira");
                player.Respawn(new Vector2(robot.GetComponent<Rigidbody2D>().position.x - 1.2f, .77f));
                Keys(Key.D);
                for (int tick = 0; tick < 30 && body.position.x > 3; tick++)
                    yield return new WaitForFixedUpdate();
                Keys();
                yield return Pause(.06f);
                Require(Hud("VIDAS   2") && body.position.x < 3 && PlayingEffects() &&
                    player.GetComponent<SpriteRenderer>().color.a < .9f,
                    "contato lateral com robô tira uma vida, toca alerta e aplica respawn com proteção visual");
                player.Respawn(robot.GetComponent<Rigidbody2D>().position);
                yield return Pause(.20f);
                Require(Hud("VIDAS   2") && body.position.x > 10, "novo contato durante proteção não retira outra vida");
            }
            for (int remaining = baseline ? 2 : 1; remaining >= 0; remaining--)
            {
                player.Respawn(new Vector2(21.4f, -6f));
                yield return Pause(.14f);
                Require(Hud($"VIDAS   {remaining}"), $"dano por queda contabiliza {remaining} vidas");
            }
            Require(!body.simulated && Hud(baseline ? "Missão encerrada" : "Game Over"), "Game Over bloqueia o astronauta");
            if (!baseline)
            {
                VerifyTypography("Game Over");
                photo = "game-over";
                yield return Pause(.14f);
                yield return Click("Menu inicial");
                Require(Scene("MainMenu"), "botão do Game Over retorna ao menu");
                yield return Click("Nova missão");
                Require(Scene("Level01") && Hud("VIDAS   3"), "clique no menu inicia uma nova campanha");
            }
            Keys(Key.R);
            yield return Pause(.38f);
            Keys();
            Require(Scene("Level01") && Hud("VIDAS   3") && Hud("PONTOS   0000"), "reinício por R");
        }

        // O posicionamento isola o vão, a coleta e o portão. Os saltos usam o Input System real.
        private IEnumerator VerifySector(int index, string title, int count, float takeoff, float landing,
            int incomingScore, string picture)
        {
            for (int frame = 0; frame < 40 && !Hud("VIDAS"); frame++)
                yield return null;
            ReadPlayer();
            bool expected = Scene($"Level{index:00}") && Hud(title) && Hud($"CÉLULAS   0/{count}") &&
                Hud($"PONTOS   {incomingScore:0000}") && Hud("VIDAS   2") && !Hud("Missão concluída");
            if (!expected)
                Write("CENA E HUD OBTIDOS " + SceneManager.GetActiveScene().name + " | " +
                    string.Join(" | ", FindAnyObjectByType<StationHud>().GetComponentsInChildren<TMP_Text>()
                        .Select(label => label.text)));
            Require(expected, $"{title} inicia com HUD, vidas e placar esperado");
            VerifyTypography($"HUD da fase {index}");
            var header = FindAnyObjectByType<StationHud>().GetComponentsInChildren<TMP_Text>()
                .Single(text => text.text.Contains(title));
            Require(header.preferredWidth <= header.rectTransform.rect.width + 1,
                $"nome inteiro da fase {index} cabe no HUD");
            var audio = FindAnyObjectByType<StationAudio>().GetComponents<AudioSource>();
            Require(audio.Any(source => source.loop && source.isPlaying && source.clip.name == "orbita"),
                $"trilha espacial ativa na fase {index}");
            var door = FindAnyObjectByType<ExitDoor>();
            player.Respawn(door.transform.position + Vector3.right * .3f);
            yield return Pause(.19f);
            Require(Hud("Saída bloqueada") && door.GetComponent<SpriteRenderer>().sprite.name == "PortaFechada",
                $"saída da fase {index} bloqueia avanço sem células");

            player.Respawn(new Vector2(takeoff, .77f));
            yield return Pause(.11f);
            photo = picture;
            yield return Pause(.13f);
            Keys(Key.D, Key.LeftShift, Key.Space);
            for (int frame = 0; frame < 45 && body.position.x < landing; frame++)
                yield return new WaitForFixedUpdate();
            Keys();
            yield return Pause(.26f);
            Require(body.position.x >= landing && body.position.y > .70f && body.position.y < .90f && Hud("VIDAS   2"),
                $"salto controlado sobre vão da fase {index} com pouso ({body.position.x:F2}, {body.position.y:F2})");

            // Isole os gatilhos de coleta. Na partida contínua, todas as patrulhas ficam ativas.
            foreach (var robot in FindObjectsByType<PatrolRobot>())
                robot.gameObject.SetActive(false);

            var cells = FindObjectsByType<EnergyCell>().OrderBy(cell => cell.transform.position.x).ToArray();
            Require(cells.Length == count, $"fase {index} possui {count} células");
            player.Respawn(cells[0].transform.position);
            yield return Pause(.09f);
            Require(!cells[0].gameObject.activeSelf && FindAnyObjectByType<CellPulse>() != null && PlayingEffects(),
                $"coleta da fase {index} aplica brilho e efeito sonoro");
            foreach (var item in cells.Where(item => item.gameObject.activeSelf))
            {
                player.Respawn(item.transform.position);
                yield return Pause(.18f);
            }
            Require(Hud($"CÉLULAS   {count}/{count}") && Hud($"PONTOS   {incomingScore + 100 * count:0000}") &&
                door.GetComponent<SpriteRenderer>().sprite.name == "PortaAberta",
                $"fase {index} coleta todas as células e libera a porta");
            player.Respawn(door.transform.position + Vector3.right * .35f);
            yield return Pause(.31f);
            if (index < 3)
                Require(Scene($"Level{index + 1:00}"), $"saída da fase {index} carrega a próxima cena");
        }

        private IEnumerator Click(string label)
        {
            Button button = FindObjectsByType<Button>().Single(choice => choice.name == label);
            Vector2 point = RectTransformUtility.WorldToScreenPoint(null, button.transform.position);
            var hits = new System.Collections.Generic.List<RaycastResult>();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = point }, hits);
            Require(hits.Any(hit => hit.gameObject == button.gameObject), $"UI expõe a área clicável de {label}");
            InputSystem.QueueStateEvent(mouse, new MouseState { position = point });
            yield return InterfaceWait(.06f);
            InputSystem.QueueStateEvent(mouse, new MouseState { position = point }.WithButton(MouseButton.Left));
            yield return InterfaceWait(.06f);
            InputSystem.QueueStateEvent(mouse, new MouseState { position = point });
            yield return InterfaceWait(.25f);
        }

        private static object InterfaceWait(float seconds) =>
            Time.timeScale == 0 ? new WaitForSecondsRealtime(seconds) : Pause(seconds);

        private bool PlayingEffects() =>
            FindAnyObjectByType<StationAudio>().GetComponents<AudioSource>().Any(s => !s.loop && s.isPlaying);

        private void VerifyTypography(string screen)
        {
            var canvas = FindAnyObjectByType<Canvas>();
            var scaler = canvas.GetComponent<CanvasScaler>();
            var labels = canvas.GetComponentsInChildren<TextMeshProUGUI>()
                .Where(label => !string.IsNullOrEmpty(label.text)).ToArray();
            Require(scaler.uiScaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize &&
                scaler.referenceResolution == new Vector2(1920, 1080) &&
                canvas.renderMode == RenderMode.ScreenSpaceOverlay && !canvas.pixelPerfect &&
                FindAnyObjectByType<Camera>().targetTexture == null &&
                labels.Length > 0 && canvas.GetComponentsInChildren<Text>(true).Length == 0,
                $"{screen} usa apenas TextMeshPro em Canvas de referência Full HD");

            Canvas.ForceUpdateCanvases();
            foreach (var label in labels)
            {
                label.ForceMeshUpdate();
                if (label.font == null || label.font.name != "Inter-Regular SDF" ||
                    label.font.atlasWidth != 2048 || label.font.atlasHeight != 2048 ||
                    label.font.atlasTexture.filterMode != FilterMode.Bilinear ||
                    label.fontSharedMaterial.shader.name != "TextMeshPro/Distance Field" ||
                    !label.font.HasCharacters(label.text) || label.mesh.vertexCount == 0 ||
                    label.isTextOverflowing || label.isTextTruncated)
                    throw new InvalidOperationException($"Rótulo de {screen} fora da área ou sem glifos Inter: {label.text}");
            }
            Write($"OK {screen} renderiza a fonte Inter, com acentos e sem cortes");
        }

        private IEnumerator CaptureStill()
        {
            while (true)
            {
                yield return new WaitForEndOfFrame();
                if (string.IsNullOrEmpty(photo)) continue;
                string filename = photo;
                photo = null;
                Texture2D texture = ScreenCapture.CaptureScreenshotAsTexture();
                if (texture.width == 1920 && texture.height == 1080)
                {
                    Directory.CreateDirectory("Docs/Imagens");
                    File.WriteAllBytes($"Docs/Imagens/{filename}.png", texture.EncodeToPNG());
                }
                else
                    Write($"CAPTURA OMITIDA {filename}: o Game View está em {texture.width} × {texture.height}");
                Destroy(texture);
            }
        }

        private void ReadPlayer()
        {
            player = FindAnyObjectByType<Astronaut>();
            body = player.GetComponent<Rigidbody2D>();
            animator = player.GetComponent<Animator>();
        }

        private bool Playing(string clip) => animator.GetCurrentAnimatorClipInfo(0).Any(info => info.clip.name == clip);
        private void Write(string message) { File.AppendAllText(report, message + "\n"); Debug.Log("AUDITORIA " + message); }
        private void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
            Write("OK " + message);
        }
        private void Keys(params Key[] keys) => InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
        private static WaitForSeconds Pause(float time) => new(time);
        private static bool Scene(string name) => SceneManager.GetActiveScene().name == name;
        private static bool Hud(string value)
        {
            var hud = FindAnyObjectByType<StationHud>();
            return hud != null && hud.GetComponentsInChildren<TMP_Text>().Any(text => text.text.Contains(value));
        }
    }
}
#endif
