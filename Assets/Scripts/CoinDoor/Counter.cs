// Counter.cs 1.0.0
//
// Counts up by one each time something runs AddOne, and shows the count on a
// text, like Coins: 2 / 3. When the count reaches the goal, it runs
// On Goal Reached, once.
//
// 1. Download Door.cs, Message.cs and TouchEvent.cs too. Put them anywhere in
//    Assets/ (not in Assets/Editor/).
// 2. Make an empty object (GameObject > Create Empty), name it CoinCounter,
//    then Add Component > Counter.
// 3. Drag your text (a Text - TextMeshPro under the Canvas) into Label.
// 4. Make something run AddOne: a TouchEvent's On Touched, or a Script Graph.
// 5. Under On Goal Reached, click +, drag in what should happen, and pick the
//    method, like Door > Open.
//
// Works with: TouchEvent, Door, Message.

using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class Counter : MonoBehaviour
{
    [Tooltip("How many so far. Watch it change while the game is playing.")]
    public int count = 0;

    [Tooltip("The count that runs On Goal Reached. Try 3.")]
    public int goal = 3;

    [Tooltip("The words shown in front of the count. Keep the space at the end.")]
    public string prefix = "Coins: ";

    [Tooltip("The text that shows the count. Drag a Text - TextMeshPro here.")]
    public TMP_Text label;

    [Tooltip("What happens when the count reaches the goal. Click + to add something, like Door > Open.")]
    public UnityEvent onGoalReached;

    void Start()
    {
        if (label == null)
            Debug.LogWarning(name + " has a Counter with no Label, so the count won't show. Drag a text into Label.");
        Show();
    }

    public void AddOne()
    {
        count = count + 1;
        Show();

        // Equal, not greater or equal, so it runs only once.
        if (count == goal) onGoalReached.Invoke();
    }

    void Show()
    {
        if (label != null) label.text = prefix + count + " / " + goal;
    }
}
