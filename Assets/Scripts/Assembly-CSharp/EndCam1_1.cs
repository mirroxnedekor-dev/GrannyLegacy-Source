// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using UnityEngine.UI;

public class EndCam1_1 : MonoBehaviour
{
    public GameObject BloodScreen;
    public GameObject BloodImpact1;
    public GameObject BloodImpact2;
    public GameObject BloodOnGroundNear;
    public Image Black;
    public GameObject Cam2;
    public Gameovers GO;

    public void BloodImpactInitial()
    {
        BloodImpact1.SetActive(true);
    }

    public void BloodOnTheGroundAppears()
    {
        BloodOnGroundNear.SetActive(true);
    }

    public void BloodSc()
    {
        BloodScreen.SetActive(true);
        BloodImpact2.SetActive(true);
    }

    public void CamSwitch()
    {
        Cam2.SetActive(true);
    }

    public void Fade()
    {
        GO.Fadin = true;
    }

    public void FadeOut()
    {
        GO.Fadin = false;
    }
}