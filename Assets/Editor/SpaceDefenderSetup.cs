using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SpaceDefender.Editor
{
    public static partial class SpaceDefenderSetup
    {
        public const string LevelPath = "Assets/Scenes/Level01.unity";
        private const string Root = "Assets/SpaceDefender";
        private const string Art = Root + "/Sprites";
        private const string Animations = Root + "/Animations";
        private const string Prefabs = Root + "/Prefabs";
        private const string Audio = Root + "/Audio";
        private const string GroundLayer = "StationGround";
        private const string SamplePath = "Assets/Scenes/SampleScene.unity";

        [MenuItem("Tools/SpaceDefender/Setup Game")]
        private static void SetupFromMenu()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(LevelPath) != null &&
                !EditorUtility.DisplayDialog("SpaceDefender", "Reconstruir o menu e as três fases com os layouts iniciais?",
                    "Reconstruir", "Cancelar"))
                return;

            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                SetupGame();
        }

        [MenuItem("Tools/SpaceDefender/Setup Game", true)]
        private static bool CanSetup() => !EditorApplication.isPlayingOrWillChangePlaymode;

        // Também pode ser chamado com -executeMethod SpaceDefender.Editor.SpaceDefenderSetup.SetupGame.
        public static void SetupGame()
        {
            Directory.CreateDirectory(Art);
            Directory.CreateDirectory(Animations);
            Directory.CreateDirectory(Prefabs);
            Directory.CreateDirectory(Root + "/Art");
            Directory.CreateDirectory("Assets/Scenes");
            AssetDatabase.Refresh();

            int ground = EnsureGroundLayer();
            if (GraphicsSettings.defaultRenderPipeline == null)
                GraphicsSettings.defaultRenderPipeline =
                    AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/UniversalRP.asset");

            var profile = AssetDatabase.LoadAssetAtPath<StationVisualProfile>(VisualProfilePath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<StationVisualProfile>();
                AssetDatabase.CreateAsset(profile, VisualProfilePath);
            }
            BindFinalProfile(profile);
            RuntimeAnimatorController astronautController = StationAnimationFactory.Astronaut(Art, Animations);
            RuntimeAnimatorController robotController = StationAnimationFactory.Robot(Art, Animations);
            if (profile.astronautClips != null) astronautController = profile.astronautClips;
            if (profile.robotClips != null) robotController = profile.robotClips;
            var idle = PickSprite(profile.astronautIdle, () => AssetDatabase.LoadAssetAtPath<Sprite>($"{Art}/Astronauta_Parado.png"));
            var robotIdle = PickSprite(profile.robotIdle, () => AssetDatabase.LoadAssetAtPath<Sprite>($"{Art}/Robo_EsteiraA.png"));
            var cellSprite = PickSprite(profile.cell, () => StationSpriteFactory.Cell(Art));
            var platform = PickSprite(profile.platform, () => StationSpriteFactory.Platform(Art));
            var ladder = PickSprite(profile.ladder, () => StationSpriteFactory.Ladder(Art));
            var wall = PickSprite(profile.wall, () => StationSpriteFactory.Wall(Art));
            var hazard = PickSprite(profile.hazard, () => StationSpriteFactory.Hazard(Art));
            var closedDoor = PickSprite(profile.doorClosed, () => StationSpriteFactory.Door(Art, false));
            var openDoor = PickSprite(profile.doorOpen, () => StationSpriteFactory.Door(Art, true));
            TMP_FontAsset interfaceFont = StationTypography.LoadFont();
            Material statusMaterial = StationTypography.LoadStatusMaterial(interfaceFont);

            GameObject playerPrefab = BuildAstronaut(ground, astronautController, idle);
            GameObject robotPrefab = BuildRobot(robotController, robotIdle);
            GameObject spiderPrefab = UsesFinalArt ? BuildRobot(
                StationAnimationFactory.Spider(Animations, StationAnimationFactory.Robot(Art, Animations)),
                ImportFinalSprite("Robos/Aranha01"), true) : robotPrefab;
            GameObject cellPrefab = BuildCell(cellSprite);
            GameObject doorPrefab = BuildDoor(closedDoor, openDoor);
            GameObject hazardPrefab = BuildHazard(hazard);
            GameObject ladderPrefab = BuildLadder(ladder);

            StationSector[] sectors = StationSector.Campaign();
            var landmarks = sectors.Select(sector =>
                PickSprite(profile.Landmark(sector.Theme), () => StationSpriteFactory.Landmark(Art, sector.Theme))).ToArray();
            foreach (StationSector sector in sectors)
            {
                Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var level = new GameObject($"{sector.Scene} · {sector.Title}");
                var scenery = Child(level.transform, "Cenário").transform;
                var entities = Child(level.transform, "Entidades").transform;
                var props = Child(level.transform, "Células de energia").transform;
                var spawn = Child(level.transform, "Ponto de respawn").transform;
                spawn.position = new Vector3(2.4f, 0.77f);
                var player = Place(playerPrefab, entities, spawn.position).GetComponent<Astronaut>();
                var hud = BuildHud(sector, interfaceFont, statusMaterial);
                var pause = BuildPause(hud, interfaceFont, sector.Accent);
                BuildEventSystem();
                var session = level.AddComponent<LevelSession>();
                var sounds = BuildAudio(level.transform);
                var doorObject = Place(doorPrefab, entities, new Vector2(sector.Width - 1.8f, 1.33f));
                var door = doorObject.GetComponent<ExitDoor>();
                door.Configure(session, doorObject.GetComponent<SpriteRenderer>(), closedDoor, openDoor);
                PrefabUtility.RecordPrefabInstancePropertyModifications(door);
                player.BindSession(session);
                PrefabUtility.RecordPrefabInstancePropertyModifications(player);

                foreach (Vector2 position in sector.Cells)
                {
                    var cell = Place(cellPrefab, props, position).GetComponent<EnergyCell>();
                    cell.Configure(session);
                    PrefabUtility.RecordPrefabInstancePropertyModifications(cell);
                }

                session.Configure(player, spawn, hud, door, sounds, pause, sector.Cells.Length, sector.Next, sector.Message);
                Camera view = BuildCamera(player.transform, sector.Width);
                var sectorPlatform = sector.Theme == 1 ? profile.laboratoryPlatform : sector.Theme == 2 ? profile.reactorPlatform : platform;
                BuildScenery(scenery, PickSprite(sectorPlatform, () => platform), wall, landmarks[sector.Theme],
                    profile.Background(sector.Theme), view, ground, sector);
                foreach (float x in sector.Ladders)
                    Place(ladderPrefab, scenery, new Vector2(x, 0));
                foreach (float x in sector.Hazards)
                    PlaceHazard(hazardPrefab, entities, session, new Vector2(x, .42f));
                for (int i = 0; i < sector.Robots.Length; i++)
                {
                    var robot = sector.Robots[i];
                    var model = sector.Theme > 0 && i % 2 == 1 ? spiderPrefab : robotPrefab;
                    PlaceRobot(model, entities, session, new Vector2(robot.X, robot.Y), robot.Left, robot.Right, robot.Speed);
                }

                var light = new GameObject("Luz global 2D").AddComponent<Light2D>();
                light.lightType = Light2D.LightType.Global;
                light.intensity = UsesFinalArt ? .95f : 1;

                string path = $"Assets/Scenes/{sector.Scene}.unity";
                if (!EditorSceneManager.SaveScene(scene, path))
                    throw new InvalidOperationException($"Falha ao salvar {path}.");
            }

            BuildMissionMenu(PickSprite(profile.stationBackground, () => landmarks[0]),
                PickSprite(profile.menuPortrait, () => idle), interfaceFont);
            var paths = new[] { MenuPath }.Concat(sectors.Select(sector => $"Assets/Scenes/{sector.Scene}.unity")).ToArray();
            var otherScenes = EditorBuildSettings.scenes.Where(entry =>
                !paths.Contains(entry.path) && entry.path != SamplePath);
            EditorBuildSettings.scenes = paths.Select(path => new EditorBuildSettingsScene(path, true))
                .Concat(otherScenes).ToArray();
            AssetDatabase.SaveAssets();
            Debug.Log("SpaceDefender: menu e campanha Level01–Level03 salvos e registrados.");
        }

        private static StationAudio BuildAudio(Transform parent)
        {
            var obj = Child(parent, "Trilha e efeitos");
            var track = obj.AddComponent<AudioSource>();
            track.playOnAwake = false;
            track.loop = true;
            track.volume = .31f;
            track.clip = LoadSound("orbita");
            var signals = obj.AddComponent<AudioSource>();
            signals.playOnAwake = false;
            signals.volume = .55f;
            var audio = obj.AddComponent<StationAudio>();
            audio.Configure(track, signals, LoadSound("pulo"), LoadSound("coleta"), LoadSound("dano"),
                LoadSound("robo"), LoadSound("bloqueio"), LoadSound("saida"), LoadSound("derrota"));
            return audio;
        }

        // Campos vazios de UnityEngine.Object também podem carregar um nulo serializado.
        private static Sprite PickSprite(Sprite supplied, Func<Sprite> fallback) => supplied != null ? supplied : fallback();

        private static AudioClip LoadSound(string name)
        {
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>($"{Audio}/{name}.wav");
            if (clip == null)
                throw new InvalidOperationException($"Áudio ausente: {name}.wav");
            return clip;
        }

        private static GameObject BuildAstronaut(int ground, RuntimeAnimatorController controller, Sprite idle)
        {
            var obj = new GameObject("Astronauta");
            var sprite = AddSprite(obj, idle, 10);
            var animator = obj.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            var body = obj.AddComponent<Rigidbody2D>();
            body.gravityScale = 3.1f;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            var capsule = obj.AddComponent<CapsuleCollider2D>();
            capsule.size = new Vector2(0.67f, 1.5f);
            obj.AddComponent<Astronaut>().Configure(body, capsule, sprite, animator, 1 << ground);
            return SavePrefab(obj);
        }

        private static GameObject BuildRobot(RuntimeAnimatorController controller, Sprite idle, bool spider = false)
        {
            var obj = new GameObject(spider ? "Robô aranha" : "Robô patrulheiro");
            var sprite = AddSprite(obj, idle, 7);
            var animator = obj.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            var body = obj.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            AddTrigger(obj, new Vector2(0.96f, 0.95f), new Vector2(0, -0.05f));
            obj.AddComponent<PatrolRobot>().Configure(body, sprite, obj.GetComponent<BoxCollider2D>(), animator);
            return SavePrefab(obj);
        }

        private static GameObject BuildCell(Sprite sprite)
        {
            var obj = new GameObject("Célula de energia");
            AddSprite(obj, sprite, 6);
            AddTrigger(obj, new Vector2(0.66f, 0.76f));
            obj.AddComponent<EnergyCell>();
            if (UsesFinalArt)
            {
                var halo = AddSprite(Child(obj.transform, "Halo da célula"), EffectSprite("LuzDifusa", false), 5);
                halo.color = new Color(.26f, 1f, .66f, .72f);
                halo.transform.localScale = Vector3.one * 1.28f;
                MakeUnlit(halo);
            }
            return SavePrefab(obj);
        }

        private static GameObject BuildDoor(Sprite closed, Sprite open)
        {
            var obj = new GameObject("Porta de saída");
            var renderer = AddSprite(obj, closed, 5);
            AddTrigger(obj, new Vector2(1.25f, 2.4f));
            obj.AddComponent<ExitDoor>().Configure(null, renderer, closed, open);
            return SavePrefab(obj);
        }

        private static GameObject BuildHazard(Sprite sprite)
        {
            var obj = new GameObject("Piso eletrificado");
            AddSprite(obj, sprite, 6);
            AddTrigger(obj, new Vector2(1.72f, 0.53f), new Vector2(0, -0.1f));
            obj.AddComponent<DamageZone>();
            return SavePrefab(obj);
        }

        private static GameObject BuildLadder(Sprite sprite)
        {
            var obj = new GameObject("Escada de manutenção");
            AddTrigger(obj, new Vector2(0.68f, 4.1f), new Vector2(0, 2.05f));
            obj.AddComponent<Ladder>();
            if (UsesFinalArt)
            {
                var ladder = Child(obj.transform, "Escada visível");
                ladder.transform.localPosition = new Vector3(0, 2.05f);
                ladder.transform.localScale = new Vector3(.68f / sprite.bounds.size.x, 4.1f / sprite.bounds.size.y, 1);
                AddSprite(ladder, sprite, 1);
                return SavePrefab(obj);
            }
            for (int i = 0; i < 8; i++)
            {
                var rung = Child(obj.transform, $"Degrau {i + 1}");
                rung.transform.localPosition = new Vector3(0, 0.25f + i * 0.5f);
                AddSprite(rung, sprite, 1);
            }
            return SavePrefab(obj);
        }

        private static void PlaceRobot(GameObject prefab, Transform group, LevelSession session, Vector2 position,
            float left, float right, float speed)
        {
            GameObject robot = Place(prefab, group, position);
            var patrol = robot.GetComponent<PatrolRobot>();
            patrol.SetRoute(left, right, speed);
            patrol.BindSession(session);
            PrefabUtility.RecordPrefabInstancePropertyModifications(patrol);
        }

        private static void PlaceHazard(GameObject prefab, Transform group, LevelSession session, Vector2 position)
        {
            BindDamage(Place(prefab, group, position), session);
        }

        private static void BindDamage(GameObject obj, LevelSession session)
        {
            var damage = obj.GetComponent<DamageZone>();
            damage.Configure(session);
            PrefabUtility.RecordPrefabInstancePropertyModifications(damage);
        }

        private static void BuildScenery(Transform parent, Sprite metal, Sprite wall, Sprite landmark,
            Sprite scenic, Camera view, int ground, StationSector sector)
        {
            if (scenic != null) BuildScenicPlate(parent, view, scenic, sector);
            else
            {
                var background = Child(parent, "Estrutura da estação").transform;
                for (int x = 2; x < sector.Width + 2; x += 4)
                {
                    for (int y = -2; y <= 10; y += 4)
                    {
                        var panel = Child(background, "Painel de fundo");
                        panel.transform.position = new Vector3(x, y);
                        AddSprite(panel, wall, -10).color = sector.WallTint;
                    }
                }

                for (int x = 6; x < sector.Width - 2; x += 15)
                {
                    var detail = Child(background, "Estrutura característica");
                    detail.transform.position = new Vector3(x, sector.Theme == 0 ? 4.7f : 2.9f);
                    detail.transform.localScale = Vector3.one * 1.25f;
                    AddSprite(detail, landmark, -6);
                }
            }

            var floors = Child(parent, "Plataformas e paredes").transform;
            for (int i = 0; i < sector.Decks.Length; i++)
            {
                StationSector.Deck deck = sector.Decks[i];
                Solid(floors, $"Plataforma {i + 1}", metal, ground, deck.Left, deck.Right, deck.Top);
            }
            Solid(floors, "Muro esquerdo", metal, ground, -0.6f, 0.1f, 8, 9);
            Solid(floors, "Muro direito", metal, ground, sector.Width - .1f, sector.Width + .6f, 8, 9);
        }

        private static void Solid(Transform parent, string name, Sprite metal, int layer,
            float left, float right, float top, float height = 0.67f)
        {
            GameObject obj = Child(parent, name);
            obj.layer = layer;
            obj.transform.position = new Vector3((left + right) / 2, top - height / 2);
            float width = right - left;
            obj.AddComponent<BoxCollider2D>().size = new Vector2(width, height);

            // Cada trecho tem um único colisor e sprites lado a lado.
            int pieces = Mathf.CeilToInt(width / metal.bounds.size.x);
            float pieceWidth = width / pieces;
            for (int i = 0; i < pieces; i++)
            {
                var tile = Child(obj.transform, "Placa metálica");
                tile.transform.localPosition = new Vector3(-width / 2 + pieceWidth * (i + 0.5f), 0);
                tile.transform.localScale = new Vector3(pieceWidth / metal.bounds.size.x, height / metal.bounds.size.y, 1);
                AddSprite(tile, metal, 0);
            }
        }

        private static Camera BuildCamera(Transform target, float width)
        {
            var obj = new GameObject("Câmera principal");
            obj.tag = "MainCamera";
            obj.transform.position = new Vector3(9.75f, 2.75f, -10);
            var camera = obj.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5.5f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color32(10, 17, 31, 255);
            obj.AddComponent<AudioListener>();
            obj.AddComponent<StationCamera>().Configure(target, width);
            return camera;
        }

        private static StationHud BuildHud(StationSector sector, TMP_FontAsset font, Material statusMaterial)
        {
            var canvas = BuildCanvas("HUD");
            Color ink = new Color32(225, 240, 248, 255);
            Color accent = sector.Accent;
            Color panel = new Color32(6, 15, 29, 234);
            var top = Panel(canvas.transform, "Painel de status", new Vector2(0, 1),
                new Vector2(431, -99), new Vector2(766, 126), panel);
            Panel(top, "Sinal de setor", new Vector2(0, .5f), new Vector2(2, 0), new Vector2(4, 126), accent);
            Panel(top, "Divisor", new Vector2(.5f, .5f), new Vector2(0, -1), new Vector2(708, 1),
                new Color32(122, 178, 197, 120));
            Label(top, font, $"SPACEDEFENDER   /   {sector.Title.ToUpperInvariant()}",
                new Vector2(0, 27), new Vector2(708, 38), 25, accent, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            var lives = Label(top, font, "", new Vector2(-260, -29), new Vector2(178, 36), 23, ink, TextAlignmentOptions.MidlineLeft);
            var score = Label(top, font, "", new Vector2(-53, -29), new Vector2(191, 36), 23, ink, TextAlignmentOptions.MidlineLeft);
            var cells = Label(top, font, "", new Vector2(150, -29), new Vector2(173, 36), 23, ink, TextAlignmentOptions.MidlineLeft);
            lives.name = "Vidas";
            score.name = "Pontuação";
            cells.name = "Células";

            var bottom = Panel(canvas.transform, "Controles", new Vector2(.5f, 0),
                new Vector2(0, 49), new Vector2(1100, 54), panel);
            Label(bottom, font, "WASD / SETAS  mover e escalar    ·    SHIFT  correr    ·    ESPAÇO  pular    ·    R  reiniciar    ·    M  menu",
                Vector2.zero, new Vector2(1070, 38), 20, ink, TextAlignmentOptions.Center);
            var status = Label(canvas.transform, font, "", new Vector2(0, -164), new Vector2(1460, 52),
                26, accent, TextAlignmentOptions.Center, FontStyles.Bold, new Vector2(.5f, 1));
            status.name = "Mensagem da fase";
            status.fontSharedMaterial = statusMaterial;

            var overlay = FullImage(canvas.transform, "Tela de resultado", null, new Color32(2, 7, 15, 182));
            var result = Panel(overlay.transform, "Resultado", new Vector2(.5f, .5f),
                Vector2.zero, new Vector2(760, 334), panel);
            Panel(result, "Faixa de resultado", new Vector2(.5f, 1), new Vector2(0, -2), new Vector2(760, 4), accent);
            Label(result, font, "RELATÓRIO DA MISSÃO", new Vector2(0, 110), new Vector2(570, 28),
                18, accent, TextAlignmentOptions.Center, FontStyles.Bold);
            var title = Label(result, font, "", new Vector2(0, 49), new Vector2(650, 69),
                54, ink, TextAlignmentOptions.Center, FontStyles.Bold);
            var details = Label(result, font, "", new Vector2(0, -27), new Vector2(620, 36),
                24, ink, TextAlignmentOptions.Center);
            title.name = "Título do resultado";
            details.name = "Detalhes do resultado";
            var restart = InterfaceButton(result, font, "Reiniciar", new Vector2(-157, -103), new Vector2(280, 62),
                accent, new Color32(8, 20, 31, 255));
            var menu = InterfaceButton(result, font, "Menu inicial", new Vector2(157, -103), new Vector2(280, 62),
                new Color32(33, 53, 74, 255), ink);
            overlay.gameObject.SetActive(false);
            var hud = canvas.AddComponent<StationHud>();
            hud.Configure(lives, score, cells, status, overlay.gameObject, title, details, restart, menu);
            return hud;
        }

        private static RectTransform Panel(Transform parent, string name, Vector2 anchor, Vector2 position,
            Vector2 size, Color color)
        {
            var obj = new GameObject(name, typeof(RectTransform), typeof(Image));
            var rect = obj.GetComponent<RectTransform>();
            SetRect(rect, parent, anchor, position, size);
            var image = obj.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return rect;
        }

        private static TextMeshProUGUI Label(Transform parent, TMP_FontAsset font, string value, Vector2 position, Vector2 size,
            int fontSize, Color color, TextAlignmentOptions align, FontStyles style = FontStyles.Normal, Vector2? anchor = null)
        {
            var obj = new GameObject(value.Length == 0 ? "Texto dinâmico" : "Rótulo", typeof(RectTransform), typeof(TextMeshProUGUI));
            SetRect(obj.GetComponent<RectTransform>(), parent, anchor ?? new Vector2(0.5f, 0.5f), position, size);
            var text = obj.GetComponent<TextMeshProUGUI>();
            text.font = font;
            text.text = value;
            text.fontSize = fontSize;
            text.fontStyle = style;
            text.color = color;
            text.alignment = align;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.overflowMode = TextOverflowModes.Truncate;
            text.raycastTarget = false;
            return text;
        }

        private static void SetRect(RectTransform rect, Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
        {
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        private static int EnsureGroundLayer()
        {
            int existing = LayerMask.NameToLayer(GroundLayer);
            if (existing >= 0)
                return existing;

            var tags = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            var layers = tags.FindProperty("layers");
            for (int i = 8; i < layers.arraySize; i++)
            {
                var slot = layers.GetArrayElementAtIndex(i);
                if (string.IsNullOrEmpty(slot.stringValue))
                {
                    slot.stringValue = GroundLayer;
                    tags.ApplyModifiedPropertiesWithoutUndo();
                    return i;
                }
            }

            throw new InvalidOperationException("Reserve uma camada para StationGround em Project Settings.");
        }

        private static GameObject SavePrefab(GameObject obj)
        {
            string path = $"{Prefabs}/{obj.name}.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(obj, path);
            UnityEngine.Object.DestroyImmediate(obj);
            if (prefab == null)
                throw new InvalidOperationException($"Falha ao salvar {path}.");
            return prefab;
        }

        private static GameObject Place(GameObject prefab, Transform parent, Vector2 position)
        {
            var obj = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            obj.transform.position = position;
            return obj;
        }

        private static GameObject Child(Transform parent, string name)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            return obj;
        }

        private static SpriteRenderer AddSprite(GameObject obj, Sprite sprite, int order)
        {
            var renderer = obj.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = order;
            return renderer;
        }

        private static void AddTrigger(GameObject obj, Vector2 size, Vector2 offset = default)
        {
            var collider = obj.AddComponent<BoxCollider2D>();
            collider.size = size;
            collider.offset = offset;
            collider.isTrigger = true;
        }
    }
}

