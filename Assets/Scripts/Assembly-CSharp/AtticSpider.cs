// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class AtticSpider : MonoBehaviour
{
    public float WalkSpeed = 2.0f;
    public float SpeedRotate = 10.0f;
    public Vector3 MeatPos = new Vector3(-4.67f, 0f, 38.9f);
    public Transform PlayerP;
    public PlayerStatus PlayerStatus;
    public Animator Animator;
    public GameObject Footsteps;
    public Vector3 StartPos;
    public float DistanceDet = 0.5f;
    public bool MeatGoes;
    public bool CloseToMeat;
    public GameObject MeatPlate;
    public float EatingTime = 8.0f;
    public ScreenEffects ScreenEffects;
    public AudioSource HissNoise;
    public AudioClip Aggro;
    public AudioClip Die;
    public AudioClip Sting;
    public bool IsTargetingPlayer;
    public bool IsKilling;
    public bool isEating;
    public bool KillingProcess;
    public bool Died;
    public EnemyController EC;
    public TeddyHunt TH;
    public GameObject Blood;

    public void Dies()
    {
        if (!Died)
        {
            Died = true;
            PlayerP.gameObject.GetComponent<MobileFPS>().InWeb = false;
            Blood.SetActive(true);
            StartCoroutine(KilledSpider());

            if (PlayerPrefs.GetInt("Granny") == 1 && EC.Granny.activeSelf)
            {
                AI_Granny granny = EC.Granny.GetComponent<AI_Granny>();
                if (!granny.IsDying)
                {
                    TH.AlwaysAngry1 = true;
                    granny.ResetAIDecision();
                    granny.ChaseAction();
                }
            }

            if (PlayerPrefs.GetInt("Grandpa") == 1
                || (PlayerPrefs.GetInt("Grandpa") == 2 && EC.Grandpa.activeSelf))
            {
                AI_Grandpa grandpa = EC.Grandpa.GetComponent<AI_Grandpa>();
                if (!grandpa.IsDying)
                {
                    TH.AlwaysAngry2 = true;
                    grandpa.ResetAIDecision();
                    grandpa.ChaseAction();
                }
            }
        }
    }

    private IEnumerator EatMeat()
    {
        isEating = true;
        MeatGoes = false;
        yield return new WaitForSeconds(EatingTime);
        if (!Died)
        {
            MeatPlate.SetActive(false);
            isEating = false;
        }
    }

    public void GetMad()
    {
        if (!KillingProcess && !Died)
        {
            ScreenEffects.NormalSee = true;
            KillingProcess = true;
            IsTargetingPlayer = true;
            PlayerP.gameObject.GetComponent<MobileFPS>().InWeb = true;

            if (PlayerPrefs.GetInt("Granny") == 1 && EC.Granny.activeSelf)
            {
                AI_Granny granny = EC.Granny.GetComponent<AI_Granny>();
                if (!granny.IsDying)
                {
                    granny.StopAI();
                }
            }

            if (PlayerPrefs.GetInt("Grandpa") == 1
                || (PlayerPrefs.GetInt("Grandpa") == 2 && EC.Grandpa.activeSelf))
            {
                AI_Grandpa grandpa = EC.Grandpa.GetComponent<AI_Grandpa>();
                if (!grandpa.IsDying)
                {
                    grandpa.StopAI();
                }
            }

            HissNoise.PlayOneShot(Aggro);
        }
    }

    private IEnumerator KilledSpider()
    {
        ScreenEffects.NormalSee = false;
        Footsteps.SetActive(false);
        Animator.Play("die");
        HissNoise.PlayOneShot(Die);
        yield return new WaitForSeconds(9.0f);
        gameObject.SetActive(false);
    }

    public void MeatIsThere()
    {
        MeatGoes = true;
        MeatPlate.SetActive(true);
    }

    public void MoveToPos(Vector3 pos)
    {
        Vector3 target = new Vector3(pos.x, transform.position.y, pos.z);
        transform.position = Vector3.MoveTowards(transform.position, target, WalkSpeed * Time.deltaTime);
    }

    private void Start()
    {
        StartPos = transform.position;
    }

    private IEnumerator StingKill()
    {
        PlayerStatus.LookAtSpider = true;
        Animator.Play("attack");
        PlayerStatus.PlayerGettingStopped();
        yield return new WaitForSeconds(0.4f);
        HissNoise.PlayOneShot(Sting);
        IsKilling = false;
        PlayerStatus.NormalDeath();
        PlayerStatus.DamageSpider();
        KillingProcess = false;
        PlayerStatus.LookAtSpider = false;
    }

    private void Update()
    {
        if (Died)
        {
            return;
        }

        if (IsTargetingPlayer)
        {
            MoveToPos(PlayerP.position);
            Footsteps.SetActive(true);
            Animator.Play("Walk");
            transform.LookAt(new Vector3(PlayerP.position.x, transform.position.y, PlayerP.position.z));

            if (Vector3.Distance(transform.position, PlayerP.position) <= DistanceDet)
            {
                IsTargetingPlayer = false;
                IsKilling = true;
                StartCoroutine(StingKill());
            }
            return;
        }

        if (IsKilling)
        {
            Footsteps.SetActive(false);
            return;
        }

        if (MeatGoes && !isEating)
        {
            MoveToPos(MeatPos);
            transform.localEulerAngles = new Vector3(0f, -7.74f, 0f);
            Footsteps.SetActive(true);
            Animator.Play("Walk");

            if (CloseToMeat)
            {
                StartCoroutine(EatMeat());
            }
            return;
        }

        if (!MeatGoes && !isEating)
        {
            if (transform.position != StartPos)
            {
                Footsteps.SetActive(true);
                Animator.Play("Walk");
                transform.localEulerAngles = new Vector3(0f, -181.35f, 0f);
                MoveToPos(StartPos);
                return;
            }

            transform.localEulerAngles = new Vector3(0f, 4.514f, 0f);
        }

        Footsteps.SetActive(false);
        Animator.Play("idle");
    }
}