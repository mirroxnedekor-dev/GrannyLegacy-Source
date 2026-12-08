// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class WaterSplash : MonoBehaviour
{
    public bool CanSplash = true;
    public AudioSource Audio;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player" && CanSplash)
        {
            CanSplash = false;
            Audio.Play();
        }
    }
}