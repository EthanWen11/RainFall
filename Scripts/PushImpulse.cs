using UnityEngine;
using System.Collections;

public class PushableImpulse : MonoBehaviour
{
    [Header("Impulse Settings")]
    public Vector2 impulseDirection = Vector2.up;
    public float impulseStrength = 10f;
    public GameController gc;

    private Rigidbody2D rb;
    private Coroutine yeetRoutine;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (gc == null)
            return;

        if (gc.currentAct == 1 && yeetRoutine == null)
        {
            yeetRoutine = StartCoroutine(YeetLoop(3f));
        }

        if (gc.currentAct != 1 && yeetRoutine != null)
        {
            StopCoroutine(yeetRoutine);
            yeetRoutine = null;
        }
    }

    public void ApplyImpulse()
    {
        if (rb == null) return;

        Vector2 dir = impulseDirection.normalized;
        rb.AddForce(dir * impulseStrength, ForceMode2D.Impulse);
    }

    private IEnumerator YeetLoop(float delay)
    {
        while (true)
        {
            yield return new WaitForSeconds(delay);
            ApplyImpulse();
        }
    }
}