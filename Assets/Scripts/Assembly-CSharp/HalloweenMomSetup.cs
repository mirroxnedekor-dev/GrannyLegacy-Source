// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class HalloweenMomSetup : MonoBehaviour
{
    public Texture2D MomHalloween;
    public Texture2D MomHalloweenAngry;
    public Texture2D MomCH;
    public Texture2D MomCHAngry;
    public Texture2D MomLava;
    public Texture2D MomLavaAngry;
    public AI_MomSpider AI;
    public GameObject CA;
    public Texture_Changing[] Ts;
    public Texture2D Halloween;
    public GameObject HalloweenWebs;
    public GameObject Easter;
    public GameObject June;
    public GameObject September;
    public GameObject Valentines;
    public GameObject March;
    public GameObject Presents;
    public GameObject EasterEggs;
    public GameObject GrandpaGingerBread;
    public SpecialEffectsManager SEM;

    private void Start()
    {
        if (PlayerPrefs.GetInt("Holiday") == 7)
        {
            CA.SetActive(false);
            June.SetActive(true);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 6)
        {
            CA.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 5)
        {
            CA.SetActive(false);
            Easter.SetActive(true);
            if (PlayerPrefs.GetInt("Diff") == 3 || PlayerPrefs.GetInt("Diff") == 4 || PlayerPrefs.GetInt("Diff") == 5)
            {
                EasterEggs.SetActive(false);
            }
        }
        else if (PlayerPrefs.GetInt("Holiday") == 4)
        {
            CA.SetActive(false);
            March.SetActive(true);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 3)
        {
            CA.SetActive(false);
            Valentines.SetActive(true);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 2)
        {
            AI.MomNormal = MomCH;
            AI.MomAngry = MomCHAngry;
        }
        else if (PlayerPrefs.GetInt("Holiday") == 1)
        {
            AI.MomNormal = MomHalloween;
            AI.MomAngry = MomHalloweenAngry;
            CA.SetActive(false);

            foreach (Texture_Changing t in Ts)
            {
                t.Default = Halloween;
            }

            HalloweenWebs.SetActive(true);
        }

        if (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2)
        {
            GrandpaGingerBread.SetActive(true);
        }
        else
        {
            GrandpaGingerBread.SetActive(false);
        }

        if (SEM.lavaAtmosphereOn)
        {
            AI.MomNormal = MomLava;
            AI.MomAngry = MomLavaAngry;
        }
    }
}