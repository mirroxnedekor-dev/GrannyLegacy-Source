// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using UnityEngine.UI;

public class BGManager : MonoBehaviour
{
    public GameObject MusicG;
    public Toggle Music;
    public AudioSource Attic;
    public AudioSource Outside;
    public AudioSource House;
    public AudioSource Cellar;
    public AudioSource HouseMusic;
    public AudioSource CellarMusic;
    public AudioSource ChaseNormal;
    public AudioSource ChaseMom;
    public WindowJumping WJ;
    public bool CanFade;
    public bool InAttic;
    public bool InHouse;
    public bool InOutside;
    public bool InCellar;
    public float Speed;
    public float MaxHouse = 0.7f;
    public float MaxAttic = 0.7f;
    public float MaxOutside = 0.7f;
    public float MaxCellar = 0.5f;
    public float MaxHouseMusic = 0.3f;
    public float MaxCellarMusic = 0.4f;
    public bool MomHunting;
    public bool GrannyHunting;
    public float MaxMom = 0.7f;
    public float MaxGranny = 0.8f;
    public float FadeBackBG;
    public float SpeedChaseFade = 2.0f;
    public AudioSource FanNoise;

    private void Start()
    {
        if (PlayerPrefs.GetInt("Music") == 1)
        {
            Music.isOn = true;
            MusicG.SetActive(true);
        }
        else if (PlayerPrefs.GetInt("Music") == 0)
        {
            Music.isOn = false;
            MusicG.SetActive(false);
        }
    }

    private void Update()
    {
        if (GrannyHunting)
        {
            if (ChaseNormal.volume < MaxGranny)
            {
                ChaseNormal.volume += SpeedChaseFade * Time.deltaTime;
            }
            if (!ChaseNormal.isPlaying)
            {
                ChaseNormal.Play();
            }
        }
        else
        {
            ChaseNormal.volume -= SpeedChaseFade * Time.deltaTime;
            if (ChaseNormal.isPlaying && ChaseNormal.volume == 0f)
            {
                ChaseNormal.Stop();
            }
        }

        if (MomHunting)
        {
            if (ChaseMom.volume < MaxMom)
            {
                ChaseMom.volume += SpeedChaseFade * Time.deltaTime;
            }
            if (!ChaseMom.isPlaying)
            {
                ChaseMom.Play();
            }
        }
        else
        {
            ChaseMom.volume -= SpeedChaseFade * Time.deltaTime;
            if (ChaseMom.isPlaying && ChaseMom.volume == 0f)
            {
                ChaseMom.Stop();
            }
        }

        FanNoise.mute = !InAttic;

        if (CanFade)
        {
            if (!InCellar)
            {
                if (GrannyHunting)
                {
                    if (HouseMusic.volume > 0f)
                    {
                        HouseMusic.volume -= FadeBackBG * 0.4f * Time.deltaTime;
                    }
                }
                else
                {
                    if (HouseMusic.volume < MaxHouseMusic)
                    {
                        HouseMusic.volume += MaxHouseMusic * FadeBackBG * Time.deltaTime;
                    }
                }

                if (CellarMusic.volume > 0f)
                {
                    CellarMusic.volume -= FadeBackBG * 0.4f * Time.deltaTime;
                }
            }
            else if (MomHunting)
            {
                if (HouseMusic.volume > 0f)
                {
                    HouseMusic.volume -= Speed * 0.4f * Time.deltaTime;
                }
                if (CellarMusic.volume > 0f)
                {
                    CellarMusic.volume -= Speed * 0.4f * Time.deltaTime;
                }
            }
            else
            {
                if (HouseMusic.volume > 0f)
                {
                    HouseMusic.volume -= FadeBackBG * 0.4f * Time.deltaTime;
                }
                if (CellarMusic.volume < MaxCellarMusic)
                {
                    CellarMusic.volume += MaxCellarMusic * FadeBackBG * Time.deltaTime;
                }
            }

            if (InAttic)
            {
                WJ.WentOutside = false;
                if (Attic.volume < MaxAttic)
                {
                    Attic.volume += MaxAttic * Speed * Time.deltaTime;
                }
                if (House.volume > 0f)
                {
                    House.volume -= Speed * 0.4f * Time.deltaTime;
                }
                if (Outside.volume > 0f)
                {
                    Outside.volume -= Speed * 0.4f * Time.deltaTime;
                }
                if (Cellar.volume > 0f)
                {
                    Cellar.volume -= Speed * 0.4f * Time.deltaTime;
                }
            }
            else if (InHouse)
            {
                WJ.WentOutside = false;
                if (House.volume < MaxHouse)
                {
                    House.volume += MaxHouse * Speed * Time.deltaTime;
                }
                if (Attic.volume > 0f)
                {
                    Attic.volume -= Speed * 0.4f * Time.deltaTime;
                }
                if (Outside.volume > 0f)
                {
                    Outside.volume -= Speed * 0.4f * Time.deltaTime;
                }
                if (Cellar.volume > 0f)
                {
                    Cellar.volume -= Speed * 0.4f * Time.deltaTime;
                }
            }
            else if (InOutside)
            {
                WJ.WentOutside = true;
                if (Outside.volume < MaxOutside)
                {
                    Outside.volume += MaxOutside * Speed * Time.deltaTime;
                }
                if (Attic.volume > 0f)
                {
                    Attic.volume -= Speed * 0.4f * Time.deltaTime;
                }
                if (House.volume > 0f)
                {
                    House.volume -= Speed * 0.4f * Time.deltaTime;
                }
                if (Cellar.volume > 0f)
                {
                    Cellar.volume -= Speed * 0.4f * Time.deltaTime;
                }
            }
            else if (InCellar)
            {
                WJ.WentOutside = false;
                if (Cellar.volume < MaxCellar)
                {
                    Cellar.volume += MaxCellar * Speed * Time.deltaTime;
                }
                if (Outside.volume > 0f)
                {
                    Outside.volume -= Speed * 0.4f * Time.deltaTime;
                }
                if (Attic.volume > 0f)
                {
                    Attic.volume -= Speed * 0.4f * Time.deltaTime;
                }
                if (House.volume > 0f)
                {
                    House.volume -= Speed * 0.4f * Time.deltaTime;
                }
            }
        }

        if (!Music.isOn)
        {
            PlayerPrefs.SetInt("Music", 0);
            PlayerPrefs.Save();
            MusicG.SetActive(false);
        }
        else
        {
            MusicG.SetActive(true);
            PlayerPrefs.SetInt("Music", 1);
            PlayerPrefs.Save();
        }
    }
}