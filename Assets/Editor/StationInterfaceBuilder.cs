using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace SpaceDefender.Editor
{
    public static partial class SpaceDefenderSetup
    {
        public const string MenuPath = "Assets/Scenes/MainMenu.unity";
        public const string VisualProfilePath = "Assets/SpaceDefender/Art/StationVisualProfile.asset";

        private static GameObject BuildCanvas(string name)
        {
            var canvas = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            return canvas;
        }

        private static void BuildEventSystem(GameObject firstSelection = null)
        {
            var events = new GameObject("Entrada da interface", typeof(EventSystem));
            events.GetComponent<EventSystem>().firstSelectedGameObject = firstSelection;
            var module = events.AddComponent<InputSystemUIInputModule>();
            var bindings = InterfaceActions();
            module.actionsAsset = bindings.First().action.actionMap.asset;
            module.move = bindings.Single(action => action.action.name == "Navigate");
            module.submit = bindings.Single(action => action.action.name == "Submit");
            module.point = bindings.Single(action => action.action.name == "Point");
            module.leftClick = bindings.Single(action => action.action.name == "Click");
        }

        private static InputActionReference[] InterfaceActions()
        {
            const string path = "Assets/SpaceDefender/Input/Interface.asset";
            var existing = AssetDatabase.LoadAllAssetsAtPath(path).OfType<InputActionReference>().ToArray();
            if (existing.Length == 4) return existing;

            Directory.CreateDirectory("Assets/SpaceDefender/Input");
            AssetDatabase.Refresh();
            var asset = ScriptableObject.CreateInstance<InputActionAsset>();
            var map = asset.AddActionMap("Interface");
            var navigate = map.AddAction("Navigate", InputActionType.PassThrough, expectedControlLayout: "Vector2");
            navigate.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
            navigate.AddBinding("<Gamepad>/dpad");
            var submit = map.AddAction("Submit", InputActionType.Button, "<Keyboard>/enter");
            submit.AddBinding("<Keyboard>/numpadEnter");
            submit.AddBinding("<Gamepad>/buttonSouth");
            var point = map.AddAction("Point", InputActionType.PassThrough, "<Mouse>/position",
                expectedControlLayout: "Vector2");
            var click = map.AddAction("Click", InputActionType.PassThrough, "<Mouse>/leftButton",
                expectedControlLayout: "Button");
            AssetDatabase.CreateAsset(asset, path);
            var references = new[] { navigate, submit, point, click }.Select(InputActionReference.Create).ToArray();
            foreach (var reference in references)
                AssetDatabase.AddObjectToAsset(reference, asset);
            AssetDatabase.SaveAssets();
            return references;
        }

        private static Button InterfaceButton(Transform parent, TMP_FontAsset font, string title, Vector2 position,
            Vector2 size, Color background, Color ink)
        {
            RectTransform rect = Panel(parent, title, new Vector2(.5f, .5f), position, size, background);
            var image = rect.GetComponent<Image>();
            image.raycastTarget = true;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            ColorBlock colors = button.colors;
            colors.highlightedColor = new Color(.86f, 1f, .99f);
            colors.selectedColor = new Color(.72f, .91f, .95f);
            colors.disabledColor = new Color(.27f, .45f, .53f);
            button.colors = colors;
            Label(rect, font, title, Vector2.zero, size, 25, ink, TextAlignmentOptions.Center, FontStyles.Bold);
            return button;
        }

        private static void BuildMissionMenu(Sprite picture, Sprite astronaut, TMP_FontAsset font)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var backdropCamera = new GameObject("Câmera do menu", typeof(Camera), typeof(AudioListener));
            var camera = backdropCamera.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color32(8, 16, 31, 255);
            var canvas = BuildCanvas("Menu inicial");
            Color ink = new Color32(228, 241, 250, 255);
            Color mint = new Color32(100, 255, 230, 255);
            var stage = FullImage(canvas.transform, "Estação orbital", picture, new Color32(180, 203, 229, 255));
            stage.gameObject.AddComponent<AspectRatioFitter>().aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            stage.GetComponent<AspectRatioFitter>().aspectRatio = picture.rect.width / picture.rect.height;
            FullImage(canvas.transform, "Sombra editorial", EffectSprite("GradienteMenu", true), new Color32(5, 12, 24, 255));
            var footer = Panel(canvas.transform, "Rodapé", new Vector2(.5f, 0), new Vector2(0, 43),
                new Vector2(1920, 86), new Color32(6, 14, 27, 233));
            Panel(footer, "Linha de luz", new Vector2(.5f, 1), Vector2.zero, new Vector2(1920, 2), mint);

            Vector2 left = new(-436, 25);
            Illustration(canvas.transform, "Astronauta", astronaut, new Vector2(509, -8), new Vector2(578, 826));
            var central = MenuCard(canvas.transform, "Apresentação", left, mint);
            Label(central, font, "MISSÃO ORBITAL", new Vector2(0, 330), new Vector2(725, 35),
                 22, mint, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            Label(central, font, "SPACEDEFENDER", new Vector2(0, 260), new Vector2(733, 100),
                 76, ink, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            Label(central, font, "Recupere as células de energia e estabilize o reator.",
                new Vector2(0, 178), new Vector2(725, 50), 26, ink, TextAlignmentOptions.MidlineLeft);
            Button[] main = MenuButtons(central, font, mint, 100, 64, "Nova missão", "Continuar missão",
                "Selecionar fase", "Como jogar", "Configurações", "Créditos", "Sair");
            var sectors = MenuCard(canvas.transform, "Selecionar fase", left, mint);
            MenuHeading(sectors, font, "Selecionar fase", mint);
            Button[] sectorButtons = MenuButtons(sectors, font, mint, 130, 88,
                "01   Estação Espacial", "02   Laboratório Abandonado", "03   Reator Nuclear", "Voltar");
            var guide = MenuCard(canvas.transform, "Como jogar", left, mint);
            MenuHeading(guide, font, "Como jogar", mint);
            MenuLines(guide, font, ink, "WASD ou setas   ·   Andar e escalar", "Shift   ·   Correr", "Espaço   ·   Pular",
                "Esc   ·   Pausar", "Caia sobre os robôs para derrotá-los.", "Colete as células e alcance a porta.");
            var guideBack = MenuButtons(guide, font, mint, -266, 64, "Voltar")[0];
            var credits = MenuCard(canvas.transform, "Créditos", left, mint);
            MenuHeading(credits, font, "Créditos", mint);
            MenuLines(credits, font, ink, "Projeto   ·   SpaceDefender", "Aluno   ·   Victor Mattos", "Instituição   ·   UNIFECAF",
                "Curso   ·   Análise e Desenvolvimento de Sistemas", "Disciplina   ·   Game Development",
                "Tecnologias   ·   Unity, C# e Visual Studio Code", "Ano   ·   2026");
            var creditsBack = MenuButtons(credits, font, mint, -266, 64, "Voltar")[0];
            var settings = BuildSettings(canvas.transform, font, left, mint);
            sectors.gameObject.SetActive(false);
            guide.gameObject.SetActive(false);
            credits.gameObject.SetActive(false);
            Label(footer, font, "ENTER   confirmar    ·    SETAS OU MOUSE   navegar",
                new Vector2(0, 1), new Vector2(1180, 42), 22, ink, TextAlignmentOptions.Center);

            BuildEventSystem(main[0].gameObject);
            canvas.AddComponent<MissionMenu>().Configure(central.gameObject, sectors.gameObject, guide.gameObject,
                credits.gameObject, settings, main, sectorButtons.Take(3).ToArray(), sectorButtons[3], guideBack, creditsBack);
            var sound = new GameObject("Trilha do menu").AddComponent<AudioSource>();
            sound.clip = LoadSound("orbita");
            sound.loop = true;
            sound.playOnAwake = true;
            sound.volume = .28f;
            if (!EditorSceneManager.SaveScene(scene, MenuPath))
                throw new InvalidOperationException("Falha ao salvar o menu inicial.");
        }

        private static RectTransform MenuCard(Transform parent, string name, Vector2 position, Color accent)
        {
            var panel = Panel(parent, name, new Vector2(.5f, .5f), position, new Vector2(864, 824),
                new Color32(6, 15, 28, 237));
            Panel(panel, "Marca lateral", new Vector2(0, .5f), new Vector2(2, 0), new Vector2(4, 824), accent);
            return panel;
        }

        private static void MenuHeading(RectTransform parent, TMP_FontAsset font, string title, Color accent) =>
            Label(parent, font, title, new Vector2(0, 272), new Vector2(720, 90), 54, accent,
                TextAlignmentOptions.MidlineLeft, FontStyles.Bold);

        private static void MenuLines(RectTransform parent, TMP_FontAsset font, Color ink, params string[] lines)
        {
            for (int index = 0; index < lines.Length; index++)
                Label(parent, font, lines[index], new Vector2(0, 172 - index * 52), new Vector2(720, 42),
                    24, ink, TextAlignmentOptions.MidlineLeft);
        }

        private static Button[] MenuButtons(RectTransform panel, TMP_FontAsset font, Color accent, float top,
            float spacing, params string[] items)
        {
            var buttons = new Button[items.Length];
            for (int index = 0; index < items.Length; index++)
                buttons[index] = InterfaceButton(panel, font, items[index], new Vector2(0, top - index * spacing),
                    new Vector2(720, 54), index == 0 ? accent : new Color32(32, 54, 74, 255),
                    index == 0 ? new Color32(7, 20, 29, 255) : new Color32(228, 241, 250, 255));
            return buttons;
        }

        private static StationSettingsMenu BuildSettings(Transform parent, TMP_FontAsset font, Vector2 position, Color accent)
        {
            var panel = MenuCard(parent, "Painel de configurações", position, accent);
            MenuHeading(panel, font, "Configurações", accent);
            var controls = MenuButtons(panel, font, accent, 140, 84, "Volume geral", "Resolução", "Tela cheia", "Voltar");
            var settings = panel.gameObject.AddComponent<StationSettingsMenu>();
            settings.Configure(controls[0], controls[1], controls[2], controls[3]);
            panel.gameObject.SetActive(false);
            return settings;
        }

        private static StationPauseMenu BuildPause(StationHud hud, TMP_FontAsset font, Color accent)
        {
            var panel = MenuCard(hud.transform, "Painel de pausa", Vector2.zero, accent);
            panel.GetComponent<Image>().raycastTarget = true;
            MenuHeading(panel, font, "Jogo pausado", accent);
            var controls = MenuButtons(panel, font, accent, 140, 84, "Continuar", "Reiniciar fase", "Configurações", "Menu inicial");
            var settings = BuildSettings(hud.transform, font, Vector2.zero, accent);
            panel.gameObject.SetActive(false);
            var pause = hud.gameObject.AddComponent<StationPauseMenu>();
            pause.Configure(panel.gameObject, settings, controls[0], controls[1], controls[2], controls[3]);
            return pause;
        }

        private static void Illustration(Transform parent, string name, Sprite sprite, Vector2 position, Vector2 size)
        {
            RectTransform rect = Panel(parent, name, new Vector2(.5f, .5f), position, size, Color.white);
            var image = rect.GetComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = true;
        }
    }
}
