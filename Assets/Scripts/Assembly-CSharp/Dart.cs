// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.Animations;

public class Dart : MonoBehaviour
{
    public bool DidTheJob;
    private bool DidBounce;
    public float BounceForce = 3f;
    public ParentConstraint PC;
    public GameObject EC;
    public GameObject SyringeEffect;
    public Transform SyringeEffectSpawn;
    public bool EnergyFilled;
    public GameObject ElectricBomb;

    public void InitiateDrop()
    {
        transform.parent = null;
        GetComponent<Rigidbody>().isKinematic = false;
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.name == "WallBumpShelf" && !DidBounce && !DidTheJob)
        {
            DidBounce = true;
            Vector3 direction = transform.forward * BounceForce + -transform.right * 0.4f + transform.up * 0.3f;
            GetComponent<Rigidbody>().AddForce(Vector3.Normalize(direction) * BounceForce, ForceMode.Impulse);
        }

        if (other.gameObject.name == "RemoteControlRat")
        {
            other.gameObject.GetComponent<RemoteRat>().Impact();
        }

        if (other.gameObject.name == "SpiderWall")
        {
            other.gameObject.GetComponentInParent<SpiderWall>().DeathInitiates();
        }

        if (EnergyFilled)
        {
            Instantiate(ElectricBomb, transform.position, transform.rotation);
            EnergyFilled = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!DidTheJob)
        {
            if (other.gameObject.tag == "granny")
            {
                if (!EC.GetComponent<EnemyController>().Granny.GetComponent<AI_Granny>().CaughtPlayer
                    && !EC.GetComponent<EnemyController>().Granny.GetComponent<AI_Granny>().IsDying
                    && !EC.GetComponent<EnemyController>().GrannyKilled)
                {
                    DidTheJob = true;
                    EC.GetComponent<EnemyController>().Granny.GetComponent<AI_Granny>().ShootDart();
                    GetComponent<Rigidbody>().isKinematic = true;
                    transform.SetParent(other.transform, true);
                    StartCoroutine(TimerGo());
                }
            }

            if (other.gameObject.tag == "granpa")
            {
                if (!EC.GetComponent<EnemyController>().Grandpa.GetComponent<AI_Grandpa>().CaughtPlayer
                    && !EC.GetComponent<EnemyController>().Grandpa.GetComponent<AI_Grandpa>().IsDying
                    && !EC.GetComponent<EnemyController>().GrandpaKilled)
                {
                    DidTheJob = true;
                    EC.GetComponent<EnemyController>().Grandpa.GetComponent<AI_Grandpa>().ShootDart();
                    GetComponent<Rigidbody>().isKinematic = true;
                    transform.SetParent(other.transform, true);
                    StartCoroutine(TimerGo());
                }
            }

            if (other.gameObject.name == "CrowNest")
            {
                if (!other.GetComponentInParent<CrowManage>().HurtTemp)
                {
                    other.GetComponentInParent<CrowManage>().HurtBird();
                }
            }

            if (other.gameObject.tag == "Santa")
            {
                if (!GameObject.Find("LittleSanta").GetComponent<LittleFucker>().Hurt)
                {
                    GameObject.Find("LittleSanta").GetComponent<LittleFucker>().KnockedOut();
                }
            }
        }
    }

    private void Start()
    {
        EC = GameObject.Find("EnemyController");
        StartCoroutine(TimerStop());
    }

    private IEnumerator TimerGo()
    {
        yield return new WaitForSeconds(1.5f);
        transform.parent = null;
        GetComponent<Rigidbody>().isKinematic = false;
    }

    private IEnumerator TimerStop()
    {
        yield return new WaitForSeconds(4f);
        DidTheJob = true;
    }
}