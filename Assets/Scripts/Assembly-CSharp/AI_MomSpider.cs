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

public class AI_MomSpider : MonoBehaviour
{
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
    public bool RunningToPoint;
    public bool IsAngry;
    public bool IsChasing;
    public bool IsWalking;
    public bool IsIdle;
    public bool IsHit;
    public bool IsEating;
    public float TimerMaxNewNav = 5.0f;
    public float TimerChoosing;
    public float DistanceFromNav = 2.0f;
    public bool PlayerClose;
    public Transform Run1;
    public Transform Run2;
    public Enter_SC SC;
    public bool CapableOfWebs;
    public GameObject Web;
    public Transform WebSpawnP;
    public bool WebPregnant;
    public float TimerAddWeb;
    public float TimerMaxWeb;
    public Animation Anim;
    public AnimationClip WalkAnim;
    public AnimationClip Idle;
    public AnimationClip Stunned;
    public AnimationClip EatPlayer;
    public Eyes_MomSpider Eyes;
    public BoneController BC;
    public Transform PlayerHead;
    public Transform PlayerHeadHand;
    public Transform LookAtP;
    public ScreenEffects ScreenEffects;
    public BGManager BG;
    public AudioSource Steps;
    public AudioSource Breath;
    public AudioSource HitScream;
    public AudioSource MomEat;
    public Material Mom;
    public Texture MomNormal;
    public Texture MomAngry;
    public Texture MomNormalNM;
    public Texture MomAngryNM;
    public Color MomNormalEyes;
    public Color MomAngryEyes;
    public TeddyHunt TH;
    public Transform NewNav;

    private enum MomAIState
    {
        None,
        Hit,
        Eating,
        Angry,
        Chasing,
        Idle,
        RunningToPoint,
        Walking
    }

    private static readonly int GlowColorId = Shader.PropertyToID("_GlowColor");

    private LookAtMotor _lookAtMotor;
    private AudioSource _screamAudio;
    private WaitForSeconds _waitStunned;
    private WaitForSeconds _waitReset;

    private string _walkAnimName;
    private string _idleAnimName;
    private string _stunnedAnimName;
    private string _eatAnimName;

    private AnimationState _walkAnimState;
    private AnimationState _eatAnimState;

    private int _lastTextureMode = -1;
    private bool _lastAlreadyHunted;
    private float _sqrDistanceFromNav;

    private void Awake()
    {
        _waitReset = new WaitForSeconds(19.0f);
        _sqrDistanceFromNav = DistanceFromNav * DistanceFromNav;

        if (BC != null)
        {
            _lookAtMotor = BC.GetMotor<LookAtMotor>();
        }

        if (Eyes != null && Eyes.ScreamSee != null)
        {
            _screamAudio = Eyes.ScreamSee.GetComponent<AudioSource>();
        }

        if (Anim != null)
        {
            if (WalkAnim != null)
            {
                _walkAnimName = WalkAnim.name;
                _walkAnimState = Anim[_walkAnimName];
            }
            if (Idle != null)
            {
                _idleAnimName = Idle.name;
            }
            if (Stunned != null)
            {
                _stunnedAnimName = Stunned.name;
                AnimationState stunnedState = Anim[_stunnedAnimName];
                if (stunnedState != null)
                {
                    _waitStunned = new WaitForSeconds(stunnedState.length);
                }
            }
            if (EatPlayer != null)
            {
                _eatAnimName = EatPlayer.name;
                _eatAnimState = Anim[_eatAnimName];
            }
        }
    }

    private void Start()
    {
        if (Agent != null)
        {
            Agent.enabled = true;
        }

        switch (PlayerPrefs.GetInt("Diff"))
        {
            case 0:
                Run_Speed = 3.4f;
                Run_Anim = 1.35f;
                break;
            case 1:
                Run_Speed = 4.8f;
                Run_Anim = 1.6f;
                break;
            case 2:
                Run_Speed = 5.5f;
                Run_Anim = 1.83f;
                break;
            case 3:
                Run_Speed = 8.5f;
                Run_Anim = 2.83f;
                break;
            case 4:
                Run_Speed = 11.0f;
                Run_Anim = 3.4f;
                CapableOfWebs = true;
                break;
            case 5:
                Run_Speed = 13.5f;
                Run_Anim = 3.75f;
                CapableOfWebs = true;
                break;
        }

        Transform startPoint = Random.Range(0, 2) == 0 ? Run1 : Run2;
        if (startPoint != null)
        {
            CurrentTarget = startPoint.position;
            RunningToPoint = true;
        }
        else
        {
            ChooseWaypoint();
        }
    }

