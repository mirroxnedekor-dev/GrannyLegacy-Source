// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class Halloween_GrannyR : MonoBehaviour
{
    public Texture2D WitchTexture;
    public Texture2D BunnyTexture;
    public Texture2D MarchTexture;
    public Texture2D LGBTTexture;
    public Texture2D ChristmasTexture;
    public Texture2D ValentineTexture;
    public Texture_Changing TC;

    private void Update()
    {
        if (PlayerPrefs.GetInt("Holiday") == 5)
        {
            TC.Default = BunnyTexture;
        }
        else if (PlayerPrefs.GetInt("Holiday") == 6)
        {
            TC.Default = LGBTTexture;
        }
        else if (PlayerPrefs.GetInt("Holiday") == 4)
        {
            TC.Default = MarchTexture;
        }
        else if (PlayerPrefs.GetInt("Holiday") == 3)
        {
            TC.Default = ValentineTexture;
        }
        else if (PlayerPrefs.GetInt("Holiday") == 2)
        {
            TC.Default = ChristmasTexture;
        }
        else if (PlayerPrefs.GetInt("Holiday") == 1)
        {
            TC.Default = WitchTexture;
        }
    }
}