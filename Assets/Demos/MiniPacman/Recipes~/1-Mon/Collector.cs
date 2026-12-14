// Collector.cs at the end of Monday (Mini Pacman: eat it).
// Recipe copy: the // comments name each line's card and its place
// (A top of file, B with the variables, D inside Update, E inside the if).
// Students type the code without the comments.

using UnityEngine;

public class Collector : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)  // WHEN W1
    {
        if (other.gameObject.tag == "Pellet")  // IF I1
        {
            Destroy(other.gameObject);  // E, THEN T1
        }
    }
}
