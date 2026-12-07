// Message.cs 1.0.0
//
// Shows words on a text. Put it on the text, then run Show and type the words,
// like You win!
//
// 1. Drop this file anywhere in Assets/ (not in Assets/Editor/).
// 2. Select the text (a Text - TextMeshPro under the Canvas).
//    Add Component > Message.
// 3. Make something run Show: a TouchEvent's On Touched (type the words in the
//    box under the method), or a Script Graph.
//
// Works with: TouchEvent, Counter.

using UnityEngine;
using TMPro;

public class Message : MonoBehaviour
{
    TMP_Text words;

    void Awake()
    {
        words = GetComponent<TMP_Text>();
        if (words == null)
            Debug.LogWarning(name + " has a Message but no text. Put Message on a Text - TextMeshPro object.");
    }

    public void Show(string text)
    {
        if (words != null) words.text = text;
    }
}
