// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class SpiderAggro : MonoBehaviour
{
    public AtticSpider AtticSpider;
    public bool StopAggro;

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player" && !AtticSpider.MeatGoes && !AtticSpider.isEating && !StopAggro)
        {
            AtticSpider.GetMad();
        }
    }
}