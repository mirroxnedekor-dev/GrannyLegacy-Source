// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class SpectralGranny : MonoBehaviour
{
    public NavMeshAgent Agent;
    public float WanderRadius = 25f;
    public float WanderSpeed = 3f;
    public float LungeSpeed = 12f;
    public float LungeRadius = 10f;
    private float LungeTimer;
    public float LungeTimerMax = 10f;
    public bool IsLunging;
    public Animation Anim;
    public float TimerScream = 0.35f;
    public AudioSource ScreamSpec;
    public bool CanKill;
    public float IntroMoveSpeed = 1f;
    public EnemyController EC;
    public PlayerStatus PS;
    public Transform GrannyPos;
    public GameObject GrannyP;

    public void ChooseWaypoint()
    {
        Vector3 randomDirection = Random.insideUnitSphere * WanderRadius;
        randomDirection += transform.position;
        NavMeshHit hit;
        NavMesh.SamplePosition(randomDirection, out hit, WanderRadius, -1);
        Agent.SetDestination(hit.position);
    }

    private void OnTriggerStay(Collider other)
    {
        if (CanKill)
        {
            if (other.gameObject.tag == "granny" && !EC.GetComponent<EnemyController>().GrannyKilled)
            {
                EC.GetComponent<EnemyController>().GrannyDeathS();
                CanKill = false;
            }

            if (other.gameObject.tag == "granpa" && !EC.GetComponent<EnemyController>().GrandpaKilled)
            {
                EC.GetComponent<EnemyController>().GrandpaDeathS();
                CanKill = false;
            }

            if (other.gameObject.tag == "Player")
            {
                PS.GetComponent<PlayerStatus>().NormalDeath();
                CanKill = false;
            }
        }
    }

    private IEnumerator SpectralNoiseLunge()
    {
        yield return new WaitForSeconds(TimerScream);

        ScreamSpec.Play();
        Agent.speed = LungeSpeed;

        if (Random.Range(0f, 100f) < 5f)
        {
            if (GrannyP.activeSelf)
            {
                Agent.SetDestination(GrannyPos.transform.position);
            }
            else
            {
                Vector3 dir = (transform.forward * 2f + Random.insideUnitSphere).normalized;
                Vector3 targetPos = transform.position + dir * (LungeRadius * 1.8f);
                NavMeshHit hit;
                NavMesh.SamplePosition(targetPos, out hit, LungeRadius * 2f, -1);
                Agent.SetDestination(hit.position);
            }
        }
        else
        {
            Vector3 dir = (transform.forward * 2f + Random.insideUnitSphere).normalized;
            Vector3 targetPos = transform.position + dir * (LungeRadius * 1.8f);
            NavMeshHit hit;
            NavMesh.SamplePosition(targetPos, out hit, LungeRadius * 2f, -1);
            Agent.SetDestination(hit.position);
        }

        CanKill = true;
    }

    private IEnumerator Start()
    {
        Agent.enabled = false;
        Vector3 startPos = transform.localPosition;
        Vector3 endPos = new Vector3(startPos.x, startPos.y, -44.4f);
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * IntroMoveSpeed;
            transform.localPosition = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }

        Agent.enabled = true;
        Agent.speed = WanderSpeed;
        ChooseWaypoint();
    }

    public void StartLunge()
    {
        Anim.CrossFade("SpectralGranny_Forward");
        LungeTimer = 0f;
        IsLunging = true;
        StartCoroutine(SpectralNoiseLunge());
    }

    private void Update()
    {
        if (!Agent.enabled)
        {
            return;
        }

        LungeTimer += Time.deltaTime;
        if (IsLunging)
        {
            if (!Agent.pathPending && Agent.remainingDistance <= 1f)
            {
                IsLunging = false;
                Agent.speed = WanderSpeed;
                ChooseWaypoint();
            }
        }
        else
        {
            Anim["SpectralGranny_Wander"].speed = 0.2f;
            Anim.CrossFade("SpectralGranny_Wander");
            CanKill = false;

            if (LungeTimer < LungeTimerMax)
            {
                if (!Agent.pathPending && Agent.remainingDistance <= 1.5f)
                {
                    ChooseWaypoint();
                }
            }
            else
            {
                StartLunge();
            }
        }
    }
}