    public void AddNewNav()
    {
        if (Waypoints != null && NewNav != null)
        {
            Waypoints.Add(NewNav);
        }
    }

    public void ChaseAction()
    {
        if (!IsHit && !IsEating)
        {
            IsChasing = true;
            IsWalking = false;
            IsIdle = false;
            RunningToPoint = false;

            if (Player != null)
            {
                SetAgentDestination(Player.position);
            }
        }
    }

    public void ChooseWaypoint()
    {
        if (Waypoints == null || Waypoints.Count == 0)
        {
            IsWalking = false;
            IsIdle = true;
            return;
        }

        if (Waypoints.Count == 1)
        {
            WaypointNumb = 0;
        }
        else
        {
            do
            {
                WaypointNumb = Random.Range(0, Waypoints.Count);
            }
            while (WaypointNumb == CurrentWaypoint);
        }

        CurrentWaypoint = WaypointNumb;
        if (Waypoints[WaypointNumb] != null)
        {
            CurrentTarget = Waypoints[WaypointNumb].position;
            IsWalking = true;
            IsIdle = false;
        }
        else
        {
            IsWalking = false;
            IsIdle = true;
        }
    }

    public void HitMom()
    {
        if (!IsEating)
        {
            IsChasing = false;
            IsWalking = false;
            IsIdle = false;
            IsHit = true;
            RunningToPoint = false;

            if (_screamAudio != null) _screamAudio.Stop();
            if (HitScream != null) HitScream.Play();
            if (Anim != null && !string.IsNullOrEmpty(_stunnedAnimName))
            {
                Anim.CrossFade(_stunnedAnimName);
            }

            StopAllCoroutines();
            StartCoroutine(MomHit());
        }
    }

    public void MomCaughtPlayer()
    {
        if (IsEating) return;

        if (BC != null) BC.enabled = true;

        if (BG != null)
        {
            if (BG.HouseMusic != null) BG.HouseMusic.gameObject.SetActive(false);
            BG.MomHunting = false;
            if (BG.CellarMusic != null) BG.CellarMusic.gameObject.SetActive(false);
        }

        if (Anim != null && !string.IsNullOrEmpty(_eatAnimName))
        {
            if (_eatAnimState != null) _eatAnimState.speed = 0.7f;
            Anim.CrossFade(_eatAnimName);
        }

        if (_screamAudio != null) _screamAudio.Stop();
        if (Eyes != null && Eyes.PlayerStatus != null) Eyes.PlayerStatus.MomDeath();
        if (MomEat != null) MomEat.Play();

        IsEating = true;
        if (SC != null && SC.MomMesh != null) SC.MomMesh.SetActive(true);

        if (Agent != null && Agent.enabled && Agent.isOnNavMesh)
        {
            Agent.destination = transform.position;
        }

        PlayerClose = false;
        StartCoroutine(ResetEntireThing());
    }

    public void StopChase()
    {
        if (!IsEating)
        {
            ResetToPatrol();
            if (CapableOfWebs)
            {
                WebPregnant = true;
            }
        }
    }

    private void ResetToPatrol()
    {
        IsChasing = false;
        if (BC != null) BC.enabled = false;
        if (ScreenEffects != null) ScreenEffects.NormalSee = false;
        if (BG != null) BG.MomHunting = false;

        if (Eyes != null)
        {
            Eyes.IsChasing = false;
            if (Eyes.ScreamSee != null) Eyes.ScreamSee.SetActive(false);
        }

        ChooseWaypoint();
        IsWalking = true;
        IsIdle = false;
        RunningToPoint = false;
    }

