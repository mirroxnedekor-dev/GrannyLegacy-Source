// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class Enter_SC : MonoBehaviour
{
    public BGManager BG;
    public bool Entered_SC;
    public Exit_SC ExitSC1;
    public Exit_SC ExitSC2;
    public WaterSplash WaterSplash;
    public AudioSource Mom1;
    public AudioSource Mom2;
    public AudioSource Mom3;
    public GameObject MomMesh;
    public Eyes_Granny EnemyEyes1;
    public Eyes_Grandpa EnemyEyes2;
    public FallingHolder FH;
    public WaterSplash WS;
    public Renderer HatChristmas;
    public Renderer HalloweenHat;
    public Renderer Glasses;
    public Renderer Lepra;
    public Renderer Valentines;
    public Renderer Bunny;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player" && !Entered_SC)
        {
            Entered_SC = true;
            BG.InCellar = true;
            BG.InAttic = false;
            BG.InOutside = false;
            BG.InHouse = false;
            ExitSC1.Exited_SC = false;
            ExitSC2.Exited_SC = false;
            MomMesh.SetActive(true);
            Mom1.mute = false;
            Mom2.mute = false;
            Mom3.mute = false;
            WaterSplash.CanSplash = true;
            WS.CanSplash = true;

            if (EnemyEyes1.IsChasing)
            {
                EnemyEyes1.TimerStopVision = 100f;
            }
            if (EnemyEyes2.IsChasing)
            {
                EnemyEyes2.TimerStopVision = 100f;
            }

            if (PlayerPrefs.GetInt("Holiday") == 7 || PlayerPrefs.GetInt("Holiday") == 6)
            {
                Glasses.enabled = true;
                HalloweenHat.enabled = false;
            }
            else if (PlayerPrefs.GetInt("Holiday") == 5)
            {
                Bunny.enabled = true;
                HalloweenHat.enabled = false;
            }
            else if (PlayerPrefs.GetInt("Holiday") == 4)
            {
                Lepra.enabled = true;
                HalloweenHat.enabled = false;
            }
            else if (PlayerPrefs.GetInt("Holiday") == 3)
            {
                Valentines.enabled = true;
                HalloweenHat.enabled = false;
            }
            else if (PlayerPrefs.GetInt("Holiday") == 2)
            {
                HatChristmas.enabled = true;
                HalloweenHat.enabled = false;
            }

            if (PlayerPrefs.GetInt("Holiday") == 1)
            {
                HatChristmas.enabled = false;
                HalloweenHat.enabled = true;
            }
            else if (PlayerPrefs.GetInt("Holiday") == 0)
            {
            }
        }
    }
}