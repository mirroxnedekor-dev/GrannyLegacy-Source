// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class TriggerFall : MonoBehaviour
{
    public bool Fell;
    public bool TriggerSound;
    public AudioClip Falls;
    public Rigidbody Rigidbody;
    public bool IsBumper;

    private void OnTriggerStay(Collider other)
    {
        if ((other.gameObject.tag == "Player" ||
             other.gameObject.layer == LayerMask.NameToLayer("Item") ||
             other.gameObject.tag == "arrow") && !Fell)
        {
            if (TriggerSound)
            {
                GetComponent<AudioSource>().PlayOneShot(Falls);
            }

            Fell = true;
            Rigidbody.isKinematic = false;
            Debug.Log("Falling");
        }

        if (other.gameObject.tag == "golv" && IsBumper && !Fell)
        {
            if (TriggerSound)
            {
                GetComponent<AudioSource>().PlayOneShot(Falls);
            }

            Fell = true;
            Rigidbody.isKinematic = false;
            Debug.Log("Falling");
        }
    }

    private void Start()
    {
        Rigidbody = GetComponent<Rigidbody>();
    }
}