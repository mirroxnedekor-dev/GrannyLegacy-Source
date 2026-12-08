// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class Halloween_Granny : MonoBehaviour
{
    public Texture2D WitchTexture;
    public Texture2D LeprechaunTexture;
    public Texture2D BunnyTexture;
    public Texture2D ChristmasTexture;
    public Texture2D LGBTTexture;
    public Texture2D ValentineTexture;
    public Texture2D Granny;
    public Texture_Changing[] Ts;
    public GameObject Bat;
    public GameObject Candy;
    public GameObject Broom;
    public GameObject Arrow;

    private void Update()
    {
        if (PlayerPrefs.GetInt("Holiday") == 7)
        {
            foreach (Texture_Changing t in Ts)
            {
                t.Default = Granny;
            }

            Bat.SetActive(true);
            Broom.SetActive(false);
            Candy.SetActive(false);
            Arrow.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 6)
        {
            foreach (Texture_Changing t in Ts)
            {
                t.Default = LGBTTexture;
            }

            Bat.SetActive(true);
            Broom.SetActive(false);
            Candy.SetActive(false);
            Arrow.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 5)
        {
            foreach (Texture_Changing t in Ts)
            {
                t.Default = BunnyTexture;
            }

            Bat.SetActive(true);
            Broom.SetActive(false);
            Candy.SetActive(false);
            Arrow.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 4)
        {
            foreach (Texture_Changing t in Ts)
            {
                t.Default = LeprechaunTexture;
            }

            Bat.SetActive(true);
            Broom.SetActive(false);
            Candy.SetActive(false);
            Arrow.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 3)
        {
            foreach (Texture_Changing t in Ts)
            {
                t.Default = ValentineTexture;
            }

            Bat.SetActive(false);
            Broom.SetActive(false);
            Candy.SetActive(false);
            Arrow.SetActive(true);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 2)
        {
            foreach (Texture_Changing t in Ts)
            {
                t.Default = ChristmasTexture;
            }

            Bat.SetActive(false);
            Broom.SetActive(false);
            Candy.SetActive(true);
            Arrow.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 1)
        {
            foreach (Texture_Changing t in Ts)
            {
                t.Default = WitchTexture;
            }

            Bat.SetActive(false);
            Broom.SetActive(true);
            Candy.SetActive(false);
            Arrow.SetActive(false);
        }
        else
        {
            foreach (Texture_Changing t in Ts)
            {
                t.Default = Granny;
            }

            Bat.SetActive(true);
            Broom.SetActive(false);
            Candy.SetActive(false);
            Arrow.SetActive(false);
        }
    }
}