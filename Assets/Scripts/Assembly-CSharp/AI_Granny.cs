// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using com.ootii.Actors.BoneControllers;

public class AI_Granny : MonoBehaviour
{
    public AI_Grandpa Ally;
    public Animation Anim;
    public AnimationClip Idle;
    public AnimationClip WalkAnim;
    public AnimationClip JumpscarePlayer;
    public AnimationClip UnderBed;
    public AnimationClip Tranquilized;
    public AnimationClip Search;
    public AnimationClip Pepper;
    public AnimationClip Frozen;
    public AudioSource JumpscareHit;
    public AudioSource JumpscareHitNM;
    public AudioSource JumpscareBed;
    public AudioSource HitSound;
    public float DistanceJumpscare = 1.5f;
    public float Walk_Speed = 3.0f;
    public float Run_Speed = 5.0f;
    public float Walk_Anim = 1.1f;
    public float Run_Anim = 1.2f;
    public NavMeshAgent Agent;
    public Vector3 CurrentTarget;
    public int CurrentWaypoint;
    public List<Transform> Waypoints;
    public int WaypointNumb;
    public Transform Player;
    public BoneController BC;
    public Transform PlayerHead;
    public PlayerStatus PlayerStatus;
    public WindowJumping WJ;
    public Furniture Furni;
    public bool UnSeenPlayer;
    public Eyes_Granny EnemyVision;
    public bool IsInSauna;
    public bool SaunaLocked;
    public float TimerInSauna;
    public float TimerInDangerSauna;
    public float TimerSaunaMax = 20.0f;
    public Transform SaunaPoint;
    public Transform SaunaPoint2;
    public SaunaDeath Sdeath;
    public bool IsDying;
    public GameObject Crossbow;
    public GameObject Spray;
    public GameObject Bats;
    public bool UsingWeaponProjectile;
    public float TimerShoot;
    public float TimerMaxShoot = 3.0f;
    public bool IsBlind;
    public float BlindTimer;
    public GameObject EyeLock;
    public bool PepperedEnemy;
    public GameObject SensorSprayKill;
    public bool CaughtPlayer;
    public bool IsOpeningDoor;
    public bool IsSearching;
    public bool IsAngry;
    public bool IsFollowingSound;
    public bool IsChasing;
    public bool IsWalking;
    public bool IsIdle;
    public float TimerNearNoise;
    public float TimerMaxNoise = 0.1f;
    public float TimerMaxNewNav = 5.0f;
    public float TimerChoosing;
    public float SearchTimer;
    public float MaxSearch = 5.0f;
    public AudioSource GrannyVoiceSource;
    public AudioClip[] VoiceLinesEnemy;
    public float DistanceFromNav = 2.0f;
    public float DistanceFromPlayer = 1.5f;
    public bool PlayerClose;
    public float DoorDistance = 4.0f;
    public float TimerDoorOpening;
    public float TimerMaxDoor = 2.0f;
    public bool CanOpenClosets;
    public float LockedDoorAttempts;
    public AudioClip LockedDoor;
    public TeddyHunt TH;
    public GameObject NoiseObj;
    public Transform OpenDoorRay;
    public string NoiseObjectTag = "noiseobject";
    public BGManager MusicBG;
    public ScreenEffects ScreenEffects;
    public bool TrapPregnant = true;
    public float TimerDropTrap;
    public float TimerMaxTrap = 2.0f;
    public float TimerAfterSearchTrap;
    public float TimerAfterSearchTrapMax = 6.0f;
    public GameObject BearTrap;
    public GameObject BearTrapNM;
    public Transform PointTrap;
    public float MaxTraps = 5.0f;
    public GameObject[] traps;
    public bool PlacingTrap;
    public bool NeedsToBirthTrap;
    public float DistanceRayPL = 6.0f;
    public Transform RayCheckP;
    public bool PlayerTouchedRay;
    public LayerMask LayerExP;
    public Transform BedCam1;
    public Transform BedCam2;
    public Transform BedCam3;
    public float TimerBedCaught;
    public float MaxBedCaughtTimer = 2.5f;
    public Vector3 PlayerPos;
    public Transform PlayerSpot;
    public EnemyController EC;
    public Paused Pause;
    public AudioSource FootstepS;
    public LayerMask LayerEx;
    public Vector3 DefaultRaycastDoors;
    public Transform BackyardDoorTransform;
    public bool ChooseWeapon;
    public GameObject DishesDone;
    public AnimationClip WashingDishes;
    public Transform SP_Dishes;
    public float TimerWashingDishes;
    public float TimerMaxDishes;
    public bool AtDishes;

    // Кэш компонентов и слоёв
    private FallingHolder _playerFH;
    private LookAtMotor _lookAtMotor;
    private Collider _crossbowCol;
    private Collider _sprayCol;
    private int _grannyParentLayer;
    private int _itemLayer;
    private bool _isNMTextures;
    private int _maxTrapsLimit = 5;
    private int _lastWeaponDropState = -1;

