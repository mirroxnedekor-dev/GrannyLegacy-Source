// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class PickGranny : MonoBehaviour
{
    public AI_Granny AI;

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.name == "Crossbow" && PlayerPrefs.GetInt("GrannyWP") == 1)
        {
            if (!AI.IsDying)
            {
                AI.Crossbow.SetActive(true);
                Destroy(other.gameObject);
            }
        }

        if (other.gameObject.name == "PepperSpray" && PlayerPrefs.GetInt("GrannyWP") == 2)
        {
            if (!AI.IsDying)
            {
                AI.Spray.SetActive(true);
                Destroy(other.gameObject);
            }
        }
    }
}