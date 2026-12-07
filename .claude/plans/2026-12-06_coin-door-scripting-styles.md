---
issue: ERI-213
loops:
  - "2026-12-06: 3 rounds, ready"
---

# Coin Door: one mechanic, scripted four ways

## Build record

Where the landed code differs from the steps below. The code on main wins.

- `ProjectSettings/SceneTemplateSettings.json` is tracked in this repo, so G3's
  "delete a stray" never applies; no run changed it.
- S4 took two build-and-test cycles. In the first, the V2 Script Machine saved
  `macro: null` (opening the copied scene unloaded the graph asset made earlier
  in the same run), so V2 stayed red. The builder now reloads each graph from
  its path before attaching it.
- V4's no-argument listeners (`Counter.AddOne`, `Door.Open`) use
  `UnityEventTools.AddVoidPersistentListener`, which saves the same mode the
  Inspector does; `AddPersistentListener` saved them as "event defined".
- The builder sets each Variables entry's type through Visual Scripting's
  internal `TypeSerializer` (by reflection), so the Inspector shows the type
  without first inspecting it.
- Visual Scripting wrote no files of its own; nothing extra was committed.
- The guides name value ports by position ("round output", "first round
  input"), because Visual Scripting hides most value-port labels
  (`[PortLabelHidden]`). They also say how to follow them inside this project
  without overwriting the built scenes.

## Context

Eric teaches game design in Unity. At least five students per class type at
5 words per minute or less, and typing C# names slows the whole class. He is
weighing Unity Visual Scripting (Script Graphs) as an alternative and wants to
see, first hand, the same mechanic built four ways in the same scene:

1. **C# only**: one script a student types.
2. **Script Graph only**: the same logic as a graph, no C#.
3. **Hybrid**: small C# blocks do the work (the verbs); one small Script Graph
   holds the rules.
4. **UnityEvents only**: the same C# blocks, wired in the Inspector. No code and
   no graph.

The deliverable is four playable scenes, a step-by-step guide per version
written the way a student would follow it, and a one-page comparison that counts
what each version makes a student type.

**Decisions taken** (not open for reconsideration; disagreements go to the PR
body's Decisions list):

- The mechanic is "Coin Door" as specified below, nothing more.
- All four versions start from one shared base scene that has no logic, so the
  scripting is the only difference between them.
- Player movement is the existing `TopDownMover` in every version; movement is
  not part of the comparison.
- UI text is TextMesh Pro (Eric teaches TMP), so S2 imports TMP Essentials.
- The session builds scenes and graphs with an editor build script in batch mode,
  not through the Unity MCP tools: the MCP's visual-scripting commands only know
  a fixed list of 16 node types, and `OnTriggerEnter2D` is not one of them (Pins).
- The blocks follow `unity-classroom-blocks` (header with setup steps,
  `[Tooltip]` on every public field, one job per script, no statics).

**Model and effort:** Claude Code, Opus, high effort. Load the skills
`unity-classroom-blocks` and `unity-editor-automation` before S3.

**Latitude:** names, strings, paths, counts and gate numbers in this plan are
exact. Layout, art choice within the listed sprites, node placement, and code
inside the stated API are the builder's call.

## The mechanic (identical in every version)

A walled top-down room that fits one camera view (orthographic size 5, no
camera follow). The left part holds the player and three coins. An inner wall
splits the room, with a doorway blocked by the door. The exit flag sits behind
the door.

| Object (exact name) | Tag | Has | Sprite |
|---|---|---|---|
| `Player` | Player | SpriteRenderer, Rigidbody2D (Dynamic), CapsuleCollider2D or BoxCollider2D, `TopDownMover` | `character_green_front` |
| `Coin1`, `Coin2`, `Coin3` | Coin | SpriteRenderer, CircleCollider2D (Is Trigger) | `coin_gold` |
| `Door` | (Untagged) | SpriteRenderer, BoxCollider2D (solid) | `door_closed` (open: `door_open`) |
| `Exit` | Exit | SpriteRenderer, BoxCollider2D (Is Trigger) | `flag_green_a` |
| `Walls` | (Untagged) | wall pieces with BoxCollider2D | `Assets/Scenes/Demos/Art/Square.png`, tinted |
| `Canvas` > `Label` | (Untagged) | TextMeshProUGUI, top-centre, starting text `Coins: 0 / 3` | — |
| `Canvas` > `Instructions` | (Untagged) | TextMeshProUGUI, bottom: version name, where the logic lives, "WASD to move" | — |

Sprites live in `Assets/Assets2D/Kenney - New Platformer Pack v1.1/Sprites/`
(`Characters/Default/` and `Tiles/Default/`). Each PNG is imported as Sprite
Mode Multiple at 64 PPU, so load the sprite with
`AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().First()`.

Behaviour, the same in all four versions. Every string is exact:

1. The player touches a coin, and the coin disappears (destroyed or set inactive).
2. The count goes up by one and `Label` shows `Coins: <n> / 3`.
3. When the count reaches 3, the door stops blocking: either `Door` is inactive,
   or its Collider2D is disabled and its sprite shows `door_open`.
4. The player touches `Exit` and `Label` shows `You win!`.

The tests treat the door as blocking when `Door.activeInHierarchy &&
Door.GetComponent<Collider2D>().enabled`.

## The four versions

All scenes live in `Assets/Scenes/Demos/CoinDoor/`, and graphs in
`Assets/Scenes/Demos/CoinDoor/Graphs/`.

| Scene | Logic lives in | Uses |
|---|---|---|
| `CoinDoor0_Base.unity` | nothing (starting point for every guide) | `TopDownMover` |
| `CoinDoor1_CSharp.unity` | `CoinCollector.cs` on Player | `CoinCollector` |
| `CoinDoor2_ScriptGraph.unity` | `Graphs/CoinCollectorGraph.asset` on Player (Script Machine with Source `Graph` in the Inspector; in code `machine.nest.source = GraphSource.Macro; machine.nest.macro = asset;`) | Variables on Player: `coins` (int 0), `goal` (int 3), `label` (TMP_Text → Label), `door` (GameObject → Door) |
| `CoinDoor3_Hybrid.unity` | `Graphs/CoinRules.asset` on Player (Script Machine, same source setup) | blocks `Counter`, `Door`, `Message`; Variables on Player: `counter`, `door`, `message` |
| `CoinDoor4_UnityEvents.unity` | Inspector wiring only | blocks `TouchEvent`, `Counter`, `Door`, `Message` |

The logic of each version:

- **V1 C#** `CoinCollector.OnTriggerEnter2D(Collider2D other)` does this:
  `if (other.tag == "Coin")` → `Destroy(other.gameObject)`,
  `coins = coins + 1`, `label.text = "Coins: " + coins + " / " + goal`,
  `if (coins >= goal) door.SetActive(false)`. Then
  `if (other.tag == "Exit")` → `label.text = "You win!"`. Public fields: `label`,
  `door`, `goal` (3), and `coins` ("watch it change while the game is playing").
- **V2 Script Graph** and **V3 Hybrid**: the exact unit lists are in
  "Graph units" below.
- **V4 UnityEvents**: each coin's `TouchEvent` (Tag `Player`) runs
  On Touched → `Counter.AddOne` and `GameObject.SetActive(false)` on the coin
  itself. `Counter` On Goal Reached → `Door.Open`. The Exit's `TouchEvent`
  runs On Touched → `Message.Show` with the static string `You win!`.

### Graph units (exact)

Each row is one unit in the graph asset. A constant goes in the unit's
inline port default when the port can hold one: a port typed `string`, `bool`,
a number or a Unity object. `GenericSum` ("Add") inputs are typed `object` and
cannot hold a default (`ValueInput.cs:56`); an unconnected one throws at
runtime. Their constants are therefore `Literal` units
(`new Literal(typeof(int), 1)`, `new Literal(typeof(string), "Coins: ")`). A
student building the graph by hand has to do the same.

Port keys come from the package source:

- `OnTriggerEnter2D`: `trigger`, `collider`.
- `If`: `enter`, `condition`, `ifTrue`, `ifFalse`.
- `GetVariable`: `value`. `SetVariable`: `assign`, `input`, `assigned`, `output`.
- `GenericSum`: inputs `0`, `1`, … (set by `inputCount`), output `sum`.
- `GreaterOrEqual`: `a`, `b`, `comparison`. `Literal`: `output`.
- `GetMember`: `target`, `value`. `SetMember`: `assign`, `target`, `input`, `assigned`.
- `InvokeMember`: `enter`, `exit`, `target`, `result`, and each parameter as
  `%<parameter name>` (`%tag`, `%obj`, `%value`, `%text`).

Variable units use `kind = VariableKind.Object` with the variable name as the
inline default of `name`, and an empty `object` port, so they read the Player's
own Variables. Create the asset with
`ScriptableObject.CreateInstance<ScriptGraphAsset>()`, not
`ScriptGraphAsset.DefaultGraph()`, so the graph has no
`GraphInput`/`GraphOutput` units.

**V2 `CoinCollectorGraph`: 22 units**

| # | Unit (class) | Setup | Wired from |
|---|---|---|---|
| 1 | `OnTriggerEnter2D` | | |
| 2 | `InvokeMember` `Component.CompareTag(string)` | `%tag` = `Coin` | target ← 1.collider |
| 3 | `If` | | enter ← 1.trigger; condition ← 2.result |
| 4 | `GetMember` `Component.gameObject` | | target ← 1.collider |
| 5 | `InvokeMember` `UnityEngine.Object.Destroy(Object)` | | enter ← 3.ifTrue; %obj ← 4.value |
| 6 | `GetVariable` | `coins` | |
| 7 | `Literal` int | `1` | |
| 8 | `GenericSum`, 2 inputs | | 0 ← 6.value; 1 ← 7.output |
| 9 | `SetVariable` | `coins` | assign ← 5.exit; input ← 8.sum |
| 10 | `GetVariable` | `goal` | |
| 11 | `Literal` string | `Coins: ` | |
| 12 | `Literal` string | ` / ` | |
| 13 | `GenericSum`, 4 inputs | | 0 ← 11.output; 1 ← 9.output; 2 ← 12.output; 3 ← 10.value |
| 14 | `GetVariable` | `label` | |
| 15 | `SetMember` `TMP_Text.text` | | assign ← 9.assigned; target ← 14.value; input ← 13.sum |
| 16 | `GreaterOrEqual` | | a ← 9.output; b ← 10.value |
| 17 | `If` | | enter ← 15.assigned; condition ← 16.comparison |
| 18 | `GetVariable` | `door` | |
| 19 | `InvokeMember` `GameObject.SetActive(bool)` | `%value` = `false` | enter ← 17.ifTrue; target ← 18.value |
| 20 | `InvokeMember` `Component.CompareTag(string)` | `%tag` = `Exit` | target ← 1.collider |
| 21 | `If` | | enter ← 3.ifFalse; condition ← 20.result |
| 22 | `SetMember` `TMP_Text.text` | input = `You win!` | assign ← 21.ifTrue; target ← 14.value |

Unit 13 builds the label text with "Add": the package's addition handler
concatenates as soon as either operand is a string
(`AdditionHandler.cs:142-144`). The Exit check hangs off the coin check's
`ifFalse`, which works as an "else if", because a control output connects to
only one input.

**V3 `CoinRules`: 17 units**

| # | Unit (class) | Setup | Wired from |
|---|---|---|---|
| 1–5 | same as V2 units 1–5 | | |
| 6 | `GetVariable` | `counter` | |
| 7 | `InvokeMember` `Counter.AddOne()` | | enter ← 5.exit; target ← 6.value |
| 8 | `GetMember` `Counter.count` | | target ← 6.value |
| 9 | `GetMember` `Counter.goal` | | target ← 6.value |
| 10 | `GreaterOrEqual` | | a ← 8.value; b ← 9.value |
| 11 | `If` | | enter ← 7.exit; condition ← 10.comparison |
| 12 | `GetVariable` | `door` | |
| 13 | `InvokeMember` `Door.Open()` | | enter ← 11.ifTrue; target ← 12.value |
| 14 | `InvokeMember` `Component.CompareTag(string)` | `%tag` = `Exit` | target ← 1.collider |
| 15 | `If` | | enter ← 3.ifFalse; condition ← 14.result |
| 16 | `GetVariable` | `message` | |
| 17 | `InvokeMember` `Message.Show(string)` | `%text` = `You win!` | enter ← 15.ifTrue; target ← 16.value |

The graphs use `CompareTag`, which is the node students find under that name. It
is safe here because S4 creates the `Coin` and `Exit` tags. V1 keeps Portal's
`other.tag == "Coin"`.

**The node count** is the number of entries in the graph's serialized
`elements` array whose `$type` does not contain `Connection`. It must equal the
count in the heading above (22 and 17).

### The blocks (`Assets/Scripts/CoinDoor/`)

| Script | Public API | Job |
|---|---|---|
| `CoinCollector.cs` | fields above | V1 only: the whole mechanic in one script, written the way a student would type it |
| `Counter.cs` | `int count`, `int goal = 3`, `string prefix = "Coins: "`, `TMP_Text label`, `UnityEvent onGoalReached`, `void AddOne()` | Counts up, shows `prefix + count + " / " + goal` on `label`, and fires `onGoalReached` once, when `count` first equals `goal` |
| `Door.cs` | `Sprite openSprite`, `void Open()` | Disables its Collider2D and swaps the sprite to `openSprite` |
| `Message.cs` | `void Show(string text)` | Sets the TMP_Text on its own GameObject |
| `TouchEvent.cs` | `string targetTag = "Player"`, `UnityEvent onTouched` | Runs `onTouched` when an object with `targetTag` enters its trigger |

Every block follows `unity-classroom-blocks`: a header with the version
`1.0.0`, numbered setup steps and a `Works with:` line; a `[Tooltip]` on every
public field; it adds or warns about any missing component; and no static
fields. `CoinCollector` is the exception to the add-or-warn rule: it is the
script a student types, so it keeps to classroom vocabulary. It still has a
header and a tooltip on each field. In V3 and V4, `Counter` sits on a `CoinCounter` object with `label` →
`Label`, and `Message` sits on `Label`.

## Steps

### S1. Preconditions (halt on any failure, one message listing every fix)

Run all of these, then halt if any fails:

- `ps aux | grep '[U]nity.app/Contents/MacOS/Unity'` prints nothing for this
  project. Batch mode fails on the project lock while the editor is open.
- `git branch --show-current` prints `claude/scripting-styles-demo`, and
  `git status --short` prints only `?? Assets/_Recovery/`.
- `/Applications/Unity/Hub/Editor/6000.3.23f1/Unity.app` exists.
- `grep '"com.unity.visualscripting"' Packages/manifest.json` prints `1.9.12`.

Done when: every check passes, or the halt message is sent.

### S2. TextMesh Pro essentials

Import `Library/PackageCache/com.unity.ugui@27635d171b1a/Package Resources/TMP Essential Resources.unitypackage`
in batch mode, using either `-importPackage` or `AssetDatabase.ImportPackage(path, false)`
from a one-off method (builder's call; the one-off method is not committed).

Done when: `test -f "Assets/TextMesh Pro/Resources/TMP Settings.asset"` and
`test -f "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset"`
both pass. Commit 1.

### S3. C# scripts

Write the five scripts in `Assets/Scripts/CoinDoor/`. `CoinCollector.cs` uses
only the classroom vocabulary, because it is the script a student types:
fields, `if`, `+`, `Destroy`, `SetActive`, and `.text`.

Done when: the compile gate (G1) passes, and the block check (G2) passes.
Commit 2.

### S4. Tests, base scene and the Script Graph version (risk first)

Graphs built from code are the riskiest step, so they are proven before
anything depends on them.

1. Write `Assets/Editor/Tests/CoinDoor/CoinDoor.Tests.asmdef` and
   `CoinDoorTests.cs` (the 7 tests in G4). The asmdef references
   `UnityEngine.TestRunner`, `UnityEditor.TestRunner`, `Unity.TextMeshPro`,
   `Unity.VisualScripting.Core` and `Unity.VisualScripting.Flow`, plus
   `nunit.framework.dll` (shape in `unity-editor-automation`
   `references/editor-build-scripts.md`). Tests reach the game only through
   Unity types (GameObject, Rigidbody2D, Collider2D, TMP_Text,
   ScriptGraphAsset), since a test assembly cannot reference `Assembly-CSharp`.
   Run G4 before building anything: it is **red**, `passed="0" failed="7"`.
2. Write `Assets/Editor/CoinDoorDemoBuilder.cs`: a `public static class` with
   `[MenuItem("Coin Door/Build Demo")] public static void Run()`, idempotent,
   one log line per thing (`CoinDoorDemoBuilder: made|skipped|missing <thing>`).
   For this step it makes: tag `Coin`, tag `Exit`, `CoinDoor0_Base.unity`,
   `CoinCollectorGraph.asset`, and `CoinDoor2_ScriptGraph.unity` (a copy of the
   base plus its logic). The graph is built with the Visual Scripting API
   exactly as the "Graph units" table says, with Object variables declared
   on the Player's `Variables` component. Nodes are placed left to right and are
   readable when opened. Inputs first: a missing sprite or TMP asset logs `missing <path>`
   and exits 1 in batch mode.
3. Run the **reset recipe**, then G3, then G4. Expected: `made` 5, then
   `passed="3" failed="4"` (the base scene test, the V2 playthrough and the V2
   graph-shape test pass).

**Reset recipe.** The builder skips anything that already exists, so a fix to
the builder only reaches the assets after the old ones are gone. Run this
before every build-and-test cycle in S4 and before the done-line check:
`rm -rf Assets/Scenes/Demos/CoinDoor Assets/Scenes/Demos/CoinDoor.meta && git restore --source=main --worktree -- ProjectSettings/TagManager.asset`.
(`git restore --worktree` leaves the index alone; `git checkout main -- <path>` would
stage main's tag-less TagManager and a later commit would ship it.)
Every G3 count in this plan starts from that clean state, except the S5 runs,
which run on top of S4's output on purpose.

**Files Visual Scripting writes for itself** (for example
`ProjectSettings/VisualScriptingSettings.asset`, or anything under
`Assets/Unity.VisualScripting.Generated/` that `.gitignore` doesn't already
cover) are committed in commit 3 and listed by name in the PR body. That keeps
G3 run 3's "status adds nothing" true.

**Halt rule:** stop after three build-and-test cycles if the V2 playthrough is
still red. Report what the graph does at runtime and the error. Eric then
decides whether he builds the graphs by hand from the guides instead.

Done when: G4 prints `passed="3" failed="4"`, and the 3 that pass are the ones
named above. Commit 3.

### S5. C#, Hybrid and UnityEvents versions

Extend `CoinDoorDemoBuilder` to make `CoinDoor1_CSharp.unity`,
`CoinRules.asset`, `CoinDoor3_Hybrid.unity` and `CoinDoor4_UnityEvents.unity`.
UnityEvent wiring uses `UnityEventTools.AddPersistentListener`, and
`AddStringPersistentListener` for `You win!`. The V4 coin's `SetActive(false)`
is a persistent bool listener with `false`.

**Partial reset** for a builder fix during S5:
`rm -f Assets/Scenes/Demos/CoinDoor/CoinDoor{1_CSharp,3_Hybrid,4_UnityEvents}.unity{,.meta} Assets/Scenes/Demos/CoinDoor/Graphs/CoinRules.asset{,.meta}`.
The next run is then "run 2" again.

Done when (no full reset before these runs): G3 run 2 prints `made` 4 and `skipped` 5; G3 run 3 prints `made` 0
and `skipped` 9, and `git status --short` adds nothing; G4 prints
`passed="7" failed="0"`; G5 passes. Commit 4.

### S6. Hand-build guides and comparison (`Docs/CoinDoor/`)

Write `1_CSharp.md`, `2_ScriptGraph.md`, `3_Hybrid.md` and `4_UnityEvents.md`.
Each one starts from "Open `CoinDoor0_Base`" and ends with the scene matching
its built version. They are written in the Portal header voice: one action per
numbered step, exact menu paths, exact field names and values.

- Mark every string the student types as ``Type: `...` ``. That covers node
  search terms, variable names, tags and Inspector strings. A value picked from
  a dropdown is marked ``Pick: `...` `` and not counted. A node's search term is
  its full title as the node search shows it (for example
  `On Trigger Enter 2D`): that is the upper bound, like C# without autocomplete.
- V1's guide shows the full `CoinCollector.cs` in a fenced code block, with no
  `Type:` marker on it, so it is never counted twice.
- `Counter`, `Door`, `Message` and `TouchEvent` are teacher-provided in V3 and
  V4. The guides say "download", and their source counts as 0 typed. The
  comparison lists them in their own column.
- Take every menu path and component menu from source: `[AddComponentMenu]` and
  `[MenuItem]` strings in the package or Unity, e.g.
  `Visual Scripting/Script Machine` and `Visual Scripting/Variables`. Take node
  titles from the package's `[UnitTitle]` and member naming. Mark anything the
  builder could not trace to source with `(check this name in Unity)`.
- The Hybrid guide includes regenerating the node library so `Counter`, `Door`
  and `Message` appear in the search, using the exact menu found in source.

Write `Docs/CoinDoor/count_demo.py`. It prints six lines, in this order:

- four lines of `<guide file>: <n> characters typed`. `n` is the sum of the
  non-whitespace characters in every ``Type: `...` `` string in that guide. For
  `1_CSharp.md` it adds the non-whitespace characters of `CoinCollector.cs`,
  after dropping: lines that are blank or only `{`/`}`; `using` lines; the
  `public class` line; `[Tooltip(...)]` lines; comment lines (`//` lines and
  everything inside `/* */`); and any trailing `// ...` comment on a code line.
  Those are the lines Unity's new-script template already holds, or lines a
  student would skip.
- two lines of `<graph asset name>: <n> nodes`, counted by the node-count rule
  under "Graph units", from the asset's serialized JSON. Expected:
  `CoinCollectorGraph: 22 nodes` and `CoinRules: 17 nodes`.

Autocomplete is ignored, so the typing numbers are upper bounds, and
`COMPARISON.md` says so.

Write `Docs/CoinDoor/COMPARISON.md`: one table with a row per version and these
columns: things the student makes, teacher-provided scripts, steps in the
guide, characters typed (from `count_demo.py`), graph nodes (from
`count_demo.py`), where the "3 coins?" condition
lives, and what the student can see versus what is hidden in a block. Under the
table, add one short paragraph per version: where a beginner is likely to get
stuck, in plain words.

Done when: `python3 Docs/CoinDoor/count_demo.py` prints 6 lines, and the two
node lines read 22 and 17; every number in `COMPARISON.md` matches that output; and the step
counts equal `grep -c '^[0-9]*\. ' <guide>`. Commit 5.

### S7. Push and PR

Push the branch and open a PR against `main`, titled
`feat(demos): Coin Door demo, one mechanic scripted four ways`. The body holds:
the scene table; the gate results with counts; the Decisions list (anything the
builder chose against this plan's wording, with the reason); the Later list
(deferred findings); any files Visual Scripting generated itself; and the done
line. Leave it unmerged: Eric plays it first.

**Halt:** stop after the PR is open. Do not merge, and do not touch other
branches.

## Gates

`U=/Applications/Unity/Hub/Editor/6000.3.23f1/Unity.app/Contents/MacOS/Unity`,
run from the repo root. Run long gates in the background (they take minutes).

- **G1 compile:** `$U -batchmode -nographics -quit -projectPath . -logFile /tmp/coindoor-compile.log`
  must exit 0, and `grep -c 'error CS' /tmp/coindoor-compile.log` must print `0`.
- **G2 blocks:** for each file in `Assets/Scripts/CoinDoor/`,
  `grep -c '\[Tooltip' <file>` and
  `grep -cE '^\s*public [A-Za-z0-9_<>.]+ [A-Za-z0-9_]+\s*(=.*)?;\s*$' <file>`
  both print the expected count from the blocks table (each `[Tooltip]` sits on
  its own line above its field, so the field regex sees the field line): `CoinCollector` 4,
  `Counter` 5, `Door` 1, `Message` 0, `TouchEvent` 2. Also
  `grep -cE '^\s*(public |private |protected )?static ' Assets/Scripts/CoinDoor/*.cs`
  prints 0 for every file (a declaration check, so a header comment saying
  "static" does not trip it).
- **G3 build:** `$U -batchmode -nographics -quit -projectPath . -executeMethod CoinDoorDemoBuilder.Run -logFile /tmp/coindoor-build.log`
  exits 0. Count each verb with `grep -c '^CoinDoorDemoBuilder: made ' /tmp/coindoor-build.log`
  (and the same for `skipped `). Afterwards
  `git status --short ProjectSettings Packages` may show only
  `ProjectSettings/TagManager.asset`, plus any file Visual Scripting writes for
  itself (listed in the PR). Delete a stray `ProjectSettings/SceneTemplateSettings.json`.
- **G4 tests:** `$U -batchmode -nographics -projectPath . -runTests -testPlatform EditMode -assemblyNames CoinDoor.Tests -testResults /tmp/coindoor-tests.xml -logFile /tmp/coindoor-tests.log`
  (no `-quit`). Read the counts with
  `grep -o '<test-run [^>]*' /tmp/coindoor-tests.xml | grep -o ' \(total\|passed\|failed\)="[0-9]*"'`.
  The 7 tests:
  - `Playthrough` ×4:
    `[UnityTest] public IEnumerator Playthrough([ValueSource(nameof(VersionScenes))] string scene)`.
    The Test Framework does not support `[TestCase]` on a `[UnityTest]`. Open the
    scene, then `yield return new EnterPlayMode()`. At the start, Label reads
    `Coins: 0 / 3` and the door blocks. For i = 1..3, teleport `Player` with
    `Rigidbody2D.position` onto `Coin<i>`, then **wait for physics**. Then
    `GameObject.Find("Coin<i>") == null` (true whether the coin was destroyed or
    deactivated), Label reads `Coins: <i> / 3`, and the door blocks only while
    i < 3. Teleport onto `Exit`, wait for physics, and Label reads `You win!`.
    Finish with `yield return new ExitPlayMode()`.
  - **Wait for physics** (one helper used everywhere). In an EditMode
    `[UnityTest]`, yielding `WaitForFixedUpdate` is a single editor tick, not a
    physics step. Instead, record `Time.fixedTime`, then `yield return null`
    until `Time.fixedTime` has advanced by at least `2 * Time.fixedDeltaTime`,
    then one more `yield return null`. Give up after 5 seconds of
    `Time.realtimeSinceStartupAsDouble` and fail with `physics did not step`.
  - `BaseSceneHasNoRules` ×1 (`[UnityTest]`): the same teleports and waits in
    `CoinDoor0_Base`. All 3 coins are still found by `GameObject.Find`, the Label still reads `Coins: 0 / 3`, and the door
    still blocks.
  - `GraphShape` ×2 (`[Test]` with one `[TestCase(path, units)]` per graph:
    `CoinCollectorGraph` 22, `CoinRules` 17). Load the `ScriptGraphAsset` with
    `AssetDatabase`, then check that `graph.units.Count` equals `units` and
    that no pair of units has |Δx| < 240 and |Δy| < 120.
- **G5 untouched:** `git diff --stat main -- Assets/Scripts/Portal Assets/Scenes/Demos/*.unity Assets/Scenes/Demos/Dungeon Assets/Scenes/Demos/Prefabs Packages`
  prints nothing.

## Blast radius and do-not-touch

The work stays inside: `Assets/Scripts/CoinDoor/`,
`Assets/Editor/CoinDoorDemoBuilder.cs`, `Assets/Editor/Tests/CoinDoor/`,
`Assets/Scenes/Demos/CoinDoor/`, `Assets/TextMesh Pro/` (the import),
`ProjectSettings/TagManager.asset` (two tags), `Docs/CoinDoor/`, and any file
Visual Scripting writes for itself (`ProjectSettings/VisualScriptingSettings.asset`,
and files under `Assets/Unity.VisualScripting.Generated/` that are not
gitignored). Each new folder is committed with its `.meta`.

The Classroom Tools linter leaves anything under a folder named `Editor` alone,
and sends `.cs` files that use `UnityEditor` to `Assets/Editor`. That is why the
tests and the builder live under `Assets/Editor/`: anywhere else, the linter's
fix would move them out of their asmdef.

Do not touch:

- `Assets/Scripts/Portal/` stays byte-identical (G5). These are scratch copies
  whose fixes are tracked for porting to curriculum-2026, so an edit here would
  silently fork them. If a block needs Portal behaviour, copy it into
  `CoinDoor/`.
- The existing demo scenes and prefabs stay byte-identical (G5). Eric has played
  and approved them; a re-save changes their YAML.
- `Assets/_Recovery/` stays untracked. It is Unity's crash backup, not this
  work's, so `git add` only named paths, never `-A` or `.`.
- `Packages/manifest.json` stays unchanged. Visual Scripting and uGUI are
  already installed.

## Out-of-scope findings

- Deferred to later → a line under **Later** in the PR body.
- Deliberately not fixing → a line under **Decisions** in the PR body, with the
  reason.
- Noise → nothing.

## Commits

Use Conventional Commits, with no Co-Authored-By line:

1. `chore(tmp): import TextMesh Pro essential resources`
2. `feat(demos): Coin Door blocks and the C# version script`
3. `feat(demos): Coin Door base scene, Script Graph version and tests`
4. `feat(demos): Coin Door C#, Hybrid and UnityEvents versions`
5. `docs(demos): Coin Door hand-build guides and comparison`

## Files touched

| File | Change |
|---|---|
| `Assets/TextMesh Pro/**` | new, TMP Essentials import |
| `Assets/Scripts/CoinDoor/{CoinCollector,Counter,Door,Message,TouchEvent}.cs` | new |
| `Assets/Editor/CoinDoorDemoBuilder.cs` | new build script |
| `Assets/Editor/Tests/CoinDoor/{CoinDoor.Tests.asmdef,CoinDoorTests.cs}` | new, 7 tests |
| `Assets/Scenes/Demos/CoinDoor/CoinDoor{0_Base,1_CSharp,2_ScriptGraph,3_Hybrid,4_UnityEvents}.unity` | new, made by the builder |
| `Assets/Scenes/Demos/CoinDoor/Graphs/{CoinCollectorGraph,CoinRules}.asset` | new, made by the builder |
| `ProjectSettings/TagManager.asset` | adds tags `Coin` and `Exit` |
| `ProjectSettings/VisualScriptingSettings.asset`, non-ignored `Assets/Unity.VisualScripting.Generated/**` | new if Visual Scripting creates them; commit 3; named in the PR |
| `Docs/CoinDoor/{1_CSharp,2_ScriptGraph,3_Hybrid,4_UnityEvents,COMPARISON}.md`, `count_demo.py` | new |

## Verification

1. G1 exit 0, with `0` lines of `error CS`.
2. G3: from the reset state `made` 5 (S4); then, without a reset, `made` 4 and
   then `made` 0 (S5). The third run leaves `git status --short` unchanged.
3. G4 red at the start (`passed="0" failed="7"`), then `3/4` after S4, then
   `passed="7" failed="0"`.
4. G2 tooltip counts match and the static counts are 0; G5 is empty.
5. `python3 Docs/CoinDoor/count_demo.py` prints 6 lines, the node lines read
   22 and 17, and every line matches `COMPARISON.md`.
6. `git ls-files Assets/_Recovery` prints nothing.
7. After the done-line check (reset, then rebuild),
   `git restore --source=HEAD --staged --worktree -- Assets/Scenes/Demos/CoinDoor Assets/Scenes/Demos/CoinDoor.meta ProjectSettings/TagManager.asset`
   puts the committed files back, and `git status --short` prints only
   `?? Assets/_Recovery/`. A rebuilt scene can differ from the
   committed one in its object IDs only, so the rebuilt files are never
   committed.

## Appendix: why this shape

- One base scene plus four copies keeps the art and layout identical, so a
  side-by-side shows only the scripting difference.
- `BaseSceneHasNoRules` proves the logic lives in each version's layer, not in
  the base.
- The hand-build guides are the real comparison: counting typed characters
  answers Eric's actual question (typing load), and following the Hybrid guide
  by hand is how he sees the experience first hand.
- V3 keeps the condition (`count >= goal`) in the graph on purpose; moving it
  into `Counter` would leave nothing for the student to think through. V4 hides
  it inside `Counter.onGoalReached`, and that trade-off is what the comparison
  shows.

## Pins

All run on 2026-12-06 in `~/dev/unity/Ogden_Unity_Scratch`.

| Pin | Used in | Source command | Output |
|---|---|---|---|
| Unity version | S1, Gates | `head -1 ProjectSettings/ProjectVersion.txt` | `m_EditorVersion: 6000.3.23f1` |
| Editor installed | S1 | `ls /Applications/Unity/Hub/Editor/` | `6000.3.23f1  6000.3.25f1` |
| VS package | S1 | `grep -o '"com.unity.visualscripting"[^,]*' Packages/manifest.json` | `"com.unity.visualscripting": "1.9.12"` |
| VS runtime types exist | S4 | `grep -rlE 'class (OnTriggerEnter2D\|ScriptGraphAsset\|ScriptMachine\|InvokeMember\|GetMember\|SetMember\|If\|Literal\|GreaterOrEqual)' Library/PackageCache/com.unity.visualscripting@4edfcc09512f/Runtime` | one file each, e.g. `.../Framework/Events/Physics2D/OnTriggerEnter2D.cs` |
| Component menus | S6 | `grep -rn AddComponentMenu .../ScriptMachine.cs .../Variables.cs` | `ScriptMachine.cs:6 "Visual Scripting/Script Machine"`, `Variables.cs:39 "Visual Scripting/Variables"` |
| asmdef names | S4 | `find` + `grep '"name"'` over VS and ugui asmdefs | `Unity.VisualScripting.Core`, `Unity.VisualScripting.Flow`, `Unity.TextMeshPro` |
| TMP package path | S2 | `ls "Library/PackageCache/com.unity.ugui@27635d171b1a/Package Resources"` | `TMP Essential Resources.unitypackage` |
| TMP files after import | S2 | `tar -xzf` the unitypackage, read `*/pathname` | includes `Assets/TextMesh Pro/Resources/TMP Settings.asset`, `.../Fonts & Materials/LiberationSans SDF.asset` |
| TMP not yet imported | S2 | `ls -d "Assets/TextMesh Pro"` | `No such file or directory` |
| No VS generated folder yet | G3 | `ls Assets \| grep -i visual` | (empty) |
| Tags before | S4 | `grep -A3 'tags:' ProjectSettings/TagManager.asset` | `- Hazard`, `- Enemy` |
| Domain reload off | S4 tests | `grep -n EnterPlayMode ProjectSettings/EditorSettings.asset` | `m_EnterPlayModeOptionsEnabled: 1`, `m_EnterPlayModeOptions: 1` |
| Input handling | tests | `grep activeInputHandler ProjectSettings/ProjectSettings.asset` | `activeInputHandler: 2` |
| `TopDownMover` idles without a keyboard | G4 teleports | `sed -n '38,60p' Assets/Scripts/Portal/TopDownMover.cs` | `Update` returns when `Keyboard.current == null`; `FixedUpdate` sets `body.linearVelocity = moveInput * moveSpeed` |
| Sprites | mechanic table | `grep -E 'spriteMode\|spritePixelsToUnits'` on each `.png.meta` | `coin_gold`, `door_closed`, `door_open`, `flag_green_a`, `character_green_front`: `spriteMode: 2`, `64` |
| Square sprite | Walls | `ls Assets/Scenes/Demos/Art/Square.png` | exists |
| Linter skips `Editor` folders | Blast radius | `grep -n 'SpecialFolders\|IsEditorScript' Assets/Editor/ClassroomTools/ProjectLinter.cs` | `:52` SpecialFolders includes `Editor`; `:105` skips them; `:124-127` UnityEditor `.cs` → `Assets/Editor` |
| MCP VS node list lacks 2D triggers | Decisions | `sed -n '104,122p' Assets/Plugins/UMP/Editor/Commands/VisualScriptCommands.cs` | 16 entries, `OnTriggerEnter` only (3D) |
| Branch start | S1 | `git rev-parse --short HEAD; git status --short` | `ff267be`; `?? Assets/_Recovery/` |
| Editor closed at plan time | S1 | `ps aux \| grep '[U]nity.app/Contents/MacOS/Unity'` | (empty) |
| G3 counts | S4, S5 | arithmetic | S4: 2 tags + base + 1 graph + 1 scene = 5; S5: 3 scenes + 1 graph = 4; total 9 |
| G4 counts | S4, S5 | arithmetic | 4 playthrough + 1 base + 2 graph-shape = 7; after S4: base + V2 playthrough + V2 graph-shape = 3 pass, 4 fail |
| `[TestCase]` unsupported on `[UnityTest]` | G4 | reviewer round 1: `grep -n 'class UnityTestAttribute' Library/PackageCache/com.unity.test-framework@bd7f943e9647/UnityEngine.TestRunner/NUnitExtensions/Attributes/UnityTestAttribute.cs` | `62: public class UnityTestAttribute : CombiningStrategyAttribute` |
| EditMode yields only special-case `IEditModeTestYieldInstruction`/`AsyncOperation` | G4 wait | reviewer round 1: `sed -n 100,160p .../UnityEditor.TestRunner/TestRunner/EditorEnumeratorTestWorkItem.cs` | other yields are one tick |
| `GraphSource.Macro` is the Inspector's "Graph" | versions table | reviewer round 1: `grep -n InspectorName .../VisualScripting.Core/Graphs/GraphSource.cs` | `9: [InspectorName("Graph")]` on `Macro` |
| VS unit classes and port keys | Graph units | `grep -rln 'class GetVariable\b\|class SetVariable\b\|class GenericSum\|class Sequence\b' Runtime`; `grep -n 'public ValueOutput\|public ValueInput\|public ControlOutput\|public ControlInput\|public VariableKind' Variables/*.cs Control/If.cs Logic/BinaryComparisonUnit.cs Math/Sum.cs` | `GetVariable.value`; `SetVariable.assign/input/assigned/output`; `UnifiedVariableUnit.kind/name/object`; `If.enter/condition/ifTrue/ifFalse`; `a`/`b`; `Sum.sum`; `GenericSum` `[UnitTitle("Add")]` |
| Add concatenates strings | Graph units V2 #13 | `grep -n string <AdditionHandler.cs>` | `142: if (leftOperand is string \|\| rightOperand is string)` / `144: return string.Concat(leftOperand, rightOperand);` |
| Multi-input max | V2 #13 | `grep -n inputCount Runtime/VisualScripting.Flow/MultiInputUnit.cs` | `_inputCount = 2`; clamped to `minInputCount..10` |
| Trigger output port | Graph units | `grep -rn 'ValueOutput collider' Events/Physics2D/*.cs` | `TriggerEvent2DUnit.cs:13: public ValueOutput collider` |
| `GenericSum` inputs can't hold defaults | Graph units | reviewer round 2: `grep -n 'if (!SupportsDefaultValue(type))' Runtime/VisualScripting.Flow/Ports/ValueInput.cs`; `class GenericSum : Sum<object>` | `56`; object ports take no inline default |
| Port keys `result`/`value`/`output`/`comparison`/`input` | Graph units | `grep -n 'ValueOutput(' GetMember.cs Literal.cs BinaryComparisonUnit.cs InvokeMember.cs`; `grep -n outputKey BinaryComparisonUnit.cs`; reviewer round 2 `SetMember.cs:78` | `value`, `output`, `comparison` (`:30`), `result` (`:118`), SetMember `input` |
| Node counts | Graph units, S6, G4 | arithmetic over the unit tables | V2 22 rows (19 action/value units + 3 `Literal`); V3 rows 1–5 + 6–17 = 17 |
| VS settings file location | Blast radius | reviewer round 1: `grep -ni 'VisualScriptingSettings.asset' .../Editor/VisualScripting.Core/Utilities/PluginPaths.cs` | `:64`, under ProjectSettings; not present yet |

Done when: after the reset recipe, G3 prints `made` 9 and G4 prints `passed="7" failed="0"`   Eric verifies: play each CoinDoor scene (3 coins open the door, the flag shows You win!), open both graphs and check they read cleanly, and build the Hybrid version by hand from `Docs/CoinDoor/3_Hybrid.md`
