#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace SpaceDefender
{
    public sealed partial class StationPlayValidation
    {
        private int routeScore;
        private int routeSector;
        private static readonly WaitForFixedUpdate RouteStep = new();

        // A rota só envia teclas e lê o estado da partida. Portas, física e coleta agem normalmente.
        private IEnumerator VerifyContinuousCampaign()
        {
            routeScore = 0;
            Require(Scene("MainMenu") && SceneManager.sceneCountInBuildSettings == 4 &&
                Enumerable.Range(1, 3).All(index => SceneUtility.GetScenePathByBuildIndex(index) == $"Assets/Scenes/Level{index:00}.unity"),
                "campanha contínua começa no menu com as três fases na lista de build");
            Keys(Key.Enter);
            yield return Pause(.4f);
            Keys();
            BeginRouteSector(1, 4);
            yield return WalkTo(6.15f);
            yield return JumpTo(10.7f);
            yield return ClimbAt(10.7f);
            yield return WalkTo(18.74f);
            yield return JumpTo(24.2f);
            yield return WalkTo(25.08f);
            yield return JumpTo(28.65f);
            yield return JumpTo(33.72f);
            yield return WalkTo(34.54f);
            yield return JumpTo(39.55f);
            yield return WalkTo(40.4f);
            yield return Stomp(43.1f, 44.85f);
            yield return ThroughDoor(46.2f, 4);

            BeginRouteSector(2, 5);
            yield return ClimbAt(7.8f);
            yield return WalkTo(12.82f);
            yield return JumpTo(18.42f);
            yield return WalkTo(19.72f);
            yield return Stomp(21.75f, 21.15f);
            yield return WalkTo(22.9f);
            yield return JumpTo(27.8f);
            yield return ClimbAt(27.8f);
            yield return WalkTo(32.65f);
            yield return JumpTo(36.20f);
            yield return Stomp(38.3f, 38.30f);
            yield return JumpTo(42.2f);
            yield return WalkTo(42.4f);
            yield return JumpTo(46.15f);
            yield return WalkTo(46.34f);
            yield return JumpTo(50.95f);
            yield return Stomp(53.6f, 53.0f);
            yield return ThroughDoor(56.2f, 5);

            BeginRouteSector(3, 6);
            yield return WalkTo(4.7f);
            yield return JumpTo(8.5f);
            yield return ClimbAt(8.5f);
            yield return WalkTo(12.97f);
            yield return JumpTo(19.0f);
            yield return JumpTo(22.65f);
            yield return WalkTo(24.0f);
            yield return JumpTo(29.12f);
            yield return JumpTo(34.15f);
            yield return Stomp(36.65f, 36.15f, waitUntilReturningAt: 36.95f);
            yield return JumpTo(40.4f);
            yield return ClimbAt(40.4f);
            yield return WalkTo(41.65f);
            yield return Stomp(44f, 43.9f);
            yield return WalkTo(45.82f);
            yield return JumpTo(49.78f);
            yield return JumpTo(52.65f);
            yield return WalkTo(53.5f);
            yield return JumpTo(56.94f);
            yield return WalkTo(57.12f);
            yield return JumpTo(61.71f);
            yield return Stomp(63.05f, 62.9f);
            yield return ThroughDoor(66.2f, 6, jump: true);
            Require(Scene("Level03") && Hud("Missão concluída") && Hud("2900 pontos") &&
                Hud("VIDAS   3") && !body.simulated, "vitória natural na terceira fase com 15 células, 7 robôs e 2900 pontos");
            VerifyTypography("vitória da campanha contínua");
            photo = "campanha-concluida";
            yield return Pause(.16f);
        }

        private void BeginRouteSector(int index, int cells)
        {
            routeSector = index;
            ReadPlayer();
            Require(Scene($"Level{index:00}") && Hud($"PONTOS   {routeScore:0000}") &&
                Hud("VIDAS   3") && Hud($"CÉLULAS   0/{cells}") && !Hud("Missão concluída"),
                $"fase {index} iniciou pela rota natural, com pontos e vidas preservados");
        }

        private IEnumerator WalkTo(float target)
        {
            for (int tick = 0; tick < 220 && Mathf.Abs(target - body.position.x) > .075f; tick++)
            {
                RouteInput(target, false, false);
                yield return RouteStep;
                RouteAlive(target);
            }
            Keys();
            yield return Pause(.06f);
            RoutePosition(target, "andou");
        }

        private IEnumerator JumpTo(float target)
        {
            float startY = body.position.y;
            for (int tick = 0; tick < 5; tick++)
            {
                RouteInput(target, true, true);
                yield return RouteStep;
            }
            if (body.position.y <= startY + .18f) throw new InvalidOperationException($"Pulo não iniciou rumo a {target}, posição {body.position}");
            yield return SettleAt(target);
            RoutePosition(target, "pulou");
        }

        private IEnumerator ClimbAt(float ladder)
        {
            yield return WalkTo(ladder);
            Keys(Key.W);
            for (int tick = 0; tick < 100 && body.position.y < 4.17f; tick++)
                yield return RouteStep;
            if (body.position.y < 4.17f) throw new InvalidOperationException($"Escada {ladder}, posição {body.position}");
            yield return WalkTo(ladder + 1.22f);
            yield return SettleAt(ladder + 1.22f);
            if (body.position.y < 3.8f) throw new InvalidOperationException($"Não chegou à plataforma da escada {ladder}, posição {body.position}");
        }

        private IEnumerator Stomp(float home, float landing, float waitUntilReturningAt = 0)
        {
            var robot = FindObjectsByType<PatrolRobot>()
                .Where(candidate => !candidate.IsDefeated)
                .OrderBy(candidate => Mathf.Abs(candidate.transform.position.x - home)).First();
            var robotBody = robot.GetComponent<Rigidbody2D>();
            var robotAnimator = robot.GetComponent<Animator>();
            if (waitUntilReturningAt > 0)
            {
                Keys();
                bool returning = false;
                for (int tick = 0; tick < 140 && !returning; tick++)
                {
                    float previousX = robotBody.position.x;
                    yield return RouteStep;
                    returning = previousX >= waitUntilReturningAt && robotBody.position.x < waitUntilReturningAt;
                }
                if (!returning) throw new InvalidOperationException($"Patrulha em {home} não cruzou o ponto de retorno");
            }
            int liveBefore = FindObjectsByType<EnergyCell>().Length;
            int scoreBefore = ReadHudScore();
            for (int tick = 0; tick < 47 && !robot.IsDefeated; tick++)
            {
                Vector2 beforeContact = body.position;
                RouteInput(robotBody.position.x, true, tick < 4);
                yield return RouteStep;
                if (!Hud("VIDAS   3"))
                    throw new InvalidOperationException($"Dano antes do pisão em {home}, astronauta {beforeContact}, robô {robotBody.position}, quadro {tick}");
            }
            int collectedDuringJump = liveBefore - FindObjectsByType<EnergyCell>().Length;
            Require(robot.IsDefeated && !robot.GetComponent<Collider2D>().enabled && body.linearVelocity.y > 0 &&
                ReadHudScore() == scoreBefore + 200 + collectedDuringJump * 100 &&
                PlayingEffects() && Hud("VIDAS   3"), $"pisão em {home:0.00} derrotou robô, deu 200 pontos e impulso com efeito sonoro");
            routeScore += 200;
            yield return SettleAt(landing, robotAnimator);
            RoutePosition(landing, "pousou após o pisão");
        }

        private IEnumerator SettleAt(float target, Animator defeated = null)
        {
            bool checkDefeatClip = defeated != null;
            bool sawDefeatClip = false;
            for (int tick = 0; tick < 105; tick++)
            {
                RouteInput(target, true, false);
                yield return RouteStep;
                RouteAlive(target);
                if (checkDefeatClip && !sawDefeatClip && defeated != null &&
                    defeated.GetCurrentAnimatorClipInfo(0).Any(info => info.clip.name == "Robo_Derrota"))
                    sawDefeatClip = true;
                if (animator.GetBool("Grounded") && Mathf.Abs(target - body.position.x) <= .14f) break;
            }
            Keys();
            yield return Pause(.045f);
            if (checkDefeatClip) Require(sawDefeatClip, "Animator reproduz o clipe de derrota");
            if (!animator.GetBool("Grounded")) throw new InvalidOperationException($"Sem pouso em {target}, posição {body.position}");
        }

        private IEnumerator ThroughDoor(float door, int cells, bool jump = false)
        {
            routeScore += cells * 100;
            Require(Hud($"CÉLULAS   {cells}/{cells}") && Hud($"PONTOS   {routeScore:0000}") &&
                !Hud("Missão concluída"), $"fase {routeSector} coletou todas as células antes de tocar a saída");
            int current = routeSector;
            for (int tick = 0; tick < 145; tick++)
            {
                if (!Scene($"Level{current:00}") || Hud("Missão concluída")) break;
                RouteInput(door, jump, jump && tick < 4);
                yield return RouteStep;
            }
            Keys();
            yield return Pause(.36f);
            Require(current == 3 ? Hud("Missão concluída") : Scene($"Level{current + 1:00}"),
                $"porta da fase {current} respondeu ao contato do astronauta");
        }

        private void RouteInput(float target, bool sprint, bool jump)
        {
            float difference = target - body.position.x;
            Key direction = difference > 0 ? Key.D : Key.A;
            bool moving = Mathf.Abs(difference) > .065f;
            if (jump && !moving) Keys(Key.Space);
            else if (jump && sprint) Keys(direction, Key.LeftShift, Key.Space);
            else if (jump) Keys(direction, Key.Space);
            else if (!moving) Keys();
            else if (sprint && Mathf.Abs(difference) > .25f) Keys(direction, Key.LeftShift);
            else Keys(direction);
        }

        private void RouteAlive(float target)
        {
            if (!Hud("VIDAS   3"))
                throw new InvalidOperationException($"Dano na fase {routeSector} durante trecho rumo a {target}, posição {body.position}");
        }

        private void RoutePosition(float target, string action)
        {
            if (Mathf.Abs(target - body.position.x) > .25f)
                throw new InvalidOperationException($"Fase {routeSector}, alvo {target}, posição {body.position}");
            Write($"ROTA Level{routeSector:00} {action} até {body.position.x:0.00}, altura {body.position.y:0.00}");
        }

        private static int ReadHudScore()
        {
            string score = FindAnyObjectByType<StationHud>().GetComponentsInChildren<TMP_Text>()
                .Select(label => label.text).First(value => value.StartsWith("PONTOS", StringComparison.Ordinal));
            return int.Parse(score.Substring("PONTOS".Length));
        }
    }
}
#endif
