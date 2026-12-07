// Door.cs 1.0.0
//
// A door that opens when something runs Open: its collider turns off, so the
// player can walk through, and it shows the open-door picture.
//
// 1. Drop this file anywhere in Assets/ (not in Assets/Editor/).
// 2. Select the door. It needs a Sprite Renderer and a Box Collider 2D with
//    Is Trigger unchecked, so it blocks. Then Add Component > Door.
// 3. Drag the open-door picture into Open Sprite.
// 4. Make something run Open: a Counter's On Goal Reached, or a Script Graph.
//
// Works with: Counter.

using UnityEngine;

public class Door : MonoBehaviour
{
    [Tooltip("The picture to show once the door is open. Leave it empty to keep the closed picture.")]
    public Sprite openSprite;

    Collider2D wall;
    SpriteRenderer picture;

    void Awake()
    {
        picture = GetComponent<SpriteRenderer>();
        wall = GetComponent<Collider2D>();
        if (wall == null)
        {
            wall = gameObject.AddComponent<BoxCollider2D>();
            Debug.LogWarning(name + " had no collider, so Door added a Box Collider 2D. Add one yourself to set its size.");
        }
    }

    public void Open()
    {
        wall.enabled = false;
        if (picture != null && openSprite != null) picture.sprite = openSprite;
    }
}
