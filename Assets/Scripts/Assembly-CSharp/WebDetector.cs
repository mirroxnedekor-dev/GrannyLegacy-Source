// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class WebDetector : MonoBehaviour
{
    public MobileFPS FPS;
    public AudioClip WebEnter;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "WebTrap")
        {
            AudioSource.PlayClipAtPoint(WebEnter, transform.position);
            FPS.InWeb = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.name == "WebTrap")
        {
            FPS.InWeb = false;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.name == "WebTrap")
        {
            FPS.InWeb = true;
        }
    }
}