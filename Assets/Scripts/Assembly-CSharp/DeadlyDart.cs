// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class DeadlyDart : MonoBehaviour
{
    public bool DidTheJob;
    public GameObject DartObj;
    public GameObject EC;
    public GameObject PlayerStatus;

    private void OnTriggerEnter(Collider other)
    {
        if (!DidTheJob)
        {
            if (other.gameObject.tag == "granpa")
            {
                if (!EC.GetComponent<EnemyController>().Grandpa.GetComponent<AI_Grandpa>().CaughtPlayer)
                {
                    if (!EC.GetComponent<EnemyController>().Grandpa.GetComponent<AI_Grandpa>().IsDying)
                    {
                        if (!EC.GetComponent<EnemyController>().GrandpaKilled)
                        {
                            DidTheJob = true;
                            EC.GetComponent<EnemyController>().Grandpa.GetComponent<AI_Grandpa>().ShootDart();
                            DartObj.GetComponent<Rigidbody>().isKinematic = true;
                            DartObj.transform.parent = other.gameObject.transform;
                            StartCoroutine(TimerGo());
                        }
                    }
                }
            }

            if (other.gameObject.tag == "Player")
            {
                if (PlayerStatus.GetComponent<PlayerStatus>().Player.activeSelf)
                {
                    if (!PlayerStatus.GetComponent<PlayerStatus>().Killed)
                    {
                        if (!PlayerStatus.GetComponent<PlayerStatus>().Player.GetComponent<FallingHolder>().isLanding)
                        {
                            if (!PlayerStatus.GetComponent<PlayerStatus>().Player.GetComponent<FallingHolder>().isFalling)
                            {
                                PlayerStatus.GetComponent<PlayerStatus>().NormalDeath();
                                DidTheJob = true;
                                PlayerStatus.GetComponent<PlayerStatus>().ScreenEffects.BlindedAction();
                                StartCoroutine(TimerGo());
                            }
                        }
                    }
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
        PlayerStatus = GameObject.Find("PlayerManage");
        StartCoroutine(TimerStop());
    }

    private IEnumerator TimerGo()
    {
        yield return new WaitForSeconds(3f);
        Destroy(DartObj);
    }

    private IEnumerator TimerStop()
    {
        yield return new WaitForSeconds(2f);
        DidTheJob = true;
        yield return new WaitForSeconds(2f);
        Destroy(DartObj);
    }
}