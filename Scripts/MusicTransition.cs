using UnityEngine;

public class MusicTransition : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameController gc = FindFirstObjectByType<GameController>();
            if (gc != null)
            {
                gc.MusicTransitionAct2();
            }

            // Prevent retriggering
            GetComponent<Collider2D>().enabled = false;
        }
    }
}
