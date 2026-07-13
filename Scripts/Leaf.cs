using UnityEngine;
using System.Collections;

public class Leaf : MonoBehaviour
{
    public Collider2D[] colliders;
    public SpriteRenderer sprite;
    public bool touchMeNot;
    public bool activated;
    public Animator animator;

    void Awake() 
    {
        colliders = GetComponents<Collider2D>();
        if (colliders == null) {
            Debug.LogWarning($"{name} has no colliders!");
        }
        sprite = GetComponentInChildren<SpriteRenderer>();
        // animator = GetComponent<Animator>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // If the Leaf is a touch me not, it becomes collidable after a certain amount of time

    }

    public void Deactivate()
    {
        Debug.Log("Succesfully entered Deactivate in Leaf");
        activated = true;

        foreach (Collider2D col in colliders)
            col.enabled = false; 
        
        if (sprite != null)
            sprite.color = new Color(1f, 1f, 1f, 0.7f);
        
        if (touchMeNot) {
            // touch me nots automatically reactivate after 3 seconds
            StartCoroutine(ReactivateAfterDelay(3f));
        } else {
            sprite.transform.localScale = new Vector3(3f, 1f, 1f); 
            animator.SetBool("isTriggered", true);
            // StartCoroutine(Rotate90Degrees());
        }
    }    

    private IEnumerator Rotate90Degrees()
    {
        if (sprite == null) 
            yield break;

        float duration = 0.5f;
        float elapsed = 0f;

        Transform target = sprite.transform;

        Quaternion startRot = target.rotation;
        Quaternion endRot = Quaternion.Euler(0, 0, target.rotation.eulerAngles.z + 90);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            target.rotation = Quaternion.Slerp(startRot, endRot, elapsed / duration);
            yield return null;
        }

        target.rotation = endRot; 
    }

    private IEnumerator ReactivateAfterDelay(float delay)
    {
        Debug.Log("Successfully started Coroutine to Reactivate Leaf");
        animator.SetBool("isTriggered", true);
        yield return new WaitForSeconds(delay);

        activated = false;
        animator.SetBool("isTriggered", false);

        foreach (Collider2D col in colliders)
            col.enabled = true;

        if (sprite != null)
            sprite.color = new Color(1f, 1f, 1f, 1f);
        
    }
}
