// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class ObjectsHalloween : MonoBehaviour
{
    public Texture2D Halloween;
    public Material M;

    private void Start()
    {
        if (PlayerPrefs.GetInt("Holiday") == 1)
        {
            M.mainTexture = Halloween;
        }
        else
        {
            Destroy(GetComponent<ObjectsHalloween>());
        }
    }
}