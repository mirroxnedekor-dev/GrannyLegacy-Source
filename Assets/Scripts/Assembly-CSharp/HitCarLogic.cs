// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class HitCarLogic : MonoBehaviour
{
    public EnemyController Status;

    private void OnTriggerEnter(Collider Obj)
    {
        if (Obj.gameObject.tag == "granny")
        {
            if (!Status.GetComponent<EnemyController>().GrannyKilled)
            {
                if (!Status.GetComponent<EnemyController>().Granny.GetComponent<AI_Granny>().CaughtPlayer)
                {
                    Status.GetComponent<EnemyController>().GrannyDeath(false);
                }
            }
        }

        if (Obj.gameObject.tag == "granpa")
        {
            if (!Status.GetComponent<EnemyController>().GrandpaKilled)
            {
                if (!Status.GetComponent<EnemyController>().Grandpa.GetComponent<AI_Grandpa>().CaughtPlayer)
                {
                    Status.GetComponent<EnemyController>().GrandpaDeath(false);
                }
            }
        }
    }
}