    // Кэш двери под лучом
    private Collider _lastDoorCol;
    private string _lastDoorName;

    private void Awake()
    {
        if (Player != null) _playerFH = Player.GetComponent<FallingHolder>();
        if (BC != null) _lookAtMotor = BC.GetMotor<LookAtMotor>();
        if (Crossbow != null) _crossbowCol = Crossbow.GetComponent<Collider>();
        if (Spray != null) _sprayCol = Spray.GetComponent<Collider>();

        _grannyParentLayer = LayerMask.NameToLayer("GrannyParent");
        _itemLayer = LayerMask.NameToLayer("Item");
    }

    private static void SetActiveIfChanged(GameObject go, bool active)
    {
        if (go != null && go.activeSelf != active)
            go.SetActive(active);
    }

    public void ChaseAction()
    {
        IsFollowingSound = false;
        IsChasing = true;
        IsWalking = false;
        IsIdle = false;
        TimerChoosing = 0f;
        SearchTimer = 0f;
        TimerBedCaught = 0f;
        IsSearching = false;
    }

    public void ChooseWaypoint()
    {
        do
        {
            WaypointNumb = Random.Range(0, Waypoints.Count);
        }
        while (WaypointNumb == CurrentWaypoint);

        CurrentWaypoint = WaypointNumb;
        CurrentTarget = Waypoints[WaypointNumb].position;
        IsSearching = false;
        IsWalking = true;
        IsIdle = false;
    }

    private IEnumerator DartProcess()
    {
        yield return new WaitForSeconds(1.7f);
        EC.GrannyDeath(false);
    }

    public void DeadDisable()
    {
        MurderNoiseObjs();
        TimerNearNoise = 0f;
        BC.enabled = false;
        MusicBG.GrannyHunting = false;
        EnemyVision.IsChasing = false;
        IsChasing = false;
        IsSearching = false;
        ScreenEffects.NormalSee = false;
        CurrentTarget = transform.position;
        Agent.enabled = false;
        PepperedEnemy = false;
        AtDishes = false;
        IsDying = true;
        UsingWeaponProjectile = false;
    }

