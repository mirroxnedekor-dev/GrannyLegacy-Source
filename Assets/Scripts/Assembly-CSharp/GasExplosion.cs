// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class GasExplosion : MonoBehaviour
{
    public float RadiusImpact = 20.0f;
    public float PushImpact = 15.0f;
    public bool CanKillPlayer = true;
    public GameObject PlayerStatus;
    public GameObject CM;

    private void Start()
    {
        CM = GameObject.Find("CrowParent");
        PlayerStatus = GameObject.Find("PlayerManage");

        Collider[] hits = Physics.OverlapSphere(transform.position, RadiusImpact);
        for (int i = 0; i < hits.Length; i++)
        {
            Collider col = hits[i];

            if (col.tag == "spiderMom")
            {
                AI_MomSpider mom = col.GetComponent<AI_MomSpider>();
                if (mom != null)
                {
                    Debug.Log("Mom pls works yastk");
                    mom.HitMom();
                }
            }

            if (col.tag == "granny")
            {
                GameObject ecObj = GameObject.Find("EnemyController");
                EnemyController ec = ecObj.GetComponent<EnemyController>();
                if (!ec.GrannyKilled && !ec.Granny.GetComponent<AI_Granny>().CaughtPlayer)
                {
                    ec.GrannyDeathS();
                }
            }

            if (col.tag == "granpa")
            {
                GameObject ecObj = GameObject.Find("EnemyController");
                EnemyController ec = ecObj.GetComponent<EnemyController>();
                if (!ec.GrandpaKilled && !ec.Grandpa.GetComponent<AI_Grandpa>().CaughtPlayer)
                {
                    ec.GrandpaDeathS();
                }
            }

            if (col.GetComponent<Collider>().name == "SpiderAtticParent")
            {
                col.GetComponent<Collider>().GetComponent<AtticSpider>().Dies();
            }

            if (col.GetComponent<Collider>().name == "CrowNest")
            {
                CM.GetComponent<CrowManage>().KillAssBird();
            }

            if (col.GetComponent<Collider>().name == "CrowEat")
            {
                CM.GetComponent<CrowManage>().KillAssBird();
            }

            if (col.gameObject.tag == "Santa")
            {
                GameObject littleSanta = GameObject.Find("LittleSanta");
                if (!littleSanta.GetComponent<LittleFucker>().Hurt)
                {
                    littleSanta.GetComponent<LittleFucker>().KnockedOut();
                }
            }

            Rigidbody rb = col.GetComponent<Rigidbody>();

            if (CanKillPlayer && col.tag == "Player")
            {
                PlayerStatus.GetComponent<PlayerStatus>().NormalDeath();
            }

            if (col.gameObject.tag == "granpasoffa")
            {
                GameObject ecObj = GameObject.Find("EnemyController");
                EnemyController ec = ecObj.GetComponent<EnemyController>();
                if (!ec.GrandpaKilled && !ec.Grandpa.GetComponent<AI_Grandpa>().CaughtPlayer)
                {
                    ec.GrandpaDeathSBed();
                }
            }

            if (col.gameObject.tag == "mom")
            {
                GameObject ecObj = GameObject.Find("EnemyController");
                EnemyController ec = ecObj.GetComponent<EnemyController>();
                if (!ec.MomKilled)
                {
                    ec.MomShoot();
                }
            }

            if (col.gameObject.name == "PlankAttic")
            {
                col.GetComponent<Collider>().GetComponent<Rigidbody>().isKinematic = false;
                col.gameObject.AddComponent<ItemSeedData>();
                col.GetComponent<ItemSeedData>().itemName = "Plank";
                col.GetComponent<Collider>().gameObject.name = "PlankaKnocked";
                col.GetComponent<Collider>().gameObject.AddComponent<OutlineCheck>();
            }

            if (col.gameObject.name == "PlankaOH")
            {
                col.GetComponent<Collider>().GetComponent<Rigidbody>().isKinematic = false;
                col.gameObject.AddComponent<ItemSeedData>();
                col.GetComponent<ItemSeedData>().itemName = "Plank";
                col.GetComponent<Collider>().gameObject.name = "PlankaKnocked";
                col.GetComponent<Collider>().gameObject.AddComponent<OutlineCheck>();
            }

            if (col.gameObject.name == "Screwdriver")
            {
                col.gameObject.layer = LayerMask.NameToLayer("Item");
            }

            if (col.gameObject.name == "SpiderWall")
            {
                col.gameObject.GetComponentInParent<SpiderWall>().DeathInitiates();
            }

            if (col.GetComponent<ScrewDart>())
            {
                col.GetComponent<ScrewDart>().processKnocked();
            }

            if (rb != null)
            {
                rb.AddExplosionForce(PushImpact, transform.position, RadiusImpact, 1.0f, ForceMode.Impulse);
            }
        }
    }

    private void Update()
    {
        PlayerStatus = GameObject.Find("PlayerManage");
    }
}