// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class KickHatch : MonoBehaviour
{
    public AudioClip KickSound;
    public bool Kicked;
    public bool ISYet;
    public GameObject Trigger;
    public float MoveLimit = 2f;
    public float MoveSpeed = 2f;
    private float XStartPosition;
    private Rigidbody rb;

    private void FixedUpdate()
    {
        if (Kicked)
        {
            if (Mathf.Abs(transform.position.x - XStartPosition) >= MoveLimit)
            {
                Kicked = false;
            }
            rb.AddForce(Vector3.right * MoveSpeed);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player" && !Kicked && !ISYet)
        {
            foreach (Collider collider in Physics.OverlapSphere(Trigger.transform.position, 5f))
            {
                if (collider.gameObject.name == "HatchSpiderCellar")
                {
                    Rigidbody component = collider.gameObject.GetComponent<Rigidbody>();
                    if (component != null)
                    {
                        component.isKinematic = false;
                        Vector3 normalized = (collider.transform.position - transform.position).normalized;
                        component.AddForce(normalized * 3f, ForceMode.Impulse);
                    }
                }
            }
            Trigger.SetActive(true);
            GetComponent<AudioSource>().PlayOneShot(KickSound);
            Kicked = true;
            ISYet = true;
            rb.isKinematic = false;
        }
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        XStartPosition = transform.position.x;
    }
}