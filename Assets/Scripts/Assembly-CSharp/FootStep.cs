// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class FootStep : MonoBehaviour
{
    public AudioClip W1;
    public AudioClip W2;
    public AudioClip W3;
    public AudioClip W4;
    public AudioClip W5;
    public AudioClip W1M;
    public AudioClip W2M;
    public AudioClip W3M;
    public AudioClip W4M;
    public AudioClip W5M;
    public AudioClip O1;
    public AudioClip O2;
    public AudioClip O3;
    public AudioClip O4;
    public AudioClip O5;
    public AudioClip S1;
    public AudioClip S2;
    public AudioClip S3;
    public AudioClip S4;
    public AudioSource FeetManager;
    public bool Water;
    public bool Outside;
    public bool House;
    public AudioClip Snow1;
    public AudioClip Snow2;
    public AudioClip Snow3;
    public AudioClip Snow4;
    public AudioClip HGrass1;
    public AudioClip HGrass2;
    public AudioClip HGrass3;
    public AudioClip HGrass4;
    public Color FogColoring;
    public Color FogHollowed;
    public bool IsHollowed;
    public float HollowTimer;
    public float HollowFinalTimer = 35f;
    public float FadeSwitchHollow = 1.5f;
    public AudioClip WindBlow;

    public void PlaySound()
    {
        AudioClip[] array;
        if (House)
        {
            if (PlayerPrefs.GetInt("Textures") == 1)
            {
                array = new AudioClip[] { W1M, W2M, W3M, W4M, W5M };
            }
            else
            {
                array = new AudioClip[] { W1, W2, W3, W4, W5 };
            }
        }
        else if (Outside)
        {
            array = new AudioClip[] { O1, O2, O3, O4, O5 };
        }
        else if (Water)
        {
            array = new AudioClip[] { S1, S2, S3, S4 };
        }
        else
        {
            return;
        }

        FeetManager.PlayOneShot(array[Random.Range(0, array.Length)]);
    }

    private void Start()
    {
        if (PlayerPrefs.GetInt("Holiday") == 1)
        {
            O1 = HGrass1;
            O2 = HGrass2;
            O3 = HGrass3;
            O4 = HGrass4;
            O5 = HGrass1;
        }
        else if (PlayerPrefs.GetInt("Holiday") == 2)
        {
            O1 = Snow1;
            O2 = Snow2;
            O3 = Snow3;
            O4 = Snow4;
            O5 = Snow1;
        }
    }

    private void Update()
    {
        if (PlayerPrefs.GetInt("Diff") == 6)
        {
            if (IsHollowed)
            {
                HollowTimer += Time.deltaTime;
                if (HollowTimer >= 7f)
                {
                    HollowTimer = 0f;
                    IsHollowed = false;
                }
            }
            else
            {
                HollowTimer += Time.deltaTime;
                if (HollowTimer >= HollowFinalTimer)
                {
                    HollowTimer = 0f;
                    FeetManager.PlayOneShot(WindBlow);
                    IsHollowed = true;
                }
            }

            Color color = IsHollowed ? FogHollowed : Color.black;
            FogColoring = Color.Lerp(FogColoring, color, Time.deltaTime * FadeSwitchHollow);
            if (Vector4.Distance(FogColoring, color) < 0.001f)
            {
                FogColoring = color;
            }
            RenderSettings.fogColor = FogColoring;
        }
    }
}