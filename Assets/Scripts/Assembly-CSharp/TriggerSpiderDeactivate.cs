// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class TriggerSpiderDeactivate : MonoBehaviour
{
    public SpiderJumpscare SJ;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player" && SJ.AbleToSpider)
        {
            SJ.SpiderTimerOff();
        }
    }
}