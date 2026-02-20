using System.IO;
using Match3.Audio;
using Match3.Board;
using Match3.Gems;
using Match3.Input;
using Match3.Level;
using Match3.Matching;
using Match3.Scoring;
using Match3.ScriptableObjects;
using Match3.SpecialGems;
using Match3.StateMachine;
using Match3.UI;
using Match3.Visual;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Match3.Editor
{
    public class Match3SceneSetup : EditorWindow
    {
        // Config references
        private BoardConfig boardConfig;
        private GameConfig gameConfig;
        private AudioConfig audioConfig;
        private LevelData levelData;

        // Optional custom assets
        private Sprite[] gemSprites = new Sprite[6];
        private Sprite boardBgSprite;
        private Sprite cellBgSprite;
        private GameObject gemPrefab;
        private GameObject particlePrefab;

        // Options
        private bool createDefaultSOs = true;
        private bool generateDefaultSprites = true;
        private bool setupAllScenes = true;

        private string status = "Ready";
        private Vector2 scrollPos;

        private static readonly string[] GemColorNames = { "Red", "Blue", "Green", "Yellow", "Purple", "Orange" };
        private static readonly Color32[] DefaultGemColors = {
            new Color32(220, 50, 50, 255),
            new Color32(50, 100, 220, 255),
            new Color32(50, 200, 50, 255),
            new Color32(240, 220, 50, 255),
            new Color32(160, 50, 200, 255),
            new Color32(240, 150, 30, 255)
        };

        public static void ShowWindow()
        {
            var window = GetWindow<Match3SceneSetup>("Match 3 - Scene Setup");
            window.minSize = new Vector2(400, 600);
        }

        private void OnGUI()
        {
            scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

            EditorGUILayout.LabelField("Match 3 - Scene Setup", EditorStyles.boldLabel);
            EditorGUILayout.Space(10);

            // Configuration
            EditorGUILayout.LabelField("Configuration", EditorStyles.boldLabel);
            boardConfig = (BoardConfig)EditorGUILayout.ObjectField("Board Config", boardConfig, typeof(BoardConfig), false);
            gameConfig = (GameConfig)EditorGUILayout.ObjectField("Game Config", gameConfig, typeof(GameConfig), false);
            audioConfig = (AudioConfig)EditorGUILayout.ObjectField("Audio Config", audioConfig, typeof(AudioConfig), false);
            levelData = (LevelData)EditorGUILayout.ObjectField("Level Data", levelData, typeof(LevelData), false);

            EditorGUILayout.Space(10);

            // Gem Assets
            EditorGUILayout.LabelField("Gem Assets (leave empty = default)", EditorStyles.boldLabel);
            for (int i = 0; i < 6; i++)
            {
                gemSprites[i] = (Sprite)EditorGUILayout.ObjectField($"{GemColorNames[i]} Gem Sprite", gemSprites[i], typeof(Sprite), false);
            }

            EditorGUILayout.Space(10);

            // Background
            EditorGUILayout.LabelField("Background", EditorStyles.boldLabel);
            boardBgSprite = (Sprite)EditorGUILayout.ObjectField("Board BG Sprite", boardBgSprite, typeof(Sprite), false);
            cellBgSprite = (Sprite)EditorGUILayout.ObjectField("Cell BG Sprite", cellBgSprite, typeof(Sprite), false);

            EditorGUILayout.Space(10);

            // Prefabs
            EditorGUILayout.LabelField("Prefabs (leave empty = default)", EditorStyles.boldLabel);
            gemPrefab = (GameObject)EditorGUILayout.ObjectField("Gem Prefab", gemPrefab, typeof(GameObject), false);
            particlePrefab = (GameObject)EditorGUILayout.ObjectField("Particle Prefab", particlePrefab, typeof(GameObject), false);

            EditorGUILayout.Space(10);

            // Options
            createDefaultSOs = EditorGUILayout.Toggle("Create Default ScriptableObjects", createDefaultSOs);
            generateDefaultSprites = EditorGUILayout.Toggle("Generate Default Sprites", generateDefaultSprites);
            setupAllScenes = EditorGUILayout.Toggle("Setup All Three Scenes", setupAllScenes);

            EditorGUILayout.Space(20);

            // Setup Button
            GUI.backgroundColor = new Color(0.3f, 0.8f, 0.3f);
            if (GUILayout.Button("SETUP SCENE", GUILayout.Height(40)))
            {
                RunSetup();
            }
            GUI.backgroundColor = Color.white;

            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField($"Status: {status}", EditorStyles.miniLabel);

            EditorGUILayout.EndScrollView();
        }

        private void RunSetup()
        {
            try
            {
                status = "Creating folders...";
                CreateFolderStructure();

                if (createDefaultSOs)
                {
                    status = "Creating ScriptableObjects...";
                    CreateDefaultScriptableObjects();
                }

                status = "Creating prefabs...";
                CreateDefaultPrefabs();

                status = "Building Game scene...";
                BuildGameScene();

                if (setupAllScenes)
                {
                    status = "Building MainMenu scene...";
                    BuildMainMenuScene();

                    status = "Building LevelSelect scene...";
                    BuildLevelSelectScene();

                    AddScenesToBuildSettings();
                }

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();

                status = "Setup complete!";
                Debug.Log("Match 3 Scene Setup completed successfully!");
            }
            catch (System.Exception e)
            {
                status = $"Error: {e.Message}";
                Debug.LogError($"Match 3 Scene Setup failed: {e}");
            }
        }

        private void CreateFolderStructure()
        {
            string[] folders = {
                "Assets/ScriptableObjects/Definitions",
                "Assets/ScriptableObjects/Config",
                "Assets/ScriptableObjects/Levels",
                "Assets/Prefabs",
                "Assets/Scenes",
                "Assets/GeneratedSprites"
            };

            foreach (var folder in folders)
            {
                string fullPath = Path.Combine(Application.dataPath, "..", folder);
                if (!Directory.Exists(fullPath))
                    Directory.CreateDirectory(fullPath);
            }
            AssetDatabase.Refresh();
        }

        private void CreateDefaultScriptableObjects()
        {
            // Create GemDefinitions
            var gemDefs = new GemDefinition[6];
            for (int i = 0; i < 6; i++)
            {
                string path = $"Assets/ScriptableObjects/Definitions/Gem_{GemColorNames[i]}.asset";
                var existing = AssetDatabase.LoadAssetAtPath<GemDefinition>(path);
                if (existing != null)
                {
                    gemDefs[i] = existing;
                    continue;
                }

                var gemDef = CreateInstance<GemDefinition>();
                gemDef.gemColor = (GemColor)i;
                gemDef.defaultColor = DefaultGemColors[i];
                gemDef.gemSprite = gemSprites[i]; // null if not assigned

                AssetDatabase.CreateAsset(gemDef, path);
                gemDefs[i] = gemDef;
            }

            // Create SpecialGemDefinitions
            string[] specialNames = { "StripedH", "StripedV", "Wrapped", "ColorBomb" };
            SpecialGemType[] specialTypes = { SpecialGemType.StripedHorizontal, SpecialGemType.StripedVertical,
                SpecialGemType.Wrapped, SpecialGemType.ColorBomb };
            for (int i = 0; i < 4; i++)
            {
                string path = $"Assets/ScriptableObjects/Definitions/Special_{specialNames[i]}.asset";
                if (AssetDatabase.LoadAssetAtPath<SpecialGemDefinition>(path) != null) continue;

                var specialDef = CreateInstance<SpecialGemDefinition>();
                specialDef.specialType = specialTypes[i];
                AssetDatabase.CreateAsset(specialDef, path);
            }

            // Create BoardConfig
            if (boardConfig == null)
            {
                string path = "Assets/ScriptableObjects/Config/DefaultBoardConfig.asset";
                var existing = AssetDatabase.LoadAssetAtPath<BoardConfig>(path);
                if (existing != null)
                {
                    boardConfig = existing;
                }
                else
                {
                    boardConfig = CreateInstance<BoardConfig>();
                    boardConfig.width = 8;
                    boardConfig.height = 8;
                    boardConfig.cellSize = 1.0f;
                    boardConfig.activeGems = gemDefs;
                    AssetDatabase.CreateAsset(boardConfig, path);
                }
            }

            // Create GameConfig
            if (gameConfig == null)
            {
                string path = "Assets/ScriptableObjects/Config/DefaultGameConfig.asset";
                var existing = AssetDatabase.LoadAssetAtPath<GameConfig>(path);
                if (existing != null)
                {
                    gameConfig = existing;
                }
                else
                {
                    gameConfig = CreateInstance<GameConfig>();
                    AssetDatabase.CreateAsset(gameConfig, path);
                }
            }

            // Create AudioConfig
            if (audioConfig == null)
            {
                string path = "Assets/ScriptableObjects/Config/DefaultAudioConfig.asset";
                var existing = AssetDatabase.LoadAssetAtPath<AudioConfig>(path);
                if (existing != null)
                {
                    audioConfig = existing;
                }
                else
                {
                    audioConfig = CreateInstance<AudioConfig>();
                    AssetDatabase.CreateAsset(audioConfig, path);
                }
            }

            // Create varied board configs for different level groups
            var boardConfigs = new BoardConfig[4];

            // Config 0: Classic 8x8 full rectangle
            boardConfigs[0] = boardConfig;

            // Config 1: 8x8 Diamond
            string diamondPath = "Assets/ScriptableObjects/Config/DiamondBoardConfig.asset";
            var existingDiamond = AssetDatabase.LoadAssetAtPath<BoardConfig>(diamondPath);
            if (existingDiamond != null)
            {
                boardConfigs[1] = existingDiamond;
            }
            else
            {
                boardConfigs[1] = CreateInstance<BoardConfig>();
                boardConfigs[1].width = 9;
                boardConfigs[1].height = 9;
                boardConfigs[1].cellSize = 1.0f;
                boardConfigs[1].activeGems = boardConfig.activeGems;
                boardConfigs[1].theme = BoardTheme.Ocean;
                boardConfigs[1].SetDiamondShape();
                AssetDatabase.CreateAsset(boardConfigs[1], diamondPath);
            }

            // Config 2: 9x9 Cross
            string crossPath = "Assets/ScriptableObjects/Config/CrossBoardConfig.asset";
            var existingCross = AssetDatabase.LoadAssetAtPath<BoardConfig>(crossPath);
            if (existingCross != null)
            {
                boardConfigs[2] = existingCross;
            }
            else
            {
                boardConfigs[2] = CreateInstance<BoardConfig>();
                boardConfigs[2].width = 9;
                boardConfigs[2].height = 9;
                boardConfigs[2].cellSize = 1.0f;
                boardConfigs[2].activeGems = boardConfig.activeGems;
                boardConfigs[2].theme = BoardTheme.Forest;
                boardConfigs[2].SetCrossShape();
                AssetDatabase.CreateAsset(boardConfigs[2], crossPath);
            }

            // Config 3: 7x7 Candy theme
            string candyPath = "Assets/ScriptableObjects/Config/CandyBoardConfig.asset";
            var existingCandy = AssetDatabase.LoadAssetAtPath<BoardConfig>(candyPath);
            if (existingCandy != null)
            {
                boardConfigs[3] = existingCandy;
            }
            else
            {
                boardConfigs[3] = CreateInstance<BoardConfig>();
                boardConfigs[3].width = 7;
                boardConfigs[3].height = 7;
                boardConfigs[3].cellSize = 1.1f;
                boardConfigs[3].activeGems = boardConfig.activeGems;
                boardConfigs[3].theme = BoardTheme.Candy;
                boardConfigs[3].SetFullRectangle();
                AssetDatabase.CreateAsset(boardConfigs[3], candyPath);
            }

            BoardTheme[] themes = { BoardTheme.Classic, BoardTheme.Ocean, BoardTheme.Forest, BoardTheme.Candy, BoardTheme.Night, BoardTheme.Desert };

            for (int i = 1; i <= 20; i++)
            {
                string path = $"Assets/ScriptableObjects/Levels/Level_{i:D2}.asset";
                if (AssetDatabase.LoadAssetAtPath<LevelData>(path) != null) continue;

                var ld = CreateInstance<LevelData>();
                ld.levelNumber = i;
                ld.levelName = $"Level {i}";

                // Rotate through board configs
                int configIndex = ((i - 1) / 5) % boardConfigs.Length;
                ld.boardConfig = boardConfigs[configIndex];

                ld.totalMoves = Mathf.Max(10, 25 - (i / 4));
                ld.targetScore = 3000 + (i - 1) * 1000;
                ld.oneStarScore = ld.targetScore;
                ld.twoStarScore = (int)(ld.targetScore * 1.5f);
                ld.threeStarScore = ld.targetScore * 2;
                AssetDatabase.CreateAsset(ld, path);

                if (i == 1 && levelData == null) levelData = ld;
            }
        }

        private void CreateDefaultPrefabs()
        {
            // Gem Prefab
            if (gemPrefab == null)
            {
                string path = "Assets/Prefabs/Gem.prefab";
                var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (existing != null)
                {
                    gemPrefab = existing;
                }
                else
                {
                    var go = new GameObject("Gem");
                    var sr = go.AddComponent<SpriteRenderer>();
                    sr.sortingOrder = 1;

                    // Add overlay child
                    var overlay = new GameObject("Overlay");
                    overlay.transform.SetParent(go.transform);
                    overlay.transform.localPosition = Vector3.zero;
                    var overlaySr = overlay.AddComponent<SpriteRenderer>();
                    overlaySr.sortingOrder = 2;
                    overlaySr.enabled = false;

                    var normalGem = go.AddComponent<NormalGem>();

                    // Wire serialized fields via SerializedObject
                    gemPrefab = PrefabUtility.SaveAsPrefabAsset(go, path);
                    DestroyImmediate(go);

                    // Wire sprite renderers via SerializedObject
                    WireGemPrefabReferences(path);
                }
            }

            // Particle Prefab
            if (particlePrefab == null)
            {
                string path = "Assets/Prefabs/MatchParticle.prefab";
                var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (existing != null)
                {
                    particlePrefab = existing;
                }
                else
                {
                    var go = new GameObject("MatchParticle");
                    var ps = go.AddComponent<ParticleSystem>();
                    var main = ps.main;
                    main.duration = 0.5f;
                    main.startLifetime = 0.4f;
                    main.startSpeed = 3f;
                    main.startSize = 0.15f;
                    main.maxParticles = 20;
                    main.simulationSpace = ParticleSystemSimulationSpace.World;

                    var emission = ps.emission;
                    emission.rateOverTime = 0;
                    emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 15) });

                    var shape = ps.shape;
                    shape.shapeType = ParticleSystemShapeType.Circle;
                    shape.radius = 0.2f;

                    var colorOverLifetime = ps.colorOverLifetime;
                    colorOverLifetime.enabled = true;
                    var gradient = new Gradient();
                    gradient.SetKeys(
                        new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                        new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) }
                    );
                    colorOverLifetime.color = gradient;

                    var renderer = go.GetComponent<ParticleSystemRenderer>();
                    renderer.sortingOrder = 60;

                    particlePrefab = PrefabUtility.SaveAsPrefabAsset(go, path);
                    DestroyImmediate(go);
                }
            }

            // FloatingScore Prefab
            string floatPath = "Assets/Prefabs/FloatingScore.prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(floatPath) == null)
            {
                var go = new GameObject("FloatingScore");
                var tmp = go.AddComponent<TextMeshPro>();
                tmp.text = "+100";
                tmp.fontSize = 5;
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.sortingOrder = 100;
                go.AddComponent<FloatingScorePopup>();
                PrefabUtility.SaveAsPrefabAsset(go, floatPath);
                DestroyImmediate(go);
            }
        }

        private void WireGemPrefabReferences(string prefabPath)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null) return;

            using (var editScope = new PrefabUtility.EditPrefabContentsScope(prefabPath))
            {
                var root = editScope.prefabContentsRoot;
                var gem = root.GetComponent<NormalGem>();
                if (gem == null) return;

                var sr = root.GetComponent<SpriteRenderer>();
                var overlaySr = root.transform.Find("Overlay")?.GetComponent<SpriteRenderer>();

                var so = new SerializedObject(gem);
                var srProp = so.FindProperty("spriteRenderer");
                var overlayProp = so.FindProperty("overlayRenderer");
                if (srProp != null) srProp.objectReferenceValue = sr;
                if (overlayProp != null) overlayProp.objectReferenceValue = overlaySr;
                so.ApplyModifiedProperties();
            }

            gemPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        }

        private void BuildGameScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "Game";

            // Camera
            var cameraGo = new GameObject("Main Camera");
            var cam = cameraGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 6f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.1f, 0.08f, 0.15f);
            cameraGo.AddComponent<AudioListener>();
            var cameraFramer = cameraGo.AddComponent<CameraFramer>();
            cameraGo.tag = "MainCamera";

            // GameBootstrapper
            var bootstrapper = new GameObject("[GameBootstrapper]");
            var bootComp = bootstrapper.AddComponent<GameBootstrapper>();
            // Load all level data
            var levels = new System.Collections.Generic.List<LevelData>();
            for (int i = 1; i <= 20; i++)
            {
                var ld = AssetDatabase.LoadAssetAtPath<LevelData>($"Assets/ScriptableObjects/Levels/Level_{i:D2}.asset");
                if (ld != null) levels.Add(ld);
            }
            var bootSo = new SerializedObject(bootComp);
            var levelsArr = bootSo.FindProperty("allLevels");
            levelsArr.arraySize = levels.Count;
            for (int i = 0; i < levels.Count; i++)
                levelsArr.GetArrayElementAtIndex(i).objectReferenceValue = levels[i];
            bootSo.FindProperty("gameConfig").objectReferenceValue = gameConfig;
            bootSo.FindProperty("audioConfig").objectReferenceValue = audioConfig;
            bootSo.FindProperty("defaultBoardConfig").objectReferenceValue = boardConfig;
            bootSo.ApplyModifiedProperties();

            // ---Board---
            var boardGo = new GameObject("Board");
            var boardComp = boardGo.AddComponent<Board.Board>();
            var boardInit = boardGo.AddComponent<BoardInitializer>();
            var boardGrav = boardGo.AddComponent<BoardGravity>();
            var boardShuf = boardGo.AddComponent<BoardShuffler>();

            // ---Game Logic---
            var gameFlowGo = new GameObject("GameFlow");
            var sm = gameFlowGo.AddComponent<GameStateMachine>();
            var matchDetector = gameFlowGo.AddComponent<MatchDetector>();
            var matchResolver = gameFlowGo.AddComponent<MatchResolver>();
            var gemAnimator = gameFlowGo.AddComponent<GemAnimator>();

            var inputGo = new GameObject("Input");
            var inputHandler = inputGo.AddComponent<TouchInputHandler>();

            var specialGo = new GameObject("SpecialGems");
            var specialFactory = specialGo.AddComponent<SpecialGemFactory>();
            var specialActivator = specialGo.AddComponent<SpecialGemActivator>();
            var specialCombo = specialGo.AddComponent<SpecialGemComboResolver>();

            var scoringGo = new GameObject("Scoring");
            var scoreTracker = scoringGo.AddComponent<ScoreTracker>();
            var moveTracker = scoringGo.AddComponent<MoveTracker>();
            var objectiveChecker = scoringGo.AddComponent<ObjectiveChecker>();

            var levelGo = new GameObject("Level");
            var levelLoader = levelGo.AddComponent<LevelLoader>();
            levelGo.AddComponent<LevelProgressSaver>();

            // ---Audio---
            var audioGo = new GameObject("AudioPlayer");
            var audioPlayerComp = audioGo.AddComponent<AudioPlayer>();
            var audioEvents = audioGo.AddComponent<GameAudioEvents>();

            // ---Effects---
            var effectsGo = new GameObject("EffectPlayer");
            var matchEffectPlayer = effectsGo.AddComponent<MatchEffectPlayer>();
            var specialEffectPlayer = effectsGo.AddComponent<SpecialEffectPlayer>();
            var boardBg = effectsGo.AddComponent<BoardBackground>();

            // ---UI---
            var canvasGo = new GameObject("Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasGo.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1080, 1920);
            canvasGo.AddComponent<GraphicRaycaster>();

            // HUD
            var hudGo = CreateUIPanel(canvasGo.transform, "HUD");
            var hudComp = hudGo.AddComponent<GameHUD>();
            CreateHUDElements(hudGo.transform, hudComp);

            // Game Over Panel
            var gameOverGo = CreateUIPanel(canvasGo.transform, "GameOverPanel");
            var gameOverComp = gameOverGo.AddComponent<GameOverPanel>();
            CreateGameOverElements(gameOverGo.transform, gameOverComp);
            gameOverGo.SetActive(false);

            // Level Complete Panel
            var levelCompleteGo = CreateUIPanel(canvasGo.transform, "LevelCompletePanel");
            var levelCompleteComp = levelCompleteGo.AddComponent<LevelCompletePanel>();
            CreateLevelCompleteElements(levelCompleteGo.transform, levelCompleteComp);
            levelCompleteGo.SetActive(false);

            // Event System
            var eventSystemGo = new GameObject("EventSystem");
            eventSystemGo.AddComponent<EventSystem>();
            eventSystemGo.AddComponent<InputSystemUIInputModule>();

            // Wire LevelLoader references
            WireLevelLoader(levelLoader, boardComp, boardInit, boardGrav, boardShuf,
                sm, matchDetector, matchResolver, inputHandler, specialFactory,
                specialActivator, specialCombo, scoreTracker, moveTracker,
                objectiveChecker, gemAnimator, cameraFramer, boardBg,
                matchEffectPlayer, specialEffectPlayer, audioPlayerComp, audioEvents,
                hudComp, gameOverComp, levelCompleteComp);

            // Save scene
            string scenePath = "Assets/Scenes/Game.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
        }

        private void WireLevelLoader(LevelLoader loader, Board.Board board, BoardInitializer init,
            BoardGravity gravity, BoardShuffler shuffler, GameStateMachine sm,
            MatchDetector detector, MatchResolver resolver, TouchInputHandler input,
            SpecialGemFactory factory, SpecialGemActivator activator,
            SpecialGemComboResolver combo, ScoreTracker score, MoveTracker moves,
            ObjectiveChecker objective, GemAnimator animator, CameraFramer framer,
            BoardBackground bg, MatchEffectPlayer matchFx, SpecialEffectPlayer specialFx,
            AudioPlayer audio, GameAudioEvents audioEvents,
            GameHUD hud, GameOverPanel gameOver, LevelCompletePanel levelComplete)
        {
            var so = new SerializedObject(loader);
            so.FindProperty("board").objectReferenceValue = board;
            so.FindProperty("boardInitializer").objectReferenceValue = init;
            so.FindProperty("boardGravity").objectReferenceValue = gravity;
            so.FindProperty("boardShuffler").objectReferenceValue = shuffler;
            so.FindProperty("stateMachine").objectReferenceValue = sm;
            so.FindProperty("matchDetector").objectReferenceValue = detector;
            so.FindProperty("matchResolver").objectReferenceValue = resolver;
            so.FindProperty("inputHandler").objectReferenceValue = input;
            so.FindProperty("specialGemFactory").objectReferenceValue = factory;
            so.FindProperty("specialGemActivator").objectReferenceValue = activator;
            so.FindProperty("specialGemComboResolver").objectReferenceValue = combo;
            so.FindProperty("scoreTracker").objectReferenceValue = score;
            so.FindProperty("moveTracker").objectReferenceValue = moves;
            so.FindProperty("objectiveChecker").objectReferenceValue = objective;
            so.FindProperty("gemAnimator").objectReferenceValue = animator;
            so.FindProperty("cameraFramer").objectReferenceValue = framer;
            so.FindProperty("boardBackground").objectReferenceValue = bg;
            so.FindProperty("matchEffectPlayer").objectReferenceValue = matchFx;
            so.FindProperty("specialEffectPlayer").objectReferenceValue = specialFx;
            so.FindProperty("audioPlayer").objectReferenceValue = audio;
            so.FindProperty("gameAudioEvents").objectReferenceValue = audioEvents;
            so.FindProperty("gameHUD").objectReferenceValue = hud;
            so.FindProperty("gameOverPanel").objectReferenceValue = gameOver;
            so.FindProperty("levelCompletePanel").objectReferenceValue = levelComplete;
            so.FindProperty("gameConfig").objectReferenceValue = gameConfig;
            so.FindProperty("audioConfig").objectReferenceValue = audioConfig;
            so.FindProperty("gemPrefab").objectReferenceValue = gemPrefab;
            so.FindProperty("matchParticlePrefab").objectReferenceValue = particlePrefab;
            so.ApplyModifiedProperties();
        }

        private GameObject CreateUIPanel(Transform parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            go.AddComponent<CanvasGroup>();
            return go;
        }

        private void CreateHUDElements(Transform parent, GameHUD hud)
        {
            // HUD background bar at top
            var hudBg = new GameObject("HUDBg");
            hudBg.transform.SetParent(parent, false);
            var hudBgRt = hudBg.AddComponent<RectTransform>();
            hudBgRt.anchorMin = new Vector2(0, 1);
            hudBgRt.anchorMax = new Vector2(1, 1);
            hudBgRt.offsetMin = new Vector2(0, -90);
            hudBgRt.offsetMax = Vector2.zero;
            var hudBgImg = hudBg.AddComponent<Image>();
            hudBgImg.color = new Color(0.05f, 0.04f, 0.1f, 0.85f);

            // Score Text
            var scoreGo = CreateTextElement(parent, "ScoreText", "0", 36, TextAlignmentOptions.Left,
                new Vector2(0, 1), new Vector2(0.3f, 1), new Vector2(20, -8), new Vector2(0, -48));

            // Moves Text
            var movesGo = CreateTextElement(parent, "MovesText", "20", 36, TextAlignmentOptions.Right,
                new Vector2(0.7f, 1), new Vector2(1, 1), new Vector2(0, -8), new Vector2(-20, -48));

            // Target Text
            var targetGo = CreateTextElement(parent, "TargetText", "Target: 5000", 24, TextAlignmentOptions.Center,
                new Vector2(0.3f, 1), new Vector2(0.7f, 1), new Vector2(0, -8), new Vector2(0, -38));

            // Progress Bar Background
            var progressBg = new GameObject("ProgressBarBg");
            progressBg.transform.SetParent(parent, false);
            var bgRt = progressBg.AddComponent<RectTransform>();
            bgRt.anchorMin = new Vector2(0.1f, 1);
            bgRt.anchorMax = new Vector2(0.9f, 1);
            bgRt.offsetMin = new Vector2(0, -78);
            bgRt.offsetMax = new Vector2(0, -65);
            var bgImg = progressBg.AddComponent<Image>();
            bgImg.color = new Color(0.2f, 0.2f, 0.3f);

            // Progress Bar Fill
            var progressFill = new GameObject("ProgressBarFill");
            progressFill.transform.SetParent(progressBg.transform, false);
            var fillRt = progressFill.AddComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = Vector2.zero;
            fillRt.offsetMax = Vector2.zero;
            var fillImg = progressFill.AddComponent<Image>();
            fillImg.color = new Color(0.3f, 0.8f, 0.3f);
            fillImg.type = Image.Type.Filled;
            fillImg.fillMethod = Image.FillMethod.Horizontal;

            // Wire references
            var so = new SerializedObject(hud);
            so.FindProperty("scoreText").objectReferenceValue = scoreGo.GetComponent<TextMeshProUGUI>();
            so.FindProperty("movesText").objectReferenceValue = movesGo.GetComponent<TextMeshProUGUI>();
            so.FindProperty("targetText").objectReferenceValue = targetGo.GetComponent<TextMeshProUGUI>();
            so.FindProperty("progressBar").objectReferenceValue = fillImg;
            so.ApplyModifiedProperties();
        }

        private void CreateGameOverElements(Transform parent, GameOverPanel panel)
        {
            // Background overlay
            var bgImg = parent.gameObject.AddComponent<Image>();
            bgImg.color = new Color(0, 0, 0, 0.7f);

            var titleGo = CreateTextElement(parent, "Title", "Game Over", 64, TextAlignmentOptions.Center,
                new Vector2(0, 0.5f), new Vector2(1, 0.8f), Vector2.zero, Vector2.zero);

            var scoreGo = CreateTextElement(parent, "ScoreText", "Score: 0", 40, TextAlignmentOptions.Center,
                new Vector2(0.2f, 0.4f), new Vector2(0.8f, 0.55f), Vector2.zero, Vector2.zero);

            var retryBtn = CreateButton(parent, "RetryButton", "Retry",
                new Vector2(0.15f, 0.15f), new Vector2(0.48f, 0.3f), new Color(0.3f, 0.7f, 0.3f));

            var menuBtn = CreateButton(parent, "MenuButton", "Menu",
                new Vector2(0.52f, 0.15f), new Vector2(0.85f, 0.3f), new Color(0.7f, 0.3f, 0.3f));

            var so = new SerializedObject(panel);
            so.FindProperty("titleText").objectReferenceValue = titleGo.GetComponent<TextMeshProUGUI>();
            so.FindProperty("finalScoreText").objectReferenceValue = scoreGo.GetComponent<TextMeshProUGUI>();
            so.FindProperty("retryButton").objectReferenceValue = retryBtn.GetComponent<Button>();
            so.FindProperty("menuButton").objectReferenceValue = menuBtn.GetComponent<Button>();
            so.ApplyModifiedProperties();
        }

        private void CreateLevelCompleteElements(Transform parent, LevelCompletePanel panel)
        {
            var bgImg = parent.gameObject.AddComponent<Image>();
            bgImg.color = new Color(0, 0, 0, 0.7f);

            var titleGo = CreateTextElement(parent, "Title", "Level Complete!", 64, TextAlignmentOptions.Center,
                new Vector2(0, 0.6f), new Vector2(1, 0.85f), Vector2.zero, Vector2.zero);

            var scoreGo = CreateTextElement(parent, "ScoreText", "Score: 0", 40, TextAlignmentOptions.Center,
                new Vector2(0.2f, 0.45f), new Vector2(0.8f, 0.6f), Vector2.zero, Vector2.zero);

            // Stars
            var starImages = new Image[3];
            for (int i = 0; i < 3; i++)
            {
                var starGo = new GameObject($"Star_{i}");
                starGo.transform.SetParent(parent, false);
                var rt = starGo.AddComponent<RectTransform>();
                float x = 0.35f + i * 0.15f;
                rt.anchorMin = new Vector2(x, 0.35f);
                rt.anchorMax = new Vector2(x + 0.1f, 0.45f);
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
                var img = starGo.AddComponent<Image>();
                img.color = Color.gray;
                starImages[i] = img;
            }

            var nextBtn = CreateButton(parent, "NextLevelButton", "Next Level",
                new Vector2(0.15f, 0.1f), new Vector2(0.48f, 0.25f), new Color(0.3f, 0.7f, 0.3f));

            var menuBtn = CreateButton(parent, "MenuButton", "Menu",
                new Vector2(0.52f, 0.1f), new Vector2(0.85f, 0.25f), new Color(0.5f, 0.5f, 0.7f));

            var so = new SerializedObject(panel);
            so.FindProperty("titleText").objectReferenceValue = titleGo.GetComponent<TextMeshProUGUI>();
            so.FindProperty("scoreText").objectReferenceValue = scoreGo.GetComponent<TextMeshProUGUI>();
            var starsProp = so.FindProperty("starImages");
            starsProp.arraySize = 3;
            for (int i = 0; i < 3; i++)
                starsProp.GetArrayElementAtIndex(i).objectReferenceValue = starImages[i];
            so.FindProperty("nextLevelButton").objectReferenceValue = nextBtn.GetComponent<Button>();
            so.FindProperty("menuButton").objectReferenceValue = menuBtn.GetComponent<Button>();
            so.ApplyModifiedProperties();
        }

        private void BuildMainMenuScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            scene.name = "MainMenu";

            var cameraGo = new GameObject("Main Camera");
            cameraGo.AddComponent<Camera>().clearFlags = CameraClearFlags.SolidColor;
            cameraGo.GetComponent<Camera>().backgroundColor = new Color(0.1f, 0.08f, 0.2f);
            cameraGo.AddComponent<AudioListener>();
            cameraGo.tag = "MainCamera";
            SceneManager.MoveGameObjectToScene(cameraGo, scene);

            var canvasGo = new GameObject("Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasGo.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1080, 1920);
            canvasGo.AddComponent<GraphicRaycaster>();
            SceneManager.MoveGameObjectToScene(canvasGo, scene);

            var panelGo = CreateUIPanel(canvasGo.transform, "MainMenuPanel");
            var menuPanel = panelGo.AddComponent<MainMenuPanel>();

            var titleGo = CreateTextElement(panelGo.transform, "Title", "Match 3", 80, TextAlignmentOptions.Center,
                new Vector2(0.1f, 0.6f), new Vector2(0.9f, 0.85f), Vector2.zero, Vector2.zero);

            var playBtn = CreateButton(panelGo.transform, "PlayButton", "Play",
                new Vector2(0.25f, 0.3f), new Vector2(0.75f, 0.45f), new Color(0.3f, 0.8f, 0.3f));

            var so = new SerializedObject(menuPanel);
            so.FindProperty("titleText").objectReferenceValue = titleGo.GetComponent<TextMeshProUGUI>();
            so.FindProperty("playButton").objectReferenceValue = playBtn.GetComponent<Button>();
            so.ApplyModifiedProperties();

            var eventSystemGo = new GameObject("EventSystem");
            eventSystemGo.AddComponent<EventSystem>();
            eventSystemGo.AddComponent<InputSystemUIInputModule>();
            SceneManager.MoveGameObjectToScene(eventSystemGo, scene);

            // Add GameBootstrapper so navigation works from this scene
            var bootstrapperGo = CreateBootstrapperForScene(scene);

            EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainMenu.unity");
            EditorSceneManager.CloseScene(scene, true);
        }

        private void BuildLevelSelectScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            scene.name = "LevelSelect";

            var cameraGo = new GameObject("Main Camera");
            cameraGo.AddComponent<Camera>().clearFlags = CameraClearFlags.SolidColor;
            cameraGo.GetComponent<Camera>().backgroundColor = new Color(0.1f, 0.08f, 0.2f);
            cameraGo.AddComponent<AudioListener>();
            cameraGo.tag = "MainCamera";
            SceneManager.MoveGameObjectToScene(cameraGo, scene);

            var canvasGo = new GameObject("Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasGo.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1080, 1920);
            canvasGo.AddComponent<GraphicRaycaster>();
            SceneManager.MoveGameObjectToScene(canvasGo, scene);

            var panelGo = CreateUIPanel(canvasGo.transform, "LevelSelectPanel");
            var levelPanel = panelGo.AddComponent<LevelSelectPanel>();

            CreateTextElement(panelGo.transform, "Title", "Select Level", 56, TextAlignmentOptions.Center,
                new Vector2(0.1f, 0.85f), new Vector2(0.9f, 0.95f), Vector2.zero, Vector2.zero);

            // Level button grid container
            var gridGo = new GameObject("LevelGrid");
            gridGo.transform.SetParent(panelGo.transform, false);
            var gridRt = gridGo.AddComponent<RectTransform>();
            gridRt.anchorMin = new Vector2(0.05f, 0.15f);
            gridRt.anchorMax = new Vector2(0.95f, 0.82f);
            gridRt.offsetMin = Vector2.zero;
            gridRt.offsetMax = Vector2.zero;
            var gridLayout = gridGo.AddComponent<GridLayoutGroup>();
            gridLayout.cellSize = new Vector2(120, 120);
            gridLayout.spacing = new Vector2(20, 20);
            gridLayout.childAlignment = TextAnchor.UpperCenter;

            var backBtn = CreateButton(panelGo.transform, "BackButton", "Back",
                new Vector2(0.3f, 0.03f), new Vector2(0.7f, 0.12f), new Color(0.7f, 0.3f, 0.3f));

            var so = new SerializedObject(levelPanel);
            so.FindProperty("levelButtonContainer").objectReferenceValue = gridGo.transform;
            so.FindProperty("backButton").objectReferenceValue = backBtn.GetComponent<Button>();
            so.ApplyModifiedProperties();

            var eventSystemGo = new GameObject("EventSystem");
            eventSystemGo.AddComponent<EventSystem>();
            eventSystemGo.AddComponent<InputSystemUIInputModule>();
            SceneManager.MoveGameObjectToScene(eventSystemGo, scene);

            // Add GameBootstrapper so navigation works from this scene
            var bootstrapperGo = CreateBootstrapperForScene(scene);

            // Add LevelProgressSaver
            var saverGo = new GameObject("LevelProgressSaver");
            saverGo.AddComponent<LevelProgressSaver>();
            SceneManager.MoveGameObjectToScene(saverGo, scene);

            EditorSceneManager.SaveScene(scene, "Assets/Scenes/LevelSelect.unity");
            EditorSceneManager.CloseScene(scene, true);
        }

        private GameObject CreateBootstrapperForScene(UnityEngine.SceneManagement.Scene scene)
        {
            var go = new GameObject("[GameBootstrapper]");
            var boot = go.AddComponent<GameBootstrapper>();
            SceneManager.MoveGameObjectToScene(go, scene);

            // Wire level data and configs
            var levels = new System.Collections.Generic.List<LevelData>();
            for (int i = 1; i <= 20; i++)
            {
                var ld = AssetDatabase.LoadAssetAtPath<LevelData>($"Assets/ScriptableObjects/Levels/Level_{i:D2}.asset");
                if (ld != null) levels.Add(ld);
            }
            var bootSo = new SerializedObject(boot);
            var levelsArr = bootSo.FindProperty("allLevels");
            levelsArr.arraySize = levels.Count;
            for (int i = 0; i < levels.Count; i++)
                levelsArr.GetArrayElementAtIndex(i).objectReferenceValue = levels[i];
            bootSo.FindProperty("gameConfig").objectReferenceValue = gameConfig;
            bootSo.FindProperty("audioConfig").objectReferenceValue = audioConfig;
            bootSo.FindProperty("defaultBoardConfig").objectReferenceValue = boardConfig;
            bootSo.ApplyModifiedProperties();

            return go;
        }

        private GameObject CreateTextElement(Transform parent, string name, string text, int fontSize,
            TextAlignmentOptions alignment, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 offsetMin, Vector2 offsetMax)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.alignment = alignment;
            tmp.color = Color.white;
            return go;
        }

        private GameObject CreateButton(Transform parent, string name, string text,
            Vector2 anchorMin, Vector2 anchorMax, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            var img = go.AddComponent<Image>();
            img.color = color;

            var btn = go.AddComponent<Button>();
            var colors = btn.colors;
            colors.highlightedColor = color * 1.2f;
            colors.pressedColor = color * 0.8f;
            btn.colors = colors;

            var textGo = new GameObject("Text");
            textGo.transform.SetParent(go.transform, false);
            var textRt = textGo.AddComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = Vector2.zero;
            textRt.offsetMax = Vector2.zero;
            var tmp = textGo.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = 36;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;

            return go;
        }

        private void AddScenesToBuildSettings()
        {
            var scenes = new EditorBuildSettingsScene[] {
                new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/LevelSelect.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/Game.unity", true)
            };
            EditorBuildSettings.scenes = scenes;
        }
    }
}
