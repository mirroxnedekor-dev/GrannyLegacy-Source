// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class Exit_SC : MonoBehaviour
{
    public BGManager BG;
    public bool Exited_SC = true;
    public Enter_SC EnterSC;
    public Exit_SC Other_ExitSC;
    public AudioSource Mom1;
    public AudioSource Mom2;
    public AudioSource Mom3;
    public GameObject MomMesh;
    public AI_MomSpider AI;
    public WaterSplash WSplash;
    public Renderer HatChristmas;
    public Renderer HalloweenHat;
    public Renderer Glasses;
    public Renderer Lepra;
    public Renderer Valentines;
    public Renderer Bunny;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player" && !Exited_SC)
        {
            if (AI.IsChasing)
            {
                AI.StopChase();
            }

            Exited_SC = true;
            MomMesh.SetActive(false);
            Mom1.mute = true;
            Mom2.mute = true;
            Mom3.mute = true;
            BG.InCellar = false;
            BG.InAttic = false;
            BG.InOutside = false;
            BG.InHouse = true;
            WSplash.CanSplash = false;
            EnterSC.Entered_SC = false;
            Other_ExitSC.Exited_SC = true;
            HatChristmas.enabled = false;
            HalloweenHat.enabled = false;
            Glasses.enabled = false;
            Lepra.enabled = false;
            Valentines.enabled = false;
            Bunny.enabled = false;
        }
    }

    public void StopNewDay()
    {
        Exited_SC = true;
        Other_ExitSC.Exited_SC = true;
        EnterSC.Entered_SC = false;
        WSplash.CanSplash = false;
        MomMesh.SetActive(false);
        Mom1.mute = true;
        Mom2.mute = true;
        Mom3.mute = true;
    }
}