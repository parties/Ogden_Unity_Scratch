# Coin Door, version 1: C# only

You write one C# script, CoinCollector, and put it on the Player. It does the whole game: picks up coins, counts them, opens the door, and says You win!

How to read this guide: do one numbered step at a time.

- "Type:" in front of a code box means you type what is in the box, exactly (spaces and capitals matter).
- "Pick:" in front of a code box means you choose it from a list. You don't type it.
- Words in **bold** are buttons, fields and windows you look for on screen.
- A name marked "(check this name in Unity)" comes from Unity itself, not from a file this guide could read, so the words on your screen may differ a little.

Following this inside the Ogden_Unity_Scratch project? The finished scenes and graphs already exist under these names in `Assets/Scenes/Demos/CoinDoor/`. Save your scene and graph into a folder of your own (for example `Assets/Practice/`) wherever a step says where to save, so you don't overwrite them.

## Make the scene

1. Open `CoinDoor0_Base`: in the **Project** window, go to `Assets/Scenes/Demos/CoinDoor` and double-click `CoinDoor0_Base`.
2. Choose **File > Save As**.
3. In the save window, Type: `CoinDoor1_CSharp` as the file name, then click **Save**.

## Write the script

4. In the **Project** window, go to the `Assets/Scripts` folder.
5. Right-click inside it and choose **Create > Scripting > MonoBehaviour Script** (check this name in Unity).
6. Name it: Type: `CoinCollector`, then press Enter.
7. Double-click `CoinCollector` to open it in your code editor.
8. Delete everything between the class's `{` and its last `}` (Unity's `Start` and `Update`).
9. Type the script so it matches the code below, line for line. Unity already wrote the `using UnityEngine;` and `public class` lines; add `using TMPro;` under them.
10. Save the file and go back to Unity. Wait for the spinner in the bottom-right corner to stop.

## Put it on the Player

11. In the **Hierarchy**, click **Player**.
12. In the **Inspector**, click **Add Component > Scripts > Coin Collector** (check this name in Unity).
13. From the **Hierarchy**, drag **Canvas > Label** into the **Label** field of Coin Collector.
14. From the **Hierarchy**, drag **Door** into the **Door** field.
15. Check **Goal** reads 3 and **Coins** reads 0.
16. Choose **File > Save**.

## Play it

17. Press **Play**. Walk with WASD onto each coin; the count goes up, and the third coin removes the door.
18. Walk onto the green flag. The top text says You win!

## The script

Type this. The comment lines and the `[Tooltip(...)]` lines are there to help the next reader; you can skip them.

```csharp
// CoinCollector.cs 1.0.0
//
// Pick up coins. When you have enough, the door goes away. Touch the flag to
// win. This is the whole Coin Door game in one script.
//
// 1. Drop this file anywhere in Assets/ (not in Assets/Editor/).
// 2. Select the Player. Add Component > CoinCollector.
// 3. Drag Label (the coin text) into Label, and Door into Door.
// 4. Each coin needs Tag: Coin and a Circle Collider 2D with Is Trigger
//    checked. The flag needs Tag: Exit and a trigger collider too.
// 5. The Player needs a Rigidbody 2D, or the coins never feel a touch.
//
// Works with: TopDownMover.

using UnityEngine;
using TMPro;

public class CoinCollector : MonoBehaviour
{
    [Tooltip("The text that shows the coin count, like Coins: 0 / 3.")]
    public TMP_Text label;

    [Tooltip("The door that goes away when you have enough coins.")]
    public GameObject door;

    [Tooltip("How many coins open the door. Try 3.")]
    public int goal = 3;

    [Tooltip("Coins picked up so far. Watch it change while the game is playing.")]
    public int coins = 0;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Coin")
        {
            Destroy(other.gameObject);
            coins = coins + 1;
            label.text = "Coins: " + coins + " / " + goal;
            if (coins >= goal)
            {
                door.SetActive(false);
            }
        }
        if (other.tag == "Exit")
        {
            label.text = "You win!";
        }
    }
}
```

Your scene now matches `CoinDoor1_CSharp`.

In the Ogden_Unity_Scratch project the finished `CoinCollector.cs` already sits in `Assets/Scripts/CoinDoor/`, and a second class with the same name won't compile. Practise this version in a new project (copy `TopDownMover.cs` and the base scene's objects), or read along with the finished file.
