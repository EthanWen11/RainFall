using UnityEngine;
using Unity.Cinemachine;

public class ChangeCinemachineCollider : MonoBehaviour
{
    public CinemachineCamera virtualCam;   // NEW TYPE FOR CM 3.x
    private CinemachineConfiner2D confiner;

    public Collider2D act1Collider;
    public Collider2D act2Collider;

    void Awake()
    {
        confiner = virtualCam.GetComponent<CinemachineConfiner2D>();
    }

    public void SwitchToAct1()
    {
        confiner.BoundingShape2D = act1Collider;   // NEW FIELD NAME
        confiner.InvalidateBoundingShapeCache();
    }

    public void SwitchToAct2()
    {
        confiner.BoundingShape2D = act2Collider;
        confiner.InvalidateBoundingShapeCache();
    }
}
