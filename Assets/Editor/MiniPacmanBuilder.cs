// MiniPacmanBuilder.cs
//
// Builds the Mini Pacman starter for the VGD build-along (week of 2026-12-14):
// a one-screen tile maze with a Player, 10 pellets, a Door in front of the
// Goal, one Ghost, and hidden YOU WIN / YOU LOSE banners. No Collector script:
// students write that one, one rule a day. A teacher tool, not a classroom block.
//
// Menu: Mini Pacman > Build Starter, or in batch mode
//   -executeMethod MiniPacmanBuilder.Run
// Menu: Mini Pacman > Export Starter Package, or
//   -executeMethod MiniPacmanBuilder.Export
// The package also carries Classroom Tools (Assets/Editor/ClassroomTools), so
// students import one file into a new project.
//
// It makes only what is missing and never changes a thing that exists, so your
// Inspector tuning survives. To rebuild a thing, delete it and run again.
// Full reset: rm -rf the Prefabs and Tiles folders, MiniPacman.unity and
// NoFriction.physicsMaterial2D (with their .meta files) under
// Assets/Demos/MiniPacman, then run again.
// Each thing logs one line: "MiniPacmanBuilder: made|skipped|missing <thing>".

using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

public static class MiniPacmanBuilder
{
    const string Folder = "Assets/Demos/MiniPacman";
    const string SpriteFolder = Folder + "/Sprites";
    const string TileFolder = Folder + "/Tiles";
    const string PrefabFolder = Folder + "/Prefabs";
    const string ScenePath = Folder + "/MiniPacman.unity";
    const string WallTilePath = TileFolder + "/Wall.asset";
    const string PelletPrefabPath = PrefabFolder + "/Pellet.prefab";
    const string GhostPrefabPath = PrefabFolder + "/Ghost.prefab";
    const string NoFrictionPath = Folder + "/NoFriction.physicsMaterial2D";
    const string PackagePath = "Exports/MiniPacman-starter.unitypackage";

    // Package contents: the game folder, the two Portal scripts it uses, and Classroom
    // Tools, so students do one import. Recipes~ ends in ~, so Unity never imports it
    // and it stays out of the package.
    // Assets/Editor/ClassroomTools must be the released copy from curriculum-2026
    // unity/templates/ClassroomTools.unitypackage, files and .meta files byte for byte.
    // Same GUIDs means the Classroom Tools updater, or a later import of that package,
    // writes over these files instead of adding a second copy.
    // Assets/Editor/Autosave.cs stays out: ClassroomTools/Autosave.cs does the same job.
    const string ClassroomToolsFolder = "Assets/Editor/ClassroomTools";
    static readonly string[] PackageAssets =
    {
        Folder,
        "Assets/Scripts/Portal/TopDownMover.cs",
        "Assets/Scripts/Portal/MazeGhost.cs",
        ClassroomToolsFolder,
    };

    // The maze, top row first. # is a wall tile; every other square is open.
    // 19 x 11 squares, one unit each. The Goal room (right) opens only through the Door.
    static readonly string[] Maze =
    {
        "###################",
        "#       #     #####",
        "# ### # # ### #####",
        "#     #   #   #####",
        "# ### ### # # #   #",
        "#             D   #",
        "# ### ### # # #   #",
        "#     #   #   #####",
        "# ### # # ### #####",
        "#       #     #####",
        "###################",
    };

    // Squares as (column, row), counted from the top-left of Maze.
    static readonly Vector2Int PlayerSquare = new Vector2Int(1, 5);
    static readonly Vector2Int DoorSquare = new Vector2Int(14, 5);
    static readonly Vector2Int GoalSquare = new Vector2Int(16, 5);
    static readonly Vector2Int GhostSquare = new Vector2Int(11, 1);
    static readonly Vector2Int[] PelletSquares =
    {
        new Vector2Int(3, 1), new Vector2Int(6, 1), new Vector2Int(10, 1), new Vector2Int(1, 3),
        new Vector2Int(8, 3), new Vector2Int(12, 3), new Vector2Int(4, 5), new Vector2Int(9, 5),
        new Vector2Int(5, 7), new Vector2Int(11, 9),
    };

