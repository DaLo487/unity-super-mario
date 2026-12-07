using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Builds levels 1-2 and 1-3 from the existing prefabs and registers the three
/// levels in Build Settings. Run via Tools > Mario > Build Levels 1-2 & 1-3.
/// </summary>
public static class LevelBuilder
{
    private const string PF = "Assets/Prefabs/";

    [InitializeOnLoadMethod]
    private static void AutoBuildIfMissing()
    {
        // Build the levels automatically when the editor reloads the scripts,
        // so the user doesn't have to remember to click the menu item.
        if (ScenesExist())
        {
            return;
        }

        EditorApplication.delayCall += () =>
        {
            if (ScenesExist())
            {
                return;
            }

            string currentScene = EditorSceneManager.GetActiveScene().path;
            BuildAll();
            if (!string.IsNullOrEmpty(currentScene))
            {
                EditorSceneManager.OpenScene(currentScene);
            }
        };
    }

    private static bool ScenesExist()
    {
        return File.Exists(Path.Combine(Application.dataPath, "Scenes", "1-2.unity"))
            && File.Exists(Path.Combine(Application.dataPath, "Scenes", "1-3.unity"));
    }

    private struct GroundSegment
    {
        public int start;
        public int width;
        public GroundSegment(int start, int width) { this.start = start; this.width = width; }
    }

    private class LevelSpec
    {
        public int length;
        public int flagX;
        public bool underground;
        public GroundSegment[] ground;
        public Vector2Int[] bricks;
        public Vector2Int[] mystery;
        public Vector2Int[] hard;
        public Vector2Int[] coins;
        public Vector2Int[] pipes;
        public int[] goombas;
        public int[] koopas;
    }

