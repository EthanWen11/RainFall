using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class HeadSurfaceChecker : MonoBehaviour
{
    public Player player;
    private Collider2D col;
    public float waterLevel;
    public GameObject waterSurface;

    private void Awake() {
        col = GetComponent<Collider2D>();
        waterLevel = waterSurface.transform.position.y;
    }

    private void Update() {
        if (transform.position.y > waterLevel + 0.02f) {
            player.headAboveWater = true;
            // Debug.Log("HEAD ABOVE WATER, Player atSurface: " + player.atSurface + "Player isSwimming: " + player.isSwimming);
        }
        else if (transform.position.y < waterLevel - 0.02f) {
            player.headAboveWater = false;
            // Debug.Log("HEAD BELOW WATER, Player atSurface: " + player.atSurface + "Player isSwimming: " + player.isSwimming);
        }
    }

    private void OnDrawGizmos() {
        Collider2D c = GetComponent<Collider2D>();
        if (c == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(c.bounds.center, c.bounds.size);
    }
}
