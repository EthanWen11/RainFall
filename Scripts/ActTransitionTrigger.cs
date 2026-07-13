using UnityEngine;

public class ActTransitionTrigger : MonoBehaviour
{
    public bool triggersAct2 = true;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player entered Act transition trigger");

            GameController gc = FindFirstObjectByType<GameController>();
            if (gc != null)
            {
                if (triggersAct2)
                    gc.StartAct2();
            }

            // Prevent retriggering
            GetComponent<Collider2D>().enabled = false;
        }
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
