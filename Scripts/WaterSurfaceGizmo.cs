using UnityEngine;

public class WaterSurfaceGizmo : MonoBehaviour
{
    private void OnDrawGizmos() {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(transform.position, GetComponent<Collider2D>().bounds.size);
    }
}