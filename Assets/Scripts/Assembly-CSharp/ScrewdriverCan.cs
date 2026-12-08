// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class ScrewdriverCan : MonoBehaviour
{
    public AudioSource Audio;
    public AudioClip Sound;
    public GameObject Screw;
    public bool Hit;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "arrow" && !Hit)
        {
            Audio.PlayOneShot(Sound);
            Screw.layer = LayerMask.NameToLayer("Item");
            gameObject.layer = LayerMask.NameToLayer("Default");
            Hit = true;
        }
    }
}