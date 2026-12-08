// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Pumpkin : MonoBehaviour
{
    public NavMeshAgent agent;
    public Animation animPumpkin;
    public float forceLaunch;
    public float hitCount;
    public float hitsNeeded;
    public bool patrolling = true;
    public bool launched;
    public AudioClip fartClip;

    private void OnCollisionEnter(Collision other)
    {
        if (launched)
        {
            hitCount += 1f;
            if (hitCount >= hitsNeeded)
            {
                StartCoroutine(RecoverAndStandUp());
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player" || other.gameObject.tag == "granny" || other.gameObject.tag == "granpa" || other.gameObject.layer == LayerMask.NameToLayer("Item"))
        {
            TriggerLaunch();
        }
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
        Vector3 randomDirection = Random.insideUnitSphere * 25f;
        randomDirection += transform.position;
        NavMeshHit hit;
        NavMesh.SamplePosition(randomDirection, out hit, 25f, -1);
        Vector3 finalPosition = hit.position;
        agent.SetDestination(finalPosition);
    }

    private IEnumerator RecoverAndStandUp()
    {
        float t = 0f;
        Vector3 startVel = GetComponent<Rigidbody>().velocity;

        while (t < 0.4f)
        {
            GetComponent<Rigidbody>().velocity = Vector3.Lerp(startVel, Vector3.zero, t / 0.4f);
            t += Time.deltaTime;
            yield return null;
        }

        GetComponent<Rigidbody>().velocity = Vector3.zero;
        GetComponent<Rigidbody>().isKinematic = true;
        agent.enabled = true;

        yield return new WaitForSeconds(0.01f);

        GetComponent<Collider>().isTrigger = true;
        gameObject.layer = LayerMask.NameToLayer("Default");
        patrolling = true;
        launched = false;
        RandomWaypoint();
    }

    private void Start()
    {
        RandomWaypoint();
    }

    public void TriggerLaunch()
    {
        if (!launched)
        {
            patrolling = false;
            launched = true;
            hitCount = 0f;
            agent.enabled = false;
            gameObject.layer = LayerMask.NameToLayer("Item");
            GetComponent<Collider>().isTrigger = false;
            GetComponent<Rigidbody>().isKinematic = false;

            Vector3 dir = Random.onUnitSphere;
            if (dir.y < 0.2f)
            {
                dir.y = 0.2f;
            }
            else if (dir.y > 0.6f)
            {
                dir.y = 0.6f;
            }

            GetComponent<Rigidbody>().AddForce(dir * forceLaunch, ForceMode.VelocityChange);
            animPumpkin.Play("PumpkinIdleLaunch");
            GetComponent<AudioSource>().Play();
            AudioSource.PlayClipAtPoint(fartClip, transform.position);
        }
    }

    private void Update()
    {
        if (agent.isOnNavMesh && patrolling)
        {
            if (!agent.isStopped && agent.remainingDistance < 1.6f)
            {
                RandomWaypoint();
            }

            if (patrolling && !animPumpkin.IsPlaying("WalkPumpkin"))
            {
                animPumpkin.CrossFade("WalkPumpkin");
            }
        }
    }
}