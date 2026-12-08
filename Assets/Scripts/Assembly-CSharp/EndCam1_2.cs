// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using UnityEngine.UI;

public class EndCam1_2 : MonoBehaviour
{
    public void Fade()
    {
        GO.Fadin = true;
    }

    public void FadeOut()
    {
        GO.Fadin = false;
    }

    public void GrandpaReposition()
    {
        GO.BasementSwitchGrandpaPosition();
    }

    public void GrannyComes()
    {
        AnimGranny.Play("GameOver_EatingPlayer");
        AnimGranny["GameOver_EatingPlayer"].speed = 3f;
        Granny.transform.position = EatingPosition.position;
        Granny.transform.rotation = EatingPosition.rotation;
        Granny.SetActive(true);

        for (int i = 0; i < GO.GrannyWPs.Length; i++)
        {
            GO.GrannyWPs[i].enabled = false;
        }

        GO.Creepyteeth.SetActive(true);
        GO.Oldteeth.SetActive(false);
    }

    public Image Black;
    public GameObject Granny;
    public Animation AnimGranny;
    public Transform EatingPosition;
    public Gameovers GO;

    public void Send()
    {
        GO.EndProcess();
    }

}