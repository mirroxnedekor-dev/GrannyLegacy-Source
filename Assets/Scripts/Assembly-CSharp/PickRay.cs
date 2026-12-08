// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PickRay : MonoBehaviour
{
    public GameObject Button;
    public GameObject Ring;
    public bool WantsRing;
    public GameObject Drop1;
    public GameObject Player;
    public float RaycastDis = 5.0f;
    public float RaycastCheckItemDis = 1.0f;
    public bool CanDropDis = true;
    public float DropForceItem = 5.0f;
    public Transform DropP;
    public Transform DropPPlank;
    public Transform DropPFreezeTrap;
    public Transform DropPointGridsPos;
    public Transform DropPointNormalPos;
    public ChargingAnimHold CAH;
    public WeightController WC;
    public PlayerStatus PlayerStatus;
    public CrowManage CM;
    public WindowJumping WJ;
    public AtticSpider AS;
    public Escapes Escapes;
    public Transform SpawnDart;
    public GameObject DartShoot;
    public GameObject UnchargedCrossbow;
    public GameObject ChargedCrossbow;
    public float ShootSpeed;
    public bool IsCharged;
    public GameObject ShootCB1;
    public GameObject ShootB1;
    public float ImpactS1 = 15.0f;
    public float Gun1RayDistance = 25.0f;
    public Transform RayShoot1;
    public bool LoadedGun;
    public GameObject ShootB2;
    public float ImpactS2 = 25.0f;
    public GameObject MuzzleFront;
    public float Gun2RayDistance = 25.0f;
    public Transform RayShoot2;
    public float AmmoAmount = 1.0f;
    public Transform ShotgunHandMain;
    public Transform ShotgunHandPipes;
    public Vector3 ShotgunHandMain_ZeroPos;
    public Vector3 ShotgunHandMain_ZeroRot;
    public AudioClip EmptyGun;
    public Animation ShootHead;
    public GameObject BloodEffect;
    public GameObject ExplosionGas;
    public bool IsPOWER;
    public GameObject MoreAmmo1;
    public GameObject MoreAmmo2;
    public GameObject FuelTankButton;
    public GameObject RotateWinchButton;
    public GameObject UseB;
    public GameObject SprayB;
    public ParticleSystem EffectSpray;
    public float SprayLeft = 6.0f;
    public bool IsCloseRemote;
    public float ChargePoints;
    public bool MeatPlaced;
    public bool DartHasEnergy;
    public TMP_Text Space;
    public TMP_Text Shoot1;
    public TMP_Text Shoot2;
    public TMP_Text Shoot3;
    public TMP_Text SprayShoot;
    public TMP_Text Use;
    public Image Crosshair;
    public Image EButton_Door;
    public Image EButton_Pick;
    public Image EButtonWinch;
    public GameObject AmmoCounterUI;
    public GameObject AmmoUI1;
    public GameObject AmmoUI2;
    public GameObject ItemDrop;
    public GameObject O_FT;
    public GameObject O_PTRAP;
    public GameObject ImpactLord;
    public GameObject H_DSH;
    public GameObject H_CP;
    public GameObject H_HA;
    public GameObject H_MK;
    public GameObject H_PK;
    public GameObject H_SK;
    public GameObject H_CO;
    public GameObject H_CR;
    public GameObject H_TD;
    public GameObject H_WK;
    public GameObject H_SD;
    public GameObject H_PL;
    public GameObject H_BA;
    public GameObject H_PP1;
    public GameObject H_PP2;
    public GameObject H_PP3;
    public GameObject H_PP4;
    public GameObject H_PLAYK;
    public GameObject H_ME;
    public GameObject H_TE;
    public GameObject H_CW1;
    public GameObject H_CW2;
    public GameObject H_WH;
    public GameObject H_SG;
    public GameObject H_GAS;
    public GameObject H_PS1;
    public GameObject H_PS2;
    public GameObject H_PS3;
    public GameObject H_CK;
    public GameObject H_CB;
    public GameObject H_SP;
    public GameObject H_WR;
    public GameObject H_EP;
    public GameObject H_MEAT;
    public GameObject H_SPK;
    public GameObject H_BO;
    public GameObject H_SPRAY;
    public GameObject H_RC;
    public GameObject H_BS;
    public GameObject H_FT;
    public GameObject H_RPK;
    public GameObject H_WC;
    public GameObject H_WS;
    public GameObject H_SPIDERK;
    public GameObject H_CC;
    public GameObject H_TM;
    public GameObject H_VAS;
    public GameObject H_VAS2;
    public GameObject H_VAS3;
    public GameObject H_DATA;
    public GameObject H_BATON;
    public GameObject H_EK;
    public GameObject H_PTRAP;
    public GameObject H_RAT;
    public GameObject H_ORNFREEZE;
    public GameObject H_ORNBOMB;
    public GameObject H_FUSE;
    public GameObject T_HighlightItem;
    public GameObject T_NeedShit;
    public AudioClip PickUp;
    public AudioClip PickUpSoft;
    public AudioClip PickUpKey;
    public AudioClip UsedKey;
    public AudioClip Screw;
    public AudioClip CodeVerify;
    public AudioClip DragSwitch;
    public AudioClip UnlockDoor;
    public AudioClip LockedSafe;
    public AudioClip AttemptOpenDoor;
    public AudioClip PlaceS;
    public AudioClip LockedTrunk;
    public AudioClip LoadGun;
    public AudioClip ReloadGun;
    public AudioClip LoadPrepareGun;
    public AudioClip PickCross;
    public AudioClip LoadCross;
    public AudioClip ShootCross;
    public AudioClip ClickRemote;
    public AudioClip FillSeedy;
    public AudioClip ImpactSound;
    public bool buttonClicked;
    public bool buttonClicked2;
    public HandlePuzzles HP;
    public EnemyController EnemyControl;
    public Inventory Inventory;
    public LayerMask GunLayers;
    public bool TookMelon;
    public bool PiecePickedUp;
    public bool BookPickedUp;
    public GameObject Noisy1;
    public GameObject Noisy2;
    public LayerMask LayersIncluded;
    public ParticleSystem ElectricEffectBaton;
    public GameObject ParticleEffectElectricSpawn;
    public GameObject MelonBlown;
    public LittleFucker LF;
    public GameObject ScrewdriverStanding;
    public KeyCode MainInteract;
    public KeyCode DropKey;
    public KeyCode ShootKey;

    private DoorRay _doorRay;
    private AudioSource _audioSource;
    private FallingHolder _playerFH;
    private Image _ammoImg1;
    private Image _ammoImg2;
    private TextManager _needShitTM;
    private TMP_Text _needShitTMP;
    private TMP_Text _highlightTMP;
    private Animation _sgAnim;
    private Animation _dshAnim;
    private AudioSource _sprayAudio;
    private AudioSource _electricBatonAudio;
    private int _itemLayer;
    private int _defaultLayer;
    private Collider _lastHighlightCollider;
    private string _lastHighlightText;
    private Collider _lastRayCollider;
    private string _lastHitName;

    private void Awake()
    {
        _doorRay = GetComponent<DoorRay>();
        if (_doorRay == null) _doorRay = FindObjectOfType<DoorRay>();

        _audioSource = GetComponent<AudioSource>();
        if (Player != null) _playerFH = Player.GetComponent<FallingHolder>();
        if (AmmoUI1 != null) _ammoImg1 = AmmoUI1.GetComponent<Image>();
        if (AmmoUI2 != null) _ammoImg2 = AmmoUI2.GetComponent<Image>();
        if (T_NeedShit != null)
        {
            _needShitTM = T_NeedShit.GetComponent<TextManager>();
            _needShitTMP = T_NeedShit.GetComponent<TMP_Text>();
        }
        if (T_HighlightItem != null) _highlightTMP = T_HighlightItem.GetComponent<TMP_Text>();
        if (H_SG != null) _sgAnim = H_SG.GetComponentInChildren<Animation>();
        if (H_DSH != null) _dshAnim = H_DSH.GetComponent<Animation>();
        if (EffectSpray != null) _sprayAudio = EffectSpray.GetComponent<AudioSource>();
        if (ElectricEffectBaton != null) _electricBatonAudio = ElectricEffectBaton.GetComponent<AudioSource>();

        _itemLayer = LayerMask.NameToLayer("Item");
        _defaultLayer = LayerMask.NameToLayer("Default");
    }

    private static void SetActiveIfChanged(GameObject go, bool active)
    {
        if (go != null && go.activeSelf != active)
            go.SetActive(active);
    }

    private static void SetEnabledIfChanged(Behaviour comp, bool enabled)
    {
        if (comp != null && comp.enabled != enabled)
            comp.enabled = enabled;
    }

    private void ShowRing()
    {
        WantsRing = true;
        SetActiveIfChanged(Ring, true);
    }

    private void HideRing()
    {
        WantsRing = false;
        if (_doorRay == null || !_doorRay.WantsRing)
            SetActiveIfChanged(Ring, false);
    }

    private void ShowNeedText(string msg)
    {
        if (_needShitTM != null) _needShitTM.Stop();
        SetActiveIfChanged(T_NeedShit, true);
        if (_needShitTM != null) _needShitTM.Add();
        if (_needShitTMP != null) _needShitTMP.text = msg;
    }

    private void ShowHighlight(Collider col, string text)
    {
        SetActiveIfChanged(RotateWinchButton, false);
        SetActiveIfChanged(T_HighlightItem, true);
        if (_highlightTMP != null && (_lastHighlightCollider != col || _lastHighlightText != text))
        {
            _highlightTMP.text = text;
            _lastHighlightCollider = col;
            _lastHighlightText = text;
        }
        ShowRing();
    }

    public void CheckItemDropping()
    {
        if (H_CR.activeSelf)
        {
            H_CR.SetActive(false);
            if (IsCharged)
            {
                GameObject droppedDart = Instantiate(ItemDrop, DropP.position, DropP.rotation);
                droppedDart.GetComponent<ItemSpawn>().CountItem = 37f;
                IsCharged = false;
                DartHasEnergy = false;
            }

            Drop1.SetActive(false);
            buttonClicked2 = false;

            GameObject droppedObj = Instantiate(ItemDrop, DropP.position, DropP.rotation);
            droppedObj.GetComponent<ItemSpawn>().CountItem = 1f;
        }
        else if (H_DSH.activeSelf)
        {
            H_DSH.SetActive(false);
            Drop1.SetActive(false);
            buttonClicked2 = false;

            GameObject droppedObj = Instantiate(ItemDrop, DropP.position, DropP.rotation);
            droppedObj.GetComponent<ItemSpawn>().CountItem = 30f;

            ShotgunHandMain.localPosition = ShotgunHandMain_ZeroPos;
            ShotgunHandMain.localEulerAngles = ShotgunHandMain_ZeroRot;
            Vector3 pipesAngles = ShotgunHandPipes.localEulerAngles;
            ShotgunHandPipes.localEulerAngles = new Vector3(9.6000004f, pipesAngles.y, pipesAngles.z);
        }
        else if (H_FT.activeSelf)
        {
            H_FT.SetActive(false);
            Drop1.SetActive(false);
            buttonClicked2 = false;

            GameObject droppedTrap = Instantiate(O_FT, DropPFreezeTrap.position, DropPFreezeTrap.rotation);
            droppedTrap.GetComponent<Rigidbody>().AddForce(Vector3.down * DropForceItem, ForceMode.Impulse);
        }
        else if (H_PTRAP.activeSelf)
        {
            H_PTRAP.SetActive(false);
            Drop1.SetActive(false);
            buttonClicked2 = false;

            GameObject droppedTrap = Instantiate(O_PTRAP, DropPFreezeTrap.position, DropPFreezeTrap.rotation);
            droppedTrap.GetComponent<Rigidbody>().AddForce(Vector3.down * DropForceItem, ForceMode.Impulse);
        }
        else
        {
            Drop1.SetActive(false);
            buttonClicked2 = false;
            Inventory.DropLogic();
        }
    }

    public void DeathAction()
    {
        CheckItemDropping();
        if (_needShitTM != null) _needShitTM.Stop();
        RotateWinchButton.SetActive(false);
        T_HighlightItem.SetActive(false);
        ShootCB1.SetActive(false);
        ShootB1.SetActive(false);
        ShootB2.SetActive(false);
        UseB.SetActive(false);
    }

    public void FellObjectBackyard()
    {
        int curVersion = PlayerPrefs.GetInt("CURVERSION", 0);
        if (curVersion != 0 && curVersion != 1 && curVersion != 2)
            ShowNeedText("Item fell out of bounds. It has been teleported in the backyard");
        else
            ShowNeedText("Item fell out of bounds. It has been teleported in a bedroom");
    }

    private void HandleButtonClick() { buttonClicked = true; }
    private void HandleButtonClick1() { buttonClicked2 = true; }

    public void PickBaton()
    {
        buttonClicked = false;
        CheckItemDropping();
        TurnOffItemTexts();
        H_BATON.SetActive(true);
        Drop1.SetActive(true);
        HideRing();
        _audioSource.PlayOneShot(PickUp);
    }

    public void PickShooty()
    {
        MoreAmmo1.SetActive(true);
        MoreAmmo2.SetActive(true);
        if (_dshAnim == null && H_DSH != null) _dshAnim = H_DSH.GetComponent<Animation>();

        if (AmmoAmount == 0.0f)
        {
            _dshAnim.Stop();
            _dshAnim.CrossFade("PickUpShootyEmpty");
        }
        else if (AmmoAmount == 1.0f || AmmoAmount == 2.0f)
        {
            _dshAnim.Stop();
            _dshAnim.CrossFade("PickUpShooty");
        }
    }

    public void PickShotgun()
    {
        MoreAmmo1.SetActive(true);
        if (_sgAnim == null && H_SG != null) _sgAnim = H_SG.GetComponentInChildren<Animation>();

        if (!LoadedGun)
        {
            _audioSource.PlayOneShot(LoadGun);
            _sgAnim.Play("OpenEmpty");
        }
        else
        {
            _audioSource.PlayOneShot(LoadPrepareGun);
            _sgAnim.Play("Load");
        }
    }

    private void HandleShootImpact(RaycastHit hit, Vector3 forwardDir, float impactForce)
    {
        string hitName = hit.collider.gameObject.name;
        string hitTag = hit.collider.gameObject.tag;

        switch (hitName)
        {
            case "CandleStick":
            case "CandleStick2":
            case "CandleStickCellar":
                hit.collider.GetComponent<Rigidbody>().isKinematic = false;
                break;
            case "WaterWheelMovable":
                GameObject trigger = GameObject.Find("WaterWheelJumpscareTrigger");
                if (trigger != null) trigger.GetComponent<VentTriggerPush>().HitI();
                break;
            case "Cowleg":
                hit.collider.GetComponent<CowlegRuin>().RuinMeat();
                break;
            case "ShootableTargetCollider":
                hit.collider.GetComponent<StealDoorHit>().OpenIt();
                break;
            case "SpiderAtticParent":
                hit.collider.GetComponent<AtticSpider>().Dies();
                break;
            case "RobotProtect":
                hit.collider.GetComponent<AI_RobotEnemy>().KillRobot();
                break;
            case "PlankAttic":
            case "PlankaOH":
                hit.collider.GetComponent<Rigidbody>().isKinematic = false;
                hit.collider.gameObject.AddComponent<ItemSeedData>().itemName = "Plank";
                hit.collider.gameObject.name = "PlankaKnocked";
                hit.collider.gameObject.AddComponent<OutlineCheck>();
                break;
            case "SpiderAtticButtonClose":
                hit.collider.GetComponent<AtticSpiderButton>().StopSpider();
                break;
            case "CameraBase":
                hit.collider.GetComponent<CameraSmack>().SmackCam();
                break;
            case "Rat1":
            case "Rat2":
                hit.collider.GetComponent<RatEnemy>().WaitingTime = 0.0f;
                break;
            case "CrowNest":
            case "CrowEat":
                CM.KillAssBird();
                break;
            case "Screwdriver":
                hit.collider.gameObject.layer = _itemLayer;
                break;
            case "CanScrewDriver":
                hit.collider.gameObject.layer = _defaultLayer;
                ScrewdriverStanding.layer = _itemLayer;
                break;
            case "RemoteControlRat":
                hit.collider.gameObject.GetComponent<RemoteRat>().Impact();
                break;
            case "SpiderWall":
                hit.collider.gameObject.GetComponentInParent<SpiderWall>().DeathInitiates();
                break;
        }

        switch (hitTag)
        {
            case "BearTrapActivated":
                hit.collider.GetComponent<BearTrapLogic>().ShootGun();
                break;
            case "mom":
                if (!EnemyControl.MomKilled) EnemyControl.MomShoot();
                Instantiate(BloodEffect, hit.point, hit.transform.rotation);
                break;
            case "bloodshootable":
                Instantiate(BloodEffect, hit.point, hit.transform.rotation);
                break;
            case "spiderMom":
                AI_MomSpider mom = hit.collider.GetComponent<AI_MomSpider>();
                if (mom != null && !mom.IsHit) mom.HitMom();
                Instantiate(BloodEffect, hit.point, hit.transform.rotation);
                break;
            case "granpa":
                if (!EnemyControl.GrandpaKilled)
                {
                    AI_Grandpa grandpa = EnemyControl.Grandpa.GetComponent<AI_Grandpa>();
                    if (!grandpa.IsDying) EnemyControl.GrandpaDeathS();
                }
                Instantiate(ImpactLord, hit.point, hit.transform.rotation);
                Instantiate(BloodEffect, hit.point, hit.transform.rotation);
                break;
            case "granpasoffa":
                if (!EnemyControl.GrandpaKilled)
                {
                    AI_Grandpa grandpa = EnemyControl.Grandpa.GetComponent<AI_Grandpa>();
                    if (!grandpa.IsDying) EnemyControl.GrandpaDeathSBed();
                }
                Instantiate(ImpactLord, hit.point, hit.transform.rotation);
                Instantiate(BloodEffect, hit.point, hit.transform.rotation);
                break;
            case "granny":
                if (!EnemyControl.GrannyKilled)
                {
                    AI_Granny granny = EnemyControl.Granny.GetComponent<AI_Granny>();
                    if (!granny.IsDying) EnemyControl.GrannyDeathS();
                }
                Instantiate(ImpactLord, hit.point, hit.transform.rotation);
                Instantiate(BloodEffect, hit.point, hit.transform.rotation);
                break;
            case "Santa":
                if (!LF.Hurt) LF.KnockedOut();
                break;
        }

        ItemSeedData seedData = hit.collider.gameObject.GetComponent<ItemSeedData>();
        if (seedData != null)
        {
            if (seedData.itemName == "Gas")
            {
                Instantiate(ExplosionGas, hit.collider.transform.position, hit.collider.transform.rotation);
                Destroy(hit.collider.gameObject);
            }
            else if (seedData.itemName == "Melon")
            {
                MelonBlown.transform.position = hit.collider.gameObject.transform.position;
                MelonBlown.transform.rotation = hit.collider.gameObject.transform.rotation;
                MelonBlown.SetActive(true);
                Destroy(hit.collider.gameObject);
            }
        }

        Rigidbody rb = hit.collider.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(forwardDir * impactForce, ForceMode.Impulse);
        }
    }

    public void ShootGun1()
    {
        Vector3 forwardDir = RayShoot2.TransformDirection(Vector3.forward);
        ShootHead.Play("shootGun");
        Instantiate(MuzzleFront, DropP.position, DropP.transform.rotation);
        Instantiate(Noisy1, Player.transform.position, Player.transform.rotation);
        Instantiate(Noisy2, Player.transform.position, Player.transform.rotation);

        if (!Physics.Raycast(RayShoot2.position, forwardDir, out RaycastHit hit, Gun2RayDistance, GunLayers))
            return;

        if (IsPOWER)
            Instantiate(ExplosionGas, hit.point, hit.collider.transform.rotation);

        HandleShootImpact(hit, forwardDir, ImpactS1);
    }

    public void ShootGun2()
    {
        Vector3 forwardDir = RayShoot2.TransformDirection(Vector3.forward);
        ShootHead.Play("shootGun");
        Instantiate(MuzzleFront, DropP.position, DropP.transform.rotation);
        Instantiate(Noisy1, Player.transform.position, Player.transform.rotation);
        Instantiate(Noisy2, Player.transform.position, Player.transform.rotation);

        if (!Physics.Raycast(RayShoot2.position, forwardDir, out RaycastHit hit, Gun2RayDistance, GunLayers))
            return;

        if (IsPOWER)
            Instantiate(ExplosionGas, hit.point, hit.collider.transform.rotation);

        AudioSource.PlayClipAtPoint(ImpactSound, hit.point);
        HandleShootImpact(hit, forwardDir, ImpactS2);
    }

    public void StopSetOfTexts()
    {
        if (_needShitTM != null) _needShitTM.Stop();
    }

    public void TurnOffItemTexts()
    {
        SetActiveIfChanged(RotateWinchButton, false);
        SetActiveIfChanged(T_HighlightItem, false);
        _lastHighlightCollider = null;
    }

    private void ClearInteractionUI()
    {
        TurnOffItemTexts();
        buttonClicked = false;
        _lastRayCollider = null;
        HideRing();
        SetActiveIfChanged(FuelTankButton, false);
    }

    private void Update()
    {
        bool isPaused = Paused.IsPaused;
        bool isJumpscared = PlayerStatus.IsJumpscared;

        SetActiveIfChanged(AmmoUI1, AmmoAmount >= 1.0f);
        SetActiveIfChanged(AmmoUI2, AmmoAmount >= 2.0f);

        SetActiveIfChanged(UnchargedCrossbow, !IsCharged);
        SetActiveIfChanged(ChargedCrossbow, IsCharged);
        SetActiveIfChanged(H_TD, IsCharged);

        if (!H_CR.activeSelf || isPaused || isJumpscared)
        {
            SetActiveIfChanged(ShootCB1, false);
        }
        else if (IsCharged)
        {
            if (Input.GetKeyDown(ShootKey) && !_playerFH.isFalling && !_playerFH.isLanding && !WJ.IsJumping && CanDropDis)
            {
                IsCharged = false;
                _audioSource.PlayOneShot(ShootCross);
                GameObject dart = Instantiate(DartShoot, SpawnDart.position, SpawnDart.rotation);
                dart.GetComponent<Rigidbody>().AddForce(dart.transform.forward * ShootSpeed, ForceMode.Impulse);
                if (DartHasEnergy)
                {
                    dart.GetComponent<Dart>().EnergyFilled = true;
                    DartHasEnergy = false;
                }
            }
            SetActiveIfChanged(ShootCB1, true);
        }
        else
        {
            SetActiveIfChanged(ShootCB1, false);
        }

        if (!H_SPRAY.activeSelf || isPaused || isJumpscared || EffectSpray.isPlaying)
        {
            SetActiveIfChanged(SprayB, false);
        }
        else if (SprayLeft > 0.0f)
        {
            if (Input.GetKeyDown(ShootKey) && !_playerFH.isFalling && !_playerFH.isLanding && !WJ.IsJumping && CanDropDis)
            {
                SprayLeft -= 1.0f;
                EffectSpray.Play();
                if (_sprayAudio != null) _sprayAudio.Play();
            }
            SetActiveIfChanged(SprayB, true);
        }
        else
        {
            SetActiveIfChanged(SprayB, false);
            if (Input.GetKeyDown(ShootKey)) ShowNeedText("It's empty");
        }

        if (!H_RC.activeSelf || HP.usedRemote || isPaused || isJumpscared)
        {
            SetActiveIfChanged(UseB, false);
        }
        else if (IsCloseRemote)
        {
            if (Input.GetKeyDown(ShootKey) && !_playerFH.isFalling && !_playerFH.isLanding && !WJ.IsJumping && CanDropDis)
            {
                HP.OpenRemote();
                _audioSource.PlayOneShot(ClickRemote);
            }
            SetActiveIfChanged(UseB, true);
        }
        else
        {
            SetActiveIfChanged(UseB, true);
            if (Input.GetKeyDown(ShootKey))
            {
                _audioSource.PlayOneShot(ClickRemote);
                ShowNeedText("I need to get closer");
            }
        }

        if (!H_SG.activeSelf || isPaused || isJumpscared)
        {
            SetActiveIfChanged(ShootB1, false);
        }
        else if (!LoadedGun)
        {
            SetActiveIfChanged(ShootB1, false);
            if (Input.GetKeyDown(ShootKey)) _audioSource.PlayOneShot(EmptyGun);
        }
        else
        {
            if (Input.GetKeyDown(ShootKey) && !_playerFH.isFalling && !_playerFH.isLanding && !WJ.IsJumping)
            {
                if (!_sgAnim.isPlaying)
                {
                    LoadedGun = false;
                    _sgAnim.Stop();
                    _sgAnim.CrossFade("Shoot");
                    ShootGun1();
                }
            }
            SetActiveIfChanged(ShootB1, true);
        }

        if (!H_DSH.activeSelf || isPaused || isJumpscared)
        {
            SetActiveIfChanged(AmmoCounterUI, false);
            SetActiveIfChanged(ShootB2, false);
        }
        else
        {
            SetActiveIfChanged(AmmoCounterUI, true);
            if (AmmoAmount <= 0.0f)
            {
                SetActiveIfChanged(ShootB2, false);
                if (Input.GetKeyDown(ShootKey)) _audioSource.PlayOneShot(EmptyGun);
            }
            else
            {
                if (Input.GetKeyDown(ShootKey) && !_playerFH.isFalling && !_playerFH.isLanding && !WJ.IsJumping && !_dshAnim.isPlaying)
                {
                    if (AmmoAmount == 1.0f)
                    {
                        AmmoAmount -= 1.0f;
                        _dshAnim.Stop();
                        _dshAnim.Play("ShootShootyEmpty");
                        ShootGun2();
                    }
                    else if (AmmoAmount == 2.0f)
                    {
                        AmmoAmount -= 1.0f;
                        _dshAnim.Stop();
                        _dshAnim.Play("ShootShooty");
                        ShootGun2();
                    }
                }
                SetActiveIfChanged(ShootB2, true);
            }
        }

        if (Input.GetKeyDown(MainInteract) && (Ring.activeSelf || WantsRing) && !isPaused)
        {
            if (!_playerFH.isFalling && !_playerFH.isLanding && !WJ.IsJumping && !isJumpscared)
                buttonClicked = true;
        }

        if (Input.GetKeyDown(DropKey) && Drop1.activeSelf && !isPaused)
        {
            if (!_playerFH.isFalling && !WJ.IsJumping && !isJumpscared && CanDropDis)
                buttonClicked2 = true;
        }

        if (isPaused) return;

        bool playerCanAct = !_playerFH.isLanding && !WJ.IsJumping && !isJumpscared;
        SetEnabledIfChanged(Space, playerCanAct);
        SetEnabledIfChanged(Shoot1, playerCanAct);
        SetEnabledIfChanged(Shoot2, playerCanAct);
        SetEnabledIfChanged(Shoot3, playerCanAct);
        SetEnabledIfChanged(SprayShoot, playerCanAct);
        SetEnabledIfChanged(Use, playerCanAct);
        SetEnabledIfChanged(_ammoImg2, playerCanAct);
        SetEnabledIfChanged(_ammoImg1, playerCanAct);

        bool hasButtonActive = EButton_Door.gameObject.activeSelf
            || EButton_Pick.gameObject.activeSelf
            || EButtonWinch.gameObject.activeSelf;
        SetEnabledIfChanged(Crosshair, !hasButtonActive);

        if (buttonClicked2 && !isJumpscared)
            CheckItemDropping();

        Vector3 fwd = transform.TransformDirection(Vector3.forward);
#if UNITY_EDITOR
        Debug.DrawRay(transform.position, fwd * RaycastCheckItemDis, Color.black);
        Debug.DrawRay(transform.position, fwd * RaycastDis, Color.red);
#endif

        if (Physics.Raycast(transform.position, fwd, out RaycastHit gridHit, RaycastCheckItemDis, GunLayers))
            CanDropDis = gridHit.collider.gameObject.name == "HoleGrid";
        else
            CanDropDis = true;

        if (Physics.Raycast(transform.position, fwd, out RaycastHit dropPosHit, 0.6f) && dropPosHit.collider.gameObject.name == "HoleGrid")
            DropP.position = DropPointGridsPos.position;
        else
            DropP.position = DropPointNormalPos.position;

        if (!Physics.Raycast(transform.position, fwd, out RaycastHit hit, RaycastDis, LayersIncluded)
            || _playerFH.isFalling || _playerFH.isLanding || WJ.IsJumping || isJumpscared)
        {
            ClearInteractionUI();
            HP.FillingTank = false;
            HP.RotatingWinch = false;
            return;
        }

        if (_lastRayCollider != hit.collider)
        {
            _lastRayCollider = hit.collider;
            _lastHitName = hit.collider.gameObject.name;
        }
        string hitName = _lastHitName;
        bool wasClicked = buttonClicked;
        bool handled = true;

        switch (hitName)
        {
            case "HatchSpiderCellarClosed" when !HP.SpiderCellarDone:
                if (!_audioSource.isPlaying)
                {
                    TurnOffItemTexts();
                    ShowRing();
                    if (buttonClicked)
                    {
                        buttonClicked = false;
                        if (!H_SPIDERK.activeSelf) { _audioSource.PlayOneShot(LockedSafe); ShowNeedText("I need a spider key"); }
                        else { H_SPIDERK.SetActive(false); Drop1.SetActive(false); HP.OpenHatchSpiderCellar(); StopSetOfTexts(); HideRing(); }
                    }
                }
                break;

            case "WheelCrankCollider" when !HP.WheelCrankPlaced:
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (!H_WC.activeSelf) ShowNeedText("I need a wheel crank");
                    else { H_WC.SetActive(false); Drop1.SetActive(false); HP.WheelCrankRotate(); StopSetOfTexts(); HideRing(); }
                }
                break;

            case "ironDoorLock" when !HP.PlacedStick && HP.IronDoors.isPlaying:
                break;

            case "PadlockSpiderCellar" when !HP.UsedRustyPadlock:
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (!H_RPK.activeSelf) ShowNeedText("I need some sort of padlock key");
                    else { H_RPK.SetActive(false); Drop1.SetActive(false); HP.UseRustyPadlock(); StopSetOfTexts(); HideRing(); _audioSource.PlayOneShot(UsedKey); }
                }
                break;

            case "PlaceWinchHandleColl":
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (H_WH.activeSelf) { H_WH.SetActive(false); Drop1.SetActive(false); Destroy(hit.collider.GetComponent<BoxCollider>()); HP.WinchHandleThere.SetActive(true); StopSetOfTexts(); HideRing(); }
                    else ShowNeedText("I need a winch handle");
                }
                break;

            case "Cable" when !HP.CutWire1:
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (H_CP.activeSelf || H_CC.activeSelf) { HP.CuttingWire1(); StopSetOfTexts(); HideRing(); }
                    else ShowNeedText("I need cutting pliers");
                }
                break;

            case "Cable2" when !HP.CutWire2:
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (H_CP.activeSelf || H_CC.activeSelf) { HP.CuttingWire2(); StopSetOfTexts(); HideRing(); }
                    else ShowNeedText("I need cutting pliers");
                }
                break;

            case "CableFan" when !HP.CutAtticWire:
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (H_CP.activeSelf || H_CC.activeSelf) { HP.CutAtticWires(); StopSetOfTexts(); HideRing(); }
                    else ShowNeedText("I need cutting pliers");
                }
                break;

            case "WeaponLockerDoor" when !HP.UsedWPKey:
                if (!_audioSource.isPlaying)
                {
                    TurnOffItemTexts();
                    ShowRing();
                    if (buttonClicked)
                    {
                        buttonClicked = false;
                        if (!H_WK.activeSelf) { _audioSource.PlayOneShot(LockedSafe); ShowNeedText("I need a weapon key"); }
                        else { HP.UseWPKey(); StopSetOfTexts(); HideRing(); }
                    }
                }
                break;

            case "BookPlace":
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (H_BO.activeSelf) { HP.PutBook(); H_BO.SetActive(false); Drop1.SetActive(false); StopSetOfTexts(); HideRing(); hit.collider.gameObject.name = "InteractedAlready!"; }
                    else ShowNeedText("Maybe I can put some sort of book here");
                }
                break;

            case "MeatPlate" when !MeatPlaced:
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (H_MEAT.activeSelf) { AS.MeatIsThere(); H_MEAT.SetActive(false); Drop1.SetActive(false); StopSetOfTexts(); HideRing(); MeatPlaced = true; }
                    else ShowNeedText("An empty plate");
                }
                break;

            case "BatteryLockFrontDoor" when !HP.UsedBattery:
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (!H_BA.activeSelf) { HP.NoBattery(); ShowNeedText("I need a battery"); }
                    else { H_BA.SetActive(false); Drop1.SetActive(false); HP.UseBattery(); StopSetOfTexts(); HideRing(); }
                }
                break;

            case "HangLock" when !HP.UsedPadlockKey:
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (!H_PK.activeSelf) ShowNeedText("I need a padlock key");
                    else { HP.UsePadlockKey(); StopSetOfTexts(); HideRing(); _audioSource.PlayOneShot(UsedKey); }
                }
                break;

            case "HangLockGarage" when !HP.usedPadlockForPort:
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (!H_PK.activeSelf) ShowNeedText("I need a padlock key");
                    else { HP.UsePadlockKey2(); StopSetOfTexts(); HideRing(); _audioSource.PlayOneShot(UsedKey); }
                }
                break;

            case "GarageportOpen" when !HP.openedPort:
                AudioSource portAudio = hit.collider.GetComponent<AudioSource>();
                if (!portAudio.isPlaying)
                {
                    TurnOffItemTexts();
                    ShowRing();
                    if (buttonClicked)
                    {
                        buttonClicked = false;
                        if (!HP.usedPadlockForPort) { portAudio.Play(); ShowNeedText("It's locked"); }
                        else { HP.OpenPort(); StopSetOfTexts(); HideRing(); }
                    }
                }
                break;

            case "ElectricCoilDoor" when !HP.usedElecKey:
                if (!_audioSource.isPlaying)
                {
                    TurnOffItemTexts();
                    ShowRing();
                    if (buttonClicked)
                    {
                        buttonClicked = false;
                        if (!H_EK.activeSelf) { _audioSource.PlayOneShot(LockedSafe); ShowNeedText("I need a cabinet key"); }
                        else { HP.UseElecKey(); StopSetOfTexts(); HideRing(); _audioSource.PlayOneShot(PlaceS); }
                    }
                }
                break;

            case "RechargingBulb":
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (!H_BATON.activeSelf) ShowNeedText("I need something electric");
                    else if (ChargePoints <= 0.0f) ShowNeedText("I need to recharge the baton");
                    else { ChargePoints -= 1.0f; HP.RechargedSites += 1.0f; hit.collider.GetComponent<ChargeBulb>().ZapIT(); hit.collider.gameObject.name = "ChargedBulbYes"; StopSetOfTexts(); HideRing(); }
                }
                break;

            case "ColliderChargeBaton" when HP.usedElecKey && !CAH.IsLoading:
                if (_electricBatonAudio == null || !_electricBatonAudio.isPlaying)
                {
                    TurnOffItemTexts();
                    ShowRing();
                    if (buttonClicked)
                    {
                        buttonClicked = false;
                        if (H_BATON.activeSelf)
                        {
                            if (ChargePoints >= 2.0f) ShowNeedText("It's recharged");
                            else { ChargePoints = 2.0f; ElectricEffectBaton.Play(); if (_electricBatonAudio != null) _electricBatonAudio.Play(); StopSetOfTexts(); HideRing(); }
                        }
                        else if (H_CR.activeSelf && H_TD.activeSelf)
                        {
                            ElectricEffectBaton.Play();
                            if (_electricBatonAudio != null) _electricBatonAudio.Play();
                            StopSetOfTexts();
                            HideRing();
                            DartHasEnergy = true;
                        }
                        else ShowNeedText("An electric coil");
                    }
                }
                break;

            case "GrandpaHitBody" when H_BATON.activeSelf:
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (ChargePoints >= 2.0f) { ChargePoints = 0.0f; Instantiate(ParticleEffectElectricSpawn, hit.point, Quaternion.identity); EnemyControl.GrandpaDeathSBed(); }
                    else ShowNeedText("I could electrocute him");
                }
                break;

            case "BakluckaLocked" when !HP.UsedCarKey:
                if (!_audioSource.isPlaying)
                {
                    TurnOffItemTexts();
                    ShowRing();
                    if (buttonClicked)
                    {
                        buttonClicked = false;
                        if (!H_CK.activeSelf) { _audioSource.PlayOneShot(LockedTrunk); ShowNeedText("I need a car key"); }
                        else { HP.OpenTrunkCarKey(); StopSetOfTexts(); HideRing(); }
                    }
                }
                break;

            case "CutAreaTriggerText" when !HP.PlacedMelon:
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (!H_ME.activeSelf) ShowNeedText("This is a dangerous cutting tool");
                    else { H_ME.SetActive(false); Drop1.SetActive(false); HP.PlaceMelon(); StopSetOfTexts(); HideRing(); }
                }
                break;

            case "_Highlight-Plank" when !HP.usedPlank:
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (!H_PL.activeSelf) ShowNeedText("Maybe I can use a plank");
                    else { H_PL.SetActive(false); Drop1.SetActive(false); HP.PlacePlank(); StopSetOfTexts(); HideRing(); }
                }
                break;

            case "SpecialKeyLock" when !HP.UsedSpecialKey:
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (!H_SPK.activeSelf) ShowNeedText("I need a special key");
                    else { H_SPK.SetActive(false); Drop1.SetActive(false); HP.UseSpecialKey(); StopSetOfTexts(); HideRing(); _audioSource.PlayOneShot(PlaceS); }
                }
                break;

            case "CarBatteryCollider" when !HP.PlacedCarBattery:
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (!H_CB.activeSelf) ShowNeedText("I need a car battery");
                    else { H_CB.SetActive(false); Drop1.SetActive(false); HP.CarBatteryPlace(); StopSetOfTexts(); HideRing(); }
                }
                break;

            case "EnginePartCollider" when !HP.PlacedEnginePart:
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (H_EP.activeSelf) { H_EP.SetActive(false); Drop1.SetActive(false); HP.EnginePlace(); StopSetOfTexts(); HideRing(); hit.collider.enabled = false; }
                    else ShowNeedText("I need an engine part");
                }
                break;

            case "SparkplugCable" when !HP.usedSparkPlug:
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (!H_SP.activeSelf) ShowNeedText("I need a spark plug");
                    else { H_SP.SetActive(false); Drop1.SetActive(false); HP.UseSparkplug(); StopSetOfTexts(); HideRing(); Destroy(hit.collider.gameObject); }
                }
                break;

            case "PlaceStabilizerFuseCollider" when !HP.fuseInPlace:
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (!H_FUSE.activeSelf) ShowNeedText("I need a fuse");
                    else { H_FUSE.SetActive(false); Drop1.SetActive(false); HP.PlaceFusePanel(); StopSetOfTexts(); HideRing(); Destroy(hit.collider.gameObject); }
                }
                break;

            case "EngineScrewPoint":
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (!H_WR.activeSelf) ShowNeedText("I need a wrench");
                    else { HP.SkruvEngine += 1.0f; StopSetOfTexts(); HideRing(); Destroy(hit.collider.gameObject); _audioSource.PlayOneShot(Screw); }
                }
                break;

            case "CollPlaceData" when !HP.PlacedUSB:
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (!H_DATA.activeSelf) ShowNeedText("I need some sort of data container");
                    else { H_DATA.SetActive(false); Drop1.SetActive(false); HP.PlaceUSB(); StopSetOfTexts(); HideRing(); _audioSource.PlayOneShot(PlaceS); }
                }
                break;

            case "PictureOfGranny" when HP.Days.CurrentDay != 4f:
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (H_PP1.activeSelf) { H_PP1.SetActive(false); Drop1.SetActive(false); HP.PlaceP1(); StopSetOfTexts(); HideRing(); }
                    else if (H_PP2.activeSelf) { H_PP2.SetActive(false); Drop1.SetActive(false); HP.PlaceP2(); StopSetOfTexts(); HideRing(); }
                    else if (H_PP3.activeSelf) { H_PP3.SetActive(false); Drop1.SetActive(false); HP.PlaceP3(); StopSetOfTexts(); HideRing(); }
                    else if (H_PP4.activeSelf) { H_PP4.SetActive(false); Drop1.SetActive(false); HP.PlaceP4(); StopSetOfTexts(); HideRing(); }
                    else ShowNeedText("There are missing painting pieces");
                }
                break;

            case "ButtonRoboSparking" when !HP.IsRecharging:
                AudioSource roboBtnAudio = hit.collider.GetComponent<AudioSource>();
                if (!roboBtnAudio.isPlaying)
                {
                    TurnOffItemTexts();
                    ShowRing();
                    if (buttonClicked)
                    {
                        buttonClicked = false;
                        if (HP.PlacedUSB && HP.RechargedSites == 4.0f)
                        {
                            if (HP.fuseInPlace) { HP.StartRecharging(); StopSetOfTexts(); HideRing(); }
                            else ShowNeedText("Something is wrong. The Robot won't charge");
                        }
                        hit.collider.GetComponent<Animation>().Play("PressButton");
                        roboBtnAudio.Play();
                    }
                }
                break;

            case "LockedLucka" when !WC.IfOpen:
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    ShowNeedText("Maybe I can put some weight on the weight plate");
                }
                break;

            case "ColliderCogwheelPlacement":
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (H_CW1.activeSelf) { H_CW1.SetActive(false); Drop1.SetActive(false); HP.Cogwheel1.SetActive(true); StopSetOfTexts(); HideRing(); _audioSource.PlayOneShot(PlaceS); }
                    else if (H_CW2.activeSelf) { H_CW2.SetActive(false); Drop1.SetActive(false); HP.Cogwheel2.SetActive(true); StopSetOfTexts(); HideRing(); _audioSource.PlayOneShot(PlaceS); }
                    else ShowNeedText("There are missing cogwheels");
                }
                break;

            case "ColliderShotgunPieces" when !HP.GotShotgun:
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (H_PS1.activeSelf) { H_PS1.SetActive(false); Drop1.SetActive(false); HP.P1.SetActive(true); StopSetOfTexts(); HideRing(); }
                    else if (H_PS2.activeSelf) { H_PS2.SetActive(false); Drop1.SetActive(false); HP.P2.SetActive(true); StopSetOfTexts(); HideRing(); }
                    else if (H_PS3.activeSelf) { H_PS3.SetActive(false); Drop1.SetActive(false); HP.P3.SetActive(true); StopSetOfTexts(); HideRing(); }
                    else ShowNeedText("There are missing shotgun parts");
                }
                break;

            case "PlayHousePadlock" when !HP.usedPlayhouseKey:
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (!H_PLAYK.activeSelf) ShowNeedText("I need a playhouse key");
                    else { HP.UsePlayhouse(); StopSetOfTexts(); HideRing(); _audioSource.PlayOneShot(UsedKey); }
                }
                break;

            case "DigitalPadlock" when !HP.UsedCode:
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (H_CO.activeSelf) { HP.UseCode(); StopSetOfTexts(); HideRing(); _audioSource.PlayOneShot(CodeVerify); }
                    else ShowNeedText("I need a padlock code");
                }
                break;

            case "SwitchExtreme" when !HP.OpenedExLock:
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    HP.ExtremeUnlock();
                    hit.collider.GetComponent<Animation>().Play("Spak");
                    StopSetOfTexts();
                    HideRing();
                    _audioSource.PlayOneShot(DragSwitch);
                }
                break;

            case "MomPlaceSwitch":
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    HP.PullBookshelf();
                    hit.collider.gameObject.name = "InteractedAlready!";
                    StopSetOfTexts();
                    HideRing();
                }
                break;

            case "PlankFrontDoor" when HP.PlankHit != 2.0f:
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (H_HA.activeSelf) { HP.HitPlankDoor(); StopSetOfTexts(); HideRing(); }
                    else ShowNeedText("I need a hammer");
                }
                break;

            case "PlankaOH":
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (!H_HA.activeSelf) ShowNeedText("I need a hammer");
                    else { StopSetOfTexts(); HideRing(); hit.collider.GetComponent<PlankFall>().BreakPlank(); }
                }
                break;

            case "ExitDoorCollEscape" when !HP.UsedMaster:
                if (!_audioSource.isPlaying)
                {
                    TurnOffItemTexts();
                    ShowRing();
                    if (buttonClicked)
                    {
                        buttonClicked = false;
                        if (!H_MK.activeSelf) { _audioSource.PlayOneShot(AttemptOpenDoor); ShowNeedText("I need a master key"); }
                        else if (HP.IsDoorFree) { H_MK.SetActive(false); Drop1.SetActive(false); HP.MasterKeyUsed(); StopSetOfTexts(); HideRing(); _audioSource.PlayOneShot(UnlockDoor); Escapes.EscapeDoor(); }
                        else ShowNeedText("I can't escape yet");
                    }
                }
                break;

            case "CollEnterBody":
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (HP.RechargedRobot) { StopSetOfTexts(); HideRing(); Escapes.EscapeRobo(); }
                    else ShowNeedText("I can't escape yet");
                }
                break;

            case "ChainCutCollider" when !HP.UsedChainCutter && !HP.IronDoors.isPlaying:
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (!H_CC.activeSelf) ShowNeedText("I need a chain cutter");
                    else { HP.CutChains(); Destroy(hit.collider.gameObject); StopSetOfTexts(); HideRing(); }
                }
                break;

            case "SafeDoor" when !HP.UsedSafeKey:
                if (!_audioSource.isPlaying)
                {
                    TurnOffItemTexts();
                    ShowRing();
                    if (buttonClicked)
                    {
                        buttonClicked = false;
                        if (!H_SK.activeSelf) { _audioSource.PlayOneShot(LockedSafe); ShowNeedText("I need a safe key"); }
                        else { HP.OpenSafe(); StopSetOfTexts(); HideRing(); }
                    }
                }
                break;

            case "LockActive":
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked) { buttonClicked = false; ShowNeedText("I need to find a switch"); }
                break;

            case "1_IronDoor_L":
            case "1_IronDoor_R":
                if (HP.PlacedStick && HP.UsedChainCutter && HP.UsedRustyPadlock && !HP.OpenedIronDoors && !HP.IronDoors.isPlaying)
                {
                    TurnOffItemTexts();
                    ShowRing();
                    if (buttonClicked) { buttonClicked = false; HP.OpenIronDoors(); StopSetOfTexts(); HideRing(); }
                }
                else handled = false;
                break;

            case "ScrewsSpiderCellar":
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (!H_SD.activeSelf) ShowNeedText("I need a screwdriver");
                    else { HP.ScrewsPLSpiderCellar += 1.0f; hit.collider.gameObject.name = "Untagged"; hit.collider.GetComponent<Animation>().Play("screwAnim"); StopSetOfTexts(); HideRing(); _audioSource.PlayOneShot(Screw); }
                }
                break;

            case "ScrewOldHouse":
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (!H_SD.activeSelf) ShowNeedText("I need a screwdriver");
                    else { HP.ScrewsOldHouse += 1.0f; hit.collider.gameObject.name = "ScrewedIt"; hit.collider.GetComponent<Animation>().Play("Screw1Open"); StopSetOfTexts(); HideRing(); _audioSource.PlayOneShot(Screw); }
                }
                break;

            case "ScrewOldHouse2":
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (!H_SD.activeSelf) ShowNeedText("I need a screwdriver");
                    else { HP.ScrewsOldHouse += 1.0f; hit.collider.gameObject.name = "ScrewedIt"; hit.collider.GetComponent<Animation>().Play("Screw2Open"); StopSetOfTexts(); HideRing(); _audioSource.PlayOneShot(Screw); }
                }
                break;

            case "SkruvSpakBox":
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (!H_SD.activeSelf) ShowNeedText("I need a screwdriver");
                    else { HP.ScrewsSwitchEX += 1.0f; hit.collider.gameObject.name = "Untagged"; hit.collider.GetComponent<Animation>().Play("ELscrew"); StopSetOfTexts(); HideRing(); _audioSource.PlayOneShot(Screw); }
                }
                break;

            case "PlankAttic":
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (!H_HA.activeSelf) ShowNeedText("I need a hammer");
                    else { StopSetOfTexts(); HideRing(); hit.collider.GetComponent<PlankFall>().BreakPlank(); }
                }
                break;

            case "CameraBase":
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (!H_HA.activeSelf) ShowNeedText("I need to break this camera");
                    else { StopSetOfTexts(); HideRing(); hit.collider.GetComponent<CameraSmack>().SmackCam(); }
                }
                break;

            default:
                handled = false;
                break;
        }

        if (!handled)
        {
            ItemSeedData itemSeed = hit.collider.GetComponent<ItemSeedData>();
            if (itemSeed != null)
            {
                if (itemSeed.itemName == "Crossbow")
                {
                    ShowHighlight(hit.collider, "Crossbow");
                    if (buttonClicked)
                    {
                        buttonClicked = false;
                        CheckItemDropping();
                        Destroy(hit.collider.gameObject);
                        TurnOffItemTexts();
                        H_CR.SetActive(true);
                        Drop1.SetActive(true);
                        HideRing();
                        _audioSource.PlayOneShot(PickCross);
                    }
                }
                else if (itemSeed.itemName == "FreezeTrap")
                {
                    ShowHighlight(hit.collider, "Freeze trap");
                    if (buttonClicked)
                    {
                        buttonClicked = false;
                        CheckItemDropping();
                        Destroy(hit.collider.gameObject);
                        TurnOffItemTexts();
                        H_FT.SetActive(true);
                        Drop1.SetActive(true);
                        HideRing();
                        _audioSource.PlayOneShot(PickUp);
                    }
                }
                else if (itemSeed.itemName == "PoisonTrap")
                {
                    ShowHighlight(hit.collider, "Poison trap");
                    if (buttonClicked)
                    {
                        buttonClicked = false;
                        CheckItemDropping();
                        Destroy(hit.collider.gameObject);
                        TurnOffItemTexts();
                        H_PTRAP.SetActive(true);
                        Drop1.SetActive(true);
                        HideRing();
                        _audioSource.PlayOneShot(PickUp);
                    }
                }
                else
                {
                    ItemDefs def = Inventory.GetItemDefByName(itemSeed.itemName);
                    ShowHighlight(hit.collider, def.textHighlighted);
                    if (buttonClicked)
                    {
                        buttonClicked = false;
                        CheckItemDropping();
                        Inventory.PickupItem(itemSeed.itemName);
                        if (itemSeed.itemName == "RegShotgun") PickShotgun();
                        Destroy(hit.collider.gameObject);
                        TurnOffItemTexts();
                        Drop1.SetActive(true);
                        HideRing();
                    }
                }
            }
            else if (hitName == "CrossbowGrannyWPActive")
            {
                ShowHighlight(hit.collider, "Crossbow");
                if (buttonClicked)
                {
                    buttonClicked = false;
                    CheckItemDropping();
                    hit.collider.gameObject.SetActive(false);
                    TurnOffItemTexts();
                    H_CR.SetActive(true);
                    Drop1.SetActive(true);
                    HideRing();
                    _audioSource.PlayOneShot(PickCross);
                }
            }
            else if (hitName == "PepperSprayGrannyWPActive")
            {
                ShowHighlight(hit.collider, "Pepper spray");
                if (buttonClicked)
                {
                    buttonClicked = false;
                    CheckItemDropping();
                    hit.collider.gameObject.SetActive(false);
                    TurnOffItemTexts();
                    H_SPRAY.SetActive(true);
                    Drop1.SetActive(true);
                    HideRing();
                    _audioSource.PlayOneShot(PickUp);
                }
            }
            else if (hitName == "ShotgunParentG")
            {
                ShowHighlight(hit.collider, "Double barrel shotgun");
                if (buttonClicked)
                {
                    buttonClicked = false;
                    PickShooty();
                    CheckItemDropping();
                    hit.collider.gameObject.SetActive(false);
                    EnemyControl.ShotgunGrandpa.SetActive(false);
                    TurnOffItemTexts();
                    H_DSH.SetActive(true);
                    Drop1.SetActive(true);
                    HideRing();
                    WC.RevSH2();
                }
            }
            else if (hit.collider.gameObject.CompareTag("Shotgun2") && hitName != "ShotgunParentG")
            {
                ShowHighlight(hit.collider, "Double barrel shotgun");
                if (buttonClicked)
                {
                    buttonClicked = false;
                    PickShooty();
                    CheckItemDropping();
                    if (hitName != "ShotgunBed")
                    {
                        EnemyControl.ShotgunGrandpa.SetActive(false);
                        Destroy(hit.collider.gameObject);
                    }
                    else
                    {
                        hit.collider.gameObject.SetActive(false);
                        EnemyControl.ShotgunGrandpa.SetActive(false);
                    }
                    TurnOffItemTexts();
                    H_DSH.SetActive(true);
                    Drop1.SetActive(true);
                    HideRing();
                    WC.RevSH2();
                }
            }
            else if (hit.collider.gameObject.CompareTag("ammo"))
            {
                ShowHighlight(hit.collider, "Shotgun ammo");
                if (buttonClicked)
                {
                    if (H_DSH.activeSelf)
                    {
                        if (AmmoAmount == 0.0f && !_dshAnim.isPlaying) { AmmoAmount += 1.0f; TurnOffItemTexts(); _dshAnim.Stop(); _dshAnim.Play("Load_0"); }
                        else if (AmmoAmount == 1.0f && !_dshAnim.isPlaying) { AmmoAmount += 1.0f; TurnOffItemTexts(); _dshAnim.Stop(); _dshAnim.Play("Reload"); }
                        else if (AmmoAmount == 2.0f) ShowNeedText("It's already loaded");
                    }
                    else if (H_SG.activeSelf)
                    {
                        if (LoadedGun) ShowNeedText("It's already loaded");
                        else { LoadedGun = true; _audioSource.PlayOneShot(ReloadGun); _sgAnim.Play("Load"); }
                    }
                    else ShowNeedText("I need a shotgun");
                    buttonClicked = false;
                }
            }
            else if (hit.collider.gameObject.CompareTag("arrow"))
            {
                ShowHighlight(hit.collider, "Tranquilizer dart");
                if (buttonClicked)
                {
                    if (!H_CR.activeSelf) ShowNeedText("I need a crossbow");
                    else if (IsCharged) ShowNeedText("It's already loaded");
                    else { _audioSource.PlayOneShot(LoadCross); IsCharged = true; }
                    Destroy(hit.collider.gameObject);
                    buttonClicked = false;
                }
            }
            else if (hitName == "WinchHandleRotating" && !HP.IsUpFully)
            {
                SetActiveIfChanged(T_HighlightItem, false);
                _lastHighlightCollider = null;
                SetActiveIfChanged(RotateWinchButton, true);
                HP.RotatingWinch = Input.GetKey(MainInteract);
            }
            else if (hitName == "FuelTankCollider" && !HP.TankFuelled)
            {
                TurnOffItemTexts();
                if (!HP.OpenedTank)
                {
                    HP.FuelTank.Play("tanklockOpen");
                    HP.OpenedTank = true;
                }

                if (H_GAS.activeSelf)
                {
                    SetActiveIfChanged(FuelTankButton, true);
                    HideRing();
                    HP.FillingTank = Input.GetKey(MainInteract);
                }
                else
                {
                    if (Input.GetKeyDown(MainInteract)) ShowNeedText("I need a gasoline can");
                    ShowRing();
                    SetActiveIfChanged(FuelTankButton, false);
                    HP.FillingTank = false;
                }
            }
            else if (hitName == "BirdPlate" && !CM.PutFood.activeSelf && !CM.FlyToNest.activeSelf && !CM.HurtTemp)
            {
                TurnOffItemTexts();
                ShowRing();
                if (buttonClicked)
                {
                    buttonClicked = false;
                    if (H_BS.activeSelf) { CM.FillPlate(); StopSetOfTexts(); HideRing(); _audioSource.PlayOneShot(FillSeedy); }
                    else ShowNeedText("An empty bowl");
                }
            }
            else
            {
                ClearInteractionUI();
            }
        }

        if (wasClicked) _lastRayCollider = null;

        if (!TookMelon && H_ME.activeSelf && PlayerPrefs.GetFloat("Melon_PickUpsCount", 0f) != 4.0f)
        {
            TookMelon = true;
            ShowNeedText("There's something inside this watermelon");
            PlayerPrefs.SetFloat("Melon_PickUpsCount", PlayerPrefs.GetFloat("Melon_PickUpsCount", 0f) + 1.0f);
            PlayerPrefs.Save();
        }

        if (!PiecePickedUp && (H_PP1.activeSelf || H_PP2.activeSelf || H_PP3.activeSelf || H_PP4.activeSelf)
            && PlayerPrefs.GetFloat("Pics_PickUpsCount", 0f) != 3.0f)
        {
            PiecePickedUp = true;
            ShowNeedText("Looks like a piece of a puzzle. Maybe I can place it somewhere");
            PlayerPrefs.SetFloat("Pics_PickUpsCount", PlayerPrefs.GetFloat("Pics_PickUpsCount", 0f) + 1.0f);
            PlayerPrefs.Save();
        }

        if (!BookPickedUp && H_BO.activeSelf && PlayerPrefs.GetFloat("Book_PickUpsCount", 0f) != 5.0f)
        {
            BookPickedUp = true;
            ShowNeedText("This is no ordinary book. It must have a use");
            PlayerPrefs.SetFloat("Book_PickUpsCount", PlayerPrefs.GetFloat("Book_PickUpsCount", 0f) + 1.0f);
            PlayerPrefs.Save();
        }
    }
}