    private void FixedUpdate()
    {
        RayCheckP.LookAt(Player.position);
        Vector3 rayDir = RayCheckP.TransformDirection(Vector3.forward);
#if UNITY_EDITOR
        Debug.DrawRay(RayCheckP.transform.position, rayDir * DistanceRayPL, Color.red);
#endif

        if (Physics.Raycast(RayCheckP.position, rayDir, out RaycastHit playerHit, DistanceRayPL, LayerExP)
            && playerHit.collider.CompareTag("Player"))
        {
            PlayerTouchedRay = true;
        }
        else
        {
            PlayerTouchedRay = false;
        }

        if (PlayerClose && PlayerTouchedRay && !IsBlind && !IsChasing
            && !PlayerStatus.HidingFromHouseEnemy && !EnemyVision.SC.Entered_SC)
        {
            IsFollowingSound = false;
            IsChasing = true;
            IsWalking = false;
            IsIdle = false;
            IsSearching = false;
            TimerChoosing = 0f;
            SearchTimer = 0f;
            TimerBedCaught = 0f;
        }

        if (!CaughtPlayer && !IsDying)
        {
            Vector3 doorRayDir = OpenDoorRay.TransformDirection(Vector3.forward);
#if UNITY_EDITOR
            Debug.DrawRay(OpenDoorRay.transform.position, doorRayDir * DoorDistance, Color.green);
#endif

            if (Physics.Raycast(OpenDoorRay.position, doorRayDir, out RaycastHit doorHit, DoorDistance, LayerEx))
            {
                if (_lastDoorCol != doorHit.collider)
                {
                    _lastDoorCol = doorHit.collider;
                    _lastDoorName = doorHit.collider.gameObject.name;
                }

                string hitName = _lastDoorName;
                bool resetDoorState = false;

                switch (hitName)
                {
                    case "Innerdoor":
                    case "SmallDoor":
                    case "MeatDoor":
                    case "OldHouseWoodenDoor":
                    case "OuthouseDoor":
                    case "StealDoor":
                        IsOpeningDoor = true;
                        TimerMaxDoor = 2.0f;
                        LockedDoorAttempts = 0f;
                        TimerDoorOpening += Time.deltaTime;
                        if (TimerDoorOpening >= TimerMaxDoor)
                        {
                            doorHit.collider.GetComponent<AnimatedStuff>().OpenAction();
                            TimerDoorOpening = 0f;
                            _lastDoorCol = null;
                        }
                        break;

                    case "GarderobDoor":
                    case "MetalLockerDoor":
                        if (CanOpenClosets)
                        {
                            IsOpeningDoor = true;
                            TimerMaxDoor = 1.0f;
                            LockedDoorAttempts = 0f;
                            TimerDoorOpening += Time.deltaTime;
                            Agent.isStopped = true;
                            if (TimerDoorOpening >= TimerMaxDoor)
                            {
                                doorHit.collider.GetComponent<AnimatedStuff>().OpenAction();
                                TimerDoorOpening = 0f;
                                _lastDoorCol = null;
                            }
                        }
                        else
                        {
                            Agent.isStopped = IsChasing;
                            IsOpeningDoor = false;
                            TimerDoorOpening = 0f;
                        }
                        break;

                    case "Motorhuv2":
                    case "ClosetDoorR2":
                    case "ClosetDoorL2":
                        IsOpeningDoor = true;
                        TimerMaxDoor = 0.1f;
                        LockedDoorAttempts = 0f;
                        TimerDoorOpening += Time.deltaTime;
                        if (TimerDoorOpening >= TimerMaxDoor)
                        {
                            doorHit.collider.GetComponent<AnimatedStuff>().CloseAction();
                            TimerDoorOpening = 0f;
                            _lastDoorCol = null;
                        }
                        break;

                    case "BastuDoor":
                        Sauna sauna = doorHit.collider.GetComponentInParent<Sauna>();
                        if (sauna.Closed && !sauna.PutHandle)
                        {
                            IsOpeningDoor = true;
                            TimerMaxDoor = 2.0f;
                            LockedDoorAttempts = 0f;
                            TimerDoorOpening += Time.deltaTime;
                            if (TimerDoorOpening >= TimerMaxDoor)
                            {
                                sauna.OpenDoor();
                                TimerDoorOpening = 0f;
                            }
                        }
                        else if (sauna.PutHandle && IsInSauna && TimerInSauna >= TimerSaunaMax)
                        {
                            IsOpeningDoor = true;
                            TimerMaxDoor = 2.0f;
                            TimerDoorOpening += Time.deltaTime;

                            bool playLocked = false;
                            if (TimerDoorOpening > 0.4f && LockedDoorAttempts == 0f) { LockedDoorAttempts = 1.0f; playLocked = true; }
                            else if (TimerDoorOpening > 0.8f && LockedDoorAttempts == 1f) { LockedDoorAttempts = 2.0f; playLocked = true; }
                            else if (TimerDoorOpening > 1.2f && LockedDoorAttempts == 2f) { LockedDoorAttempts = 3.0f; playLocked = true; }
                            else if (TimerDoorOpening > 2.0f && LockedDoorAttempts == 3f) { sauna.RemoveHandle(); LockedDoorAttempts = 0f; }

                            if (playLocked)
                            {
                                doorHit.collider.GetComponent<Animation>().Play("InnerdoorLocked 0");
                                doorHit.collider.GetComponentInParent<AudioSource>().PlayOneShot(sauna.DoorLocked);
                            }
                        }
                        else
                        {
                            resetDoorState = true;
                        }
                        break;

                    case "Backdoor":
                        IsOpeningDoor = true;
                        TimerMaxDoor = 2.0f;
                        TimerDoorOpening += Time.deltaTime;
                        if (TimerDoorOpening > 0.8f && LockedDoorAttempts == 0f) { LockedDoorAttempts = 1.0f; doorHit.collider.GetComponent<BackdoorManage>().LockedAttempt(); }
                        else if (TimerDoorOpening > 1.6f && LockedDoorAttempts == 1f) { LockedDoorAttempts = 2.0f; doorHit.collider.GetComponent<BackdoorManage>().LockedAttempt(); }
                        else if (TimerDoorOpening > 2.4f && LockedDoorAttempts == 2f) { LockedDoorAttempts = 3.0f; doorHit.collider.GetComponent<BackdoorManage>().LockedAttempt(); }
                        else if (TimerDoorOpening > 4.3f && LockedDoorAttempts == 3f) { LockedDoorAttempts = 0f; doorHit.collider.GetComponent<BackdoorManage>().OpenDoor(); }
                        Agent.isStopped = true;
                        break;

                    case "InnerdoorVind":
                        IsOpeningDoor = true;
                        TimerMaxDoor = 2.0f;
                        TimerDoorOpening += Time.deltaTime;
                        if (TimerDoorOpening > 0.8f && LockedDoorAttempts == 0f) { LockedDoorAttempts = 1.0f; doorHit.collider.GetComponent<AtticDoorManage>().LockedAttempt(); }
                        else if (TimerDoorOpening > 1.6f && LockedDoorAttempts == 1f) { LockedDoorAttempts = 2.0f; doorHit.collider.GetComponent<AtticDoorManage>().LockedAttempt(); }
                        else if (TimerDoorOpening > 2.4f && LockedDoorAttempts == 2f) { LockedDoorAttempts = 3.0f; doorHit.collider.GetComponent<AtticDoorManage>().LockedAttempt(); }
                        else if (TimerDoorOpening > 4.3f && LockedDoorAttempts == 3f) { LockedDoorAttempts = 0f; doorHit.collider.GetComponent<AtticDoorManage>().OpenDoor(); }
                        Agent.isStopped = true;
                        break;

                    case "prisonDoor":
                        PrisondoorGranny prisonDoor = doorHit.collider.GetComponent<PrisondoorGranny>();
                        if (prisonDoor.PCT.Locked && !prisonDoor.PCT.StoppedStuff)
                        {
                            IsOpeningDoor = true;
                            TimerMaxDoor = 2.0f;
                            TimerDoorOpening += Time.deltaTime;
                            if (TimerDoorOpening > 0.4f && LockedDoorAttempts == 0f) { LockedDoorAttempts = 1.0f; prisonDoor.GrannyAttempts(); }
                            else if (TimerDoorOpening > 0.8f && LockedDoorAttempts == 1f) { LockedDoorAttempts = 2.0f; prisonDoor.GrannyAttempts(); }
                            else if (TimerDoorOpening > 1.2f && LockedDoorAttempts == 2f) { LockedDoorAttempts = 3.0f; prisonDoor.GrannyAttempts(); }
                            else if (TimerDoorOpening > 2.0f && LockedDoorAttempts == 3f) { LockedDoorAttempts = 0f; prisonDoor.GrannySmackDoor(); }
                            Agent.isStopped = false;
                        }
                        else
                        {
                            resetDoorState = true;
                        }
                        break;

                    default:
                        resetDoorState = true;
                        break;
                }

                if (resetDoorState)
                {
                    Agent.isStopped = false;
                    IsOpeningDoor = false;
                    TimerDoorOpening = 0f;
                }
            }
            else
            {
                _lastDoorCol = null;
                TimerDoorOpening = 0f;
                LockedDoorAttempts = 0f;
                IsOpeningDoor = false;
                Agent.isStopped = false;
            }

            if (_lookAtMotor != null && PlayerHead != null && _lookAtMotor._TargetTransform != PlayerHead)
            {
                _lookAtMotor._TargetTransform = PlayerHead;
            }

            if (!IsChasing && !IsAngry && !IsDying && !PepperedEnemy)
            {
                GameObject foundNoise = GameObject.FindGameObjectWithTag(NoiseObjectTag);
                if (foundNoise != null)
                {
                    IsFollowingSound = true;
                    IsWalking = false;
                    IsIdle = false;
                    IsSearching = false;
                    TimerChoosing = 0f;
                    SearchTimer = 0f;
                    TimerBedCaught = 0f;
                    NoiseObj = foundNoise;
                }
            }

            if (NeedsToBirthTrap)
            {
                TimerAfterSearchTrap += Time.deltaTime;
                if (TimerAfterSearchTrap >= TimerAfterSearchTrapMax)
                {
                    PlacingTrap = true;
                    NeedsToBirthTrap = false;
                    TimerAfterSearchTrap = 0f;
                }
            }
            else
            {
                TimerAfterSearchTrap = 0f;
            }

            if (PlacingTrap)
            {
                TimerDropTrap += Time.deltaTime;
                if (TimerDropTrap >= TimerMaxTrap)
                {
                    GameObject trapPrefab = _isNMTextures ? BearTrapNM : BearTrap;
                    Instantiate(trapPrefab, PointTrap.position, PointTrap.rotation);
                    PlacingTrap = false;
                    TimerDropTrap = 0f;
                }
            }
            else
            {
                TimerDropTrap = 0f;
            }

            if (IsAngry && !PepperedEnemy && !IsChasing)
            {
                IsFollowingSound = false;
                IsChasing = true;
                IsWalking = false;
                IsIdle = false;
                IsSearching = false;
                TimerChoosing = 0f;
                SearchTimer = 0f;
                TimerBedCaught = 0f;
            }

            if (PlacingTrap || IsOpeningDoor)
            {
                FootstepS.volume -= Time.deltaTime * 1.5f;
            }
            else if (FootstepS.volume != 1.0f)
            {
                FootstepS.volume = 1.0f;
            }

            if ((Spray.activeSelf || Crossbow.activeSelf)
                && (!Spray.activeSelf || !ScreenEffects.Blinded)
                && !UsingWeaponProjectile && EnemyVision.Seeing && IsChasing
                && !_playerFH.isLanding && !_playerFH.isFalling
                && !PlayerStatus.HidingUnderThings)
            {
                TimerShoot += Time.deltaTime;
                if (TimerShoot >= TimerMaxShoot)
                {
                    TimerShoot = 0f;
                    UsingWeaponProjectile = true;
                    StartCoroutine(UsageProjectile());
                }
            }

            if (IsInSauna && Sdeath.Sauna.PutHandle)
            {
                TimerInSauna += Time.deltaTime;

                if (Sdeath.GrannyPresence)
                {
                    if (!IsChasing)
                    {
                        IsFollowingSound = false;
                        IsChasing = true;
                        IsWalking = false;
                        IsIdle = false;
                        IsSearching = false;
                        TimerChoosing = 0f;
                        SearchTimer = 0f;
                        TimerBedCaught = 0f;
                    }

                    TimerInDangerSauna += Time.deltaTime;
                    if (TimerInDangerSauna >= 13.5f)
                    {
                        EC.GrannyDeath(false);
                    }
                }

                if (TimerInSauna >= TimerSaunaMax)
                {
                    CurrentTarget = SaunaPoint2.position;
                    Agent.SetDestination(CurrentTarget);
                }
            }
            else
            {
                TimerInSauna = 0f;
                TimerInDangerSauna = 0f;
            }

            if (IsBlind)
            {
                SetActiveIfChanged(EyeLock, true);
                SetActiveIfChanged(SensorSprayKill, true);
                BlindTimer += Time.deltaTime;
                if (BlindTimer >= 30.0f)
                {
                    IsBlind = false;
                    BlindTimer = 0f;
                }
            }
            else
            {
                BlindTimer = 0f;
                SetActiveIfChanged(SensorSprayKill, false);
                SetActiveIfChanged(EyeLock, false);
            }

            if (IsChasing && !CaughtPlayer)
            {
                ScreenEffects.NormalSee = true;
                CurrentTarget = PlayerSpot.transform.position;

                if (EnemyVision.IsChasing)
                {
                    MusicBG.GrannyHunting = true;
                    BC.enabled = true;
                }

                IsWalking = false;
                IsIdle = false;
                IsFollowingSound = false;

                Agent.SetDestination(PlayerStatus.HidingUnderThings ? PlayerPos : CurrentTarget);

                if (UnSeenPlayer && !IsAngry && !EnemyVision.PlayerSpotted)
                {
                    float maxDist = Agent.isStopped ? 4.5f : 2.5f;
                    if (Agent.velocity == Vector3.zero && !IsOpeningDoor
                        && Vector3.Distance(transform.position, Agent.destination) <= maxDist)
                    {
                        EnemyVision.TimerStopVision = 100.0f;
                    }
                }

                if (EnemyVision.PlayerSpotted || IsAngry)
                {
                    if (Agent.velocity == Vector3.zero
                        && Vector3.Distance(transform.position, Player.position) <= 2.5f)
                    {
                        if (PlayerStatus.InCoffinAttic) PlayerStatus.CoffinHide1.GetOutM();
                        else if (PlayerStatus.InCoffinBackyard) PlayerStatus.CoffinHide2.GetOutM();
                        else if (PlayerStatus.InCar && !PlayerStatus.CarHide.CarShit.CarMoving) PlayerStatus.CarHide.GetOutM();
                        else if (PlayerStatus.InBed1 || PlayerStatus.InBed2 || PlayerStatus.InBed3)
                        {
                            TimerBedCaught += Time.deltaTime;
                            if (TimerBedCaught >= MaxBedCaughtTimer && !Ally.CaughtPlayer)
                            {
                                IsChasing = false;
                                TimerBedCaught = 0f;
                                EnemyVision.enabled = false;
                                Agent.speed = 0f;
                                Agent.baseOffset = 0f;
                                BC.enabled = false;
                                MusicBG.GrannyHunting = false;
                                ScreenEffects.NormalSee = false;
                                PlayerStatus.GrannyCaughtYouBed();
                                JumpscareBed.Play();
                                Anim.Play(UnderBed.name);
                                CaughtPlayer = true;
                                Ally.StopAI();
                            }
                        }
                    }
                }
                else
                {
                    TimerBedCaught = 0f;
                }

                Agent.speed = (IsOpeningDoor || SaunaLocked || UsingWeaponProjectile) ? 0f : Run_Speed;
                MurderNoiseObjs();
                TimerNearNoise = 0f;
                AtDishes = false;
            }
            else if (IsIdle && !IsAngry && !CaughtPlayer)
            {
                TimerChoosing += Time.deltaTime;
                Anim.CrossFade(Idle.name);
                if (TimerChoosing >= TimerMaxNewNav)
                {
                    TimerChoosing = 0f;
                    ChooseWaypoint();
                }
                AtDishes = false;
            }
            else if (IsSearching && !IsAngry && !CaughtPlayer)
            {
                Agent.speed = 0f;
                if (Agent.velocity == Vector3.zero)
                {
                    TimerNearNoise = 0f;
                    SearchTimer += Time.deltaTime;
                    Anim.CrossFade(Search.name);

                    if (SearchTimer >= MaxSearch)
                    {
                        SearchTimer = 0f;
                        IsSearching = false;
                        if (TrapPregnant)
                        {
                            traps = GameObject.FindGameObjectsWithTag("BearTrapActivated");
                            if (traps.Length < _maxTrapsLimit)
                            {
                                NeedsToBirthTrap = true;
                            }
                        }
                        Furni.CleanUp();
                        GrannyVoiceSource.PlayOneShot(VoiceLinesEnemy[Random.Range(0, VoiceLinesEnemy.Length)]);
                        ChooseWaypoint();
                    }
                }
                AtDishes = false;
            }
            else if (IsFollowingSound && !IsAngry && !CaughtPlayer && !PepperedEnemy)
            {
                IsWalking = false;
                if (NoiseObj != null) CurrentTarget = NoiseObj.transform.position;

                Agent.SetDestination(CurrentTarget);
                Agent.speed = (IsOpeningDoor || SaunaLocked) ? 0f : Run_Speed;

                if (Vector3.Distance(transform.position, Agent.destination) <= DistanceFromNav)
                {
                    TimerNearNoise += Time.deltaTime;
                    if (TimerNearNoise >= TimerMaxNoise)
                    {
                        IsFollowingSound = false;
                        IsSearching = true;
                        if (NoiseObj != null)
                        {
                            MurderNoiseObjs();
                            TimerNearNoise = 0f;
                        }
                    }
                }
                else
                {
                    TimerNearNoise = 0f;
                }
                AtDishes = false;
            }
            else if (!IsWalking && AtDishes && !IsChasing && !IsFollowingSound && !IsSearching)
            {
                Agent.speed = 0f;
                Anim.CrossFade(WashingDishes.name);
                TimerWashingDishes += Time.deltaTime;
                if (TimerWashingDishes >= TimerMaxDishes)
                {
                    TimerWashingDishes = 0f;
                    AtDishes = false;
                    ChooseWaypoint();
                }
            }
            else if (IsWalking && !IsFollowingSound && !IsAngry)
            {
                Agent.speed = (IsOpeningDoor || PlacingTrap) ? 0f : Walk_Speed;
                Anim.CrossFade(WalkAnim.name);
                Anim[WalkAnim.name].speed = Walk_Anim;
                Agent.SetDestination(CurrentTarget);

                if (Vector3.Distance(transform.position, Agent.destination) <= DistanceFromNav)
                {
                    if (Waypoints[CurrentWaypoint].gameObject.name == "Nav1")
                    {
                        IsWalking = false;
                        if (IsBlind)
                        {
                            IsIdle = true;
                        }
                        else
                        {
                            TimerWashingDishes = 0f;
                            AtDishes = true;
                            transform.position = SP_Dishes.position;
                            transform.rotation = SP_Dishes.rotation;
                        }
                    }
                    else
                    {
                        IsWalking = false;
                        IsIdle = true;
                        AtDishes = false;
                    }
                }
            }

            if (Agent.velocity == Vector3.zero && !CaughtPlayer)
            {
                if (!PepperedEnemy && !AtDishes)
                {
                    if (!IsChasing)
                    {
                        if (IsSearching && !IsInSauna && TimerInSauna < TimerSaunaMax)
                            Anim.CrossFade(Search.name);
                        else if (Sdeath.Sauna.PutHandle && IsInSauna && !IsIdle && !IsWalking && !IsOpeningDoor && !IsFollowingSound)
                        {
                            Anim.CrossFade(Idle.name);
                            LookAtThings(SaunaPoint.gameObject, 15.0f);
                        }
                        else
                            Anim.CrossFade(Idle.name);
                    }
                    else
                    {
                        if (UsingWeaponProjectile) LookAtThings(Player.gameObject, 15.0f);
                        else Anim.CrossFade(Idle.name);

                        if (!IsOpeningDoor && !Sdeath.GrannyPresence && !UsingWeaponProjectile)
                        {
                            if (PlayerStatus.InBed1) LookAtThings(BedCam1.gameObject, 15.0f);
                            else if (PlayerStatus.InBed2) LookAtThings(BedCam2.gameObject, 15.0f);
                            else if (PlayerStatus.InBed3) LookAtThings(BedCam3.gameObject, 15.0f);
                            else LookAtThings(Player.gameObject, 15.0f);
                        }
                        else if (Sdeath.Sauna.PutHandle && IsInSauna)
                        {
                            LookAtThings(SaunaPoint.gameObject, 15.0f);
                        }
                    }
                }
            }
            else if (!PepperedEnemy)
            {
                if (IsWalking && !PlacingTrap)
                {
                    Anim.CrossFade(WalkAnim.name);
                    Anim[WalkAnim.name].speed = Walk_Anim;
                }
                else if (IsFollowingSound || IsSearching || (IsChasing && !UsingWeaponProjectile))
                {
                    Anim.CrossFade(WalkAnim.name);
                    Anim[WalkAnim.name].speed = Run_Anim;
                }
                else if (IsChasing && UsingWeaponProjectile)
                {
                    LookAtThings(Player.gameObject, 15.0f);
                }
            }

            if (Vector3.Distance(transform.position, Player.position) <= DistanceJumpscare
                && IsChasing && !Ally.CaughtPlayer && !UsingWeaponProjectile && !WJ.IsJumping
                && !_playerFH.isLanding && !_playerFH.isFalling
                && !PlayerStatus.HidingUnderThings && EnemyVision.Seeing)
            {
                Agent.speed = 0f;
                Agent.enabled = false;
                CaughtPlayer = true;
                PlayerStatus.GrannyCaughtYou();
                MurderNoiseObjs();
                BC.enabled = false;
                MusicBG.GrannyHunting = false;
                ScreenEffects.NormalSee = false;

                if (_isNMTextures)
                {
                    JumpscareHit.Play();
                    JumpscareHitNM.Play();
                }
                else
                {
                    JumpscareHit.Play();
                }

                if (Ally.gameObject.activeSelf) Ally.StopAI();

                Anim.CrossFade(JumpscarePlayer.name);
                StartCoroutine(SmackTimer());
                AtDishes = false;
            }
        }

        if (CaughtPlayer)
        {
            if (PlayerStatus.InBed1) LookAtThings(BedCam1.gameObject, 15.0f);
            else if (PlayerStatus.InBed2) LookAtThings(BedCam2.gameObject, 15.0f);
            else if (PlayerStatus.InBed3) LookAtThings(BedCam3.gameObject, 15.0f);
            else LookAtThings(Player.gameObject, 15.0f);
        }

        if (AtDishes)
        {
            SetActiveIfChanged(DishesDone, true);
            transform.position = SP_Dishes.position;
            transform.rotation = SP_Dishes.rotation;
        }
        else
        {
            SetActiveIfChanged(DishesDone, false);
        }

        int weaponDropState = (!PepperedEnemy && !IsDying) ? 0 : 1;
        if (_lastWeaponDropState != weaponDropState)
        {
            _lastWeaponDropState = weaponDropState;
            bool droppable = weaponDropState == 1;
            int targetLayer = droppable ? _itemLayer : _grannyParentLayer;

            if (_crossbowCol != null) _crossbowCol.enabled = droppable;
            if (Crossbow != null) Crossbow.layer = targetLayer;
            if (_sprayCol != null) _sprayCol.enabled = droppable;
            if (Spray != null) Spray.layer = targetLayer;
        }
    }

