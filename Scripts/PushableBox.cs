using UnityEngine;

public class PushableBox : MonoBehaviour
{
    private Rigidbody2D rb;
    public bool isBeingPushed = false;
    public float stopDrag = 1.0f; // high drag when idle
    public float moveDrag = 0.1f; // lower drag when pushed

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void FixedUpdate()
    {
        // Get current velocity
        Vector2 velocity = rb.linearVelocity;

        // Apply horizontal drag only
        float targetDrag = isBeingPushed ? moveDrag : stopDrag;
        velocity.x = Mathf.Lerp(velocity.x, 0, targetDrag * Time.fixedDeltaTime);

        // Assign the new velocity back
        rb.linearVelocity = new Vector2(velocity.x, rb.linearVelocity.y);

        // Reset pushing state each frame
        isBeingPushed = false;
    }         
}