    static readonly Color WallBlue = new Color(0.16f, 0.27f, 0.9f);
    static readonly Color PacYellow = new Color(1f, 0.9f, 0f);
    static readonly Color PelletCream = new Color(1f, 0.86f, 0.67f);
    static readonly Color GhostRed = new Color(1f, 0.24f, 0.24f);
    static readonly Color DoorPink = new Color(1f, 0.55f, 0.8f);
    static readonly Color GoalGreen = new Color(0.31f, 1f, 0.47f);
    static readonly Color LoseRed = new Color(1f, 0.27f, 0.27f);

    // Sprite file, pixels per unit.
    static readonly (string file, int ppu)[] Sprites =
    {
        ("Square.png", 64), ("Circle.png", 64), ("Pacman.png", 64), ("Ghost.png", 64),
        ("Star.png", 64), ("Win.png", 100), ("Lose.png", 100),
    };

    static Sprite square, circle, pacman, ghost, star, win, lose;

    [MenuItem("Mini Pacman/Build Starter")]
    public static void Run()
    {
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        SetSpriteImports();
        if (!LoadSprites())
        {
            Debug.LogError("MiniPacmanBuilder stopped: make the sprites first (uv run --with pillow python Tools/minipacman_sprites.py).");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        MakeFolder(TileFolder);
        MakeFolder(PrefabFolder);
        MakeTag("Pellet");
        MakeTag("Goal");
        MakeTag("Ghost");

        var noFriction = MakeNoFriction();
        var wall = MakeWallTile();
        // Prefabs are built in an empty scene, so no instance is left in a real scene.
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var pelletPrefab = MakePelletPrefab();
        var ghostPrefab = MakeGhostPrefab();
        AssetDatabase.SaveAssets();

        MakeScene(wall, noFriction, pelletPrefab, ghostPrefab);
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Mini Pacman/Export Starter Package")]
    public static void Export()
    {
        foreach (string path in PackageAssets)
        {
            if (!File.Exists(path) && !AssetDatabase.IsValidFolder(path))
            {
                Log("missing", path);
                if (Application.isBatchMode) EditorApplication.Exit(1);
                return;
            }
        }
        Directory.CreateDirectory(Path.GetDirectoryName(PackagePath));
        // Delete the old package first, so a failed export can't leave it looking new.
        if (File.Exists(PackagePath)) File.Delete(PackagePath);
        AssetDatabase.ExportPackage(PackageAssets, PackagePath, ExportPackageOptions.Recurse);
        if (!File.Exists(PackagePath) || new FileInfo(PackagePath).Length == 0)
        {
            Log("missing", PackagePath);
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }
        Log("made", PackagePath);
        // Shows which Classroom Tools went in: it should match the portal.json title.
        var version = System.Text.RegularExpressions.Regex.Match(
            File.ReadAllText(ClassroomToolsFolder + "/DayLog.cs"), "Version = \"([0-9.]+)\"");
        Debug.Log("MiniPacmanBuilder: packed Classroom Tools " + version.Groups[1].Value);
    }

    // ---------- sprites ----------

    // Sprite Single, centre pivot, smooth (Bilinear) edges, no compression. The
    // .meta files then hold Pixels Per Unit, so Classroom Tools' pixel-art fixer
    // leaves them alone in a student's project.
    static void SetSpriteImports()
    {
        foreach (var (file, ppu) in Sprites)
        {
            string path = SpriteFolder + "/" + file;
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                Log("missing", path);
                continue;
            }
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            bool done = importer.textureType == TextureImporterType.Sprite
                && importer.spriteImportMode == SpriteImportMode.Single
                && Mathf.Approximately(importer.spritePixelsPerUnit, ppu)
                && importer.filterMode == FilterMode.Bilinear
                && importer.textureCompression == TextureImporterCompression.Uncompressed
                && !importer.mipmapEnabled
                && settings.spriteAlignment == (int)SpriteAlignment.Center;
            if (done)
            {
                Log("skipped", "import " + path);
                continue;
            }
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = ppu;
            importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.Center;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
            Log("made", "import " + path);
        }
    }

    static bool LoadSprites()
    {
        var missing = new List<string>();
        square = Load("Square.png", missing);
        circle = Load("Circle.png", missing);
        pacman = Load("Pacman.png", missing);
        ghost = Load("Ghost.png", missing);
        star = Load("Star.png", missing);
        win = Load("Win.png", missing);
        lose = Load("Lose.png", missing);
        foreach (var path in missing) Log("missing", path);
        return missing.Count == 0;
    }

    static Sprite Load(string file, List<string> missing)
    {
        string path = SpriteFolder + "/" + file;
        var sprite = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault();
        if (sprite == null) missing.Add(path);
        return sprite;
    }

    // ---------- project ----------

    static void MakeFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        AssetDatabase.CreateFolder(Path.GetDirectoryName(path).Replace('\\', '/'), Path.GetFileName(path));
    }

