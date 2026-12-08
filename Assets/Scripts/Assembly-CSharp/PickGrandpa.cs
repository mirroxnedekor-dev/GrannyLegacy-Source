// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class PickGrandpa : MonoBehaviour
{
    public AI_Grandpa AI;

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Shotgun2")
        {
            if (!AI.IsDying)
            {
                AI.Shotgun.SetActive(true);
                Destroy(other.gameObject);
            }
        }
    }
}