// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AI_RobotEnemy : MonoBehaviour
{
    public Camera CameraView;
    public float ViewRange = 100.0f;
    public GameObject Player;
    public bool IsChasing;
    public bool Seeing;
    public float TimerStopVision;
    public float MaxVisionConvinced = 4.0f;
    public AudioSource Talk;
    public AudioClip[] YappingClips;
    public List<Transform> Waypoints;
    public int WaypointNumb;
    public int CurrentWaypoint;
    public Vector3 CurrentTarget;
    public float SquareMagnitude;
    public PlayerStatus PlayerStatus;
    public bool PlayerSpotted;
    public GameObject NoiseObjGranny;
    public LayerMask ExLayer;
    public Transform OpenDoorRay;
    public NavMeshAgent Agent;
    public Animation Anim;
    public AnimationClip Patrol;
    public AnimationClip Shoot;
    public float TimerShoot;
    public float TimerStopShoot = 1.5f;
    public Transform Spawn;
    public bool Dead;
    public GameObject DeadNoise;
    public AudioClip BeepGo;
    public GameObject PL;

    public void ChooseWaypoint()
    {
        do
        {
            WaypointNumb = Random.Range(0, Waypoints.Count);
        }
        while (WaypointNumb == CurrentWaypoint);

        CurrentWaypoint = WaypointNumb;
        CurrentTarget = Waypoints[WaypointNumb].position;
    }

    public void KillRobot()
    {
        if (!Dead)
        {
            Dead = true;
            Anim.Play("die");
            DeadNoise.SetActive(true);
            Agent.enabled = false;
            GetComponent<AudioSource>().volume = 0f;
            gameObject.layer = LayerMask.NameToLayer("Default");
        }
    }

    private void Start()
    {
        transform.position = Spawn.position;
        Agent.enabled = true;
        ChooseWaypoint();
    }

    private void Update()
    {
        if (!Dead)
        {
            if (PL.activeSelf)
            {
                GetComponent<AudioSource>().enabled = true;
                Agent.isStopped = false;
            }
            else if (!PL.activeSelf)
            {
                GetComponent<AudioSource>().enabled = false;
                Agent.isStopped = true;
            }

            if (IsChasing)
            {
                Agent.speed = 0f;
                Vector3 dir = new Vector3(
                    Player.transform.position.x - transform.position.x,
                    0f,
                    Player.transform.position.z - transform.position.z
                );
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), Time.deltaTime * 15.0f);

                if (!Anim.IsPlaying(Shoot.name) && Seeing)
                {
                    TimerShoot += Time.deltaTime;
                }

                if (TimerShoot >= TimerStopShoot)
                {
                    TimerShoot = 0f;
                    Anim.Play(Shoot.name);
                }
            }
            else
            {
                Agent.speed = 3.0f;
                Anim.Play(Patrol.name);

                if (Agent.enabled)
                {
                    Agent.destination = CurrentTarget;
                }

                if (Vector3.Distance(transform.position, Agent.destination) <= 3.0f)
                {
                    ChooseWaypoint();
                }
            }
        }

        if (Dead)
        {
            return;
        }

        SquareMagnitude = (Player.transform.position - transform.position).sqrMagnitude;
        Vector3 viewportPos = CameraView.WorldToViewportPoint(Player.transform.position);
        bool inView = viewportPos.z > 0f && viewportPos.x > 0f && viewportPos.x < 1f && viewportPos.y > 0f && viewportPos.y < 1f;

        if (Physics.Linecast(CameraView.transform.position, Player.transform.position, out RaycastHit hit))
        {
            if (hit.collider.tag == "Player")
            {
                if (ViewRange > SquareMagnitude && inView)
                {
                    if (!IsChasing)
                    {
                        int clipIndex = Random.Range(0, YappingClips.Length);
                        Instantiate(NoiseObjGranny, gameObject.transform.position, gameObject.transform.rotation);
                        Talk.PlayOneShot(YappingClips[clipIndex]);
                    }

                    IsChasing = true;
                    Seeing = true;
                }
            }
            else
            {
                Seeing = false;
            }
        }
        else
        {
            Seeing = false;
        }

        Vector3 doorDir = OpenDoorRay.TransformDirection(Vector3.forward);
        if (Physics.Raycast(OpenDoorRay.position, doorDir, out RaycastHit doorHit, 4.5f, ExLayer))
        {
            string hitName = doorHit.collider.gameObject.name;
            if (hitName == "Innerdoor" || hitName == "SmallDoor" || hitName == "MeatDoor" || hitName == "OldHouseWoodenDoor")
            {
                doorHit.collider.GetComponent<AnimatedStuff>().OpenAction();
            }
        }

        if (IsChasing)
        {
            if (Seeing)
            {
                TimerStopVision = 0f;
                return;
            }

            TimerStopVision += Time.deltaTime;
            if (TimerStopVision >= MaxVisionConvinced)
            {
                TimerStopVision = 0f;
                IsChasing = false;
                Talk.PlayOneShot(BeepGo);
            }
        }
    }
}