    static void MakeTag(string tag)
    {
        if (UnityEditorInternal.InternalEditorUtility.tags.Contains(tag))
        {
            Log("skipped", "tag " + tag);
            return;
        }
        var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var tags = tagManager.FindProperty("tags");
        tags.InsertArrayElementAtIndex(tags.arraySize);
        tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
        tagManager.ApplyModifiedPropertiesWithoutUndo();
        Log("made", "tag " + tag);
    }

    static PhysicsMaterial2D MakeNoFriction()
    {
        var existing = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(NoFrictionPath);
        if (existing != null)
        {
            Log("skipped", NoFrictionPath);
            return existing;
        }
        // No friction, so the player slides along a wall instead of sticking to it.
        var material = new PhysicsMaterial2D("NoFriction") { friction = 0f, bounciness = 0f };
        AssetDatabase.CreateAsset(material, NoFrictionPath);
        Log("made", NoFrictionPath);
        return material;
    }

    static Tile MakeWallTile()
    {
        var existing = AssetDatabase.LoadAssetAtPath<Tile>(WallTilePath);
        if (existing != null)
        {
            Log("skipped", WallTilePath);
            return existing;
        }
        var tile = ScriptableObject.CreateInstance<Tile>();
        tile.sprite = square;
        tile.color = WallBlue;
        // Grid: the collider is the whole square, whatever the sprite looks like.
        tile.colliderType = Tile.ColliderType.Grid;
        AssetDatabase.CreateAsset(tile, WallTilePath);
        Log("made", WallTilePath);
        return tile;
    }

