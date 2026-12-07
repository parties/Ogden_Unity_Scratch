---
status: open
kind: plan
open:
  - "S1 preconditions"
  - "S2 TextMesh Pro essentials"
  - "S3 C# scripts (blocks + C# version)"
  - "S4 tests, base scene, Script Graph version (risk first)"
  - "S5 C#, Hybrid and UnityEvents versions"
  - "S6 hand-build guides and comparison"
  - "S7 commit, push, PR"
  - "Eric verifies: play each CoinDoor scene, read both graphs, build the Hybrid version by hand from its guide"
landed: []
---

# Coin Door: one mechanic, scripted four ways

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
| `CoinDoor2_ScriptGraph.unity` | `Graphs/CoinCollectorGraph.asset` on Player (Script Machine, source Graph) | Variables on Player: `coins` (int 0), `goal` (int 3), `label` (TMP_Text → Label), `door` (GameObject → Door) |
| `CoinDoor3_Hybrid.unity` | `Graphs/CoinRules.asset` on Player | blocks `Counter`, `Door`, `Message`; Variables on Player: `counter`, `door`, `message` |
| `CoinDoor4_UnityEvents.unity` | Inspector wiring only | blocks `TouchEvent`, `Counter`, `Door`, `Message` |

The logic of each version:

- **V1 C#** `CoinCollector.OnTriggerEnter2D(Collider2D other)` does this:
  `if (other.tag == "Coin")` → `Destroy(other.gameObject)`,
  `coins = coins + 1`, `label.text = "Coins: " + coins + " / " + goal`,
  `if (coins >= goal) door.SetActive(false)`. Then
  `if (other.tag == "Exit")` → `label.text = "You win!"`. Public fields: `label`,
  `door`, `goal` (3), and `coins` ("watch it change while the game is playing").
- **V2 Script Graph**: the same steps, node for node: On Trigger Enter 2D, the
  tag check, If, Destroy, Set Variable `coins` + 1, building the label string,
  Set Text, the `>=` compare, If, Set Active false, and the Exit branch.
- **V3 Hybrid** `CoinRules`: On Trigger Enter 2D → the tag is `Coin` → If →
  Destroy the coin → `Counter.AddOne()` → `Counter.count >= Counter.goal` → If →
  `Door.Open()`. Exit branch: the tag is `Exit` → If → `Message.Show("You win!")`.
  The condition stays in the graph; the blocks do the work. Compare against
  `Counter.goal`, not a typed literal 3.
- **V4 UnityEvents**: each coin's `TouchEvent` (Tag `Player`) runs
  On Touched → `Counter.AddOne` and `GameObject.SetActive(false)` on the coin
  itself. `Counter` On Goal Reached → `Door.Open`. The Exit's `TouchEvent`
  runs On Touched → `Message.Show` with the static string `You win!`.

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
fields. In V3 and V4, `Counter` sits on a `CoinCounter` object with `label` →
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
   (`ScriptGraphAsset`, `FlowGraph.units`, `OnTriggerEnter2D`, `InvokeMember`,
   `GetMember`, `SetMember`, `If`, `GreaterOrEqual`, Object variables via the
   `Variables` component), and nodes are placed left to right, readable when
   opened. Inputs first: a missing sprite or TMP asset logs `missing <path>`
   and exits 1 in batch mode.
3. Run G3, then G4. Expected: `made` 5, then `passed="3" failed="4"` (the base
   scene test, the V2 playthrough and the V2 layout test pass).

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

Done when: G3 run 2 prints `made` 4 and `skipped` 5; G3 run 3 prints `made` 0
and `skipped` 9, and `git status --short` adds nothing; G4 prints
`passed="7" failed="0"`; G5 passes. Commit 4.

### S6. Hand-build guides and comparison (`Docs/CoinDoor/`)

Write `1_CSharp.md`, `2_ScriptGraph.md`, `3_Hybrid.md` and `4_UnityEvents.md`.
Each one starts from "Open `CoinDoor0_Base`" and ends with the scene matching
its built version. They are written in the Portal header voice: one action per
numbered step, exact menu paths, exact field names and values.

