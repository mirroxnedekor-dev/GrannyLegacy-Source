// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class Texture_Changing : MonoBehaviour
{
    public Material Material;
    public Texture Default;
    public Texture DefaultNM;

    private void Start()
    {
        if (PlayerPrefs.GetInt("Textures") == 1)
        {
            Material.mainTexture = DefaultNM;
        }
        else
        {
            Material.mainTexture = Default;
        }
    }

    private void Update()
    {
        if (PlayerPrefs.GetInt("Textures") == 1)
        {
            Material.mainTexture = DefaultNM;
        }
        else
        {
            Material.mainTexture = Default;
        }
    }
}