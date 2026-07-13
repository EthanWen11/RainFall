using UnityEngine;

public class AirBubble : MonoBehaviour
{
    public Player player;
    public SpriteRenderer bubbleRender;

    public float totalAir = 100f;
    public float currentAir = 100f;
    private float depletionDuration = 6f;

    public Animator animator;

    void Start() {
        animator = player.GetComponent<Animator>();
    }

    void Update() {
        if (!player.isSwimming && !player.atSurface && !player.atBubble)
            return;

        float airLossPerSecond = totalAir / depletionDuration;
        float airGainPerSecond = airLossPerSecond * 4f;
        
        // check if the player is at the surface or touching a bubble maker
        if (player.atSurface || player.atBubble) { 
            currentAir = totalAir; 

            transform.localScale = Vector3.one;
        } else {
            currentAir -= airLossPerSecond * Time.deltaTime; 
            
            float airRatio = currentAir / totalAir;
            transform.localScale = new Vector3(airRatio, airRatio, 1f); 
        }
        currentAir = Mathf.Clamp(currentAir, 0f, totalAir);
        // Debug.Log("Current Air: " + currentAir + "/100");
        if (currentAir <= 0 && !player.isBeingPulled) {
            // Debug.Log("Out of Air!");
            player.GetPulledToCheckpoint();
        }
    }

    void LateUpdate()
    {
        bool isSwimming = animator.GetBool("isSwimming");
        bool isTreading = animator.GetBool("isTreading");
        if (isSwimming && !isTreading)
        {
            bubbleRender.enabled = true;
        } else {
            bubbleRender.enabled = false;
        }
        if (player.facingRight) {
            transform.localPosition = new Vector3(0.75f, -1f, 0f);
        } else {
            transform.localPosition = new Vector3(-0.75f, -1f, 0f);
        }
    }

}
