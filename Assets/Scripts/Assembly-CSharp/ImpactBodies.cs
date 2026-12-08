// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class ImpactBodies : MonoBehaviour
{
    public float RadiusImpact = 20f;
    public float PushImpact = 15f;

    private void Start()
    {
        foreach (Collider col in Physics.OverlapSphere(transform.position, RadiusImpact))
        {
            Rigidbody rb = col.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Vector3 dir = (col.transform.position - transform.position).normalized;
                rb.AddForce(dir * PushImpact, ForceMode.Impulse);
            }
        }
    }
}