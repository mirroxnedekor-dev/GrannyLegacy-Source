// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class QueerEnergy : MonoBehaviour
{
    public Rigidbody rigid;
    public GameObject bumpEffect;

    private void OnCollisionEnter(Collision collision)
    {
        float speed = Random.Range(4f, 15f);
        Vector3 dir = rigid.velocity.normalized;
        Vector3 normal = collision.contacts[0].normal;
        Vector3 bounce = Vector3.Reflect(dir, normal) + Random.insideUnitSphere * 0.6f;
        bounce = bounce.normalized;

        if (bounce.y < -0.1f)
        {
            bounce.y = -0.1f;
        }
        else if (bounce.y > 0.1f)
        {
            bounce.y = 0.1f;
        }

        rigid.velocity = new Vector3(bounce.x, bounce.y * 4f * speed, bounce.z * 4f * speed);
        Instantiate(bumpEffect, transform.position, transform.rotation);
        Random.Range(0, 100);
    }

    private void Start()
    {
        rigid.freezeRotation = true;
        Vector3 dir = Random.onUnitSphere;
        if (dir.y < 0.1f)
        {
            dir.y = 0.1f;
        }
        else if (dir.y > 0.5f)
        {
            dir.y = 0.5f;
        }

        rigid.AddForce(dir * 8f, ForceMode.VelocityChange);
    }

    private void Update()
    {
        if (rigid.velocity.magnitude < 1f)
        {
            Vector3 dir = Random.onUnitSphere;
            if (dir.y < -0.1f)
            {
                dir.y = -0.1f;
            }
            else if (dir.y > 0.1f)
            {
                dir.y = 0.1f;
            }

            rigid.velocity = dir * 10f;
        }

        if (rigid.velocity.sqrMagnitude > 0.1f)
        {
            transform.forward = rigid.velocity.normalized;
        }
    }
}