    private IEnumerator MomHit()
    {
        yield return _waitStunned;
        IsHit = false;

        bool enteredSC = SC != null && SC.Entered_SC;
        bool hiding = Eyes != null && Eyes.PlayerStatus != null && Eyes.PlayerStatus.HidingFromMom;

        if (!enteredSC)
        {
            ResetToPatrol();
        }
        else if (PlayerClose && !IsEating && !hiding)
        {
            MomCaughtPlayer();
        }
        else
        {
            ChaseAction();
        }
    }

    private IEnumerator ResetEntireThing()
    {
        yield return _waitReset;
        IsEating = false;
        PlayerClose = false;

        if (Eyes != null && Eyes.PlayerStatus != null && Eyes.PlayerStatus.MomPlayer != null)
        {
            Eyes.PlayerStatus.MomPlayer.SetActive(false);
        }

        if (BG != null && BG.CellarMusic != null)
        {
            BG.CellarMusic.gameObject.SetActive(true);
        }

        ResetToPatrol();
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerClose = false;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerClose = true;
        }
    }

    private void Update()
    {
        bool enteredSC = SC != null && SC.Entered_SC;
        bool hiding = Eyes != null && Eyes.PlayerStatus != null && Eyes.PlayerStatus.HidingFromMom;

        if (PlayerClose && !IsHit && !IsEating && enteredSC && !hiding)
        {
            if (IsChasing)
            {
                if (Eyes != null && Eyes.Seeing)
                {
                    MomCaughtPlayer();
                }
            }
            else
            {
                ChaseAction();
            }
        }

        UpdateAppearance();
        UpdateWebSpawning();

        if (_lookAtMotor == null && BC != null)
        {
            _lookAtMotor = BC.GetMotor<LookAtMotor>();
        }
        if (_lookAtMotor != null)
        {
            _lookAtMotor._TargetTransform = IsEating ? PlayerHeadHand : PlayerHead;
        }

        switch (GetCurrentState())
        {
            case MomAIState.Hit:
                if (BC != null) BC.enabled = false;
                if (Agent != null) Agent.speed = 0f;
                if (ScreenEffects != null) ScreenEffects.NormalSee = false;
                TimerChoosing = 0f;
                return;

            case MomAIState.Eating:
                if (PlayerHeadHand != null && LookAtP != null)
                {
                    PlayerHeadHand.LookAt(LookAtP.position);
                }
                return;

            case MomAIState.Angry:
                ChaseAction();
                if (!IsChasing) return;
                UpdateChaseBehavior(true, enteredSC, hiding);
                break;

            case MomAIState.Chasing:
                UpdateChaseBehavior(false, enteredSC, hiding);
                break;

            case MomAIState.Idle:
                TimerChoosing += Time.deltaTime;
                PlayCrossFade(_idleAnimName);
                if (TimerChoosing >= TimerMaxNewNav)
                {
                    TimerChoosing = 0f;
                    ChooseWaypoint();
                }
                break;

            case MomAIState.RunningToPoint:
                if (Agent != null) Agent.speed = 20.0f;
                PlayWalkAnim(2.5f, false);
                SetAgentDestination(CurrentTarget);

                if ((transform.position - CurrentTarget).sqrMagnitude <= _sqrDistanceFromNav)
                {
                    RunningToPoint = false;
                    IsIdle = true;
                }
                break;

            case MomAIState.Walking:
                if (Agent != null) Agent.speed = Walk_Speed;
                PlayWalkAnim(0.7f, true);
                SetAgentDestination(CurrentTarget);

                if ((transform.position - CurrentTarget).sqrMagnitude <= _sqrDistanceFromNav)
                {
                    IsWalking = false;
                    IsIdle = true;
                }
                break;
        }
    }

    private MomAIState GetCurrentState()
    {
        if (IsHit) return MomAIState.Hit;
        if (IsEating) return MomAIState.Eating;
        if (IsAngry) return MomAIState.Angry;
        if (IsChasing) return MomAIState.Chasing;
        if (IsIdle) return MomAIState.Idle;
        if (RunningToPoint) return MomAIState.RunningToPoint;
        if (IsWalking) return MomAIState.Walking;
        return MomAIState.None;
    }

    private void UpdateAppearance()
    {
        if (Mom == null || TH == null) return;

        int textures = PlayerPrefs.GetInt("Textures");
        bool alreadyHunted = TH.AlreadyHunted;

        if (textures == _lastTextureMode && alreadyHunted == _lastAlreadyHunted) return;

        _lastTextureMode = textures;
        _lastAlreadyHunted = alreadyHunted;

        switch (textures)
        {
            case 0:
                Mom.mainTexture = alreadyHunted ? MomAngry : MomNormal;
                Mom.SetColor(GlowColorId, alreadyHunted ? MomAngryEyes : MomNormalEyes);
                break;
            case 1:
                Mom.mainTexture = alreadyHunted ? MomAngryNM : MomNormalNM;
                Mom.SetColor(GlowColorId, alreadyHunted ? MomAngryEyes : MomNormalEyes);
                break;
        }
    }

    private void UpdateWebSpawning()
    {
        if (!WebPregnant)
        {
            TimerAddWeb = 0f;
            TimerMaxWeb = 0f;
            return;
        }

        TimerAddWeb += Time.deltaTime;

        switch ((int)TimerMaxWeb)
        {
            case 0:
                if (TimerAddWeb >= 2.5f)
                {
                    TimerMaxWeb = 1.0f;
                    SpawnWeb();
                }
                break;
            case 1:
                if (TimerAddWeb >= 7.0f)
                {
                    TimerMaxWeb = 2.0f;
                    SpawnWeb();
                }
                break;
            case 2:
                if (TimerAddWeb >= 13.0f)
                {
                    TimerAddWeb = 0f;
                    TimerMaxWeb = 0f;
                    WebPregnant = false;
                    SpawnWeb();
                }
                break;
        }
    }

    private void SpawnWeb()
    {
        if (Web != null && WebSpawnP != null)
        {
            Instantiate(Web, WebSpawnP.position, WebSpawnP.rotation);
        }
    }

    private void UpdateChaseBehavior(bool isAngry, bool enteredSC, bool hiding)
    {
        bool screamActive = Eyes != null && Eyes.ScreamSee != null && Eyes.ScreamSee.activeSelf;

        if (isAngry)
        {
            if (BC != null) BC.enabled = true;
            if (screamActive && BG != null) BG.MomHunting = enteredSC;
        }
        else if (screamActive)
        {
            if (BC != null) BC.enabled = true;
            if (BG != null) BG.MomHunting = enteredSC;
        }

        if (Agent != null) Agent.speed = Run_Speed;
        if (ScreenEffects != null) ScreenEffects.NormalSee = true;
        TimerChoosing = 0f;

        if (Agent != null && Agent.velocity.sqrMagnitude < 0.0001f)
        {
            PlayCrossFade(_idleAnimName);
            if (!screamActive && !hiding && Player != null)
            {
                Vector3 dir = new Vector3(
                    Player.position.x - transform.position.x,
                    0f,
                    Player.position.z - transform.position.z
                );
                if (dir.sqrMagnitude > 0.0001f)
                {
                    transform.rotation = Quaternion.Slerp(
                        transform.rotation,
                        Quaternion.LookRotation(dir),
                        Time.deltaTime * 15.0f
                    );
                }
            }
        }
        else
        {
            PlayWalkAnim(Run_Anim, true);
        }

        if (!isAngry && hiding)
        {
            return;
        }

        if (Player != null)
        {
            SetAgentDestination(Player.position);
        }
    }

    private void SetAgentDestination(Vector3 target)
    {
        if (Agent != null && Agent.enabled && Agent.isOnNavMesh)
        {
            if (!Agent.pathPending && (!Agent.hasPath || (Agent.destination - target).sqrMagnitude > 0.04f))
            {
                Agent.SetDestination(target);
            }
        }
    }

    private void PlayCrossFade(string clipName)
    {
        if (Anim != null && !string.IsNullOrEmpty(clipName))
        {
            Anim.CrossFade(clipName);
        }
    }

    private void PlayWalkAnim(float speed, bool useCrossFade)
    {
        if (Anim == null || string.IsNullOrEmpty(_walkAnimName)) return;

        if (_walkAnimState != null)
        {
            _walkAnimState.speed = speed;
        }

        if (useCrossFade)
        {
            Anim.CrossFade(_walkAnimName);
        }
        else
        {
            Anim.Play(_walkAnimName);
        }
    }
}