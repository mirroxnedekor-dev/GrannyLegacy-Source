// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class RatEnemy : MonoBehaviour
{
    public NavMeshAgent Agent;
    public float WaitingTime;
    public bool WaitStatus;
    public bool HasToTravel;
    public Animator Anim;
    public float Radius;
    public float WaitingTimer;
    public AudioClip RatSound;
    public AudioClip RatDie;
    public bool CanHit = true;
    public GameObject NoiseOBJ;
    public ScreenEffects ScreenEffects;
    public float RotMax = 3f;
    public Transform Target;
    public LayerMask Layer;

    public void AlignToGround()
    {
        RaycastHit hit;
        if (Physics.Raycast(Target.position + Vector3.up * 0.5f, Vector3.down, out hit, 2f, Layer))
        {
            Quaternion targetRot = Quaternion.FromToRotation(Target.up, hit.normal) * Target.rotation;
            targetRot = Quaternion.Euler(targetRot.eulerAngles.x, Target.eulerAngles.y, Target.eulerAngles.z);
            Target.rotation = Quaternion.Lerp(Target.rotation, targetRot, Time.deltaTime * RotMax);
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player" && CanHit)
        {
            ScreenEffects.FanHurt();
            Instantiate(NoiseOBJ, transform.position, transform.rotation);
            WaitingTime = 120f;
            GetComponent<AudioSource>().PlayOneShot(RatSound);
            CanHit = false;
            StartCoroutine(ResetCanHit());
        }

        if (other.gameObject.tag == "granny" || other.gameObject.tag == "granpa")
        {
            WaitingTime = 100f;
            GetComponent<AudioSource>().PlayOneShot(RatDie);
        }
    }

    private IEnumerator ResetCanHit()
    {
        yield return new WaitForSeconds(2f);
        CanHit = true;
    }

    private void Start()
    {
        WaitingTime = 120f;
    }

    private void Update()
    {
        if (WaitStatus)
        {
            WaitingTime += Time.deltaTime;
            Agent.speed = 0f;

            if (WaitingTime >= WaitingTimer)
            {
                Vector3 randomPos = Random.insideUnitSphere * Radius + transform.position;
                NavMeshHit hit;
                if (NavMesh.SamplePosition(randomPos, out hit, Radius, -1))
                {
                    if (Vector3.Distance(hit.position, transform.position) > 1f)
                    {
                        Agent.SetDestination(hit.position);
                        Agent.speed = 5f;
                        WaitStatus = false;
                        HasToTravel = true;
                        WaitingTime = 0f;
                    }
                }
            }
        }

        if (HasToTravel)
        {
            if (Agent.remainingDistance <= Agent.stoppingDistance || Agent.velocity.sqrMagnitude <= 0.01f)
            {
                if (!Agent.pathPending && Agent.remainingDistance <= Agent.stoppingDistance)
                {
                    WaitStatus = true;
                    HasToTravel = false;
                }
            }
            else
            {
                GetComponent<BoxCollider>().enabled = false;
            }
        }
        else if (!WaitStatus)
        {
            GetComponent<BoxCollider>().enabled = true;
            WaitStatus = true;
        }

        if (Agent.velocity == Vector3.zero)
        {
            Anim.Play("Idle");
        }
        else
        {
            Anim.Play("Run");
        }

        if (Agent.isOnNavMesh)
        {
            AlignToGround();
        }
    }
}