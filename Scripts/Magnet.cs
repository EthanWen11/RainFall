using UnityEngine;

public class Magnet : MonoBehaviour
{
    public JunkPile junkPile;
    private bool triggered = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (triggered) return;
        if (transform.position.y < -48) {
            triggered = true;
            junkPile.Advance();
            gameObject.SetActive(false);
        }
        // if below a certain Y value -45, do the following: 
        // tell a gameobject to become active
        // call a method on the JunkPile script to advance it
        // disable itself
    }
}