- Mark every string the student types as ``Type: `...` `` (search terms in the
  graph's node search, variable names, tags, Inspector strings). V1's guide
  shows the full `CoinCollector.cs` for the student to type.
- Take every menu path and component menu from source: `[AddComponentMenu]` and
  `[MenuItem]` strings in the package or Unity, e.g.
  `Visual Scripting/Script Machine` and `Visual Scripting/Variables`. Take node
  titles from the package's `[UnitTitle]` and member naming. Mark anything the
  builder could not trace to source with `(check this name in Unity)`.
- The Hybrid guide includes regenerating the node library so `Counter`, `Door`
  and `Message` appear in the search, using the exact menu found in source.

Write `Docs/CoinDoor/count_typing.py`, which prints one line per version:
`<version>: <n> characters typed`. The count is the sum of the non-whitespace
characters in every ``Type: `...` `` string in that guide; for V1 it also counts
the non-whitespace characters of `CoinCollector.cs`, without comment lines.
Autocomplete is ignored, so these are upper bounds; the doc says so.

Write `Docs/CoinDoor/COMPARISON.md`: one table with a row per version and these
columns: things the student makes, steps in the guide, characters typed (from
the script), graph nodes (counted from the asset), where the "3 coins?" condition
lives, and what the student can see versus what is hidden in a block. Under the
table, add one short paragraph per version: where a beginner is likely to get
stuck, in plain words.

Done when: `python3 Docs/CoinDoor/count_typing.py` prints 4 lines; every
number in `COMPARISON.md` matches that output or the asset counts; and the step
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
- **G2 blocks:** for each of `Counter Door Message TouchEvent CoinCollector`,
  the `[Tooltip` count equals the public-field count, and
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
  - `Playthrough` ×4 (`[TestCase]` per version scene, as `[UnityTest]` with
    `EnterPlayMode`). At the start, Label reads `Coins: 0 / 3` and the door
    blocks. For i = 1..3, teleport `Player` with `Rigidbody2D.position` onto
    `Coin<i>` and wait 2 fixed updates and 1 frame; then `Coin<i>` is gone,
    Label reads `Coins: <i> / 3`, and the door blocks only while i < 3. Then
    teleport onto `Exit`, and Label reads `You win!`.
  - `BaseSceneHasNoRules` ×1: the same teleports in `CoinDoor0_Base`. All 3
    coins are still there, the Label still reads `Coins: 0 / 3`, and the door
    still blocks.
  - `GraphNodesDoNotOverlap` ×2 (one `[TestCase]` per graph asset): there is
    no pair of units with |Δx| < 240 and |Δy| < 120.
- **G5 untouched:** `git diff --stat main -- Assets/Scripts/Portal Assets/Scenes/Demos/*.unity Assets/Scenes/Demos/Dungeon Assets/Scenes/Demos/Prefabs Packages`
  prints nothing.

## Blast radius and do-not-touch

The work stays inside: `Assets/Scripts/CoinDoor/`,
`Assets/Editor/CoinDoorDemoBuilder.cs`, `Assets/Editor/Tests/CoinDoor/`,
`Assets/Scenes/Demos/CoinDoor/`, `Assets/TextMesh Pro/` (the import),
`ProjectSettings/TagManager.asset` (two tags), and `Docs/CoinDoor/`. Each new
folder is committed with its `.meta`.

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
| `Docs/CoinDoor/{1_CSharp,2_ScriptGraph,3_Hybrid,4_UnityEvents,COMPARISON}.md`, `count_typing.py` | new |

## Verification

1. G1 exit 0, with `0` lines of `error CS`.
2. G3 three runs: `made` 5, then 4, then 0; the third run leaves
   `git status --short` unchanged.
3. G4 red at the start (`passed="0" failed="7"`), then `3/4` after S4, then
   `passed="7" failed="0"`.
4. G2 tooltip counts match and the static counts are 0; G5 is empty.
5. `python3 Docs/CoinDoor/count_typing.py` prints 4 lines, and they match
   `COMPARISON.md`.
6. `git ls-files Assets/_Recovery` prints nothing.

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
| G4 counts | S4, S5 | arithmetic | 4 playthrough + 1 base + 2 layout = 7; after S4: base + V2 playthrough + V2 layout = 3 pass, 4 fail |

Done when: `CoinDoorDemoBuilder.Run` on a fresh checkout of the branch makes every scene and graph in the versions table and G4 prints `passed="7" failed="0"`   Eric verifies: play each CoinDoor scene (3 coins open the door, the flag shows You win!), open both graphs and check they read cleanly, and build the Hybrid version by hand from `Docs/CoinDoor/3_Hybrid.md`
