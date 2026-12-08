// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class AI_Slendrina : MonoBehaviour
{
    public NavMeshAgent Agent;
    public Transform SlendrinaTransform;
    public Renderer SlendrinaMesh;
    public Camera CameraPlayer;
    public PlayerStatus PS;
    public float NearDis = 25.0f;
    public float FarDis = 50.0f;
    public int Attemps = 30;
    public int NavMeshAreaMask = 1;
    public Vector3 normalExtent;
    public Vector3 easierExtent;
    public Vector3 normalCenter;
    public Vector3 easierCenter;
    public float WanderSpeed;
    public float DistanceFromPlayerSpawn;
    public bool PathingToPlayer;
    public Transform TeleportPointA;
    public Transform TeleportPointB;
    public Transform SPPlayerBack;
    public Vector3 StartPosV;
    public Transform StartPos;
    public Transform LookAtPoint;
    public Transform LookRayCast;
    public Transform LookRayCast2;
    public Transform LookRayCast3;
    public GameObject CamPivot;
    public Transform PlayerTransform;
    public MobileFPS FPS;
    public Transform HeadPL;
    public float Health = 100.0f;
    public float DamageSpeed;
    public bool PlayerCaughtAttention;
    public bool IsRenderingSlendrina;
    public bool SlendrinaTouchesPlayer;
    public LayerMask LayersRay;
    public bool Travel;
    public float TimerTeleport;
    public float TimerMaxTeleport;
    public float TimerIdle;
    public float TimerMaxIdle = 10.0f;
    public AudioSource SawSource;
    public AudioSource SlendrinaHunts;
    public AudioClip StareFar;
    public AudioClip StareNear;
    public float CloseDistance = 7.0f;
    public float TeleportAwayDistance;
    public Image BloodScreen;
    public float BorderBloodValue;
    public float SpeedBorderFade = 1.5f;
    public float SpeedLookingFade = 1.5f;
    public float SpeedBorderFadeGo = 0.5f;
    public float SpeedLookingFadeGo = 1.0f;
    public EnemyController EC;
    public FallingHolder Fall;
    public Enter_SC SC;
    public AtticSpider AS;
    public Animation ShakeAnim;

    public bool CameraRenderSlendrina(Renderer MeshE, Camera Player)
    {
        Plane[] planes = GeometryUtility.CalculateFrustumPlanes(Player);
        return GeometryUtility.TestPlanesAABB(planes, MeshE.bounds);
    }

    public void EnemySpawn()
    {
        Agent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
        TimerTeleport = 0f;
        if (ShakeAnim.transform.eulerAngles != Vector3.zero)
        {
            ShakeAnim.transform.localEulerAngles = Vector3.zero;
        }
    }

    public void KeepDistanceManual(float desiredDistance)
    {
        Vector3 targetPos = PlayerTransform.position - PlayerTransform.forward * desiredDistance;
        targetPos.y = PlayerTransform.position.y;
        if (NavMesh.SamplePosition(targetPos, out NavMeshHit hit, 0.8f, -1))
        {
            transform.position = hit.position;
        }
    }

    public void ReturnIdle()
    {
        GetComponent<Rigidbody>().isKinematic = true;
        SlendrinaTouchesPlayer = false;
        Agent.enabled = false;
        transform.position = StartPos.position;
        PathingToPlayer = false;
        PlayerCaughtAttention = false;
    }

    private void Start()
    {
        if (!Travel)
        {
            Agent.enabled = false;
        }

        switch (PlayerPrefs.GetInt("Diff"))
        {
            case 0:
                DamageSpeed = 55.0f;
                break;
            case 1:
                DamageSpeed = 75.0f;
                break;
            case 2:
                DamageSpeed = 85.0f;
                break;
            case 3:
                DamageSpeed = 105.0f;
                break;
            case 4:
                DamageSpeed = 125.0f;
                break;
            case 5:
                DamageSpeed = 155.0f;
                break;
        }
    }

    public void Teleport()
    {
        if (!Travel)
        {
            if (NavMesh.SamplePosition(SPPlayerBack.position, out NavMeshHit hit, 1.0f, -1))
            {
                Vector3 dir = (hit.position - PlayerTransform.position).normalized;
                if (Vector3.Dot(dir, PlayerTransform.forward) < 0f)
                {
                    Agent.enabled = false;
                    SlendrinaTransform.position = hit.position;
                    Agent.Warp(hit.position);
                    Agent.enabled = true;
                    return;
                }
            }

            PathingToPlayer = false;
            return;
        }

        Agent.enabled = false;
        Agent.enabled = true;
    }

    private void Update()
    {
        if (!PathingToPlayer &&
            !PS.IsJumpscared &&
            !SC.Entered_SC &&
            !AS.KillingProcess &&
            !PS.Killed &&
            PlayerTransform.gameObject.activeSelf &&
            !Travel &&
            !PS.HidingUnderThings &&
            !PS.HidingInClosets &&
            !PS.InCar &&
            !PS.InBed1 &&
            !PS.InBed2 &&
            !PS.InBed3 &&
            !PS.InCoffinAttic &&
            !PS.InCoffinBackyard)
        {
            if (!PlayerCaughtAttention)
            {
                TimerTeleport += Time.deltaTime;
            }

            if (TimerTeleport >= TimerMaxTeleport)
            {
                PathingToPlayer = true;
                TimerTeleport = 0f;
                TimerIdle = 0f;
                TimerMaxTeleport = Random.Range(11f, 20f);
                Teleport();
            }
        }
        else if (!PS.HidingUnderThings &&
                 PlayerTransform.gameObject.activeSelf &&
                 !SC.Entered_SC &&
                 !AS.KillingProcess &&
                 !PS.IsJumpscared &&
                 !PS.Killed &&
                 !PS.HidingInClosets &&
                 !PS.InCar &&
                 !PS.InBed1 &&
                 !PS.InBed2 &&
                 !PS.InBed3 &&
                 !PS.InCoffinAttic &&
                 !PS.InCoffinBackyard)
        {
            if (PathingToPlayer)
            {
                if (!PlayerCaughtAttention)
                {
                    TimerIdle += Time.deltaTime;
                }

                if (TimerIdle >= TimerMaxIdle)
                {
                    PathingToPlayer = false;
                    TimerIdle = 0f;
                    GetComponent<Rigidbody>().isKinematic = true;
                    SlendrinaTouchesPlayer = false;
                    Agent.enabled = false;
                    transform.position = StartPos.position;
                    PlayerCaughtAttention = false;
                    PathingToPlayer = false;
                }
            }
        }
        else
        {
            GetComponent<Rigidbody>().isKinematic = true;
            SlendrinaTouchesPlayer = false;
            Agent.enabled = false;
            transform.position = StartPos.position;
            PlayerCaughtAttention = false;
            PathingToPlayer = false;
        }

        LookRayCast.LookAt(HeadPL.transform.position);
        LookRayCast2.LookAt(HeadPL.transform.position);
        LookRayCast3.LookAt(HeadPL.transform.position);

        float dist = Vector3.Distance(transform.position, PlayerTransform.transform.position);
        if (TeleportAwayDistance >= dist && !PlayerCaughtAttention && PathingToPlayer)
        {
            TimerIdle = 100f;
        }

        RaycastHit hit;
        if (Physics.Raycast(LookRayCast.position, LookRayCast.TransformDirection(Vector3.forward), out hit, Mathf.Infinity, LayersRay) ||
            Physics.Raycast(LookRayCast2.position, LookRayCast2.TransformDirection(Vector3.forward), out hit, Mathf.Infinity, LayersRay) ||
            Physics.Raycast(LookRayCast3.position, LookRayCast3.TransformDirection(Vector3.forward), out hit, Mathf.Infinity, LayersRay))
        {
            SlendrinaTouchesPlayer = hit.collider.gameObject.tag == "Player";
        }
        else
        {
            SlendrinaTouchesPlayer = false;
        }

        IsRenderingSlendrina = GeometryUtility.TestPlanesAABB(
            GeometryUtility.CalculateFrustumPlanes(CameraPlayer),
            SlendrinaMesh.bounds);

        BloodScreen.color = new Color(1f, 0f, 0f, BorderBloodValue);

        Vector3 targetPos = PlayerTransform.transform.position;
        Vector3 myPos = transform.position;
        Quaternion lookRot = Quaternion.LookRotation(new Vector3(targetPos.x - myPos.x, 0f, targetPos.z - myPos.z));
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, Time.deltaTime * 15f);

        if (SlendrinaTouchesPlayer &&
            IsRenderingSlendrina &&
            !PS.Killed &&
            PathingToPlayer &&
            !PS.IsJumpscared &&
            !Fall.isFalling &&
            !Fall.isLanding)
        {
            SlendrinaHunts.volume += Time.deltaTime * SpeedLookingFade;
            Health -= Time.deltaTime * DamageSpeed;
            ShakeAnim.CrossFade("LookAtSlendrina");

            if (Health <= 0f)
            {
                PS.NormalDeath();
            }

            if (BorderBloodValue < 1f)
            {
                BorderBloodValue += Time.deltaTime * SpeedBorderFade;
            }

            Agent.speed = 0f;

            if (!PS.Player.GetComponent<MobileFPS>().CamK)
            {
                float step = Time.deltaTime * 10f;
                Vector3 newDir = Vector3.RotateTowards(
                    CamPivot.transform.forward,
                    LookAtPoint.position - CamPivot.transform.position,
                    step,
                    0f);
                PlayerTransform.transform.rotation = Quaternion.Euler(0f, CamPivot.transform.eulerAngles.y, 0f);
                CamPivot.transform.rotation = Quaternion.LookRotation(newDir);
            }

            if (!PlayerCaughtAttention)
            {
                PlayerCaughtAttention = true;
                if (PlayerTransform.gameObject.activeSelf)
                {
                    FPS.DragHead();
                }

                if (CloseDistance >= Vector3.Distance(transform.position, PlayerTransform.position))
                {
                    SawSource.PlayOneShot(StareNear);
                }
                else if (Vector3.Distance(transform.position, PlayerTransform.position) <= Mathf.Infinity)
                {
                    SawSource.PlayOneShot(StareFar);
                }
            }

            if (FPS.CamK)
            {
                Bounds b = default;
                b.center = easierCenter;
                b.extents = easierExtent;
                SlendrinaMesh.GetComponent<SkinnedMeshRenderer>().localBounds = b;
            }
        }
        else
        {
            if (ShakeAnim.IsPlaying("LookAtSlendrina"))
            {
                ShakeAnim.Play("IdleShake");
            }

            SlendrinaHunts.volume -= Time.deltaTime * SpeedLookingFadeGo;

            if (BorderBloodValue > 0f)
            {
                BorderBloodValue -= Time.deltaTime * SpeedBorderFadeGo;
            }

            if (PlayerCaughtAttention)
            {
                GetComponent<Rigidbody>().isKinematic = true;
                SlendrinaTouchesPlayer = false;
                Agent.enabled = false;
                transform.position = StartPos.position;
                PathingToPlayer = false;
                PlayerCaughtAttention = false;
            }

            Health = 100f;
            SkinnedMeshRenderer smr = SlendrinaMesh.GetComponent<SkinnedMeshRenderer>();
            if (smr.bounds.center != normalCenter || smr.bounds.extents != normalExtent)
            {
                Bounds b = default;
                b.center = normalCenter;
                b.extents = normalExtent;
                smr.localBounds = b;
            }
        }

        if (IsRenderingSlendrina && !SlendrinaTouchesPlayer)
        {
            if (Vector3.Distance(transform.position, PlayerTransform.transform.position) <= Mathf.Infinity)
            {
                Agent.speed = 0f;
            }
        }

        if (PathingToPlayer && Travel)
        {
            Agent.SetDestination(PlayerTransform.position);
        }
    }
}