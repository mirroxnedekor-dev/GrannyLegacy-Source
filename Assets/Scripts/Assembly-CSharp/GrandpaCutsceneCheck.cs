// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class GrandpaCutsceneCheck : MonoBehaviour
{
    public GameObject Cane;
    public GameObject Shooty;

    private void Start()
    {
        if (PlayerPrefs.GetInt("Grandpa") == 1)
        {
            Cane.SetActive(true);
        }
        else if (PlayerPrefs.GetInt("Grandpa") == 2)
        {
            Shooty.SetActive(true);
        }
    }
}