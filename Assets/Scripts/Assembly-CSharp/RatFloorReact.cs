// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class RatFloorReact : MonoBehaviour
{
    public AudioClip Scream;
    public Animator Anim;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "golv" || other.gameObject.tag == "Noice")
        {
            AudioSource.PlayClipAtPoint(Scream, transform.position);
            Anim.Play("RatDropped");
        }
    }
}