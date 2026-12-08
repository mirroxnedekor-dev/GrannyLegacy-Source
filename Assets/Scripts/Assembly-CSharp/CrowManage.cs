// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class CrowManage : MonoBehaviour
{
    public Animator NestBird;
    public GameObject BirdEat;
    public Animation Flying;
    public AudioSource Audio;
    public AudioClip Attack;
    public AudioClip Crow;
    public GameObject FlyToFood;
    public GameObject FlyToNest;
    public GameObject PutFood;
    public ScreenEffects ScreenEffects;
    public Transform SPNoise;
    public GameObject Noise;
    public GameObject ColliderPickUp;
    public GameObject BloodKill;
    public GameObject DoorBur;
    public bool Killed;
    public TeddyHunt TH;
    public EnemyController EC;
    public bool HurtTemp;

    public void AttemptSteal()
    {
        Instantiate(Noise, SPNoise.position, SPNoise.rotation);
        ScreenEffects.FanHurt();
        NestBird.Play("Attack");
        StartCoroutine(WaitAfterAttack());
        Audio.PlayOneShot(Attack);
    }

    public void FillPlate()
    {
        if (Killed)
        {
            PutFood.SetActive(true);
            return;
        }

        if (FlyToNest.activeSelf)
        {
            return;
        }

        if (DoorBur.name != "OpenedObject")
        {
            DoorBur.GetComponent<Animation>().Play("BurDoorOpen");
            DoorBur.GetComponent<AudioSource>().Play();
            DoorBur.name = "OpenedObject";
        }

        StartCoroutine(TimerEating());
    }

    public void HurtBird()
    {
        Instantiate(Noise, SPNoise.position, SPNoise.rotation);
        ColliderPickUp.SetActive(false);
        NestBird.Play("BlindedBird");
        HurtTemp = true;
        StartCoroutine(WaitAfterAttack2());
        Audio.PlayOneShot(Crow);
    }

    public void HurtDart()
    {
        Instantiate(Noise, SPNoise.position, SPNoise.rotation);
        NestBird.Play("Attack");
        StartCoroutine(WaitAfterAttack());
        Audio.PlayOneShot(Crow);
    }

    public void KillAssBird()
    {
        Killed = true;
        ColliderPickUp.SetActive(false);

        if (NestBird.gameObject.activeSelf)
        {
            BloodKill.transform.position = NestBird.transform.position;
            BloodKill.SetActive(true);
            NestBird.gameObject.SetActive(false);
        }
        else if (BirdEat.activeSelf)
        {
            BloodKill.transform.position = BirdEat.transform.position;
            BloodKill.SetActive(true);
            BirdEat.SetActive(false);
        }

        if (PlayerPrefs.GetInt("Granny") == 1 && EC.Granny.activeSelf)
        {
            TH.AlwaysAngry1 = true;
        }

        if ((PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2) && EC.Grandpa.activeSelf)
        {
            TH.AlwaysAngry2 = true;
        }
    }

    private void Start()
    {
        NestBird.Play("CrowIdle");
    }

    private IEnumerator TimerEating()
    {
        ColliderPickUp.SetActive(false);
        PutFood.SetActive(true);
        Flying.Play("FlyEat");
        FlyToFood.SetActive(true);
        NestBird.gameObject.SetActive(false);

        yield return new WaitForSeconds(Flying["FlyEat"].length);

        FlyToFood.SetActive(false);
        BirdEat.SetActive(true);

        yield return new WaitForSeconds(8f);

        if (!Killed)
        {
            BirdEat.SetActive(false);
            FlyToNest.SetActive(true);
            PutFood.SetActive(false);
            Flying.Play("CrowFlyBack");
        }

        yield return new WaitForSeconds(Flying["CrowFlyBack"].length);

        if (!Killed)
        {
            NestBird.gameObject.SetActive(true);
            NestBird.Play("CrowIdle");
            FlyToNest.SetActive(false);
            ColliderPickUp.SetActive(true);
        }
    }

    private IEnumerator WaitAfterAttack()
    {
        yield return new WaitForSeconds(1.5f);
        NestBird.Play("CrowIdle");
    }

    private IEnumerator WaitAfterAttack2()
    {
        yield return new WaitForSeconds(3.5f);
        HurtTemp = false;
        NestBird.Play("CrowIdle");
        if (!Killed)
        {
            ColliderPickUp.SetActive(true);
        }
    }
}