    static GameObject MakePelletPrefab()
    {
        var existing = AssetDatabase.LoadAssetAtPath<GameObject>(PelletPrefabPath);
        if (existing != null)
        {
            Log("skipped", PelletPrefabPath);
            return existing;
        }
        var go = MakeSprite("Pellet", "Pellet", circle, PelletCream, Vector2.zero, 0.3f, 2);
        var area = go.AddComponent<CircleCollider2D>();
        area.isTrigger = true;
        area.radius = 0.5f; // 0.15 units after the 0.3 scale
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, PelletPrefabPath);
        Object.DestroyImmediate(go);
        Log("made", PelletPrefabPath);
        return prefab;
    }

    static GameObject MakeGhostPrefab()
    {
        var existing = AssetDatabase.LoadAssetAtPath<GameObject>(GhostPrefabPath);
        if (existing != null)
        {
            Log("skipped", GhostPrefabPath);
            return existing;
        }
        var go = MakeSprite("Ghost", "Ghost", ghost, GhostRed, Vector2.zero, 1f, 4);
        var area = go.AddComponent<CircleCollider2D>();
        area.isTrigger = true;
        area.radius = 0.4f;
        // MazeGhost's RequireComponent adds the Rigidbody 2D (saved as Dynamic), and
        // MazeGhost.Awake makes it Kinematic with gravity 0 on every Play; the
        // StarterPlaysWithNoRules test checks that. Walls is left empty here: a prefab
        // can't hold a scene object, and empty means the first Tilemap Collider 2D.
        var mazeGhost = go.AddComponent<MazeGhost>();
        mazeGhost.speed = 2.5f;
        mazeGhost.chaseChance = 0f;
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, GhostPrefabPath);
        Object.DestroyImmediate(go);
        Log("made", GhostPrefabPath);
        return prefab;
    }

    // ---------- scene ----------

    static void MakeScene(Tile wall, PhysicsMaterial2D noFriction, GameObject pelletPrefab, GameObject ghostPrefab)
    {
        if (File.Exists(ScenePath))
        {
            Log("skipped", ScenePath);
            return;
        }
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);
        var camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 6.5f; // the 11-row maze plus a 1-unit border
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Color.black;
        cameraObject.AddComponent<AudioListener>();

        var light = new GameObject("Global Light 2D").AddComponent<Light2D>();
        light.lightType = Light2D.LightType.Global;

        // Grid offset so the maze is centred: square (0,0) of the Tilemap sits at (-9, -5).
        var grid = new GameObject("Grid").AddComponent<Grid>();
        grid.transform.position = new Vector3(-9.5f, -5.5f, 0f);
        var wallsObject = new GameObject("Walls");
        wallsObject.transform.SetParent(grid.transform, false);
        var walls = wallsObject.AddComponent<Tilemap>();
        wallsObject.AddComponent<TilemapRenderer>();
        wallsObject.AddComponent<TilemapCollider2D>();
        // SetTiles, not SetTile: in batch mode (Unity 6000.3.23f1) SetTile left the map empty.
        var squares = new List<Vector3Int>();
        for (int row = 0; row < Maze.Length; row++)
            for (int col = 0; col < Maze[row].Length; col++)
                if (Maze[row][col] == '#') squares.Add(Cell(col, row));
        walls.SetTiles(squares.ToArray(), squares.Select(s => (TileBase)wall).ToArray());
        Log(squares.Count(walls.HasTile) == squares.Count ? "made" : "missing", squares.Count + " wall tiles");

        var player = MakeSprite("Player", "Player", pacman, PacYellow, Center(walls, PlayerSquare), 1f, 5);
        var body = player.AddComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        body.freezeRotation = true;
        // A teleport in a playtest must still report touches: a sleeping body doesn't.
        body.sleepMode = RigidbodySleepMode2D.NeverSleep;
        var round = player.AddComponent<CircleCollider2D>();
        round.radius = 0.4f; // 0.8 units across in a 1-unit corridor, so it fits round corners
        round.sharedMaterial = noFriction;
        player.AddComponent<TopDownMover>().moveSpeed = 4f;

        var pellets = new GameObject("Pellets").transform;
        for (int i = 0; i < PelletSquares.Length; i++)
        {
            var pellet = (GameObject)PrefabUtility.InstantiatePrefab(pelletPrefab, scene);
            pellet.name = "Pellet" + (i + 1);
            pellet.transform.SetParent(pellets, false);
            pellet.transform.position = Center(walls, PelletSquares[i]);
        }

        // A thin solid bar across the corridor. Not a trigger: it blocks.
        var door = MakeSprite("Door", "Untagged", square, DoorPink, Center(walls, DoorSquare), 1f, 3);
        door.transform.localScale = new Vector3(0.35f, 1f, 1f);
        door.AddComponent<BoxCollider2D>();

        var goal = MakeSprite("Goal", "Goal", star, GoalGreen, Center(walls, GoalSquare), 1f, 3);
        var goalArea = goal.AddComponent<CircleCollider2D>();
        goalArea.isTrigger = true;
        goalArea.radius = 0.4f;

        var ghostObject = (GameObject)PrefabUtility.InstantiatePrefab(ghostPrefab, scene);
        ghostObject.name = "Ghost";
        ghostObject.transform.position = Center(walls, GhostSquare);
        ghostObject.GetComponent<MazeGhost>().walls = walls;

        // Hidden until a rule shows them: Thursday's win.SetActive(true) and lose.SetActive(true).
        var winBanner = MakeSprite("Win", "Untagged", win, PacYellow, Vector2.zero, 1f, 20);
        winBanner.SetActive(false);
        var loseBanner = MakeSprite("Lose", "Untagged", lose, LoseRed, Vector2.zero, 1f, 20);
        loseBanner.SetActive(false);

        EditorSceneManager.SaveScene(scene, ScenePath);
        Log("made", ScenePath);
    }

    static Vector3Int Cell(int col, int row) => new Vector3Int(col, Maze.Length - 1 - row, 0);

    static Vector2 Center(Tilemap walls, Vector2Int square) => walls.GetCellCenterWorld(Cell(square.x, square.y));

    static GameObject MakeSprite(string name, string tag, Sprite sprite, Color color, Vector2 position, float scale, int order)
    {
        var go = new GameObject(name);
        go.tag = tag;
        go.transform.position = position;
        go.transform.localScale = new Vector3(scale, scale, 1f);
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        renderer.sortingOrder = order;
        return go;
    }

    static void Log(string verb, string thing) => Debug.Log("MiniPacmanBuilder: " + verb + " " + thing);
}
