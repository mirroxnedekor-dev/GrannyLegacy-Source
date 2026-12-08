// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class SprayPower : MonoBehaviour
{
    public P_hitGrandpa PHG;
    public ParticleSystem C;
    public AI_MomSpider AIMom;

    private void OnParticleCollision(GameObject hit)
    {
        if (!GetComponent<ParticleSystem>().isPlaying)
        {
            return;
        }

        if (hit.tag == "spiderMom")
        {
            if (!AIMom.IsHit)
            {
                AIMom.HitMom();
            }
        }

        if (hit.name == "PepperGrannyEye")
        {
            P_hitGranny phg = hit.GetComponent<P_hitGranny>();
            if (!phg.Granny.PepperedEnemy)
            {
                hit.GetComponent<P_hitGranny>().HitAttempt();
            }
        }

        if (hit.name == "CrowNest")
        {
            CrowManage cm = hit.GetComponentInParent<CrowManage>();
            if (!cm.HurtTemp)
            {
                hit.GetComponentInParent<CrowManage>().HurtBird();
            }
        }

        if (hit.tag == "granpa")
        {
            if (!PHG.Grandpa.PepperedEnemy)
            {
                PHG.HitAttempt();
            }
        }

        if (hit.tag == "Santa")
        {
            GameObject santa = GameObject.Find("LittleSanta");
            LittleFucker lf = santa.GetComponent<LittleFucker>();
            if (!lf.Hurt)
            {
                santa.GetComponent<LittleFucker>().KnockedOut();
            }
        }
    }
}