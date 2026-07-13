using UnityEngine;

public class RainFollowCamera : MonoBehaviour
{
    public Camera mainCamera;
    public float offsetY = 5f; // slightly above the camera view
    public float waterLevel = -41.4f;

    public ParticleSystem ps;
    public GameController gc;

    void Start()
    {
        ps = GetComponent<ParticleSystem>();

        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    void LateUpdate()
    {
        if (!mainCamera) return;

        // Center the particle system on the camera
        Vector3 camPos = mainCamera.transform.position;
        transform.position = new Vector3(camPos.x, camPos.y + offsetY, 0);

        // ignore particle system logic unless during act 2
        if (gc.currentAct != 2)
        {
            if (ps.isPlaying) ps.Stop();
            return;
        }

        // if y position is below water level, disable the particle system, else enable
        if (transform.position.y < waterLevel)
        {
            if (ps.isPlaying) ps.Stop();
        }
        else
        {
            if (!ps.isPlaying) ps.Play();
        }
    }
}
