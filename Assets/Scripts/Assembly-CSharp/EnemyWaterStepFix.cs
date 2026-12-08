// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class EnemyWaterStepFix : MonoBehaviour
{
    public EnemyFootstep GrannySteps;
    public EnemyFootstep GrandpaSteps;

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "granny")
        {
            GrannySteps.InWater = false;
        }
        if (other.gameObject.tag == "granpa")
        {
            GrandpaSteps.InWater = false;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "granny")
        {
            GrannySteps.InWater = true;
        }
        if (other.gameObject.tag == "granpa")
        {
            GrandpaSteps.InWater = true;
        }
    }
}