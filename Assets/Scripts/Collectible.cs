using UnityEngine;

public class Collectible : MonoBehaviour
{
    public float moveSpeed = 1.8f; // Default speed, can be set by TrafficSpawner or GameManager
    public float offScreenY = -6f; // Y position where the collectible is considered off-screen

    // A reference to the GameManager script to get current traffic speed if desired
    private GameManager _gameManager; 

    void Start()
    {
        _gameManager = FindObjectOfType<GameManager>();
        // Optional: Make collectible speed match current traffic speed for consistency
        if (_gameManager != null)
        {
            moveSpeed = _gameManager.CurrentTrafficSpeed * 0.8f; // Slightly slower than traffic for easier collection
            // Or just keep a fixed moveSpeed if you prefer.
        }
    }

    void Update()
    {
        // Move the collectible downwards
        transform.Translate(Vector2.down * moveSpeed * Time.deltaTime);

        // If it goes off-screen, destroy it
        if (transform.position.y < offScreenY)
        {
            Destroy(gameObject);
        }
    }
}