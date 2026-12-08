// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class LittleFucker : MonoBehaviour
{
    public NavMeshAgent Agent;
    public AudioSource Sounds;
    public AudioClip Laughter;
    public AudioClip Aggro;
    public AudioClip Smack;
    public PickRay PickRaycastScript;
    public Transform Player;
    public float WalkSpeed = 2.5f;
    public float RunSpeed = 4.5f;
    public Vector3 DestinationTarget;
    public bool WanderingPathCheck;
    public float IdleTimer;
    public float IdleMax = 5f;
    public bool Attacking;
    public Animator Anim;
    public AudioSource FootStepAudio;
    public AudioClip[] Steps;
    public float DetectionRange = 12f;
    public float DetectionRangeNear = 2f;
    public bool Interested = true;
    public bool Chasing;
    public LayerMask Layers;
    public Transform PlayerHead;
    public Transform RaycastH;
    public Animation AnimCam;
    public GameObject NoiseObjGrandpa;
    public GameObject NoiseObjGranny;
    public GameObject CollisionTrapObject;
    public bool Active;
    public bool Hurt;
    public bool Unwrapped;
    public GameObject Present;
    public float TOffset = -1.6f;
    public float TOffsetBack;
    public float ToffsetChangeTimer = 0.5f;
    public float ToffsetChangeTimerBack = 0.5f;
    public float CrossFadeSpeed = 3.5f;
    public string currentAnimation;
    public string newAnimation;
    public bool NormalLogicStatus = true;
    public bool StareAtPlayer;
    public float StareWeight = 0.4f;
    public Transform HeadBone;
    public Vector3 SLP;
    public float LookSpeed = 6f;
    public float WeightTransition;
    public bool CanLook;
    public float SmW;
    public AnimationClip FallDownClip;

    private IEnumerator AttackSequence()
    {
        Attacking = true;
        Chasing = false;
        Agent.isStopped = true;
        Anim.speed = 1f;
        newAnimation = "Attack";
        if (!NormalLogicStatus)
        {
            Anim.CrossFade("Bite", CrossFadeSpeed);
        }
        CanLook = true;
        yield return new WaitForSeconds(0.15f);
        Sounds.PlayOneShot(Smack);
        CanLook = false;
        if (PlayerPrefs.GetInt("Diff") == 4 || PlayerPrefs.GetInt("Diff") == 5)
        {
            Instantiate(NoiseObjGranny, transform.position, transform.rotation);
            Instantiate(NoiseObjGrandpa, transform.position, transform.rotation);
        }
        yield return new WaitForSeconds(0.2f);
        PickRaycastScript.CheckItemDropping();
        int num = Random.Range(0, 2);
        if (num == 0)
        {
            AnimCam.Play("playerSlapped");
        }
        else if (num == 1)
        {
            AnimCam.Play("playerSlapped2");
        }
        yield return new WaitForSeconds(0.7f);
        Agent.isStopped = false;
        Attacking = false;
        Sounds.PlayOneShot(Laughter);
        StartCoroutine(Rest());
    }

    public void FootStepPlay()
    {
        FootStepAudio.PlayOneShot(Steps[Random.Range(0, Steps.Length)]);
    }

    public void InitiateAI()
    {
        Active = true;
        WanderingPathCheck = false;
        Anim.enabled = true;
    }

    public void KnockedOut()
    {
        if (!Hurt)
        {
            Hurt = true;
            CollisionTrapObject.SetActive(false);
            Chasing = false;
            Agent.isStopped = true;
            Anim.speed = 1f;
            newAnimation = "KnockedOut";
            if (!NormalLogicStatus)
            {
                Anim.CrossFade("FallDown", CrossFadeSpeed);
            }
            StartCoroutine(KnockoutRoutine());
        }
    }

    private IEnumerator KnockoutRoutine()
    {
        Anim.SetTrigger("StandUp");
        yield return new WaitForSeconds(FallDownClip.length);
        Anim.speed = 1f;
        newAnimation = "StandUp";
        yield return new WaitForSeconds(6.5f);
        Hurt = false;
        Chasing = false;
        Agent.isStopped = false;
        WanderingPathCheck = false;
        CollisionTrapObject.SetActive(true);
    }

    public void OnAnimatorIK(int layerIndex)
    {
        float b = ((StareAtPlayer || Chasing) && !Attacking && !Hurt) ? StareWeight : 0f;
        SmW = Mathf.Lerp(SmW, b, Time.deltaTime * LookSpeed);
        if (SmW >= 0.01f)
        {
            SLP = Vector3.Lerp(SLP, PlayerHead.position, Time.deltaTime * LookSpeed);
            Anim.SetLookAtWeight(SmW, 0f, 0.5f, 0.2f, 0.5f);
            Anim.SetLookAtPosition(SLP);
        }
        else
        {
            Anim.SetLookAtWeight(0f);
        }
    }

    private IEnumerator Rest()
    {
        yield return new WaitForSeconds(20f);
        Interested = true;
    }

    private void Update()
    {
        if (!Unwrapped && Present == null)
        {
            Unwrapped = true;
            Active = true;
            WanderingPathCheck = false;
            Anim.enabled = true;
        }

        if (NormalLogicStatus && newAnimation != "" && newAnimation != currentAnimation)
        {
            Anim.ResetTrigger(currentAnimation);
            Anim.SetTrigger(newAnimation);
            currentAnimation = newAnimation;
        }

        if (Vector3.Distance(transform.position, Player.position) <= 3.5f && Attacking)
        {
            if (Agent.velocity == Vector3.zero && CanLook)
            {
                Quaternion b = Quaternion.LookRotation(new Vector3(Player.transform.position.x - transform.position.x, 0f, Player.transform.position.z - transform.position.z));
                transform.rotation = Quaternion.Slerp(transform.rotation, b, Time.deltaTime * 15f);
            }
        }

        if (!Active || Hurt || Attacking)
        {
            return;
        }

        if (Interested)
        {
            if (!Chasing)
            {
                RaycastH.LookAt(PlayerHead);
                StareAtPlayer = false;
                Debug.DrawRay(RaycastH.position, RaycastH.forward * DetectionRange, Color.green);
                if (Physics.Raycast(RaycastH.position, RaycastH.forward, out RaycastHit hitInfo, DetectionRange, Layers))
                {
                    if (hitInfo.collider.gameObject.tag == "Player")
                    {
                        Agent.speed = RunSpeed;
                        Agent.SetDestination(Player.position);
                        Anim.speed = 2.1f;
                        newAnimation = "Wander";
                        if (!NormalLogicStatus)
                        {
                            Anim.CrossFade("Run", CrossFadeSpeed);
                        }
                        Sounds.PlayOneShot(Aggro);
                        Chasing = true;
                    }
                }
            }
            else
            {
                StareAtPlayer = false;
            }
        }
        else if (!Chasing && !Interested)
        {
            RaycastH.LookAt(PlayerHead);
            Debug.DrawRay(RaycastH.position, RaycastH.forward * DetectionRangeNear, Color.blue);
            if (Physics.Raycast(RaycastH.position, RaycastH.forward, out RaycastHit hitInfo2, DetectionRangeNear, Layers))
            {
                StareAtPlayer = hitInfo2.collider.gameObject.tag == "Player";
            }
            else
            {
                StareAtPlayer = false;
            }
        }
        else
        {
            StareAtPlayer = false;
        }

        if (!Chasing)
        {
            WanderLogic();
            return;
        }

        WanderingPathCheck = false;
        Agent.speed = RunSpeed;
        Agent.SetDestination(Player.position);

        if (Vector3.Distance(transform.position, Player.position) <= 2.4f && !Attacking)
        {
            Sounds.Stop();
            StartCoroutine(AttackSequence());
            Interested = false;
            Chasing = false;
        }
        else if (Agent.velocity == Vector3.zero)
        {
            Quaternion b2 = Quaternion.LookRotation(new Vector3(Player.transform.position.x - transform.position.x, 0f, Player.transform.position.z - transform.position.z));
            transform.rotation = Quaternion.Slerp(transform.rotation, b2, Time.deltaTime * 15f);
            Anim.speed = 1.4f;
            if (newAnimation != "Idle")
            {
                Anim.CrossFade("Idle1", CrossFadeSpeed);
                newAnimation = "Idle";
            }
        }
        else
        {
            Anim.speed = 2.1f;
            if (newAnimation != "Wander")
            {
                Anim.CrossFade("Run", CrossFadeSpeed);
                newAnimation = "Wander";
            }
        }
    }

    public void WanderLogic()
    {
        if (!WanderingPathCheck)
        {
            for (int i = 0; i < 25; i++)
            {
                Vector2 vector = Random.insideUnitCircle.normalized * Random.Range(5f, 25f);
                Vector3 sourcePosition = transform.position + new Vector3(vector.x, 0f, vector.y);
                if (NavMesh.SamplePosition(sourcePosition, out NavMeshHit hit, 3f, -1))
                {
                    DestinationTarget = hit.position;
                    WanderingPathCheck = true;
                    Agent.speed = WalkSpeed;
                    Agent.SetDestination(DestinationTarget);
                    Anim.speed = 1f;
                    newAnimation = "Wander";
                    if (!NormalLogicStatus)
                    {
                        Anim.CrossFade("Run", CrossFadeSpeed);
                    }
                    return;
                }
            }
            WanderingPathCheck = false;
        }
        else if (!Agent.pathPending && Agent.remainingDistance <= Agent.stoppingDistance + 0.05f)
        {
            Anim.speed = 1f;
            Agent.ResetPath();
            DestinationTarget = transform.position;
            if (!NormalLogicStatus)
            {
                if (newAnimation != "Idle")
                {
                    Anim.CrossFade("Idle1", CrossFadeSpeed);
                    newAnimation = "Idle";
                }
            }
            else
            {
                newAnimation = "Idle";
            }

            IdleTimer += Time.deltaTime;
            if (IdleTimer >= IdleMax)
            {
                IdleTimer = 0f;
                WanderingPathCheck = false;
            }
        }
    }
}