    [MenuItem("Tools/Mario/Build Levels 1-2 & 1-3")]
    public static void BuildAll()
    {
        // Make sure Mario/Goomba/Koopa prefabs use the Animator before we
        // instantiate them into the new scenes.
        AnimatorConverter.Convert();

        BuildLevel("1-2", Level1_2(), 3);
        BuildLevel("1-3", Level1_3(), 1);
        ConfigureBuildSettings();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[LevelBuilder] Levels 1-2 and 1-3 created under Assets/Scenes. " +
                  "1-1 now leads to 1-2, 1-2 leads to 1-3, and 1-3 loops back to 1-1.");
    }

    private static LevelSpec Level1_2()
    {
        return new LevelSpec
        {
            length = 200,
            flagX = 190,
            underground = true,
            ground = new[]
            {
                new GroundSegment(0, 40),
                new GroundSegment(44, 44),
                new GroundSegment(92, 48),
                new GroundSegment(144, 56),
            },
            bricks = new[]
            {
                new Vector2Int(46, 5), new Vector2Int(47, 5), new Vector2Int(48, 5), new Vector2Int(49, 5),
                new Vector2Int(60, 5), new Vector2Int(61, 5), new Vector2Int(62, 5),
                new Vector2Int(94, 5), new Vector2Int(95, 5), new Vector2Int(96, 5), new Vector2Int(97, 5),
                new Vector2Int(110, 5), new Vector2Int(111, 5),
                new Vector2Int(150, 5), new Vector2Int(151, 5), new Vector2Int(152, 5),
            },
            mystery = new[]
            {
                new Vector2Int(50, 5), new Vector2Int(70, 5), new Vector2Int(100, 5),
                new Vector2Int(130, 5), new Vector2Int(165, 5),
            },
            hard = new Vector2Int[0],
            coins = new[]
            {
                new Vector2Int(41, 3), new Vector2Int(42, 3), new Vector2Int(43, 3),
                new Vector2Int(89, 3), new Vector2Int(90, 3), new Vector2Int(91, 3),
                new Vector2Int(141, 3), new Vector2Int(142, 3), new Vector2Int(143, 3),
                new Vector2Int(52, 6), new Vector2Int(71, 6), new Vector2Int(101, 6),
                new Vector2Int(131, 6), new Vector2Int(166, 6),
            },
            pipes = new[]
            {
                new Vector2Int(16, 2), new Vector2Int(30, 3), new Vector2Int(76, 2),
                new Vector2Int(116, 3), new Vector2Int(168, 2),
            },
            goombas = new[] { 10, 24, 55, 65, 105, 120, 155, 170 },
            koopas = new[] { 80, 135 },
        };
    }

    private static LevelSpec Level1_3()
    {
        return new LevelSpec
        {
            length = 220,
            flagX = 200,
            underground = false,
            ground = new[]
            {
                new GroundSegment(0, 30),
                new GroundSegment(34, 28),
                new GroundSegment(66, 34),
                new GroundSegment(104, 36),
                new GroundSegment(144, 36),
                new GroundSegment(184, 36),
            },
            bricks = new[]
            {
                new Vector2Int(70, 5), new Vector2Int(71, 5), new Vector2Int(72, 5), new Vector2Int(73, 5), new Vector2Int(74, 5),
                new Vector2Int(110, 5), new Vector2Int(111, 5), new Vector2Int(112, 5), new Vector2Int(113, 5),
                new Vector2Int(160, 5), new Vector2Int(161, 5), new Vector2Int(162, 5),
            },
            mystery = new[]
            {
                new Vector2Int(48, 5), new Vector2Int(90, 5), new Vector2Int(130, 5), new Vector2Int(175, 5),
            },
            hard = new[]
            {
                new Vector2Int(31, 3), new Vector2Int(32, 3), new Vector2Int(33, 3),
                new Vector2Int(63, 3), new Vector2Int(64, 3), new Vector2Int(65, 3),
                new Vector2Int(101, 3), new Vector2Int(102, 3), new Vector2Int(103, 3),
                new Vector2Int(141, 3), new Vector2Int(142, 3), new Vector2Int(143, 3),
                new Vector2Int(181, 3), new Vector2Int(182, 3), new Vector2Int(183, 3),
                new Vector2Int(50, 5), new Vector2Int(51, 5), new Vector2Int(52, 5),
            },
            coins = new[]
            {
                new Vector2Int(51, 6), new Vector2Int(52, 6),
                new Vector2Int(71, 6), new Vector2Int(72, 6),
                new Vector2Int(111, 6), new Vector2Int(112, 6),
                new Vector2Int(161, 6), new Vector2Int(162, 6),
                new Vector2Int(91, 4), new Vector2Int(131, 4),
            },
            pipes = new[]
            {
                new Vector2Int(14, 2), new Vector2Int(24, 3), new Vector2Int(86, 2),
                new Vector2Int(126, 3), new Vector2Int(166, 2),
            },
            goombas = new[] { 8, 20, 40, 58, 96, 116, 152, 172 },
            koopas = new[] { 70, 138 },
        };
    }

    private static void BuildLevel(string sceneName, LevelSpec spec, int nextStage)
    {
        string path = $"Assets/Scenes/{sceneName}.unity";
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Game Manager (keeps the 3-life system across scenes; destroys duplicates).
        new GameObject("Game Manager").AddComponent<GameManager>();

        // Ground.
        Transform groundParent = new GameObject("Ground").transform;
        string groundPrefab = spec.underground ? PF + "UndergroundBlock.prefab" : PF + "Ground.prefab";
        foreach (GroundSegment segment in spec.ground)
        {
            PlaceGroundSegment(groundPrefab, groundParent, segment.start, segment.width);
        }

        // Player.
        GameObject mario = Place(PF + "Mario.prefab", null, new Vector3(2f, 2f, 0f));

        // Camera.
        GameObject camGO = new GameObject("Main Camera");
        camGO.tag = "MainCamera";
        Camera camera = camGO.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 7f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = spec.underground
            ? new Color(0.05f, 0.05f, 0.09f)
            : new Color(0.36f, 0.58f, 0.988f);
        camGO.AddComponent<AudioListener>();
        SideScrollingCamera sideScrolling = camGO.AddComponent<SideScrollingCamera>();
        sideScrolling.height = 6.5f;
        sideScrolling.undergroundHeight = -9.5f;
        sideScrolling.undergroundThreshold = 0f;
        sideScrolling.trackedObject = mario.transform;
        camGO.transform.position = new Vector3(11.5f, 6.5f, -10f);

        // Death barrier spanning the whole level.
        GameObject barrier = new GameObject("Death Barrier");
        barrier.transform.position = new Vector3(spec.length / 2f, -1f, 0f);
        BoxCollider2D barrierCollider = barrier.AddComponent<BoxCollider2D>();
        barrierCollider.isTrigger = true;
        barrierCollider.size = new Vector2(spec.length + 60f, 1f);
        barrier.AddComponent<DeathBarrier>();

        // Flag pole + castle.
        GameObject flagPole = Place(PF + "Flag Pole.prefab", null, new Vector3(spec.flagX, 2f, 0f));
        GameObject castle = Place(PF + "Castle.prefab", null, new Vector3(spec.flagX + 6f, 2f, 0f));
        FlagPole flag = flagPole.GetComponent<FlagPole>();
        flag.nextWorld = 1;
        flag.nextStage = nextStage;
        flag.castle = castle.transform;

        // Blocks.
        string brickPrefab = spec.underground ? PF + "UndergroundBrick.prefab" : PF + "Brick.prefab";
        Transform bricksParent = new GameObject("Bricks").transform;
        foreach (Vector2Int p in spec.bricks) Place(brickPrefab, bricksParent, new Vector3(p.x, p.y, 0f));

        Transform mysteryParent = new GameObject("Mystery").transform;
        foreach (Vector2Int p in spec.mystery) Place(PF + "MysteryBlock.prefab", mysteryParent, new Vector3(p.x, p.y, 0f));

        Transform hardParent = new GameObject("Hard").transform;
        foreach (Vector2Int p in spec.hard) Place(PF + "HardBlock.prefab", hardParent, new Vector3(p.x, p.y, 0f));

        // Pipes.
        Transform pipesParent = new GameObject("Pipes").transform;
        foreach (Vector2Int p in spec.pipes) Place(PF + "Pipe.prefab", pipesParent, new Vector3(p.x, p.y, 0f));

        // Coins (swap to the underground coin sprite for 1-2).
        Sprite undergroundCoin = AssetDatabase.LoadAssetAtPath<Sprite>(
            AssetDatabase.GUIDToAssetPath("9b006ad642d3d3441882d4a521dcfa03"));
        Transform coinsParent = new GameObject("Coins").transform;
        foreach (Vector2Int p in spec.coins)
        {
            GameObject coin = Place(PF + "Coin.prefab", coinsParent, new Vector3(p.x, p.y, 0f));
            if (spec.underground && undergroundCoin != null)
            {
                coin.GetComponent<SpriteRenderer>().sprite = undergroundCoin;
            }
        }

        // Enemies.
        Transform enemiesParent = new GameObject("Enemies").transform;
        foreach (int x in spec.goombas) Place(PF + "Goomba.prefab", enemiesParent, new Vector3(x, 2f, 0f));
        foreach (int x in spec.koopas) Place(PF + "Koopa.prefab", enemiesParent, new Vector3(x, 2f, 0f));

        EditorSceneManager.SaveScene(scene, path);
    }

    private static void PlaceGroundSegment(string prefabPath, Transform parent, int start, int width)
    {
        GameObject go = Place(prefabPath, parent, new Vector3(start + width / 2f, 0.5f, 0f));
        go.GetComponent<SpriteRenderer>().size = new Vector2(width, 2f);
        go.GetComponent<BoxCollider2D>().size = new Vector2(width, 2f);
    }

    private static GameObject Place(string prefabPath, Transform parent, Vector3 position)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (prefab == null)
        {
            Debug.LogError($"[LevelBuilder] Missing prefab: {prefabPath}");
            return null;
        }

        GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        return go;
    }

    private static void ConfigureBuildSettings()
    {
        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>();
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            if (!scene.path.Contains("Assets/Scenes/1-"))
            {
                scenes.Add(scene);
            }
        }

        scenes.Add(new EditorBuildSettingsScene("Assets/Scenes/1-1.unity", true));
        scenes.Add(new EditorBuildSettingsScene("Assets/Scenes/1-2.unity", true));
        scenes.Add(new EditorBuildSettingsScene("Assets/Scenes/1-3.unity", true));

        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
