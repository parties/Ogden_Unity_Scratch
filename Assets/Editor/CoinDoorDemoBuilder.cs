// CoinDoorDemoBuilder.cs
//
// Builds the Coin Door demo: one mechanic (pick up 3 coins, the door opens,
// touch the flag to win) scripted in different ways, each in its own scene
// under Assets/Scenes/Demos/CoinDoor/. A teacher tool, not a classroom block.
//
// Run it from the menu Coin Door > Build Demo, or in batch mode with
//   -executeMethod CoinDoorDemoBuilder.Run
//
// It makes only what is missing and never changes a thing that exists, so
// your Inspector tuning survives. To rebuild a scene or a graph, delete it and
// run again. Each thing logs one line: "CoinDoorDemoBuilder: made|skipped|missing <thing>".

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public static class CoinDoorDemoBuilder
{
    const string Folder = "Assets/Scenes/Demos/CoinDoor";
    const string GraphFolder = Folder + "/Graphs";
    const string BaseScene = Folder + "/CoinDoor0_Base.unity";
    const string CSharpScene = Folder + "/CoinDoor1_CSharp.unity";
    const string ScriptGraphScene = Folder + "/CoinDoor2_ScriptGraph.unity";
    const string HybridScene = Folder + "/CoinDoor3_Hybrid.unity";
    const string UnityEventsScene = Folder + "/CoinDoor4_UnityEvents.unity";
    const string CoinCollectorGraph = GraphFolder + "/CoinCollectorGraph.asset";
    const string CoinRulesGraph = GraphFolder + "/CoinRules.asset";

    const string Characters = "Assets/Assets2D/Kenney - New Platformer Pack v1.1/Sprites/Characters/Default/";
    const string Tiles = "Assets/Assets2D/Kenney - New Platformer Pack v1.1/Sprites/Tiles/Default/";
    const string PlayerSpritePath = Characters + "character_green_front.png";
    const string CoinSpritePath = Tiles + "coin_gold.png";
    const string DoorClosedPath = Tiles + "door_closed.png";
    const string DoorOpenPath = Tiles + "door_open.png";
    const string FlagSpritePath = Tiles + "flag_green_a.png";
    const string SquareSpritePath = "Assets/Scenes/Demos/Art/Square.png";
    const string TmpSettingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
    const string FontPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";

    // Graph layout: one grid cell per unit, read left to right.
    const float Column = 300f;
    const float Row = 180f;

    static Sprite playerSprite, coinSprite, doorClosed, doorOpen, flagSprite, square;
    static TMP_FontAsset font;

    [MenuItem("Coin Door/Build Demo")]
    public static void Run()
    {
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        if (!LoadInputs())
        {
            Debug.LogError("CoinDoorDemoBuilder stopped: restore the missing files above (TextMesh Pro: Window > TextMeshPro > Import TMP Essential Resources), then run it again.");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        MakeFolder(Folder);
        MakeFolder(GraphFolder);

        MakeTag("Coin");
        MakeTag("Exit");
        MakeBaseScene();

        MakeGraph(CoinCollectorGraph, BuildCoinCollectorGraph);
        MakeGraph(CoinRulesGraph, BuildCoinRulesGraph);
        AssetDatabase.SaveAssets();

        MakeVersionScene(CSharpScene,
            "Version 1, C#: the logic is in CoinCollector.cs on Player. WASD to move.",
            SetUpCSharpVersion);
        MakeVersionScene(ScriptGraphScene,
            "Version 2, Script Graph: the logic is in the Script Graph on Player (Graphs/CoinCollectorGraph). WASD to move.",
            SetUpScriptGraphVersion);
        MakeVersionScene(HybridScene,
            "Version 3, Hybrid: the rules are in the Script Graph on Player (Graphs/CoinRules); the Counter, Door and Message blocks do the work. WASD to move.",
            SetUpHybridVersion);
        MakeVersionScene(UnityEventsScene,
            "Version 4, UnityEvents: the logic is wired in the Inspector, on each coin's and the Exit's TouchEvent and on CoinCounter's Counter. WASD to move.",
            SetUpUnityEventsVersion);

        AssetDatabase.SaveAssets();
    }

    // ---------- inputs ----------

    static bool LoadInputs()
    {
        var missing = new List<string>();
        playerSprite = LoadSprite(PlayerSpritePath, missing);
        coinSprite = LoadSprite(CoinSpritePath, missing);
        doorClosed = LoadSprite(DoorClosedPath, missing);
        doorOpen = LoadSprite(DoorOpenPath, missing);
        flagSprite = LoadSprite(FlagSpritePath, missing);
        square = LoadSprite(SquareSpritePath, missing);
        if (AssetDatabase.LoadAssetAtPath<TMP_Settings>(TmpSettingsPath) == null) missing.Add(TmpSettingsPath);
        font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        if (font == null) missing.Add(FontPath);

        foreach (var path in missing) Log("missing", path);
        return missing.Count == 0;
    }

    // The pack's PNGs are Sprite Mode Multiple, so LoadAssetAtPath<Sprite> returns null.
    static Sprite LoadSprite(string path, List<string> missing)
    {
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

    // ---------- base scene ----------

    static void MakeBaseScene()
    {
        if (File.Exists(BaseScene))
        {
            Log("skipped", BaseScene);
            return;
        }

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);
        var camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.12f, 0.14f, 0.18f);
        cameraObject.AddComponent<AudioListener>();

        var light = new GameObject("Global Light 2D").AddComponent<Light2D>();
        light.lightType = Light2D.LightType.Global;

        // A 13 x 8 room: outer walls, plus an inner wall at x = 2.5 with a
        // 1.5-unit doorway that the door fills.
        var walls = new GameObject("Walls").transform;
        var wallColor = new Color(0.45f, 0.5f, 0.6f);
        MakeWall(walls, "WallTop", new Vector2(0f, 3.75f), new Vector2(13f, 0.5f), wallColor);
        MakeWall(walls, "WallBottom", new Vector2(0f, -3.75f), new Vector2(13f, 0.5f), wallColor);
        MakeWall(walls, "WallLeft", new Vector2(-6.25f, 0f), new Vector2(0.5f, 8f), wallColor);
        MakeWall(walls, "WallRight", new Vector2(6.25f, 0f), new Vector2(0.5f, 8f), wallColor);
        MakeWall(walls, "InnerWallUpper", new Vector2(2.5f, 2.125f), new Vector2(0.5f, 2.75f), wallColor);
        MakeWall(walls, "InnerWallLower", new Vector2(2.5f, -2.125f), new Vector2(0.5f, 2.75f), wallColor);

        var player = MakeSprite("Player", "Player", playerSprite, new Vector2(-4.5f, 0f), 0.6f, 2);
        var body = player.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Dynamic;
        body.gravityScale = 0f;
        body.freezeRotation = true;
        var capsule = player.AddComponent<CapsuleCollider2D>();
        capsule.size = new Vector2(1f, 1.4f); // 0.6 x 0.84 units after the 0.6 scale
        player.AddComponent<TopDownMover>();

        MakeCoin("Coin1", new Vector2(-3f, 2f));
        MakeCoin("Coin2", new Vector2(-1f, -2f));
        MakeCoin("Coin3", new Vector2(0.5f, 1.5f));

        var door = MakeSprite("Door", "Untagged", doorClosed, new Vector2(2.5f, 0f), 1.5f, 1);
        door.AddComponent<BoxCollider2D>().size = Vector2.one;

        var exit = MakeSprite("Exit", "Exit", flagSprite, new Vector2(4.75f, 0f), 1f, 1);
        var flagArea = exit.AddComponent<BoxCollider2D>();
        flagArea.size = new Vector2(0.8f, 1f);
        flagArea.isTrigger = true;

        var canvasObject = new GameObject("Canvas");
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObject.AddComponent<GraphicRaycaster>();

        var label = MakeText(canvasObject.transform, "Label", "Coins: 0 / 3", 56f);
        var labelRect = label.rectTransform;
        labelRect.anchorMin = labelRect.anchorMax = new Vector2(0.5f, 1f);
        labelRect.pivot = new Vector2(0.5f, 1f);
        labelRect.anchoredPosition = new Vector2(0f, -10f);
        labelRect.sizeDelta = new Vector2(900f, 80f);

        var instructions = MakeText(canvasObject.transform, "Instructions",
            "Coin Door base scene: no logic yet. Follow a guide in Docs/CoinDoor to add it. WASD to move.", 28f);
        var instructionsRect = instructions.rectTransform;
        instructionsRect.anchorMin = new Vector2(0f, 0f);
        instructionsRect.anchorMax = new Vector2(1f, 0f);
        instructionsRect.pivot = new Vector2(0.5f, 0f);
        instructionsRect.anchoredPosition = new Vector2(0f, 10f);
        instructionsRect.sizeDelta = new Vector2(-80f, 90f);

        EditorSceneManager.SaveScene(scene, BaseScene);
        Log("made", BaseScene);
    }

    static GameObject MakeSprite(string name, string tag, Sprite sprite, Vector2 position, float scale, int order)
    {
        var go = new GameObject(name);
        go.tag = tag;
        go.transform.position = position;
        go.transform.localScale = new Vector3(scale, scale, 1f);
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = order;
        return go;
    }

    static void MakeWall(Transform parent, string name, Vector2 position, Vector2 size, Color color)
    {
        var wall = MakeSprite(name, "Untagged", square, position, 1f, 0);
        wall.transform.SetParent(parent, true);
        wall.transform.localScale = new Vector3(size.x, size.y, 1f);
        wall.GetComponent<SpriteRenderer>().color = color;
        wall.AddComponent<BoxCollider2D>().size = Vector2.one;
    }

    static void MakeCoin(string name, Vector2 position)
    {
        var coin = MakeSprite(name, "Coin", coinSprite, position, 1f, 1);
        var area = coin.AddComponent<CircleCollider2D>();
        area.radius = 0.32f;
        area.isTrigger = true;
    }

    static TextMeshProUGUI MakeText(Transform parent, string name, string words, float size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var text = go.AddComponent<TextMeshProUGUI>();
        text.font = font;
        text.text = words;
        text.fontSize = size;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;
        return text;
    }

    // ---------- version scenes ----------

    // Each version is a copy of the base scene plus its own logic, so the art
    // and layout match and only the scripting differs.
    static void MakeVersionScene(string path, string instructions, Action addLogic)
    {
        if (File.Exists(path))
        {
            Log("skipped", path);
            return;
        }

        if (!AssetDatabase.CopyAsset(BaseScene, path))
        {
            Debug.LogError("CoinDoorDemoBuilder could not copy " + BaseScene + " to " + path);
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        GameObject.Find("Canvas/Instructions").GetComponent<TMP_Text>().text = instructions;
        addLogic();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Log("made", path);
    }

    static void SetUpCSharpVersion()
    {
        var collector = GameObject.Find("Player").AddComponent<CoinCollector>();
        collector.label = GameObject.Find("Canvas/Label").GetComponent<TMP_Text>();
        collector.door = GameObject.Find("Door");
        collector.goal = 3;
        collector.coins = 0;
        EditorUtility.SetDirty(collector);
    }

    static void SetUpScriptGraphVersion()
    {
        var graph = LoadGraph(CoinCollectorGraph);
        var player = GameObject.Find("Player");
        var machine = player.AddComponent<ScriptMachine>(); // adds Variables too
        machine.nest.source = GraphSource.Macro;
        machine.nest.macro = graph;

        var variables = player.GetComponent<Variables>();
        Declare(variables, "coins", 0, typeof(int));
        Declare(variables, "goal", 3, typeof(int));
        Declare(variables, "label", GameObject.Find("Canvas/Label").GetComponent<TMP_Text>(), typeof(TMP_Text));
        Declare(variables, "door", GameObject.Find("Door"), typeof(GameObject));
        EditorUtility.SetDirty(variables);
        EditorUtility.SetDirty(machine);
    }

    static void SetUpHybridVersion()
    {
        var graph = LoadGraph(CoinRulesGraph);
        AddBlocks(out var counter, out var door, out var message);

        var player = GameObject.Find("Player");
        var machine = player.AddComponent<ScriptMachine>(); // adds Variables too
        machine.nest.source = GraphSource.Macro;
        machine.nest.macro = graph;

        var variables = player.GetComponent<Variables>();
        Declare(variables, "counter", counter, typeof(Counter));
        Declare(variables, "door", door, typeof(Door));
        Declare(variables, "message", message, typeof(Message));
        EditorUtility.SetDirty(variables);
        EditorUtility.SetDirty(machine);
    }

    static void SetUpUnityEventsVersion()
    {
        AddBlocks(out var counter, out var door, out var message);

        if (counter.onGoalReached == null) counter.onGoalReached = new UnityEvent();
        UnityEventTools.AddVoidPersistentListener(counter.onGoalReached, new UnityAction(door.Open));
        EditorUtility.SetDirty(counter);

        for (int i = 1; i <= 3; i++)
        {
            var coin = GameObject.Find("Coin" + i);
            var touch = AddTouchEvent(coin);
            UnityEventTools.AddVoidPersistentListener(touch.onTouched, new UnityAction(counter.AddOne));
            UnityEventTools.AddBoolPersistentListener(touch.onTouched, new UnityAction<bool>(coin.SetActive), false);
        }

        var exitTouch = AddTouchEvent(GameObject.Find("Exit"));
        UnityEventTools.AddStringPersistentListener(exitTouch.onTouched, new UnityAction<string>(message.Show), "You win!");
    }

    static TouchEvent AddTouchEvent(GameObject target)
    {
        var touch = target.AddComponent<TouchEvent>();
        touch.targetTag = "Player";
        if (touch.onTouched == null) touch.onTouched = new UnityEvent();
        EditorUtility.SetDirty(touch);
        return touch;
    }

    // The teacher-provided blocks used by V3 and V4: Counter on a CoinCounter
    // object showing on Label, Door on Door, Message on Label.
    static void AddBlocks(out Counter counter, out Door door, out Message message)
    {
        var label = GameObject.Find("Canvas/Label");

        counter = new GameObject("CoinCounter").AddComponent<Counter>();
        counter.label = label.GetComponent<TMP_Text>();
        EditorUtility.SetDirty(counter);

        door = GameObject.Find("Door").AddComponent<Door>();
        door.openSprite = doorOpen;
        EditorUtility.SetDirty(door);

        message = label.AddComponent<Message>();
        EditorUtility.SetDirty(message);
    }

    // Opening a scene can unload an asset made earlier in the same run, so a
    // graph is always loaded again from its file before a scene uses it.
    static ScriptGraphAsset LoadGraph(string path)
    {
        var graph = AssetDatabase.LoadAssetAtPath<ScriptGraphAsset>(path);
        if (graph == null) throw new InvalidOperationException("CoinDoorDemoBuilder could not load " + path);
        return graph;
    }

    // Sets the variable and its type, so the Inspector shows the type at once.
    static void Declare(Variables variables, string name, object value, Type type)
    {
        variables.declarations.Set(name, value);
        var serializer = Type.GetType("Unity.VisualScripting.TypeSerializer, Unity.VisualScripting.Core.Editor");
        var makeHandle = serializer?.GetMethod("GenerateTypeHandle", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(Type) }, null);
        if (makeHandle != null)
            variables.declarations.GetDeclaration(name).typeHandle = (SerializableType)makeHandle.Invoke(null, new object[] { type });
    }

    // ---------- graphs ----------

    static void MakeGraph(string path, Action<FlowGraph> build)
    {
        if (AssetDatabase.LoadAssetAtPath<ScriptGraphAsset>(path) != null)
        {
            Log("skipped", path);
            return;
        }

        // CreateInstance, not DefaultGraph(), so there are no Input/Output units.
        var asset = ScriptableObject.CreateInstance<ScriptGraphAsset>();
        build(asset.graph);
        AssetDatabase.CreateAsset(asset, path);
        Log("made", path);
    }

    // V2: the whole mechanic as a graph. Unit numbers match the plan's table.
    static void BuildCoinCollectorGraph(FlowGraph g)
    {
        AddCoinCheck(g, out var u1, out var u3, out var u5);
        var u6 = Place(g, Variable(new GetVariable()), 3, 2);
        Default(u6, "name", "coins");
        var u7 = Place(g, new Literal(typeof(int), 1), 3, 3);
        var u8 = Place(g, new GenericSum { inputCount = 2 }, 4, 2);
        var u9 = Place(g, Variable(new SetVariable()), 5, 0);
        Default(u9, "name", "coins");
        var u10 = Place(g, Variable(new GetVariable()), 5, 3);
        Default(u10, "name", "goal");
        var u11 = Place(g, new Literal(typeof(string), "Coins: "), 6, 2);
        var u12 = Place(g, new Literal(typeof(string), " / "), 6, 3);
        var u13 = Place(g, new GenericSum { inputCount = 4 }, 7, 2);
        var u14 = Place(g, Variable(new GetVariable()), 6, 4);
        Default(u14, "name", "label");
        var u15 = Place(g, new SetMember(new Member(typeof(TMP_Text), "text")), 8, 0);
        var u16 = Place(g, new GreaterOrEqual(), 8, 2);
        var u17 = Place(g, new If(), 9, 0);
        var u18 = Place(g, Variable(new GetVariable()), 9, 2);
        Default(u18, "name", "door");
        var u19 = Place(g, Invoke(typeof(GameObject), "SetActive", typeof(bool)), 10, 0);
        Default(u19, "%value", false);
        var u20 = Place(g, Invoke(typeof(Component), "CompareTag", typeof(string)), 1, 4);
        Default(u20, "%tag", "Exit");
        var u21 = Place(g, new If(), 3, 5);
        var u22 = Place(g, new SetMember(new Member(typeof(TMP_Text), "text")), 7, 6);
        Default(u22, "input", "You win!");

        Value(g, u6, "value", u8, "0");
        Value(g, u7, "output", u8, "1");
        Control(g, u5, "exit", u9, "assign");
        Value(g, u8, "sum", u9, "input");
        Value(g, u11, "output", u13, "0");
        Value(g, u9, "output", u13, "1");
        Value(g, u12, "output", u13, "2");
        Value(g, u10, "value", u13, "3");
        Control(g, u9, "assigned", u15, "assign");
        Value(g, u14, "value", u15, "target");
        Value(g, u13, "sum", u15, "input");
        Value(g, u9, "output", u16, "a");
        Value(g, u10, "value", u16, "b");
        Control(g, u15, "assigned", u17, "enter");
        Value(g, u16, "comparison", u17, "condition");
        Control(g, u17, "ifTrue", u19, "enter");
        Value(g, u18, "value", u19, "target");
        Value(g, u1, "collider", u20, "target");
        Control(g, u3, "ifFalse", u21, "enter");
        Value(g, u20, "result", u21, "condition");
        Control(g, u21, "ifTrue", u22, "assign");
        Value(g, u14, "value", u22, "target");
    }

    // V3: the blocks do the work; the graph keeps the rules, including the
    // "3 coins?" check. Unit numbers match the plan's table.
    static void BuildCoinRulesGraph(FlowGraph g)
    {
        AddCoinCheck(g, out var u1, out var u3, out var u5);
        var u6 = Place(g, Variable(new GetVariable()), 3, 2);
        Default(u6, "name", "counter");
        var u7 = Place(g, Invoke(typeof(Counter), "AddOne"), 4, 0);
        var u8 = Place(g, new GetMember(new Member(typeof(Counter), "count")), 4, 2);
        var u9 = Place(g, new GetMember(new Member(typeof(Counter), "goal")), 4, 3);
        var u10 = Place(g, new GreaterOrEqual(), 5, 2);
        var u11 = Place(g, new If(), 6, 0);
        var u12 = Place(g, Variable(new GetVariable()), 6, 2);
        Default(u12, "name", "door");
        var u13 = Place(g, Invoke(typeof(Door), "Open"), 7, 0);
        var u14 = Place(g, Invoke(typeof(Component), "CompareTag", typeof(string)), 1, 4);
        Default(u14, "%tag", "Exit");
        var u15 = Place(g, new If(), 2, 5);
        var u16 = Place(g, Variable(new GetVariable()), 2, 6);
        Default(u16, "name", "message");
        var u17 = Place(g, Invoke(typeof(Message), "Show", typeof(string)), 3, 5);
        Default(u17, "%text", "You win!");

        Control(g, u5, "exit", u7, "enter");
        Value(g, u6, "value", u7, "target");
        Value(g, u6, "value", u8, "target");
        Value(g, u6, "value", u9, "target");
        Value(g, u8, "value", u10, "a");
        Value(g, u9, "value", u10, "b");
        Control(g, u7, "exit", u11, "enter");
        Value(g, u10, "comparison", u11, "condition");
        Control(g, u11, "ifTrue", u13, "enter");
        Value(g, u12, "value", u13, "target");
        Value(g, u1, "collider", u14, "target");
        Control(g, u3, "ifFalse", u15, "enter");
        Value(g, u14, "result", u15, "condition");
        Control(g, u15, "ifTrue", u17, "enter");
        Value(g, u16, "value", u17, "target");
    }

    // Units 1-5 of both graphs: on a touch, if it is a Coin, destroy it.
    static void AddCoinCheck(FlowGraph g, out IUnit trigger, out IUnit ifCoin, out IUnit destroy)
    {
        var u1 = Place(g, new OnTriggerEnter2D(), 0, 0);
        var u2 = Place(g, Invoke(typeof(Component), "CompareTag", typeof(string)), 1, 1);
        Default(u2, "%tag", "Coin");
        var u3 = Place(g, new If(), 2, 0);
        var u4 = Place(g, new GetMember(new Member(typeof(Component), "gameObject")), 2, 2);
        var u5 = Place(g, Invoke(typeof(UnityEngine.Object), "Destroy", typeof(UnityEngine.Object)), 3, 0);

        Value(g, u1, "collider", u2, "target");
        Control(g, u1, "trigger", u3, "enter");
        Value(g, u2, "result", u3, "condition");
        Value(g, u1, "collider", u4, "target");
        Control(g, u3, "ifTrue", u5, "enter");
        Value(g, u4, "value", u5, "%obj");

        trigger = u1;
        ifCoin = u3;
        destroy = u5;
    }

    static T Place<T>(FlowGraph g, T unit, int column, int row) where T : IUnit
    {
        unit.position = new Vector2(column * Column, row * Row);
        g.units.Add(unit); // adding defines the unit's ports
        return unit;
    }

    static InvokeMember Invoke(Type type, string method, params Type[] parameters)
    {
        return new InvokeMember(new Member(type, method, parameters));
    }

    // Object variables with an empty object port read the Player's own Variables.
    static T Variable<T>(T unit) where T : UnifiedVariableUnit
    {
        unit.kind = VariableKind.Object;
        return unit;
    }

    static void Default(IUnit unit, string port, object value)
    {
        unit.valueInputs[port].SetDefaultValue(value);
    }

    static void Control(FlowGraph g, IUnit from, string output, IUnit to, string input)
    {
        g.controlConnections.Add(new ControlConnection(from.controlOutputs[output], to.controlInputs[input]));
    }

    static void Value(FlowGraph g, IUnit from, string output, IUnit to, string input)
    {
        g.valueConnections.Add(new ValueConnection(from.valueOutputs[output], to.valueInputs[input]));
    }

    static void Log(string verb, string thing)
    {
        Debug.Log("CoinDoorDemoBuilder: " + verb + " " + thing);
    }
}
