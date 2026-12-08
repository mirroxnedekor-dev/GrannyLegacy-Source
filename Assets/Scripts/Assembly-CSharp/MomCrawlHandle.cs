// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class MomCrawlHandle : MonoBehaviour
{
    public GameObject SpiderKey;
    public GameObject MomDisable;
    public EnemyController EnemyController;

    public void DetachKey()
    {
        if (PlayerPrefs.GetInt("CURVERSION") == 8)
        {
            SpiderKey.transform.parent = null;
        }
        else if (PlayerPrefs.GetInt("CURVERSION") != 8)
        {
            SpiderKey.gameObject.SetActive(false);
            SpiderKey.transform.parent = null;
        }
    }

    public void MomOFF()
    {
        MomDisable.SetActive(false);
        EnemyController.PutDownMom = false;
    }
}