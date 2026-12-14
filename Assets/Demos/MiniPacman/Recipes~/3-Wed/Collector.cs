// Collector.cs at the end of Wednesday (Mini Pacman: open it).
// Recipe copy: the // comments name each line's card and its place
// (A top of file, B with the variables, D inside Update, E inside the if).
// Students type the code without the comments.

using UnityEngine;

public class Collector : MonoBehaviour
{
    public int pellets = 0;  // B, with T4
    public GameObject door;  // B, with T6

    void OnTriggerEnter2D(Collider2D other)  // WHEN W1
    {
        if (other.gameObject.tag == "Pellet")  // IF I1
        {
            Destroy(other.gameObject);  // E, THEN T1
            pellets = pellets + 1;  // E, THEN T4
        }
    }

    void Update()  // WHEN W6
    {
        if (pellets >= 5)  // D, IF I3
        {
            door.SetActive(false);  // E, THEN T6
        }
    }
}
