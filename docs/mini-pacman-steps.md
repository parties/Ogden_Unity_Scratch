# Mini Pacman build-along: step list (VGD, Mon 12-14 to Thu 12-17)

One script, `Collector`, on the Player. One rule a day. Eric shows each step on the TV with screens down, students do it, everyone presses Play.

**How the numbers are counted.** Characters = every character typed on the step's lines, spaces included, plus 1 for Enter at the end of each line; indentation is not counted. VS Code closes `{`, `(` and `"` by itself, so these are the most a student types. Minutes: slowest typists at 5 words per minute (25 characters a minute), typical students at 15 words per minute (75 characters a minute). Editor steps are timed by hand. No typing step is over 2 minutes for a slow typist, so none needed splitting.

**Where lines go** uses the letters from the 12-09 drill: A top of the file, B with the variables, C inside Start, D inside Update, E inside the if. A When (a method) has no letter: it goes inside the class braces.

## Before Monday (Eric)

1. Merge the curriculum-2026 Game Files PR and `git pull` on the server (the PR lists the steps). **Mini Pacman starter** then shows in EduDash > Game Files.
2. Every student makes a NEW Universal 2D project named `MiniPacman`. Their own game stays untouched until January.
3. The starter holds the game in `Assets/Demos/MiniPacman/`, `Assets/Scripts/Portal/TopDownMover.cs` and `MazeGhost.cs`, and Classroom Tools 4.6.0 (`Assets/Editor/ClassroomTools/`, the released files with the same GUIDs). So students import one file. Importing `ClassroomTools.unitypackage` on top later is safe: it writes over the same files.
4. Don't import the starter into an own game: a project with its own `TopDownMover.cs` or `MazeGhost.cs` gets the red error `already contains a definition for 'TopDownMover'`.

## Mon 12-14: Eat!

Rule: *When the player touches something, if it's a pellet, then it's gone.*

| # | Step | Characters | Min, 5 wpm | Min, 15 wpm |
|---|---|---|---|---|
| 1 | Unity Hub > **New project** > **Universal 2D**. Name: `MiniPacman`. **Create**. | 0 | 3.0 | 2.0 |
| 2 | EduDash > **Game Files** > download **Mini Pacman starter**. Double-click it (project open) > **Import**. | 0 | 1.5 | 1.0 |
| 3 | Unity asks to set up: **OK**. Asks to restart: **Restart**. | 0 | 1.0 | 0.8 |
| 4 | **Tools > Classroom > Start Day** (it may open by itself). If it asks for a code: EduDash > **My Progress** > **Connect Unity** > **Copy**. Paste. Type your goal. **Save my goal**. | about 20 (the goal) | 2.3 | 1.1 |
| 5 | Project window: open `Assets/Demos/MiniPacman/`, double-click **MiniPacman**. Press Play: WASD or the arrow keys move the penguin; the presents stay. Press Play again to stop. | 0 | 1.0 | 0.5 |
| 6 | Project window: click the **Scripts** folder (in `Assets`). Right-click in it > **Create > Scripting > MonoBehaviour Script**. Type the name `Collector` and press Enter (10 characters). Spell it exactly, capital C. | 0 | 1.0 | 0.5 |
| 7 | Double-click **Collector** to open it in VS Code. | 0 | 0.5 | 0.2 |
| 8 | **Delete the empty Start and Update.** Select from the line `// Start is called once...` down to the `}` that closes `Update`, and press Delete. Keep `using UnityEngine;`, the `public class Collector : MonoBehaviour` line and its `{` `}`. (Wednesday adds a new Update; two Updates is the red error CS0111.) | 0 | 1.0 | 0.5 |
| 9 | Type (W1) at **inside the class braces, where Start was**:<br>`void OnTriggerEnter2D(Collider2D other)`<br>`{`<br>`}`<br>When the player touches something. | 44 | 1.8 | 0.6 |
| 10 | Type (I1) at **inside OnTriggerEnter2D's braces**:<br>`if (other.gameObject.tag == "Pellet")`<br>`{`<br>`}`<br>If it is a pellet. "Pellet" with a capital P, in quotes. | 42 | 1.7 | 0.6 |
| 11 | Type (T1) at **E**:<br>`Destroy(other.gameObject);`<br>Then it's gone. | 27 | 1.1 | 0.4 |
| 12 | Ctrl+S to save. Click back into Unity and wait for the spinner (bottom right) to stop. Red text in the Console? See the error table. | 0 | 0.5 | 0.2 |
| 13 | Hierarchy: click **Player**. Inspector: **Add Component**, type `Coll`, click **Collector**. | 0 | 0.8 | 0.5 |
| 14 | Press **Play**. Drive into the presents: they disappear. Press Play again to stop. Sticky note up. | 0 | 1.0 | 0.8 |
| | **Typed total** (code plus the goal) | **133** | **5.3** | **1.8** |
| | Editor steps | 0 | 12.8 | 7.8 |
| | **Day total** | | **18.1** | **9.6** |

Steps 1 to 4 are new-project setup, about 7 minutes of Monday's 18 at 5 wpm; step 1 is mostly waiting for Unity to make the project. Monday is now the longest day.

