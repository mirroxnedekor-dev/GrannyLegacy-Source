// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class MonitorSubBasement : MonoBehaviour
{
    public AudioSource Audio;
    public GameObject CameraTarget;
    public Renderer Screen;

    public void HitSwitch()
    {
        if (CameraTarget.activeSelf)
        {
            CameraTarget.SetActive(false);
            Screen.enabled = false;
        }
        else
        {
            CameraTarget.SetActive(true);
            Screen.enabled = true;
        }
        Audio.Play();
    }
}