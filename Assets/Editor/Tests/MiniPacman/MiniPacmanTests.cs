// MiniPacmanTests.cs
//
// EditMode play tests for the Mini Pacman build-along (week of 2026-12-14).
// Each [UnityTest] opens the starter scene, presses Play, adds the student's
// Collector to the Player the way a student does (Add Component), drags in the
// fields it has, and teleports the Player onto things.
//
// A test assembly can't reference Assembly-CSharp, so Collector, TopDownMover
// and MazeGhost are reached by name. Only one Collector compiles at a time:
// copy one day's recipe from Assets/Demos/MiniPacman/Recipes~/ to
// Assets/Scripts/Collector.cs, then run. Each day's tests pass from that day on
// and fail before it (Tools/minipacman-gates.sh runs the whole ladder).
//
// Build the starter first: Mini Pacman > Build Starter.
// Set MINIPACMAN_SHOTS to a folder to save a 1280x720 PNG of each finished state
// (run without -nographics, or the camera renders nothing).
// Set MINIPACMAN_SWAP=1 to swap sprites the way a student does before the run:
// the Player becomes the present (Winter/pellet.png) and the Ghost the tree
// (Winter/goal.png), saved into the scene. The gate script keeps a copy of the
// scene and puts it back afterwards. Every test must still pass.

using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.Tilemaps;

public class MiniPacmanTests
{
    const string ScenePath = "Assets/Demos/MiniPacman/MiniPacman.unity";
    const string WinterFolder = "Assets/Demos/MiniPacman/Winter";

    [OneTimeSetUp]
    public void DomainReloadOff()
    {
        // The tests open the starter scene in Single mode: offer to save open edits first.
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            Assert.Ignore("Mini Pacman tests skipped: save or discard your scene edits first.");
        // As in the project settings: statics survive Play, scene objects don't.
        if (!EditorSettings.enterPlayModeOptionsEnabled) EditorSettings.enterPlayModeOptionsEnabled = true;
        if (EditorSettings.enterPlayModeOptions != EnterPlayModeOptions.DisableDomainReload)
            EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.DisableDomainReload;
        if (Environment.GetEnvironmentVariable("MINIPACMAN_SWAP") == "1") SwapSprites();
    }

    // Player > Sprite Renderer > Sprite = pellet, Ghost's = goal, then save the scene.
    static void SwapSprites()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var roots = scene.GetRootGameObjects();
        var present = AssetDatabase.LoadAssetAtPath<Sprite>(WinterFolder + "/pellet.png");
        var tree = AssetDatabase.LoadAssetAtPath<Sprite>(WinterFolder + "/goal.png");
        Assert.IsNotNull(present, "no sprite at Winter/pellet.png");
        Assert.IsNotNull(tree, "no sprite at Winter/goal.png");
        roots.Single(g => g.name == "Player").GetComponent<SpriteRenderer>().sprite = present;
        roots.Single(g => g.name == "Ghost").GetComponent<SpriteRenderer>().sprite = tree;
        EditorSceneManager.MarkSceneDirty(scene);
        Assert.IsTrue(EditorSceneManager.SaveScene(scene), "could not save the swapped scene");

        scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        roots = scene.GetRootGameObjects();
        Assert.AreEqual(present, roots.Single(g => g.name == "Player").GetComponent<SpriteRenderer>().sprite, "Player swap not saved");
        Assert.AreEqual(tree, roots.Single(g => g.name == "Ghost").GetComponent<SpriteRenderer>().sprite, "Ghost swap not saved");
        Debug.Log("MiniPacmanTests: swapped Player sprite to " + present.name + ", Ghost sprite to " + tree.name);
    }

    // ---------- the starter ----------

    [Test]
    public void StarterHasEverything()
    {
        Assert.IsTrue(File.Exists(ScenePath), "no starter scene at " + ScenePath);
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var all = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).Select(t => t.gameObject).ToList();

        // Every Winter picture, the two unused extras too, fills exactly one maze
        // square when a student swaps it in: 64 PPU, Full Rect, smooth, Clamp.
        var pictures = Directory.GetFiles(WinterFolder, "*.png").Select(p => p.Replace('\\', '/')).OrderBy(p => p).ToList();
        Assert.AreEqual(9, pictures.Count, "pictures in " + WinterFolder);
        foreach (var path in pictures)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            Assert.AreEqual(64f, importer.spritePixelsPerUnit, path + " Pixels Per Unit");
            Assert.AreEqual(FilterMode.Bilinear, importer.filterMode, path + " filter");
            Assert.AreEqual(TextureWrapMode.Clamp, importer.wrapMode, path + " wrap mode");
            Assert.AreEqual(SpriteMeshType.FullRect, settings.spriteMeshType, path + " mesh type");
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            Assert.IsNotNull(sprite, path + " is not a sprite");
            Assert.AreEqual(1f, sprite.bounds.size.x, 0.001f, path + " is not one square wide");
            Assert.AreEqual(1f, sprite.bounds.size.y, 0.001f, path + " is not one square tall");
        }

        foreach (string tag in new[] { "Pellet", "Goal", "Ghost" })
            Assert.Contains(tag, UnityEditorInternal.InternalEditorUtility.tags, "tag missing from Tags and Layers");

        // 120 wall squares in the 19 x 11 maze (MiniPacmanBuilder.Maze).
        var walls = all.Single(g => g.name == "Walls");
        Assert.IsNotNull(walls.GetComponent<TilemapCollider2D>(), "Walls has no Tilemap Collider 2D");
        var map = walls.GetComponent<Tilemap>();
        int wallSquares = 0;
        foreach (var square in map.cellBounds.allPositionsWithin)
            if (map.HasTile(square)) wallSquares++;
        Assert.AreEqual(120, wallSquares, "wall squares in the maze");
        // Grid collider: a swapped wall picture can never open a gap.
        foreach (var square in map.cellBounds.allPositionsWithin)
            if (map.HasTile(square))
                Assert.AreEqual(Tile.ColliderType.Grid, map.GetTile<Tile>(square).colliderType, "wall tile collider type at " + square);

        // The floor: a tile under every square of the maze, no collider, drawn behind everything.
        var floor = all.Single(g => g.name == "Floor");
        Assert.IsNull(floor.GetComponent<Collider2D>(), "Floor has a collider");
        var floorMap = floor.GetComponent<Tilemap>();
        int floorSquares = 0;
        foreach (var square in map.cellBounds.allPositionsWithin)
            if (floorMap.HasTile(square)) floorSquares++;
        Assert.AreEqual(19 * 11, floorSquares, "floor squares under the maze");
        int floorOrder = floor.GetComponent<TilemapRenderer>().sortingOrder;
        Assert.Less(floorOrder, walls.GetComponent<TilemapRenderer>().sortingOrder, "Floor draws over the walls");
        foreach (var r in all.Select(g => g.GetComponent<SpriteRenderer>()).Where(r => r != null))
            Assert.Less(floorOrder, r.sortingOrder, "Floor draws over " + r.name);

        var player = all.Single(g => g.name == "Player");
        Assert.AreEqual("Player", player.tag);
        Assert.IsNotNull(player.GetComponent<Rigidbody2D>(), "Player has no Rigidbody 2D");
        Assert.IsFalse(player.GetComponent<Collider2D>().isTrigger, "Player collider must be solid");
        Assert.IsNotNull(player.GetComponent("TopDownMover"), "Player has no TopDownMover");

        var pellets = all.Where(g => g.tag == "Pellet").ToList();
        Assert.AreEqual(10, pellets.Count, "pellet count");
        foreach (var p in pellets) Assert.IsTrue(p.GetComponent<Collider2D>().isTrigger, p.name + " is not a trigger");

        var door = all.Single(g => g.name == "Door");
        Assert.IsTrue(door.activeSelf, "Door starts hidden");
        Assert.IsFalse(door.GetComponent<Collider2D>().isTrigger, "Door must block");

        var goal = all.Single(g => g.name == "Goal");
        Assert.AreEqual("Goal", goal.tag);
        Assert.IsTrue(goal.GetComponent<Collider2D>().isTrigger, "Goal is not a trigger");

        var ghost = all.Single(g => g.name == "Ghost");
        Assert.AreEqual("Ghost", ghost.tag);
        Assert.IsTrue(ghost.GetComponent<Collider2D>().isTrigger, "Ghost is not a trigger");
        Assert.IsNotNull(ghost.GetComponent("MazeGhost"), "Ghost has no MazeGhost");

        Assert.IsFalse(all.Single(g => g.name == "Win").activeSelf, "Win starts shown");
        Assert.IsFalse(all.Single(g => g.name == "Lose").activeSelf, "Lose starts shown");

        Assert.IsFalse(all.Any(g => g.GetComponent("Collector") != null), "the starter must not have a Collector");
    }

    [UnityTest]
    public IEnumerator StarterPlaysWithNoRules()
    {
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        yield return new EnterPlayMode();
        Snap("0-starter");

        // The ghost walks the maze by itself for a second: MazeGhost makes its body
        // Kinematic with no gravity (the prefab saves it Dynamic), so it neither
        // falls nor walks into a wall.
        var ghost = Find("Ghost");
        var ghostBody = ghost.GetComponent<Rigidbody2D>();
        var map = Find("Walls").GetComponent<Tilemap>();
        Vector2 ghostStart = ghostBody.position;
        yield return WaitForPhysics(1f);
        Assert.AreEqual(RigidbodyType2D.Kinematic, ghostBody.bodyType, "the Ghost's Rigidbody 2D is not Kinematic in Play");
        Assert.AreEqual(0f, ghostBody.gravityScale, "the Ghost has gravity in Play");
        Assert.Greater(Vector2.Distance(ghostStart, ghostBody.position), 0.5f, "the Ghost did not walk");
        var ghostSquare = map.WorldToCell(ghostBody.position);
        Assert.IsTrue(map.cellBounds.Contains(ghostSquare), "the Ghost left the maze, now at " + ghostSquare);
        Assert.IsFalse(map.HasTile(ghostSquare), "the Ghost is inside a wall at " + ghostSquare);
        FreezeGhost();

        // The wall left of the start square stops the Player. TopDownMover is
        // switched off so the push isn't overwritten by "no key pressed".
        var player = Find("Player");
        var mover = player.GetComponent("TopDownMover") as Behaviour;
        mover.enabled = false;
        var body = player.GetComponent<Rigidbody2D>();
        float startX = body.position.x;
        double until = Time.realtimeSinceStartupAsDouble + 1.0;
        while (Time.realtimeSinceStartupAsDouble < until)
        {
            body.linearVelocity = new Vector2(-5f, 0f);
            yield return null;
        }
        Assert.Greater(body.position.x, startX - 0.15f, "the Player walked into the wall");
        mover.enabled = true;

        body.position = Find("Pellet1").transform.position;
        yield return WaitForPhysics();
        Assert.IsTrue(GameObject.Find("Pellet1") != null, "a pellet went away with no Collector");

        body.position = Find("Goal").transform.position;
        yield return WaitForPhysics();
        Assert.IsFalse(Hidden("Win").activeSelf, "Win showed with no Collector");

        yield return new ExitPlayMode();
    }

    // ---------- one day each ----------

    [UnityTest]
    public IEnumerator Day1_EatIt_PelletGoesOnTouch()
    {
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        yield return new EnterPlayMode();
        FreezeGhost();
        AddCollector();

        var body = Find("Player").GetComponent<Rigidbody2D>();
        for (int i = 1; i <= 3; i++)
        {
            body.position = Find("Pellet" + i).transform.position;
            yield return WaitForPhysics();
            Assert.IsTrue(GameObject.Find("Pellet" + i) == null, "Pellet" + i + " still there after the touch");
        }
        Assert.IsTrue(GameObject.Find("Pellet4") != null, "an untouched pellet went away");
        Snap("1-mon-eat-it");

        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator Day2_CountIt_PlusOnePerPellet()
    {
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        yield return new EnterPlayMode();
        FreezeGhost();
        var collector = AddCollector();
        var pellets = Field(collector, "pellets");
        Assert.AreEqual(0, (int)pellets.GetValue(collector), "pellets at the start");

        var body = Find("Player").GetComponent<Rigidbody2D>();
        var startSquare = body.position; // open, no pellet
        for (int i = 1; i <= 3; i++)
        {
            body.position = Find("Pellet" + i).transform.position;
            yield return WaitForPhysics();
            Assert.AreEqual(i, (int)pellets.GetValue(collector), "pellets after eating " + i);
        }
        // Walk off and back onto the spot (pellet already gone): nothing to count.
        var spot = body.position;
        body.position = startSquare;
        yield return WaitForPhysics();
        body.position = spot;
        yield return WaitForPhysics();
        Assert.AreEqual(3, (int)pellets.GetValue(collector), "pellets went up with no new pellet");
        Snap("2-tue-count-it");

        // Touching things that aren't pellets counts nothing (the If checks the tag).
        // From Thursday on, the Goal ends the game and removes the Player, so the
        // Ghost is only touched while the Player is still there.
        body.position = Find("Goal").transform.position;
        yield return WaitForPhysics();
        Assert.AreEqual(3, (int)pellets.GetValue(collector), "touching the Goal counted as a pellet");
        if (GameObject.Find("Player") != null)
        {
            body.position = Find("Ghost").transform.position;
            yield return WaitForPhysics();
            Assert.AreEqual(3, (int)pellets.GetValue(collector), "touching the Ghost counted as a pellet");
        }

        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator Day3_OpenIt_DoorGoesAtFive()
    {
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        yield return new EnterPlayMode();
        FreezeGhost();
        var collector = AddCollector();
        Assert.IsNotNull(collector.GetType().GetField("door"), "Collector has no public GameObject door yet");

        var door = Find("Door");
        var body = Find("Player").GetComponent<Rigidbody2D>();
        for (int i = 1; i <= 5; i++)
        {
            body.position = Find("Pellet" + i).transform.position;
            yield return WaitForPhysics();
            if (i < 5) Assert.IsTrue(door.activeSelf, "door went away at " + i + " pellets");
        }
        Assert.IsFalse(door.activeSelf, "door still there at 5 pellets");
        Snap("3-wed-open-it");

        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator Day4_WinIt_GoalShowsWin()
    {
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        yield return new EnterPlayMode();
        FreezeGhost();
        var win = Hidden("Win");
        var lose = Hidden("Lose");
        var collector = AddCollector();
        Assert.IsNotNull(collector.GetType().GetField("win"), "Collector has no public GameObject win yet");

        // Play it through: 5 pellets open the door, then walk onto the Goal.
        var body = Find("Player").GetComponent<Rigidbody2D>();
        for (int i = 1; i <= 5; i++)
        {
            body.position = Find("Pellet" + i).transform.position;
            yield return WaitForPhysics();
        }
        Assert.IsFalse(win.activeSelf, "Win showed before the Goal");
        body.position = Find("Goal").transform.position;
        yield return WaitForPhysics();
        Assert.IsTrue(win.activeSelf, "Win not shown after touching the Goal");
        Assert.IsFalse(lose.activeSelf, "Lose shown after touching the Goal");
        Snap("4-thu-win-it");

        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator Day4_LoseIt_GhostShowsLose()
    {
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        yield return new EnterPlayMode();
        FreezeGhost();
        var win = Hidden("Win");
        var lose = Hidden("Lose");
        var collector = AddCollector();
        Assert.IsNotNull(collector.GetType().GetField("lose"), "Collector has no public GameObject lose yet");

        var body = Find("Player").GetComponent<Rigidbody2D>();
        body.position = Find("Pellet1").transform.position;
        yield return WaitForPhysics();
        body.position = Find("Ghost").transform.position;
        yield return WaitForPhysics();
        Assert.IsTrue(lose.activeSelf, "Lose not shown after the Ghost touched the Player");
        Assert.IsFalse(win.activeSelf, "Win shown after the Ghost touched the Player");
        Assert.IsTrue(GameObject.Find("Player") == null, "the Player still runs around after losing");
        Snap("4-thu-lose-it");

        yield return new ExitPlayMode();
    }

    // ---------- helpers ----------

    // Add Component > Collector on the Player, then drag in every field it has.
    static Component AddCollector()
    {
        var type = Type.GetType("Collector, Assembly-CSharp");
        Assert.IsNotNull(type, "no Collector script in the project yet");
        var player = Find("Player");
        var collector = player.AddComponent(type);
        foreach (string name in new[] { "door", "win", "lose" })
        {
            var field = type.GetField(name);
            if (field != null && field.FieldType == typeof(GameObject))
                field.SetValue(collector, Hidden(char.ToUpper(name[0]) + name.Substring(1)));
        }
        return collector;
    }

    static FieldInfo Field(Component c, string name)
    {
        var field = c.GetType().GetField(name);
        Assert.IsNotNull(field, "Collector has no public " + name + " yet");
        Assert.AreEqual(typeof(int), field.FieldType, name + " is not an int");
        return field;
    }

    // The ghost wanders at random; stop it so it can't touch the Player mid-test.
    static void FreezeGhost()
    {
        var mazeGhost = Find("Ghost").GetComponent("MazeGhost") as Behaviour;
        Assert.IsNotNull(mazeGhost, "Ghost has no MazeGhost");
        mazeGhost.enabled = false;
    }

    static GameObject Find(string name)
    {
        var found = GameObject.Find(name);
        Assert.IsNotNull(found, "no active object named " + name);
        return found;
    }

    // Finds an object even while it is hidden (GameObject.Find skips those).
    static GameObject Hidden(string name)
    {
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        var found = scene.GetRootGameObjects().FirstOrDefault(g => g.name == name);
        Assert.IsNotNull(found, "no root object named " + name);
        return found;
    }

    // In an EditMode [UnityTest], yielding WaitForFixedUpdate is one editor
    // tick, not a physics step, so poll the fixed clock instead.
    // With seconds, waits that much game time instead of two physics steps.
    static IEnumerator WaitForPhysics(float seconds = 0f)
    {
        float start = Time.fixedTime;
        float wait = seconds > 0f ? seconds : 2f * Time.fixedDeltaTime;
        double giveUp = Time.realtimeSinceStartupAsDouble + 5.0 + seconds;
        while (Time.fixedTime - start < wait - 0.0001f)
        {
            if (Time.realtimeSinceStartupAsDouble > giveUp) Assert.Fail("physics did not step");
            yield return null;
        }
        yield return null;
    }

    // Renders the Main Camera to a 1280x720 PNG when MINIPACMAN_SHOTS names a folder.
    static void Snap(string name)
    {
        string folder = Environment.GetEnvironmentVariable("MINIPACMAN_SHOTS");
        if (string.IsNullOrEmpty(folder)) return;
        var camera = Camera.main;
        var rt = new RenderTexture(1280, 720, 24);
        camera.targetTexture = rt;
        camera.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
        tex.Apply();
        camera.targetTexture = null;
        RenderTexture.active = null;
        Directory.CreateDirectory(folder);
        File.WriteAllBytes(Path.Combine(folder, name + ".png"), tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);
        rt.Release();
        UnityEngine.Object.DestroyImmediate(rt);
    }
}
