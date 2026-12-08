// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using UnityEngine.UI;

public class EndCam5 : MonoBehaviour
{
    public Image Black;
    public Gameovers GO;
    public AudioClip Laugh;
    public Transform GrannyPoint;

    public void Fade()
    {
        GO.Fadin = true;
    }

    public void FadeOut()
    {
        GO.Fadin = false;
    }

    public void GrannyLaugh()
    {
        AudioSource.PlayClipAtPoint(Laugh, GrannyPoint.position);
    }

    public void Send()
    {
        GO.EndProcess();
    }
}