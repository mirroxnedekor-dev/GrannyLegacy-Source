// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class TrapPoison : MonoBehaviour
{
    public bool Poisoning;
    public bool Used;
    public ParticleSystem Sys;
    public AudioSource Sus;
    public GameObject Trigger;

    private void OnTriggerEnter(Collider other)
    {
        if (!Used)
        {
            if (Poisoning)
            {
                if (other.gameObject.tag == "Player")
                {
                    Sus.Play();
                    Sys.Play();
                    Used = true;
                    gameObject.layer = LayerMask.NameToLayer("EnemyPass");
                    StartCoroutine(Waiter());
                }

                if (other.gameObject.tag == "granny")
                {
                    Sus.Play();
                    Sys.Play();
                    Used = true;
                    gameObject.layer = LayerMask.NameToLayer("EnemyPass");
                    StartCoroutine(Waiter());
                }

                if (other.gameObject.tag == "spiderMom")
                {
                    Sus.Play();
                    Sys.Play();
                    Used = true;
                    gameObject.layer = LayerMask.NameToLayer("EnemyPass");
                    StartCoroutine(Waiter());
                }

                if (other.gameObject.tag == "granpa")
                {
                    Sus.Play();
                    Sys.Play();
                    Used = true;
                    gameObject.layer = LayerMask.NameToLayer("EnemyPass");
                    StartCoroutine(Waiter());
                }
            }
            else
            {
                if (other.gameObject.tag == "golv")
                {
                    Poisoning = true;
                    gameObject.layer = LayerMask.NameToLayer("Default");
                }

                if (other.gameObject.tag == "Noice")
                {
                    Poisoning = true;
                    gameObject.layer = LayerMask.NameToLayer("Default");
                }

                if (other.gameObject.tag == "water")
                {
                    Poisoning = true;
                    gameObject.layer = LayerMask.NameToLayer("Default");
                }

                if (other.gameObject.tag == "grus")
                {
                    Poisoning = true;
                    gameObject.layer = LayerMask.NameToLayer("Default");
                }
            }
        }
    }

    private IEnumerator Waiter()
    {
        yield return new WaitForSeconds(0.3f);
        Trigger.SetActive(true);
        yield return new WaitForSeconds(14f);
        Trigger.SetActive(false);
    }
}