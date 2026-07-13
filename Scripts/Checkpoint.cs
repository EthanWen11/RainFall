using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public GameObject checkpointSplash;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Find the GameController and tell it to display splash
            GameController gc = FindFirstObjectByType<GameController>();
            if (gc != null)
            {
                checkpointSplash.SetActive(true);
            }

            // Optional: set this as the player's respawn point
            // PlayerRespawn respawn = other.GetComponent<PlayerRespawn>();
            // if (respawn != null) respawn.SetCheckpoint(transform.position);
        }
    }
}
