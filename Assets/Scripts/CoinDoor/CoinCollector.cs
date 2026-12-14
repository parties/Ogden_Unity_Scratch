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
