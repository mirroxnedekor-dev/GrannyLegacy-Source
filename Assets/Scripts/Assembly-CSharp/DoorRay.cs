// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class DoorRay : MonoBehaviour
{
    public float RaycastDis = 5f;
    public GameObject Ring;
    public bool buttonClicked;
    public bool WantsRing;
    public GameObject Player;
    public PickRay PickRay;
    public PlayerStatus PlayerStatus;
    public ObjectsManager OM;
    public KeyCode InteractKey;
    public ScreenEffects ScreenEffects;
    public WindowJumping WJ;
    public GameObject NoiseGranny;
    public GameObject NoiseGrandpa;
    public GameObject MicroSparks;
    public Transform NoiseSPWMicro;
    public Transform NoiseSPLoudBell;
    public Transform NoiseSPToilet;
    public AudioSource Audio;
    public AudioClip ClosedDoor;
    public AudioClip SteelClosed;
    public AudioClip PickFlashlight;
    public Elevator Elevator;
    public GuillotineAnim GA;
    public Sauna Sauna;
    public PrisonCaptureTrigger PrisonCaptureTrigger;
    public GameObject Bomb1;
    public GameObject Bomb2;
    public FlashLightManager FLM;

    private FallingHolder _playerFH;
    private CrouchHolder _playerCH;
    private Animation _saunaDoorAnim;
    private Animation _saunaHandleAnim;
    private Animation _saunaSwitchAnim;
    private Animation _prisonDoorAnim;
    private int _doorLayer;

    private Collider _lastCollider;
    private string _lastName;
    private Animation _lastAnim;
    private AudioSource _lastAudio;
    private Present _lastPresent;
    private MonitorSubBasement _lastMonitor;
    private PlayHouseDoor _lastPlayHouseDoor;
    private FanCollider _lastFanCollider;

    private void Awake()
    {
        if (Player != null)
        {
            _playerFH = Player.GetComponent<FallingHolder>();
            _playerCH = Player.GetComponent<CrouchHolder>();
        }
        if (Sauna != null)
        {
            if (Sauna.Door != null) _saunaDoorAnim = Sauna.Door.GetComponent<Animation>();
            if (Sauna.Handle != null) _saunaHandleAnim = Sauna.Handle.GetComponent<Animation>();
            if (Sauna.Switch != null) _saunaSwitchAnim = Sauna.Switch.GetComponent<Animation>();
        }
        if (PrisonCaptureTrigger != null && PrisonCaptureTrigger.PrisonDoor != null)
        {
            _prisonDoorAnim = PrisonCaptureTrigger.PrisonDoor.GetComponent<Animation>();
        }
        _doorLayer = LayerMask.NameToLayer("Door");
    }

    private void HandleButtonClick()
    {
        buttonClicked = true;
    }

    private static void SetActiveIfChanged(GameObject go, bool active)
    {
        if (go != null && go.activeSelf != active)
            go.SetActive(active);
    }

    private void ActivateDoorRing()
    {
        WantsRing = true;
        SetActiveIfChanged(PickRay.T_HighlightItem, false);
        SetActiveIfChanged(Ring, true);
    }

    private void HideDoorRing()
    {
        WantsRing = false;
        if (PickRay == null || !PickRay.WantsRing)
            SetActiveIfChanged(Ring, false);
    }

    private void Update()
    {
        if (Paused.IsPaused)
            return;

        if (Input.GetKeyDown(InteractKey) && (Ring.activeSelf || WantsRing))
        {
            if (!_playerFH.isFalling && !WJ.IsJumping && !PlayerStatus.IsJumpscared)
            {
                buttonClicked = true;
            }
        }

        Vector3 forward = transform.TransformDirection(Vector3.forward);
#if UNITY_EDITOR
        Debug.DrawRay(transform.position, forward * RaycastDis, Color.red);
#endif

        if (Physics.Raycast(transform.position, forward, out RaycastHit hit, RaycastDis))
        {
            if (!_playerFH.isFalling && !_playerFH.isLanding && !WJ.IsJumping && !PlayerStatus.IsJumpscared)
            {
                Collider col = hit.collider;
                if (_lastCollider != col)
                {
                    _lastCollider = col;
                    _lastName = col.gameObject.name;
                    _lastAnim = col.GetComponent<Animation>();
                    _lastAudio = col.GetComponent<AudioSource>();
                    _lastPresent = col.GetComponent<Present>();
                    _lastMonitor = col.GetComponent<MonitorSubBasement>();
                    _lastPlayHouseDoor = col.GetComponent<PlayHouseDoor>();
                    _lastFanCollider = col.GetComponent<FanCollider>();
                }

                string hitName = _lastName;

                switch (hitName)
                {
                    case "Innerdoor":
                    case "Drawer":
                    case "GarderobDoor":
                    case "ClosetDoorR":
                    case "ClosetDoorL":
                    case "KitchenDoor":
                    case "FridgeDoor":
                    case "SmallDoor":
                    case "SmallDrawer":
                    case "Motorhuv":
                    case "MetalLockerDoor":
                    case "MeatDoor":
                    case "CabinetOldHouseClosed":
                    case "OldHouseWoodenDoor":
                    case "SpiderAtticDoor":
                    case "OuthouseDoor":
                    case "PlayHouseDoor":
                    case "Baklucka":
                    case "StealDoor":
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            col.GetComponent<AnimatedStuff>().OpenAction();
                            HideDoorRing();
                            _lastCollider = null;
                        }
                        return;

                    case "Innerdoor2":
                    case "Drawer2":
                    case "GarderobDoor2":
                    case "ClosetDoorR2":
                    case "ClosetDoorL2":
                    case "KitchenDoor2":
                    case "FridgeDoor2":
                    case "SmallDoor2":
                    case "SmallDrawer2":
                    case "Motorhuv2":
                    case "MetalLockerDoor2":
                    case "MeatDoor2":
                    case "CabinetOldHouseClosed2":
                    case "OldHouseWoodenDoor2":
                    case "SpiderAtticDoor2":
                    case "OuthouseDoor2":
                    case "PlayHouseDoor2":
                    case "Baklucka2":
                    case "StealDoor2":
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            col.GetComponent<AnimatedStuff>().CloseAction();
                            HideDoorRing();
                            _lastCollider = null;
                        }
                        return;

                    case "GuillotineHandle" when !GA.anim.isPlaying:
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            GA.Start1();
                            HideDoorRing();
                        }
                        return;

                    case "PlayHouseDoorLocked" when _lastPlayHouseDoor != null && _lastPlayHouseDoor.AttemptOpen:
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            _lastPlayHouseDoor.AttemptLock();
                            HideDoorRing();
                        }
                        return;

                    case "Backdoor" when _lastAnim != null && !_lastAnim.isPlaying:
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            col.GetComponent<BackdoorManage>().LockedAttempt();
                            HideDoorRing();
                        }
                        return;

                    case "InnerdoorVind" when _lastAnim != null && !_lastAnim.isPlaying:
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            col.GetComponent<AtticDoorManage>().LockedAttempt();
                            HideDoorRing();
                        }
                        return;

                    case "SmallDoorRemote" when _lastAnim != null && !_lastAnim.isPlaying:
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            _lastAnim.Play("SmallDoorLocked");
                            _lastAudio.PlayOneShot(ClosedDoor);
                            HideDoorRing();
                        }
                        return;

                    case "StealDoorLocked" when _lastAnim != null && !_lastAnim.isPlaying:
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            _lastAnim.Play("InnerdoorLocked_3");
                            _lastAudio.PlayOneShot(SteelClosed);
                            HideDoorRing();
                        }
                        return;

                    case "CarDoorInteract":
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            col.GetComponent<Rigidbody>().isKinematic = false;
                            _lastAudio.Play();
                            col.GetComponent<MeshCollider>().convex = true;
                            col.gameObject.name = "Interacted";
                            col.gameObject.layer = _doorLayer;
                            HideDoorRing();
                            _lastCollider = null;
                        }
                        return;

                    case "LockerDoorSpiderCellar":
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            _lastAnim.Play("spiderCellarLuckaOpen");
                            col.gameObject.name = "OpenedObject";
                            _lastAudio.Play();
                            HideDoorRing();
                            _lastCollider = null;
                        }
                        return;

                    case "GloveCompartment":
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            _lastAnim.Play("handskfackOpen");
                            col.gameObject.name = "OpenedObject";
                            _lastAudio.Play();
                            HideDoorRing();
                            _lastCollider = null;
                        }
                        return;

                    case "ButtonSecretDoor":
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            GameObject triggerObj = GameObject.Find("TriggerPushDoor");
                            if (triggerObj != null) triggerObj.GetComponent<PushSecretDoorTrigger>().ClickButton();
                            buttonClicked = false;
                            _lastAnim.Play("secretDoorButton");
                            col.gameObject.name = "OpenedObject";
                            HideDoorRing();
                            _lastCollider = null;
                        }
                        return;

                    case "TunnelLock":
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            _lastAnim.Play("TunnelLock");
                            col.gameObject.name = "OpenedObject";
                            _lastAudio.Play();
                            HideDoorRing();
                            _lastCollider = null;
                        }
                        return;

                    case "GridBackyardMove":
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            _lastAnim.Play("GallerHole");
                            col.gameObject.name = "OpenedObject";
                            _lastAudio.Play();
                            HideDoorRing();
                            _lastCollider = null;
                        }
                        return;

                    case "NestDoor":
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            _lastAnim.Play("BurDoorOpen");
                            col.gameObject.name = "OpenedObject";
                            _lastAudio.Play();
                            HideDoorRing();
                            _lastCollider = null;
                        }
                        return;

                    case "MicroDoor":
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            _lastAnim.Play("MicroDoorOpen");
                            MicroSparks.SetActive(true);
                            Instantiate(NoiseGranny, NoiseSPWMicro.position, NoiseSPWMicro.rotation);
                            col.gameObject.name = "OpenedObject";
                            HideDoorRing();
                            _lastCollider = null;
                        }
                        return;

                    case "FanCollider" when _lastFanCollider != null && _lastFanCollider.Interactable:
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            _lastFanCollider.Hurt();
                            HideDoorRing();
                        }
                        return;

                    case "ColliderBirdNest" when !ScreenEffects.Hurt:
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            col.GetComponentInParent<CrowManage>().AttemptSteal();
                            HideDoorRing();
                        }
                        return;

                    case "Window" when !_playerCH.Anim.isPlaying && !_playerCH.IsCrouched:
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            if (!WJ.WentOutside) WJ.JumpOutside();
                            else WJ.JumpInside();
                            HideDoorRing();
                        }
                        return;

                    case "ElevatorButtonCall" when !Elevator.ElevatorAnim.isPlaying && !Elevator.ElevatorDoor.isPlaying:
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            _lastAnim.Play("HissKnappPress");
                            Elevator.AttemptUseElevator();
                        }
                        return;

                    case "ElevatorButtonCallDown" when !Elevator.ElevatorAnim.isPlaying && !Elevator.ElevatorDoor.isPlaying && Elevator.IsUp:
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            _lastAnim.Play("HissKnappPress");
                            Elevator.DownNow();
                        }
                        return;

                    case "ElevatorDoor1" when !Elevator.ElevatorAnim.isPlaying && !Elevator.ElevatorDoor.isPlaying:
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            if (Elevator.ClosedLift) Elevator.OpenElevator();
                            else Elevator.CloseElevator();
                            HideDoorRing();
                        }
                        return;

                    case "1_CoffinLockSpiderCellar1":
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            _lastAnim.Play("CoffinLock1Open");
                            col.gameObject.name = "CoffinOpened";
                            _lastAudio.Play();
                            if (OM.NumberChoosen != 1f) Bomb1.SetActive(true);
                            _lastCollider = null;
                        }
                        return;

                    case "1_CoffinLockSpiderCellar2":
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            _lastAnim.Play("CoffinLock2Open");
                            col.gameObject.name = "CoffinOpened";
                            _lastAudio.Play();
                            if (OM.NumberChoosen != 2f) Bomb2.SetActive(true);
                            _lastCollider = null;
                        }
                        return;

                    case "BastuDoor" when !_saunaDoorAnim.isPlaying && !_saunaHandleAnim.isPlaying:
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            Sauna.OpenDoor();
                            HideDoorRing();
                        }
                        return;

                    case "BastuBom" when !_saunaDoorAnim.isPlaying && !_saunaHandleAnim.isPlaying && Sauna.Closed:
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            Sauna.HandleModify();
                            HideDoorRing();
                        }
                        return;

                    case "BastuSpak" when !_saunaSwitchAnim.isPlaying:
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            Sauna.ModifySwitch();
                            HideDoorRing();
                        }
                        return;

                    case "prisonDoor" when !_prisonDoorAnim.isPlaying && PrisonCaptureTrigger.Locked && !PrisonCaptureTrigger.StoppedStuff:
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            PrisonCaptureTrigger.AttemptOpen();
                            HideDoorRing();
                        }
                        return;

                    case "Sprint1" when PrisonCaptureTrigger.Locked:
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            _lastAnim.Play("sprintAnim");
                            col.gameObject.name = "InteractedSprint";
                            HideDoorRing();
                            _lastCollider = null;
                        }
                        return;

                    case "PresentOpenable":
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            col.GetComponent<OpenPresent>().RandomGift();
                            HideDoorRing();
                        }
                        return;

                    case "EggEasterInteractable":
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            col.GetComponent<EasterEgg>().StartEggBumping();
                            HideDoorRing();
                        }
                        return;

                    case "BellNoisyInteractive" when _lastAudio != null && !_lastAudio.isPlaying:
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            _lastAnim.Play("Klocka");
                            _lastAnim["Klocka"].speed = 0.85f;
                            _lastAudio.Play();
                            Instantiate(NoiseGrandpa, NoiseSPLoudBell.position, NoiseSPLoudBell.rotation);
                            Instantiate(NoiseGranny, NoiseSPLoudBell.position, NoiseSPLoudBell.rotation);
                            HideDoorRing();
                        }
                        return;

                    case "ToiletNoisyFlushCollider" when _lastAudio != null && !_lastAudio.isPlaying:
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            _lastAudio.Play();
                            Instantiate(NoiseGrandpa, NoiseSPToilet.position, NoiseSPToilet.rotation);
                            Instantiate(NoiseGranny, NoiseSPToilet.position, NoiseSPToilet.rotation);
                            HideDoorRing();
                        }
                        return;

                    case "FlashLightOnTable":
                        ActivateDoorRing();
                        if (buttonClicked)
                        {
                            buttonClicked = false;
                            HideDoorRing();
                            Audio.PlayOneShot(PickFlashlight);
                            col.gameObject.SetActive(false);
                            FLM.InHandFlashLight.SetActive(true);
                            _lastCollider = null;
                        }
                        return;
                }

                if (_lastPresent != null && !_lastPresent.Fading)
                {
                    ActivateDoorRing();
                    if (buttonClicked)
                    {
                        buttonClicked = false;
                        _lastPresent.UnwrapGift();
                        HideDoorRing();
                    }
                    return;
                }

                if (_lastMonitor != null && !_lastMonitor.Audio.isPlaying)
                {
                    ActivateDoorRing();
                    if (buttonClicked)
                    {
                        buttonClicked = false;
                        _lastMonitor.HitSwitch();
                        HideDoorRing();
                    }
                    return;
                }
            }
        }
        else
        {
            _lastCollider = null;
        }

        HideDoorRing();
        buttonClicked = false;
    }
}