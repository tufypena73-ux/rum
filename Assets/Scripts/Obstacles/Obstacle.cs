using UnityEngine;

public class Obstacle : MonoBehaviour
{
    // Solid obstacles (trains) cannot be destroyed by sliding
    public bool Solid { get; set; }

    private void Start()
    {
        gameObject.tag = "Obstacle";
        gameObject.name = "Obstacle";
    }
}
