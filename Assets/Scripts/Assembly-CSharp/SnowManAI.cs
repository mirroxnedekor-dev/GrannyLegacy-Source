// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class SnowManAI : MonoBehaviour
{
    public NavMeshAgent Agent;
    public GameObject SnowBall;
    public Transform SnowBallThrowPoint;
    public SnowManLogic SML;
    public Transform Player;
    public ScreenEffects ScreenEffects;
    public float AmountOfTimesHit;
    public bool Interested = true;
    public Quaternion NewRotation;
    public Transform SnowManBody;
    public float DistanceWander = 20f;
    public float CloseDis = 8f;
    public float PRCT = 1.2f;
    public Vector3 CurTarget;
    public bool TestingScene;
    public float TimerThrow;
    public float TimerMaxThrow = 0.7f;
    public GameObject NavObstacle;
    public bool ItsOff;

    public void HitSnowBall()
    {
        ScreenEffects.FreezeVolume += 0.6f;
        if (AmountOfTimesHit == 6f)
        {
            AmountOfTimesHit = 0f;
            ScreenEffects.FrozePlayer();
            Interested = false;
            StartCoroutine(TimerInterestedAgain());
        }
        else
        {
            AmountOfTimesHit += 1f;
        }
    }

    private void Start()
    {
        if (!TestingScene && (PlayerPrefs.GetInt("Diff") == 0 || PlayerPrefs.GetInt("Diff") == 1 || PlayerPrefs.GetInt("Diff") == 2 || PlayerPrefs.GetInt("Diff") == 3 || PlayerPrefs.GetInt("CURVERSION") == 0 || PlayerPrefs.GetInt("CURVERSION") == 1 || PlayerPrefs.GetInt("CURVERSION") == 2))
        {
            GetComponent<SnowManAI>().enabled = false;
            Agent.enabled = false;
            return;
        }

        NavObstacle.SetActive(false);
        SnowManBody.localEulerAngles = new Vector3(-90f, 0f, 0f);
        WanderPointChoose();
    }

    private IEnumerator TimerInterestedAgain()
    {
        yield return new WaitForSeconds(10f);
        Interested = true;
    }

    private void Update()
    {
        if (!ItsOff)
        {
            if (!Agent.pathPending && Agent.remainingDistance <= PRCT)
            {
                WanderPointChoose();
            }

            if (Interested && SML.WithinArea)
            {
                Agent.speed = 0f;
                Vector3 direction = Player.transform.position - transform.position;
                direction.y = 0f;
                Quaternion targetRot = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 10f);

                TimerThrow += Time.deltaTime;
                if (TimerThrow >= TimerMaxThrow)
                {
                    TimerThrow = 0f;
                    GameObject ball = Instantiate(SnowBall, SnowBallThrowPoint.position, SnowBallThrowPoint.rotation);
                    Rigidbody rb = ball.GetComponent<Rigidbody>();
                    rb.velocity = Vector3.zero;
                    rb.angularVelocity = Vector3.zero;
                    rb.AddForce(SnowBallThrowPoint.forward * 15f, ForceMode.Impulse);
                }
            }
            else
            {
                Agent.speed = 2f;
                TimerThrow = 0f;
            }
        }
    }

    public void WanderPointChoose()
    {
        if (!ItsOff)
        {
            NavMeshHit hit = default;
            bool found = false;

            for (int i = 0; i < 20; i++)
            {
                Vector3 randomPos = transform.position + Random.insideUnitSphere * DistanceWander;
                NavMeshHit candidateHit;
                if (NavMesh.SamplePosition(randomPos, out candidateHit, 5f, -1))
                {
                    if (Vector3.Distance(transform.position, candidateHit.position) >= CloseDis)
                    {
                        hit = candidateHit;
                        found = true;
                        break;
                    }
                }
            }

            if (!found)
            {
                Vector3 randomPos = transform.position + Random.insideUnitSphere * DistanceWander;
                NavMesh.SamplePosition(randomPos, out hit, 5f, -1);
            }

            CurTarget = hit.position;
            Agent.SetDestination(hit.position);
        }
    }
}