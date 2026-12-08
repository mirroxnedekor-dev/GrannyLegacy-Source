// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using UnityEngine.UI;

public class EndCam2 : MonoBehaviour
{
    public Image Black;
    public Animation Granny;
    public Gameovers GO;
    public GuillotineAnim GAnim;

    public void Fade()
    {
        GO.Fadin = true;
    }

    public void FadeOut()
    {
        GO.Fadin = false;
    }

    public void GrannyComes()
    {
        Granny.CrossFade("GameOver_GuillotineStare");
    }

    public void GrannyPull()
    {
        Granny.CrossFade("GameOver_GuillotinePull");
    }

    public void GuillotineAction()
    {
        GAnim.Start1();
    }

    public void Send()
    {
        GO.EndProcess();
    }
}