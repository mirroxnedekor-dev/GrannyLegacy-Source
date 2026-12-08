// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class ChristmasTexturesSetup : MonoBehaviour
{
    public Material Material;
    public Texture2D Default;
    public Texture2D NM;
    public Texture2D DefaultSnow;
    public Texture2D DefaultHalloween;
    public Texture2D DefaultSand;
    public Texture2D DefaultGrass;

    private void Update()
    {
        if (PlayerPrefs.GetInt("Textures") == 1)
        {
            Material.mainTexture = NM;
        }
        else if (PlayerPrefs.GetInt("Holiday") == 7 || PlayerPrefs.GetInt("Holiday") == 6)
        {
            Material.mainTexture = DefaultSand;
        }
        else if (PlayerPrefs.GetInt("Holiday") == 5)
        {
            Material.mainTexture = DefaultGrass;
        }
        else if (PlayerPrefs.GetInt("Holiday") == 4 || PlayerPrefs.GetInt("Holiday") == 3)
        {
            Material.mainTexture = Default;
        }
        else if (PlayerPrefs.GetInt("Holiday") == 2)
        {
            Material.mainTexture = DefaultSnow;
        }
        else if (PlayerPrefs.GetInt("Holiday") == 1)
        {
            Material.mainTexture = DefaultHalloween;
        }
        else
        {
            Material.mainTexture = Default;
        }
    }
}