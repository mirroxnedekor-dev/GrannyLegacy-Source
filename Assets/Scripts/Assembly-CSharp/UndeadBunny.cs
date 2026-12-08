// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using UnityEngine.AI;

public class UndeadBunny : MonoBehaviour
{
    public NavMeshAgent agent;
    public Animation anim;
    public float timerIdle;
    public float timerMaxIdle = 4.5f;
    public bool idle;
    public GameObject egg;
    public float changeEgg = 20f;
    public AudioClip fart;
    public Vector3 scale;

    public Vector3 PointSelect(float radius)
    {
        Vector3 sourcePosition = transform.position + Random.insideUnitSphere * radius;
        NavMesh.SamplePosition(sourcePosition, out NavMeshHit hit, radius, -1);
        return hit.position;
    }

    public void RandomWaypoint()
    {
        agent.SetDestination(PointSelect(15f));
        agent.isStopped = false;

        if (changeEgg > Random.Range(0, 100))
        {
            GameObject obj = Instantiate(egg, egg.transform.position, egg.transform.rotation);
            obj.name = "eggSpawned";
            egg.transform.localScale = scale;
            obj.SetActive(true);
            AudioSource.PlayClipAtPoint(fart, transform.position);
            egg.GetComponent<EasterEgg>().StartEggBumping();
        }
    }

    public void StopTravel()
    {
        agent.isStopped = true;
        idle = true;
        anim.CrossFade("IdleBunny");
    }

    private void Update()
    {
        if (idle)
        {
            timerIdle += Time.deltaTime;
            if (timerIdle >= timerMaxIdle)
            {
                timerIdle = 0f;
                idle = false;
                anim.CrossFade("HopBunny");
            }
        }
    }
}