// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class CandyBar : MonoBehaviour
{
    public NavMeshAgent agent;
    public Animation anim;
    public bool patrolling = true;
    public bool ableToAttack;
    public bool loved;
    public Image heartScreen;
    public Transform rayPoint;
    public LayerMask layers;
    public Transform player;
    public bool fadeHeart;
    public float valueHeartAlpha;
    public Transform shootPoint;
    public GameObject loveLetterObj;

    private IEnumerator BarfEffectStuff()
    {
        yield return new WaitForSeconds(0.4f);
    }

    public void BarfScreenOccur()
    {
        StartCoroutine(TimerBarfScreen());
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
        agent.SetDestination(hit.position);
    }

    private void Start()
    {
        RandomWaypoint();
    }

    private IEnumerator TimerBackIdle()
    {
        yield return new WaitForSeconds(0.6f);
        yield return new WaitForSeconds(0.3f);
        patrolling = true;
        loved = false;
        agent.enabled = true;
    }

    private IEnumerator TimerBarfScreen()
    {
        fadeHeart = true;
        yield return new WaitForSeconds(9f);
        fadeHeart = false;
    }

    private void Update()
    {
        RaycastHit hit;
        if (patrolling && !agent.isStopped && agent.remainingDistance < 1.6f)
        {
            RandomWaypoint();
        }

        if (patrolling)
        {
            anim.CrossFade("CandyBar_Travel");
            rayPoint.LookAt(player);
            if (Physics.Raycast(rayPoint.position, rayPoint.forward, out hit, 10f, layers))
            {
                if (hit.collider.gameObject.tag == "Player" && !fadeHeart && ableToAttack)
                {
                    ableToAttack = false;
                    loved = true;
                    patrolling = false;
                    anim.CrossFade("CandyBar_Shoot");
                    StartCoroutine(TimerBackIdle());
                    agent.enabled = false;
                }
            }

            if (agent.velocity == Vector3.zero && ableToAttack)
            {
                RandomWaypoint();
            }
        }
        else if (loved)
        {
            Vector3 direction = new Vector3(
                player.transform.position.x - transform.position.x,
                0f,
                player.transform.position.z - transform.position.z
            );
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 15f);
        }

        if (fadeHeart)
        {
            if (valueHeartAlpha < 1f)
            {
                valueHeartAlpha += Time.deltaTime * 2.5f;
            }
        }
        else if (valueHeartAlpha > 0f)
        {
            valueHeartAlpha -= Time.deltaTime * 0.3f;
        }

        heartScreen.color = new Color(1f, 1f, 1f, valueHeartAlpha);
    }
}