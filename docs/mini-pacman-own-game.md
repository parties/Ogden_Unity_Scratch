# Mini Pacman rules in your own Pacman game

You build the same `Collector` as the class, line for line, from the same day steps
(`docs/mini-pacman-steps.md`). Your game just needs objects the lines can find. Set these up
first (art time is fine), then type each day's lines with everyone else.

**Tags.** Edit > Project Settings > Tags and Layers > Tags > **+**, add `Pellet`, `Goal`,
`Ghost`. Spell them exactly like that, capitals included. If your game already uses another
word (say `Dot` or `Enemy`), either set your objects to the class's tag, or change the word in
quotes in your Collector. Pick one, not both.

**Player** (Collector goes here)
- A **Rigidbody 2D** (top-down: Gravity Scale 0, Freeze Rotation Z) and a **solid** collider
  (Is Trigger unticked). Your own movement script is fine.
- Tag **Player** if your ghosts chase with MazeGhost.

**Pellets** (Monday, Tuesday)
- Each pellet is its own GameObject with Tag **Pellet** and a collider with **Is Trigger**
  ticked. Make one, turn it into a prefab, duplicate it. Pellets painted as tiles on a Tilemap
  won't work: `Destroy(other.gameObject)` would delete the whole Tilemap.
- At least 5 of them, so Wednesday's door can open.

**Door** (Wednesday)
- One GameObject that blocks the way to the goal, with a **solid** collider. If it is part
  of your wall Tilemap, move it out to its own object first: `door.SetActive(false)` hides
  the whole object. Drag it onto Collector > Door.

**Goal** (Thursday)
- Tag **Goal** and a collider with **Is Trigger** ticked, behind the door.

**Ghosts** (Thursday)
- Tag **Ghost** and a collider with **Is Trigger** ticked. MazeGhost adds its own Kinematic
  Rigidbody 2D.
- If a ghost has **ContactDamage**, remove it: it would fight the Lose rule.

**Win and Lose** (Thursday)
- Two objects that say YOU WIN and YOU LOSE: a sprite, or GameObject > UI > Text -
  TextMeshPro (first time: click Import TMP Essentials). Untick the box at the top of the
  Inspector so each starts hidden. Drag them onto Collector > Win and Collector > Lose.

**Check before Monday:** no script named `Collector` already in your project, and the
Console has no red errors.
