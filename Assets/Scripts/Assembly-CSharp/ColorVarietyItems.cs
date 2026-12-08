// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class ColorVarietyItems : MonoBehaviour
{
    public Material Material;
    public Texture2D White;
    public Texture2D Brown;
    public Texture2D Grey;
    public Texture2D Blue;
    public Texture2D Green;
    public Texture2D Orange;
    public Texture2D Yellow;
    public Texture2D Red;
    public Texture2D Purple;
    public Texture2D Pink;
    public Texture2D Rainbow;
    public Texture2D NM;
    public string ItemColoredPref;

    private void Update()
    {
        if (PlayerPrefs.GetInt(ItemColoredPref) != 0)
        {
            if (PlayerPrefs.GetInt(ItemColoredPref) == 1)
            {
                Material.mainTexture = Brown;
            }
            else if (PlayerPrefs.GetInt(ItemColoredPref) == 2)
            {
                Material.mainTexture = Grey;
            }
            else if (PlayerPrefs.GetInt(ItemColoredPref) == 3)
            {
                Material.mainTexture = Blue;
            }
            else if (PlayerPrefs.GetInt(ItemColoredPref) == 4)
            {
                Material.mainTexture = Green;
            }
            else if (PlayerPrefs.GetInt(ItemColoredPref) == 5)
            {
                Material.mainTexture = Orange;
            }
            else if (PlayerPrefs.GetInt(ItemColoredPref) == 6)
            {
                Material.mainTexture = Yellow;
            }
            else if (PlayerPrefs.GetInt(ItemColoredPref) == 7)
            {
                Material.mainTexture = Red;
            }
            else if (PlayerPrefs.GetInt(ItemColoredPref) == 8)
            {
                Material.mainTexture = Purple;
            }
            else if (PlayerPrefs.GetInt(ItemColoredPref) == 9)
            {
                Material.mainTexture = Pink;
            }
            else if (PlayerPrefs.GetInt(ItemColoredPref) == 10)
            {
                Material.mainTexture = Rainbow;
            }
        }
        else if (PlayerPrefs.GetInt("Textures") != 0)
        {
            Material.mainTexture = NM;
        }
        else
        {
            Material.mainTexture = White;
            Destroy(GetComponent<ColorVarietyItems>());
        }
    }
}