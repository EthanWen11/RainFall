using UnityEngine;
using System.Collections;

public class Lever : MonoBehaviour
{
    public Leaf[] connectedLeaves;
    public PushableImpulse[] connectedImpulses;
    private bool activated = false;
    public bool touchMeNot;
    public Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (animator == null) {
            animator = GetComponentInChildren<Animator>();
            Debug.Log("Leaf animator found on: " + animator?.gameObject.name);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other) {
        Debug.Log($"Lever {name} triggered by {other.name}");
        if (!activated && other.CompareTag("Player")) {
            activated = true;
            if (animator != null) {
                Debug.Log("Leaf is deactivating... animator = " + animator);
                animator.SetBool("Activated", true);
            }
            Debug.Log($"Lever {name} activating Leaf targets...");
            foreach (Leaf leaf in connectedLeaves) {
                if (leaf != null) {
                    if (leaf.touchMeNot) {
                        StartCoroutine(TinyDelayBeforeDeactivate(leaf));
                    } else {
                        leaf.Deactivate();
                    }
                    Debug.Log($"Lever {name} successfully called Deactivate on {leaf.name}");
                }
            }
            foreach (PushableImpulse impulse in connectedImpulses) {
                if (impulse != null) {
                    impulse.ApplyImpulse();
                }
            }
            if (touchMeNot) {
                StartCoroutine(ReactivateAfterDelay(3f));
            }
        }
    }

    private IEnumerator TinyDelayBeforeDeactivate(Leaf leaf)
    {
        yield return new WaitForSeconds(1.5f);
        leaf.Deactivate();
        Debug.Log("Successfully called Deactivate on Touch Me Not!");
    }

    private IEnumerator ReactivateAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        activated = false;

        if(animator != null)
            animator.SetBool("Activated", false);
    }

}
