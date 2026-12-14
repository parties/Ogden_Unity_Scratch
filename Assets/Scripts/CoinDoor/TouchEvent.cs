// TouchEvent.cs 1.0.0
//
// Runs On Touched when something with the right tag walks into this object.
// A coin, a flag, a pressure plate: what happens is up to you.
//
// 1. Drop this file anywhere in Assets/ (not in Assets/Editor/).
// 2. Select the object. Give it a Collider 2D with Is Trigger checked, then
//    Add Component > TouchEvent.
// 3. Set Target Tag to the tag of what touches it, like Player. The player
//    needs that tag and a Rigidbody 2D.
// 4. Under On Touched, click +, drag in an object, and pick what it does, like
//    Counter > AddOne or GameObject > SetActive.
//
// Works with: Counter, Door, Message.

using UnityEngine;
using UnityEngine.Events;

public class TouchEvent : MonoBehaviour
{
    [Tooltip("Only things with this tag set it off, like Player. Spell it exactly.")]
    public string targetTag = "Player";

    [Tooltip("What happens when it is touched. Click + to add something.")]
    public UnityEvent onTouched;

    void Awake()
    {
        Collider2D area = GetComponent<Collider2D>();
        if (area == null)
        {
            area = gameObject.AddComponent<BoxCollider2D>();
            area.isTrigger = true;
            Debug.LogWarning(name + " had no collider, so TouchEvent added a Box Collider 2D. Add one yourself to set its size.");
        }
        else if (!area.isTrigger)
        {
            Debug.LogWarning(name + "'s collider is solid, so TouchEvent never runs. Check Is Trigger on the collider.");
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == targetTag) onTouched.Invoke();
    }
}
