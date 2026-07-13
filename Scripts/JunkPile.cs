using UnityEngine;

public class JunkPile : MonoBehaviour
{
    public int stage = 3;
    public SpriteRenderer spriteRenderer;
    public Sprite sprite3;
    public Sprite sprite2;
    public Sprite sprite1;
    public GameController gc;
    public GameObject magnet1;
    public GameObject magnet2;
    public GameObject magnet3;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        spriteRenderer.sprite = sprite3;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Advance()
    {
        if (stage < 0)
            return;

        stage--;
        if (stage == 2) {
            spriteRenderer.sprite = sprite2;
            magnet1.SetActive(true);
        } else if (stage == 1) {
            spriteRenderer.sprite = sprite1;
            magnet2.SetActive(true);
        } else if (stage == 0) {
            gc.StartAct3();
            magnet3.SetActive(true);
            gameObject.SetActive(false);
        }
        // a public method that when called:
        // decrements its personal value
        // switches to the next sprite
        // if value = 0, call a public method in GameController
        // see ActTransitionTrigger
    }
    
}
