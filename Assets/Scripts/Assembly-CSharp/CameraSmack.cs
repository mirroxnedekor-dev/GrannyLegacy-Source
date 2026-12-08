// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class CameraSmack : MonoBehaviour
{
    public GameObject Camera;
    public GameObject Smacked;
    public GameObject SmackComponents;
    public GameObject OldTrigger;
    public GameObject ScreenMonitor;

    public void SmackCam()
    {
        Smacked.SetActive(true);
        SmackComponents.SetActive(true);
        Smacked.GetComponent<Animation>().Play("CameraBroken");
        OldTrigger.GetComponent<Collider>().enabled = false;
        ScreenMonitor.SetActive(false);
        Camera.SetActive(false);
    }
}