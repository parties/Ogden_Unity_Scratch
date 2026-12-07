# Coin Door: one mechanic, four ways to script it

The same game in four scenes under `Assets/Scenes/Demos/CoinDoor/`: pick up 3 coins, the door opens, touch the flag to win. Art, layout and player movement (`TopDownMover`) are identical; only the scripting differs. Each version has a step-by-step guide in this folder that starts from `CoinDoor0_Base`.

| Version | Things the student makes | Teacher-provided scripts | Steps in the guide | Characters typed | Graph nodes | Where "3 coins?" lives | What the student sees / what is hidden |
|---|---|---|---|---|---|---|---|
| 1. C# only ([guide](1_CSharp.md)) | 1 script (`CoinCollector.cs`) on Player | none | 18 | 315 | none | `if (coins >= goal)` in `CoinCollector.cs` | Sees all of it in one script: the tag checks, the count, the text, the door, the win. Hidden: nothing but Unity calling `OnTriggerEnter2D`. |
| 2. Script Graph only ([guide](2_ScriptGraph.md)) | 1 Script Graph on Player, 4 variables (`coins`, `goal`, `label`, `door`) | none | 94 | 367 | 22 | A Greater Or Equal node (coins, goal) feeding an If, in the graph | Sees every step as a node, including how the label text is glued together. Hidden: nothing. |
| 3. Hybrid ([guide](3_Hybrid.md)) | 1 Script Graph on Player, 3 variables (`counter`, `door`, `message`), 1 empty object (`CoinCounter`) | `Counter`, `Door`, `Message` | 85 | 261 | 17 | A Greater Or Equal node (Get Count, Get Goal) feeding an If, in the graph | Sees the rules: what was touched, when the door opens, when you win. Hidden in blocks: how Counter counts and writes the text, how Door opens. |
| 4. UnityEvents only ([guide](4_UnityEvents.md)) | 1 empty object (`CoinCounter`), 8 event rows in the Inspector (1 on CoinCounter, 2 on each coin, 1 on Exit) | `TouchEvent`, `Counter`, `Door`, `Message` | 50 | 39 | none | Inside the `Counter` block: it runs On Goal Reached when its count equals Goal | Sees who calls what, spread over 5 Inspectors. Hidden in blocks: the counting, the text, the 3-coins check, the touch check. |

How the numbers were made, by `python3 Docs/CoinDoor/count_demo.py`:

```
1_CSharp.md: 315 characters typed
2_ScriptGraph.md: 367 characters typed
3_Hybrid.md: 261 characters typed
4_UnityEvents.md: 39 characters typed
CoinCollectorGraph: 22 nodes
CoinRules: 17 nodes
```

- **Characters typed** counts the non-space characters a guide marks with "Type:" (node searches, variable names, file names, values). Version 1 adds `CoinCollector.cs`, without the lines Unity's new-script template already holds or a student would skip: `using` lines, the `public class` line, lone braces, comments and `[Tooltip(...)]` lines. (So version 1's one extra line, `using TMPro;`, isn't counted.)
- **Autocomplete is ignored**, so every typing number is an upper bound. A node search counts its full title (`On Trigger Enter 2D`), the way C# counts every letter without autocomplete. In practice a student types a few letters and picks from the list, which helps the graph versions most.
- Values picked from a list ("Pick:") and objects dragged into fields count 0. The teacher-provided blocks count 0: the guides say "download" them.
- **Steps** are the numbered lines in each guide (`grep -c '^[0-9]*\. '`). The three coins in version 4 are written out step by step, not "repeat for Coin2".
- **Graph nodes** count the units in each graph asset, the same number the graph window shows.

## Where a beginner is likely to get stuck

**1. C# only.** Fewest steps, and the typing is all in one place, but every character has to be right. A misspelled `OnTriggerEnter2D` gives no error at all: the method just never runs. A missing `using TMPro;` gives a red compile error that names `TMP_Text`, which a beginner won't connect to that line. Forgetting to drag Label in gives a NullReferenceException on the first coin, not before.

**2. Script Graph only.** No compile errors, but it is the longest guide and, counted the same way, more typing than the C# version. The hard parts are choosing the right node when several have the same title (Compare Tag exists on Component and on GameObject), building the label text from two String Literals and a 4-input Add (spaces inside `Coins: ` and ` / ` are easy to lose), and keeping variable names identical in the Variables list and in every Get/Set node: a mismatch only shows up as an error when you press Play.

**3. Hybrid.** Shorter graph (17 nodes instead of 22) and less typing, and the "3 coins?" decision is still the student's. The new stumbles are setup: the blocks don't appear in the node search until Regenerate Nodes has run, and each variable needs its Type set to the block (Counter, Door, Message) before an object can be dragged in. The Exit check hanging off the first If's False port is the same in versions 2 and 3, and it is the least obvious wire in both.

**4. UnityEvents only.** Almost no typing, but the most clicking per idea, and the steps repeat three times (one set per coin). The usual stumbles are picking the right function from long dropdown lists (SetActive is under GameObject, not under a component), dragging the coin itself into its own second row, and leaving the SetActive box unchecked. The "3 coins?" rule is invisible: it lives inside Counter, so a student can't change it without opening C#, and a mistake is spread over five Inspectors with nothing to read top to bottom.