**If it goes wrong (steps 1 to 4):** the code box says the code is wrong: raise your hand; the teacher can reset it.

**Done early?** Change how it looks: click Player > Sprite Renderer > Sprite, pick any picture in Winter.

Errors students will likely hit:

| What they see | Fix |
|---|---|
| `} expected` or `Type or namespace definition, or end-of-file expected` | A brace is missing or extra. Every `{` needs its `}`: count them against the board. |
| `; expected` | The line before is missing its `;` at the end (`Destroy(other.gameObject);`). |
| `Can't add script component 'Collector' because the script class cannot be found` | Fix every red error first, then check the file name and the class name are both exactly `Collector`. |
| The penguin bumps into a present and stops, nothing happens | The pellet's **Is Trigger** box is unchecked: Pellet > Circle Collider 2D > tick Is Trigger (or re-import the starter). |
| The penguin walks halfway into the blue gift and stops | Normal: the gift is the door, and only a thin bar in its middle is solid. It goes away on Wednesday. |
| The penguin goes over presents, nothing happens, no red error | The tag is misspelled: it must be `"Pellet"`, capital P, inside quotes. Or Collector is not on the Player (Add Component again). |

## Tue 12-15: Count!

Rule: *When the player eats a pellet, then add 1 to pellets.*

| # | Step | Characters | Min, 5 wpm | Min, 15 wpm |
|---|---|---|---|---|
| 1 | Open **MiniPacman** if it isn't open. Double-click **Collector** to open it. | 0 | 0.5 | 0.2 |
| 2 | Type (T4) at **B (just inside `public class Collector : MonoBehaviour {`)**:<br>`public int pellets = 0;`<br>The number to count with. | 24 | 1.0 | 0.3 |
| 3 | Type (T4) at **E (inside the Pellet if, under `Destroy(other.gameObject);`)**:<br>`pellets = pellets + 1;`<br>Then add 1. | 23 | 0.9 | 0.3 |
| 4 | Ctrl+S. Back to Unity, wait for the spinner. | 0 | 0.5 | 0.2 |
| 5 | Hierarchy: click **Player**. Press **Play**. Watch **Collector > Pellets** in the Inspector go up by 1 for each pellet. Stop. Sticky note up. | 0 | 1.0 | 0.8 |
| | **Typed total** | **47** | **1.9** | **0.6** |
| | Editor steps | 0 | 2.0 | 1.2 |
| | **Day total** | | **3.9** | **1.9** |

Errors students will likely hit:

| What they see | Fix |
|---|---|
| `} expected` right after typing `public int pellets = 0;` | The line went inside the method. Move it up to B, just inside `public class Collector : MonoBehaviour {`. |
| `The name 'pellet' does not exist in the current context` | Spelling: `pellets` with an s, the same in all three places. |
| Pellets disappear but the number stays 0 | The `+ 1` line is outside the Pellet if, or you're watching another object: click Player during Play. |

## Wed 12-16: Open!

Rule: *When every frame, if pellets is 5 or more, then the door goes away.*