    private IEnumerator FreezeProcess()
    {
        yield return new WaitForSeconds(2.5f);
        EC.GrannyFrozeDeath();
    }

    public void FrozenEnemy()
    {
        MurderNoiseObjs();
        TimerNearNoise = 0f;
        BC.enabled = false;
        MusicBG.GrannyHunting = false;
        IsChasing = false;
        IsSearching = false;
        ScreenEffects.NormalSee = false;
        CurrentTarget = transform.position;
        Agent.enabled = false;
        IsDying = true;
        Anim.CrossFade(Frozen.name);
        StartCoroutine(FreezeProcess());
        AtDishes = false;
        UsingWeaponProjectile = false;
    }

    public void LookAtThings(GameObject ThatThing, float RotateSpeed)
    {
        Vector3 dir = new Vector3(
            ThatThing.transform.position.x - transform.position.x,
            0f,
            ThatThing.transform.position.z - transform.position.z
        );
        Quaternion targetRotation = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * RotateSpeed);
    }

    public void MurderNoiseObjs()
    {
        if (GameObject.FindGameObjectWithTag(NoiseObjectTag) == null)
            return;

        GameObject[] noiseObjs = GameObject.FindGameObjectsWithTag(NoiseObjectTag);
        for (int i = 0; i < noiseObjs.Length; i++)
        {
            if (noiseObjs[i] != gameObject)
                Destroy(noiseObjs[i]);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            PlayerClose = false;
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
            PlayerClose = true;
    }

    private IEnumerator PepperedTimer()
    {
        yield return new WaitForSeconds(2.5f);
        if (!PlayerStatus.Killed && !PlayerStatus.IsJumpscared && !IsDying)
        {
            MurderNoiseObjs();
            ChooseWaypoint();
            BlindTimer = 0f;
            PepperedEnemy = false;
            IsFollowingSound = false;
            IsSearching = false;
        }
    }

    public void PepperHit()
    {
        IsBlind = true;
        PepperedEnemy = true;
        MurderNoiseObjs();
        TimerNearNoise = 0f;
        TimerChoosing = 0f;
        SearchTimer = 0f;
        TimerBedCaught = 0f;
        BC.enabled = false;
        MusicBG.GrannyHunting = false;
        IsChasing = false;
        EnemyVision.IsChasing = false;
        EnemyVision.TimerStopVision = 0f;
        IsSearching = false;
        IsWalking = false;
        IsIdle = false;
        Agent.speed = 0f;
        ScreenEffects.NormalSee = false;
        CurrentTarget = transform.position;
        BlindTimer = 0f;
        IsDying = false;
        Anim.CrossFade(Pepper.name);
        StartCoroutine(PepperedTimer());
        AtDishes = false;
        UsingWeaponProjectile = false;
    }

    public void ResetAIDecision()
    {
        MurderNoiseObjs();
        Agent.enabled = true;
        TimerNearNoise = 0f;
        Anim.CrossFade(Idle.name);
        EnemyVision.enabled = true;
        CaughtPlayer = false;
        IsDying = false;
    }

    public void ResetCertainTimer()
    {
        TimerChoosing = 0f;
        SearchTimer = 0f;
        TimerBedCaught = 0f;
    }

    public void SensorPlayer()
    {
        if (!CaughtPlayer && !PepperedEnemy && !Ally.CaughtPlayer && !IsDying && PlayerTouchedRay)
        {
            if (WJ.IsJumping || _playerFH.isLanding || _playerFH.isFalling || PlayerStatus.HidingUnderThings)
                return;

            Agent.speed = 0f;
            Agent.enabled = false;
            CaughtPlayer = true;
            PlayerStatus.GrannyCaughtYou();
            MurderNoiseObjs();
            BC.enabled = false;
            MusicBG.GrannyHunting = false;
            ScreenEffects.NormalSee = false;

            if (_isNMTextures)
            {
                JumpscareHit.Play();
                JumpscareHitNM.Play();
            }
            else
            {
                JumpscareHit.Play();
            }

            if (Ally.gameObject.activeSelf) Ally.StopAI();

            Anim.CrossFade(JumpscarePlayer.name);
            StartCoroutine(SmackTimer());
        }
    }

    public void ShootDart()
    {
        MurderNoiseObjs();
        TimerNearNoise = 0f;
        BC.enabled = false;
        MusicBG.GrannyHunting = false;
        IsChasing = false;
        IsSearching = false;
        ScreenEffects.NormalSee = false;
        CurrentTarget = transform.position;
        Agent.enabled = false;
        IsDying = true;
        Anim.CrossFade(Tranquilized.name);
        StartCoroutine(DartProcess());
        AtDishes = false;
        UsingWeaponProjectile = false;
    }

    private IEnumerator SmackTimer()
    {
        yield return new WaitForSeconds(0.72f);
        HitSound.Play();
        PlayerStatus.KnockDeath();
        yield return new WaitForSeconds(0.3f);
    }

    public void SpeakEnemy()
    {
        GrannyVoiceSource.PlayOneShot(VoiceLinesEnemy[Random.Range(0, VoiceLinesEnemy.Length)]);
    }

    private void Start()
    {
        _isNMTextures = PlayerPrefs.GetInt("Textures") == 1;
        int diff = PlayerPrefs.GetInt("Diff");
        _maxTrapsLimit = diff == 5 ? 15 : 5;

        if (diff == 0) { Run_Speed = 2.5f; Run_Anim = 1.25f; TimerMaxShoot = 1.8f; }
        else if (diff == 1) { Run_Speed = 3.8f; Run_Anim = 1.9f; TimerMaxShoot = 1.4f; }
        else if (diff == 2) { Run_Speed = 5.0f; Run_Anim = 2.5f; TimerMaxShoot = 0.9f; }
        else if (diff == 3) { Run_Speed = 8.5f; Run_Anim = 4.25f; TimerMaxShoot = 0.5f; }
        else if (diff == 4) { Run_Speed = 12.0f; Run_Anim = 5.0f; DistanceJumpscare = 3.5f; TimerSaunaMax = 5.0f; TimerMaxShoot = 0.2f; }
        else if (diff == 5) { Run_Speed = 14.0f; Run_Anim = 5.6f; DistanceJumpscare = 4.0f; TimerSaunaMax = 5.0f; TimerMaxShoot = 0.1f; }

        if (!ChooseWeapon)
        {
            ChooseWeapon = true;
            int wp = PlayerPrefs.GetInt("GrannyWP");
            if (wp == 1) { Bats.SetActive(false); Crossbow.SetActive(true); }
            else if (wp == 2) { Bats.SetActive(false); Spray.SetActive(true); }
        }
    }

    public void StopAI()
    {
        MurderNoiseObjs();
        TimerNearNoise = 0f;
        BC.enabled = false;
        MusicBG.GrannyHunting = false;
        IsChasing = false;
        IsSearching = false;
        ScreenEffects.NormalSee = false;
        CurrentTarget = transform.position;
        Agent.enabled = false;
        Anim.CrossFade(Idle.name);
        EnemyVision.enabled = false;
        CaughtPlayer = true;
        IsDying = false;
        AtDishes = false;
        UsingWeaponProjectile = false;
    }

    public void StopChase()
    {
        MurderNoiseObjs();
        EnemyVision.IsChasing = false;
        TimerNearNoise = 0f;
        BC.enabled = false;
        MusicBG.GrannyHunting = false;
        IsFollowingSound = false;
        IsChasing = false;
        IsSearching = true;
        ScreenEffects.NormalSee = false;
        CurrentTarget = transform.position;
    }

    private IEnumerator UsageProjectile()
    {
        string animName = "UsePepperSpray";
        if (Crossbow.activeSelf)
        {
            Anim.CrossFade("ShootDart");
            animName = "ShootDart";
        }
        else if (Spray.activeSelf)
        {
            Anim.CrossFade("UsePepperSpray");
            animName = "UsePepperSpray";
        }

        yield return new WaitForSeconds(Anim[animName].length / Anim[animName].speed);
        UsingWeaponProjectile = false;
    }
}