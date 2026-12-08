// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class Poisoning : MonoBehaviour
{
    public bool PlayerCaughtInIt;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            GameObject playerManage = GameObject.Find("PlayerManage");
            PlayerStatus playerStatus = playerManage.GetComponent<PlayerStatus>();
            FallingHolder fallingHolder = playerStatus.Player.GetComponent<FallingHolder>();

            if (!fallingHolder.isFalling && !fallingHolder.isLanding)
            {
                playerStatus.NormalDeath();
            }

            PlayerCaughtInIt = true;
        }
        else if (other.gameObject.tag == "spiderMom" && !PlayerCaughtInIt)
        {
            AI_MomSpider momSpider = other.gameObject.GetComponent<AI_MomSpider>();
            if (!momSpider.IsHit)
            {
                momSpider.HitMom();
            }
        }
        else if (other.GetComponent<Collider>().gameObject.name == "SpiderAtticParent")
        {
            other.gameObject.GetComponent<AtticSpider>().Dies();
        }
        else if (other.gameObject.tag == "granny" && !PlayerCaughtInIt)
        {
            EnemyController ec = GameObject.Find("EnemyController").GetComponent<EnemyController>();
            if (!ec.GrannyKilled && !ec.Granny.GetComponent<AI_Granny>().IsDying)
            {
                ec.GrannyDeath(true);
            }
        }
        else if ((other.gameObject.tag == "granpa" || other.gameObject.name == "GranpaParent") && !PlayerCaughtInIt)
        {
            EnemyController ec = GameObject.Find("EnemyController").GetComponent<EnemyController>();
            if (!ec.GrandpaKilled && !ec.Grandpa.GetComponent<AI_Grandpa>().IsDying)
            {
                ec.GrandpaDeath(true);
            }
        }

        if (other.gameObject.tag == "Santa")
        {
            GameObject santa = GameObject.Find("LittleSanta");
            LittleFucker littleFucker = santa.GetComponent<LittleFucker>();
            if (!littleFucker.Hurt)
            {
                littleFucker.KnockedOut();
            }
        }
    }
}