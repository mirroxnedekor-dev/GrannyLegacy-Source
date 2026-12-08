// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class FlashTorch1 : MonoBehaviour
{
    public GameObject[] Flash;

    private void Start()
    {
        if (PlayerPrefs.GetInt("FlashL") == 1)
        {
            foreach (GameObject gameObject in Flash)
            {
                gameObject.SetActive(true);
            }
        }
    }
}