// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class SkeletonBarf : MonoBehaviour
{
    public NavMeshAgent agent;
    public Animation anim;
    public bool patrolling = true;
    public bool barfing;
    public AudioClip barfClip;
    public AudioClip splashBarf;
    public Image barfScreen;
    public ParticleSystem barfEffect;
    public Transform rayPoint;
    public LayerMask layers;
    public Transform player;
    public Collider collider;
    public bool fadeBarf;
    public float valueBarfAlpha;

    private IEnumerator BarfEffectStuff()
    {
        yield return new WaitForSeconds(0.4f);
        collider.enabled = true;
    }

    public void BarfScreenOccur()
    {
        StartCoroutine(TimerBarfScreen());
        barfEffect.Stop();
        barfEffect.GetComponent<AudioSource>().PlayOneShot(splashBarf);
    }

    public Vector3 PointSelect(float radius)
    {
        Vector3 randomDirection = Random.insideUnitSphere * radius;
        randomDirection += transform.position;
        NavMeshHit hit;
        NavMesh.SamplePosition(randomDirection, out hit, radius, -1);
        return hit.position;
    }

    public void RandomWaypoint()
    {
        Vector3 randomDirection = Random.insideUnitSphere * 15f;
        randomDirection += transform.position;
        NavMeshHit hit;
        NavMesh.SamplePosition(randomDirection, out hit, 15f, -1);
        Vector3 finalPosition = hit.position;
        agent.SetDestination(finalPosition);
    }

    private void Start()
    {
        RandomWaypoint();
    }

    private IEnumerator TimerBackIdle()
    {
        yield return new WaitForSeconds(0.7f);
        patrolling = true;
        barfing = false;
        collider.enabled = false;
        barfEffect.Stop();
        agent.enabled = true;
    }

    private IEnumerator TimerBarfScreen()
    {
        fadeBarf = true;
        yield return new WaitForSeconds(9f);
        fadeBarf = false;
    }

    private void Update()
    {
        if (patrolling && !agent.isStopped && agent.remainingDistance < 1.6f)
        {
            RandomWaypoint();
        }

        if (patrolling)
        {
            anim.CrossFade("BarfSkeletonIdle");
            rayPoint.LookAt(player);

            RaycastHit hit;
            if (Physics.Raycast(rayPoint.position, rayPoint.forward, out hit, 5.6f, layers))
            {
                if (hit.collider.gameObject.tag == "Player" && !fadeBarf && !barfing)
                {
                    patrolling = false;
                    barfing = true;
                    barfEffect.Play();
                    anim["BarfSkeletonBarfing"].speed = 1.5f;
                    anim.CrossFade("BarfSkeletonBarfing");
                    barfEffect.GetComponent<AudioSource>().PlayOneShot(barfClip);
                    StartCoroutine(TimerBackIdle());
                    StartCoroutine(BarfEffectStuff());
                    agent.enabled = false;
                }
            }

            if (agent.velocity == Vector3.zero && !barfing)
            {
                RandomWaypoint();
            }
        }
        else if (barfing)
        {
            Vector3 direction = player.transform.position - transform.position;
            direction.y = 0f;
            Quaternion targetRot = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 15f);
        }

        if (fadeBarf)
        {
            if (valueBarfAlpha < 1f)
            {
                valueBarfAlpha += Time.deltaTime * 2.5f;
            }
        }
        else if (valueBarfAlpha > 0f)
        {
            valueBarfAlpha -= Time.deltaTime * 0.3f;
        }

        barfScreen.color = new Color(1f, 1f, 1f, valueBarfAlpha);
    }
}