| # | Step | Characters | Min, 5 wpm | Min, 15 wpm |
|---|---|---|---|---|
| 1 | Double-click **Collector** to open it. | 0 | 0.5 | 0.2 |
| 2 | Type (T6) at **B (under `public int pellets = 0;`)**:<br>`public GameObject door;`<br>The door to open, dragged in later. | 24 | 1.0 | 0.3 |
| 3 | Type (W6) at **inside the class, below the `}` that closes OnTriggerEnter2D**:<br>`void Update()`<br>`{`<br>`}`<br>When every frame. | 18 | 0.7 | 0.2 |
| 4 | Type (I3) at **D (inside Update's braces)**:<br>`if (pellets >= 5)`<br>`{`<br>`}`<br>If pellets is 5 or more. `>=` is greater-than then equals. | 22 | 0.9 | 0.3 |
| 5 | Type (T6) at **E (inside the new if)**:<br>`door.SetActive(false);`<br>Then the door goes away. | 23 | 0.9 | 0.3 |
| 6 | Ctrl+S. Back to Unity, wait for the spinner. | 0 | 0.5 | 0.2 |
| 7 | Hierarchy: click **Player**. Drag **Door** from the Hierarchy onto **Collector > Door** in the Inspector. It reads `Door (Game Object)`. | 0 | 0.8 | 0.5 |
| 8 | Press **Play**. Eat 5 pellets: the blue gift door goes. Stop. Sticky note up. | 0 | 1.0 | 0.8 |
| | **Typed total** | **87** | **3.5** | **1.2** |
| | Editor steps | 0 | 2.8 | 1.8 |
| | **Day total** | | **6.2** | **2.9** |

Errors students will likely hit:

| What they see | Fix |
|---|---|
| `Type 'Collector' already defines a member called 'Update'` (CS0111) | Monday's empty Update is still there: delete the empty one, keep the one with the if. |
| Red `UnassignedReferenceException: The variable door of Collector has not been assigned` at 5 pellets | Stop, click Player, drag Door from the Hierarchy onto Collector > Door. |
| `CS1660: Cannot convert lambda expression to type 'bool'` on the if | It's `>=` (greater-than, then equals), not `=>`. |
| Door never goes away, no red error | The if must be inside `Update`, not inside OnTriggerEnter2D's Pellet if; and `5` must be a number you can reach. |

## Thu 12-17: Win! / Lose!

Rule: *When the player touches the goal, then show YOU WIN. When the player touches the ghost, then show YOU LOSE and the player is gone.*

| # | Step | Characters | Min, 5 wpm | Min, 15 wpm |
|---|---|---|---|---|
| 1 | Double-click **Collector** to open it. | 0 | 0.5 | 0.2 |
| 2 | Type (T7) at **B (under `public GameObject door;`)**:<br>`public GameObject win;`<br>`public GameObject lose;`<br>The two hidden banners. | 47 | 1.9 | 0.6 |
| 3 | Type (I1) at **inside OnTriggerEnter2D, below the `}` that closes the Pellet if**:<br>`if (other.gameObject.tag == "Goal")`<br>`{`<br>`}`<br>If it is the goal. | 40 | 1.6 | 0.5 |
| 4 | Type (T7 + T1) at **E (inside the Goal if)**:<br>`win.SetActive(true);`<br>`Destroy(gameObject);`<br>Then show YOU WIN, and the player leaves the maze (so the ghost can't catch you after you win). | 42 | 1.7 | 0.6 |
| 5 | Type (I1) at **below the `}` that closes the Goal if**:<br>`if (other.gameObject.tag == "Ghost")`<br>`{`<br>`}`<br>If it is the ghost. Shortcut for slow typists: copy the whole Goal if (4 lines plus its 2 lines inside), paste it below, change `Goal` to `Ghost` and `win` to `lose` (about 10 characters). | 41 | 1.6 | 0.5 |
| 6 | Type (T7 + T1) at **E (inside the Ghost if)**:<br>`lose.SetActive(true);`<br>`Destroy(gameObject);`<br>Then show YOU LOSE, and the player is gone. | 43 | 1.7 | 0.6 |
| 7 | Ctrl+S. Back to Unity, wait for the spinner. | 0 | 0.5 | 0.2 |
| 8 | Hierarchy: click **Player**. Drag **Win** (grey, it's hidden) onto **Collector > Win**, and **Lose** onto **Collector > Lose**. | 0 | 1.0 | 0.5 |
| 9 | Press **Play**. Eat 5, go through the door to the tree: YOU WIN. Stop, Play again, touch the ghost: YOU LOSE. Sticky note up. | 0 | 1.5 | 1.0 |
| | **Typed total** | **213** | **8.5** | **2.8** |
| | Editor steps | 0 | 3.5 | 2.0 |
| | **Day total** | | **12.0** | **4.8** |

Errors students will likely hit:

| What they see | Fix |
|---|---|
| `} expected` | A pasted if landed inside another if. Each `if` closes with `}` before the next `if` starts. |
| Red `UnassignedReferenceException: The variable win (or lose) ...` | Stop, click Player, drag Win onto Collector > Win and Lose onto Collector > Lose (they're grey because they're hidden). |
| Ghost touches you, nothing happens | Tag spelling: `"Ghost"` and `"Goal"` with capitals, in quotes. And the ghost's Circle Collider 2D needs Is Trigger ticked. |
| `win.SetActive(true)` shows nothing | You dragged the wrong object, or the Win object is off screen: Win should sit at X 0, Y 0. |

## Summary

| Day | Characters typed | Typing min, 5 wpm | Typing min, 15 wpm | Whole build-along min, 5 wpm |
|---|---|---|---|---|
| Mon 12-14: Eat! | 133 | 5.3 | 1.8 | 18.1 |
| Tue 12-15: Count! | 47 | 1.9 | 0.6 | 3.9 |
| Wed 12-16: Open! | 87 | 3.5 | 1.2 | 6.2 |
| Thu 12-17: Win! / Lose! | 213 | 8.5 | 2.8 | 12.0 |

The finished code for each day is in `Assets/Demos/MiniPacman/Recipes~/` (Unity skips folders ending in `~`, so the four copies never compile against each other). Screenshots of each day's finished state are in `docs/mini-pacman/`.

## Make it yours (second half of class)

Each one is an Inspector change or one drag, no code:

- Speed: Player > Top Down Mover > Move Speed (try 6). Ghost > Maze Ghost > Speed (try 4).
- Pictures: click any object > Sprite Renderer > Sprite, pick any picture in `Winter`.
- Tint: click any object > Sprite Renderer > Color. It tints the picture (white = no tint), so light colours work best. Walls: Walls > Tilemap > Color.
- More pellets: click a pellet, Ctrl+D, drag the copy to an empty square. Or drag `Prefabs/Pellet` into the Pellets object.
- A second ghost: drag `Prefabs/Ghost` from the Project window onto an open square.
- A smarter ghost: Ghost > Maze Ghost > Chase Chance 0.5, or 1 with Look Ahead 4.
- Harder door: change the 5 in `if (pellets >= 5)` (Wednesday on).
