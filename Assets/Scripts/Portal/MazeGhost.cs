// MazeGhost.cs 1.0.0
//
// A Pac-Man style ghost for a maze made of tiles. It walks from square to square
// and only decides where to go when it reaches a crossroads. It never turns back
// unless it hits a dead end.
//
// 1. Drop this file anywhere in Assets/ (not in Assets/Editor/).
// 2. Your walls are tiles on a Tilemap with a Tilemap Collider 2D. Close the
//    outside of the maze with wall tiles, or the ghost walks out of it.
// 3. Select the ghost. Add Component > Circle Collider 2D and check Is Trigger,
//    so the ghost passes through the player instead of pushing them.
// 4. Add Component > MazeGhost. It adds a Rigidbody 2D and sets it to
//    Kinematic, so the walls never stop it: it stays on the open squares by
//    itself.
// 5. Drag your walls Tilemap from the Hierarchy into Walls. Left empty, it uses
//    the first Tilemap with a Tilemap Collider 2D it finds.
// 6. Put the ghost on an open square. When you press Play it jumps to the
//    middle of that square.
// 7. For a ghost that hunts you, the player needs Tag: Player.
// 8. To hurt the player, add ContactDamage to the ghost (Target Tag: Player)
//    and Health to the player (Tag: Player too). At 0 HP the player loses.
//    Max HP 1 is one touch and you lose; Max HP 3 is three lives.
//
// Make each ghost different with two numbers:
//   - Chase Chance: 0 picks a random road at every crossroads, 1 always takes
//     the road toward its target, 0.5 does each half the time.
//   - Look Ahead: 0 aims at the player's square. 4 aims at the square four
//     squares in front of where the player is going, so it cuts you off.
// While the game is playing, select the ghost: a red box in the Scene view shows
// the square it aims at.
//
// Works with: ContactDamage, Health, TopDownMover.

using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Rigidbody2D))]
public class MazeGhost : MonoBehaviour
{
    [Tooltip("The Tilemap your walls are painted on. Leave empty to use the one with a Tilemap Collider 2D.")]
    public Tilemap walls;

    [Tooltip("How fast it walks, in units per second. Try 3.")]
    public float speed = 3f;

    [Tooltip("At each crossroads, the chance it heads for its target. 0 is always random, 1 always chases. Try 0.5.")]
    [Range(0f, 1f)]
    public float chaseChance = 0f;

    [Tooltip("How many squares in front of the player it aims. 0 aims at the player. Try 4 to cut them off.")]
    public int lookAhead = 0;

    [Tooltip("The square it is aiming at. Watch it change while the game is playing.")]
    public Vector3Int aimingAt;

    // The order matters: when two roads are just as close, the first one wins.
    // This order is the one the real Pac-Man ghosts use. It never changes.
    static readonly Vector3Int[] fourWays = { Vector3Int.up, Vector3Int.left, Vector3Int.down, Vector3Int.right };

    Rigidbody2D body;
    Transform player;
    Vector3Int square;
    Vector3Int heading = Vector3Int.zero;
    Vector3Int playerFacing = Vector3Int.zero;
    Vector2 playerWasAt;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        // Kinematic: only this script moves it, but it still notices touching the player.
        body.bodyType = RigidbodyType2D.Kinematic;
        body.gravityScale = 0f;
        body.freezeRotation = true;
    }

    void Start()
    {
        if (walls == null)
        {
            TilemapCollider2D wallCollider = FindFirstObjectByType<TilemapCollider2D>();
            if (wallCollider != null) walls = wallCollider.GetComponent<Tilemap>();
        }
        if (walls == null)
        {
            Debug.LogWarning(name + " can't find the maze. Drag your walls Tilemap into Walls on MazeGhost.");
            return;
        }

        square = walls.WorldToCell(transform.position);
        if (walls.HasTile(square))
        {
            Debug.LogWarning(name + " starts inside a wall. Move it onto an open square.");
        }
        transform.position = walls.GetCellCenterWorld(square);
        body.position = transform.position;

        GameObject playerObject = GameObject.FindWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
            playerWasAt = player.position;
        }
        else if (chaseChance > 0f)
        {
            Debug.LogWarning(name + " can't find the player, so it only wanders. Set Tag: Player on your player.");
        }
    }

    void FixedUpdate()
    {
        if (walls == null) return;

        WatchPlayer();

        // Walk toward the middle of the next square. Time.deltaTime in FixedUpdate is
        // the time of one physics step.
        Vector2 goal = walls.GetCellCenterWorld(square + heading);
        Vector2 step = Vector2.MoveTowards(body.position, goal, speed * Time.deltaTime);
        body.MovePosition(step);

        // In the middle of a square: this is the only place it decides anything.
        if (step == goal)
        {
            square = square + heading;
            ChooseHeading();
        }
    }

    // Works out which way the player is going and the square to aim at.
    void WatchPlayer()
    {
        if (player == null) return;

        Vector2 now = player.position;
        Vector2 moved = now - playerWasAt;
        playerWasAt = now;
        // The player moves freely, so round the way they went to the nearest of the four.
        if (Mathf.Abs(moved.x) > Mathf.Abs(moved.y) && Mathf.Abs(moved.x) > 0.001f)
        {
            if (moved.x > 0f) playerFacing = Vector3Int.right;
            else playerFacing = Vector3Int.left;
        }
        else if (Mathf.Abs(moved.y) > 0.001f)
        {
            if (moved.y > 0f) playerFacing = Vector3Int.up;
            else playerFacing = Vector3Int.down;
        }

        aimingAt = walls.WorldToCell(player.position) + playerFacing * lookAhead;
    }

    // Lists the open roads (not the one it came from) and picks one.
    void ChooseHeading()
    {
        Vector3Int[] open = new Vector3Int[4];
        int count = 0;
        for (int i = 0; i < fourWays.Length; i++)
        {
            Vector3Int way = fourWays[i];
            if (way == -heading) continue;
            if (walls.HasTile(square + way)) continue;
            open[count] = way;
            count = count + 1;
        }

        // A dead end: turning back is the only road left.
        if (count == 0)
        {
            if (!walls.HasTile(square - heading)) heading = -heading;
            return;
        }

        if (player != null && Random.value < chaseChance)
        {
            // Chase: the road whose next square is closest to the target, in a straight line.
            Vector3Int best = open[0];
            for (int i = 1; i < count; i++)
            {
                // Strictly closer, so a tie keeps the road that came first.
                if (Vector3Int.Distance(square + open[i], aimingAt) < Vector3Int.Distance(square + best, aimingAt))
                {
                    best = open[i];
                }
            }
            heading = best;
        }
        else
        {
            heading = open[Random.Range(0, count)];
        }
    }

    void OnDrawGizmosSelected()
    {
        if (walls == null || player == null || chaseChance <= 0f) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(walls.GetCellCenterWorld(aimingAt), walls.cellSize);
    }
}
