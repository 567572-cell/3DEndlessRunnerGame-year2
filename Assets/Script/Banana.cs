using UnityEngine;

public class Banana : MonoBehaviour
{
    public float spinSpeed = 120f;   // ADDED: how fast the banana spins (degrees per second)

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);   // ADDED: spin round
    }
}
