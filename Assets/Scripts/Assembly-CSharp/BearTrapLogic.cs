// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class BearTrapLogic : MonoBehaviour
{
    public AudioClip PlacedTrap;
    public AudioClip AggroSound;
    public bool Placed;
    public bool TrappedPlayer;
    public Animation Anim;
    public AnimationClip Clip;
    public GameObject RayB;
    public GameObject ScEFF;
    public GameObject Noise;
    public GameObject Player;
    public float RayDistance = 10.0f;
    public bool PlayerHit;
    public Transform RayCaster;
    public bool ItemCaughtIt;
    public float removeSpeed = 0.5f;
    public bool triggerableByItem = true;
    public Collider interactCollider;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "golv" || other.gameObject.tag == "grus" || other.gameObject.tag == "Noice")
        {
            if (!Placed)
            {
                Placed = true;
                gameObject.tag = "BearTrapActivated";
                if (PlayerPrefs.GetInt("Textures") == 1)
                {
                    Anim.CrossFade("BeartrapLive");
                }
                GetComponent<AudioSource>().PlayOneShot(PlacedTrap);
            }
        }

        if (other.gameObject.tag == "Player" && Placed && !TrappedPlayer && PlayerHit)
        {
            TrappedPlayer = true;
            Instantiate(Noise, transform.position, transform.rotation);
            ScEFF.GetComponent<ScreenEffects>().Blood = 1.0f;
            ScEFF.GetComponent<ScreenEffects>().Hurt = true;
            ScEFF.GetComponent<ScreenEffects>().Player.GetComponent<MobileFPS>().AbleToMove = false;
            RayB.GetComponent<RayRemoveTraps>().Trapped = true;
            GetComponent<AudioSource>().PlayOneShot(AggroSound);
            Anim.Play(Clip.name);
            GetComponent<Rigidbody>().isKinematic = true;
        }

        if (other.gameObject.layer == LayerMask.NameToLayer("Item") || other.gameObject.tag == "arrow")
        {
            if (!TrappedPlayer)
            {
                if (triggerableByItem)
                {
                    TrappedPlayer = true;
                    ItemCaughtIt = true;
                    Instantiate(Noise, transform.position, transform.rotation);
                    GetComponent<AudioSource>().PlayOneShot(AggroSound);
                    Anim.Play(Clip.name);
                    StartCoroutine(TimerDesItem());
                }
                else
                {
                    Rigidbody rb = other.GetComponent<Rigidbody>();
                    if (rb != null)
                    {
                        Vector3 dir = (other.transform.position - transform.position).normalized;
                        Vector3 forceDir = new Vector3(dir.x, 1.0f, dir.z).normalized;
                        rb.AddForce(forceDir * 15.0f, ForceMode.Impulse);
                    }
                    Physics.IgnoreCollision(interactCollider, other.GetComponent<Collider>());
                }
            }
        }

        if (other.gameObject.tag == "Santa")
        {
            GameObject littleSanta = GameObject.Find("LittleSanta");
            if (!TrappedPlayer)
            {
                TrappedPlayer = true;
                ItemCaughtIt = true;
                Instantiate(Noise, transform.position, transform.rotation);
                GetComponent<AudioSource>().PlayOneShot(AggroSound);
                Anim.Play(Clip.name);
                StartCoroutine(TimerDesItem());

                if (!littleSanta.GetComponent<LittleFucker>().Hurt)
                {
                    littleSanta.GetComponent<LittleFucker>().KnockedOut();
                }
            }
        }
    }

    public void ShootGun()
    {
        if (!TrappedPlayer)
        {
            TrappedPlayer = true;
            ItemCaughtIt = true;
            Instantiate(Noise, transform.position, transform.rotation);
            GetComponent<AudioSource>().PlayOneShot(AggroSound);
            Anim.Play(Clip.name);
            StartCoroutine(TimerDesItem());
        }
    }

    private void Start()
    {
        StartCoroutine(TimerDes());
    }

    private IEnumerator TimerDes()
    {
        yield return new WaitForSeconds(90.0f);
        if (!TrappedPlayer)
        {
            Destroy(gameObject);
        }
    }

    private IEnumerator TimerDesItem()
    {
        yield return new WaitForSeconds(10.0f);
        Destroy(gameObject);
    }

    private void Update()
    {
        ScEFF = GameObject.Find("ScreenEffects");
        RayB = GameObject.Find("RemoveBearRay");
        Player = GameObject.Find("Player");

        if (Player != null)
        {
            RayCaster.LookAt(Player.transform);
        }

        Vector3 dir = RayCaster.TransformDirection(Vector3.forward);
        int mask = ~LayerMask.GetMask("EnemyPass");

        if (Physics.Raycast(RayCaster.position, dir, out RaycastHit hit, RayDistance, mask)
            && hit.collider.gameObject.tag == "Player")
        {
            PlayerHit = true;
        }
        else
        {
            PlayerHit = false;
        }
    }
}