// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class SkullTrigger : MonoBehaviour
{
    public SkeletonBarf sb;

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player" && sb.barfing && GetComponent<BoxCollider>().enabled)
        {
            sb.BarfScreenOccur();
            GetComponent<BoxCollider>().enabled = false;
        }
    }
}