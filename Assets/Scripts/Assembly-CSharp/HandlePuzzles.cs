// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HandlePuzzles : MonoBehaviour
{
    public GameObject NoiseObj;
    public bool TankFuelled;
    public float SpeedFill = 0.1f;
    public Days Days;
    public GameObject Pic1;
    public GameObject Pic2;
    public GameObject Pic3;
    public GameObject Pic4;
    public Animation GaragePort;
    public AudioSource AudioGP;
    public GameObject HangLockPort;
    public bool openedPort;
    public bool usedPadlockForPort;
    public float FuelMeter;
    public Image FuelMeterUI;
    public Animation FuelTank;
    public bool OpenedTank;
    public bool FillingTank;
    public GameObject FillSound;
    public GameObject PlacedSparkplug;
    public bool usedSparkPlug;
    public GameObject EnginePartPlace;
    public bool PlacedEnginePart;
    public float SkruvEngine;
    public GameObject CarBatteryInPlace;
    public bool PlacedCarBattery;
    public GameObject Sparking1;
    public GameObject Sparking2;
    public GameObject Sparking3;
    public GameObject Sparking4;
    public GameObject ChargeSpark1;
    public GameObject ChargeSpark2;
    public GameObject ChargeSpark3;
    public GameObject ChargeSpark4;
    public TMP_Text YesStatus;
    public bool IsRecharging;
    public bool RechargedRobot;
    public GameObject FusePlaced;
    public bool fuseInPlace;
    public GameObject DataUSBPlaced;
    public Renderer LightPC;
    public GameObject NoDataT;
    public GameObject YesDataT;
    public bool PlacedUSB;
    public float RechargedSites;
    public GameObject DoorPanel;
    public bool usedElecKey;
    public Renderer LightRemote;
    public GameObject HandleIn;
    public GameObject HandleOut;
    public GameObject SoundEffectRemote;
    public GameObject SmallDoor;
    public bool usedRemote;
    public GameObject P1;
    public GameObject P2;
    public GameObject P3;
    public GameObject DoneShotgun;
    public bool GotShotgun;
    public AnimatedStuff CarTrunk;
    public bool UsedCarKey;
    public GameObject MetalRust;
    public float ScrewsOldHouse;
    public bool ScrewedOldHouse;
    public GameObject SlidingDoorAttic;
    public GameObject AtticLockPlace;
    public bool UsedSpecialKey;
    public AI_Grandpa Grandpa;
    public Transform NewNavGranpa;
    public GameObject LekhusHolder;
    public GameObject Cogwheel1;
    public GameObject Cogwheel2;
    public GameObject G1;
    public GameObject G2;
    public GameObject G3;
    public GameObject G4;
    public GameObject G5;
    public GameObject G1N;
    public GameObject G2N;
    public GameObject G3N;
    public GameObject G4N;
    public GameObject G5N;
    public bool PlacedCogwheels;
    public GameObject CollLekhus;
    public GameObject MelonPlace;
    public bool PlacedMelon;
    public GameObject LekhusPadlock;
    public AnimatedStuff LekhusDoor;
    public bool usedPlayhouseKey;
    public GameObject WheelHold;
    public float WheelCurrentValZ;
    public float SpeedWheelMain = 25f;
    public GameObject Hink;
    public float ValueHinkCurrentY = -30.87071f;
    public float HinkGetSpeed = 4f;
    public GameObject WinchHandleThere;
    public GameObject SoundEffectWinch;
    public float ValueWinchZ = -1.707547E-06f;
    public float ValueWireY = 4.431982f;
    public float MaxBarbScale = 1.089923f;
    public float MaxBarbPos = 4.3895f;
    public GameObject Barbwire;
    public float SpeedBarbWire = 10f;
    public float ScaleBarbWire = 6.593704f;
    public float SpeedBarbWireScaleSpeed = 5f;
    public float BarbSpedUp = 1f;
    public Renderer Barb;
    public float Tilling1 = 1f;
    public float SpeedRevTilling = 0.1f;
    public float SpeedWinchHandle = 50f;
    public float MaxBarbwire = 36.28f;
    public bool IsUpFully;
    public bool RotatingWinch;
    public GameObject Fan;
    public AudioSource FanAudio;
    public GameObject FanCollider;
    public GameObject AtticCable;
    public GameObject AtticCableB;
    public float FanRotation;
    public float SpeedRotateFan = 3f;
    public float FanStopSpeed = 10f;
    public bool RotateFan = true;
    public bool CutAtticWire;
    public GameObject CrossBowStuff;
    public Animation CrossBowDoor;
    public GameObject WeaponCrossbow;
    public GameObject[] DartsWeapon;
    public bool UsedWPKey;
    public Animation Bookshelf;
    public Animation SwitchBookshelf;
    public GameObject BookPlaced;
    public EnemyController EnemyController;
    public GameObject SafeDoorAnim;
    public bool UsedSafeKey;
    public bool IsDoorFree;
    public Renderer L1;
    public Renderer L2;
    public bool UsedMaster;
    public GameObject Cable1;
    public GameObject Cable2;
    public GameObject Cable1B;
    public GameObject Cable2B;
    public bool CutWire1;
    public bool CutWire2;
    public GameObject EXLock;
    public GameObject EXUnlock;
    public bool ScrewedSwitchEX;
    public float ScrewsSwitchEX;
    public GameObject PanelSwitch;
    public bool OpenedExLock;
    public GameObject BatteryPlaced;
    public Animation BatterySpak;
    public Animation BatteryAnim;
    public bool UsedBattery;
    public GameObject PlankDoor;
    public AudioClip SmashPlank;
    public float PlankHit;
    public GameObject CodeLock;
    public GameObject CodePad;
    public bool UsedCode;
    public GameObject HanglockDoor;
    public GameObject HangBom;
    public bool UsedPadlockKey;
    public bool SpiderCellarDone;
    public Animation HatchSpiderCellar;
    public bool WheelCrankPlaced;
    public Animation WheelCrankAction;
    public AI_MomSpider AiMom;
    public bool ScrewedPlattaSpiderCellar;
    public float ScrewsPLSpiderCellar;
    public Animation ScrewPlattaSpiderCellar;
    public bool PlacedStick;
    public bool UsedRustyPadlock;
    public bool UsedChainCutter;
    public bool OpenedIronDoors;
    public Rigidbody PadlockRusty;
    public GameObject TriggerLeave;
    public GameObject PlankPL;
    public GameObject HighlightPL;
    public GameObject TriggerPlanks;
    public TriggerBrokeFloor TBF;
    public bool usedPlank;
    public PickRay Ray;
    public Animation IronDoors;
    public GameObject RewardedT;
    public Texture2D RopeNM;
    public Texture2D RopeN;
    public GameObject DropFixDis;
    public float GasFill = 0.03f;
    public GameObject Noise_PliersDoor;
    public GameObject Noise_CarBattery;
    public GameObject Noise_Engine;
    public GameObject Noise_Spark;
    public GameObject Noise_Fan;
    public GameObject Noise_WPLocker;
    public GameObject Noise_Book;
    public GameObject Noise_Playhouse;
    public GameObject Noise_Screwdriver;
    private AudioSource _fillSoundAudio;
    private int _doorMode; // 0=easy, 1=normal/old, 2=hard, 3=extreme+
    private bool _fanStopped;

    private void Awake()
    {
        if (FillSound != null) _fillSoundAudio = FillSound.GetComponent<AudioSource>();
    }

    private static void SetActiveIfChanged(GameObject go, bool active)
    {
        if (go != null && go.activeSelf != active)
            go.SetActive(active);
    }

    public void CarBatteryPlace()
    {
        CarBatteryInPlace.SetActive(true);
        PlacedCarBattery = true;
        Noise_CarBattery.SetActive(true);
    }

    public void CutAtticWires()
    {
        AtticCable.SetActive(false);
        AtticCableB.SetActive(true);
        CutAtticWire = true;
        Noise_Fan.SetActive(true);
    }

    public void CutChains()
    {
        UsedChainCutter = true;
        IronDoors.Play("cutChain");
    }

    public void CuttingWire1()
    {
        Cable1.SetActive(false);
        Cable1B.SetActive(true);
        CutWire1 = true;
        L1.material.color = Color.green;
        Noise_PliersDoor.SetActive(true);
    }

    public void CuttingWire2()
    {
        Cable2.SetActive(false);
        Cable2B.SetActive(true);
        CutWire2 = true;
        L2.material.color = Color.green;
    }

    public void EnginePlace()
    {
        EnginePartPlace.SetActive(true);
        PlacedEnginePart = true;
        Noise_Engine.SetActive(true);
    }

    public void ExtremeUnlock()
    {
        EXLock.SetActive(false);
        EXUnlock.SetActive(true);
        Instantiate(NoiseObj, EXLock.transform.position, EXLock.transform.rotation);
        OpenedExLock = true;
        Noise_Screwdriver.SetActive(true);
    }

    public void HitPlankDoor()
    {
        if (PlankHit == 0f)
        {
            PlankDoor.GetComponent<Rigidbody>().isKinematic = false;
            AudioSource.PlayClipAtPoint(SmashPlank, PlankDoor.transform.position);
            PlankHit = 1f;
        }
        else if (PlankHit == 1f)
        {
            Destroy(PlankDoor.GetComponent<HingeJoint>());
            AudioSource.PlayClipAtPoint(SmashPlank, PlankDoor.transform.position);
            PlankHit = 2f;
        }
    }

    public void MasterKeyUsed()
    {
        UsedMaster = true;
    }

    private IEnumerator MetalRustdown()
    {
        yield return new WaitForSeconds(1f);
        MetalRust.GetComponent<Rigidbody>().isKinematic = false;
        yield return new WaitForSeconds(7f);
        MetalRust.SetActive(false);
    }

    public void NoBattery()
    {
        BatterySpak.Play("BattSpakNotOK");
    }

    public void OpenHatchSpiderCellar()
    {
        SpiderCellarDone = true;
        HatchSpiderCellar.Play("luckaVRopen");
    }

    public void OpenIronDoors()
    {
        TriggerLeave.SetActive(true);
        OpenedIronDoors = true;
        IronDoors.Play("openIrondoors");
    }

    public void OpenPort()
    {
        openedPort = true;
        GaragePort.Play("garageportOpen");
        AudioGP.Play();
    }

    public void OpenRemote()
    {
        usedRemote = true;
        HandleIn.SetActive(false);
        HandleOut.SetActive(true);
        SoundEffectRemote.SetActive(true);
        SmallDoor.name = "SmallDoor";
        LightRemote.material.color = Color.green;
    }

    public void OpenSafe()
    {
        SafeDoorAnim.GetComponent<Animation>().Play("safeDoorOpen");
        SafeDoorAnim.GetComponent<AudioSource>().Play();
        UsedSafeKey = true;
        SafeDoorAnim.layer = LayerMask.NameToLayer("Item");
    }

    public void OpenTrunkCarKey()
    {
        UsedCarKey = true;
        CarTrunk.OpenAction();
    }

    public void PlaceFusePanel()
    {
        FusePlaced.SetActive(true);
        fuseInPlace = true;
    }

    public void PlaceMelon()
    {
        PlacedMelon = true;
        MelonPlace.SetActive(true);
    }

    public void PlaceP1()
    {
        Pic1.SetActive(true);
    }

    public void PlaceP2()
    {
        Pic2.SetActive(true);
    }

    public void PlaceP3()
    {
        Pic3.SetActive(true);
    }

    public void PlaceP4()
    {
        Pic4.SetActive(true);
    }

    public void PlacePlank()
    {
        usedPlank = true;
        if (TBF != null)
        {
            TBF.BreakPlanks();
        }
        TriggerPlanks.SetActive(false);
        HighlightPL.SetActive(false);
        PlankPL.SetActive(true);
    }

    public void PlaceUSB()
    {
        PlacedUSB = true;
        DataUSBPlaced.SetActive(true);
        LightPC.material.color = Color.green;
        NoDataT.SetActive(false);
        YesDataT.SetActive(true);
    }

    public void PullBookshelf()
    {
        Bookshelf.Play("BookShelfMove");
        Bookshelf.GetComponent<AudioSource>().Play();
        SwitchBookshelf.Play("Tavelspak");
    }

    public void PutBook()
    {
        BookPlaced.SetActive(true);
        EnemyController.MomFreed();
        Noise_Book.SetActive(true);
    }

    private IEnumerator RechargeProcess()
    {
        yield return new WaitForSeconds(1f);
        Sparking1.SetActive(true);
        yield return new WaitForSeconds(1f);
        ChargeSpark1.SetActive(true);
        Sparking2.SetActive(true);
        yield return new WaitForSeconds(1f);
        ChargeSpark2.SetActive(true);
        Sparking3.SetActive(true);
        yield return new WaitForSeconds(1f);
        ChargeSpark3.SetActive(true);
        Sparking4.SetActive(true);
        yield return new WaitForSeconds(1f);
        ChargeSpark4.SetActive(true);
        yield return new WaitForSeconds(6.5f);
        ChargeSpark1.GetComponent<ParticleSystem>().Stop();
        ChargeSpark2.GetComponent<ParticleSystem>().Stop();
        ChargeSpark3.GetComponent<ParticleSystem>().Stop();
        ChargeSpark4.GetComponent<ParticleSystem>().Stop();
        ChargeSpark1.GetComponent<AudioSource>().volume = 0.7f;
        ChargeSpark2.GetComponent<AudioSource>().volume = 0.7f;
        ChargeSpark3.GetComponent<AudioSource>().volume = 0.7f;
        ChargeSpark4.GetComponent<AudioSource>().volume = 0.7f;
        yield return new WaitForSeconds(0.3f);
        ChargeSpark1.GetComponent<AudioSource>().volume = 0.2f;
        ChargeSpark2.GetComponent<AudioSource>().volume = 0.2f;
        ChargeSpark3.GetComponent<AudioSource>().volume = 0.2f;
        ChargeSpark4.GetComponent<AudioSource>().volume = 0.2f;
        yield return new WaitForSeconds(0.3f);
        ChargeSpark1.GetComponent<AudioSource>().volume = 0f;
        ChargeSpark2.GetComponent<AudioSource>().volume = 0f;
        ChargeSpark3.GetComponent<AudioSource>().volume = 0f;
        ChargeSpark4.GetComponent<AudioSource>().volume = 0f;
        yield return new WaitForSeconds(0.7f);
        Sparking1.GetComponent<ParticleSystem>().Stop();
        Sparking2.GetComponent<ParticleSystem>().Stop();
        Sparking3.GetComponent<ParticleSystem>().Stop();
        Sparking4.GetComponent<ParticleSystem>().Stop();
        Sparking1.GetComponent<AudioSource>().volume = 0.7f;
        Sparking2.GetComponent<AudioSource>().volume = 0.7f;
        Sparking3.GetComponent<AudioSource>().volume = 0.7f;
        Sparking4.GetComponent<AudioSource>().volume = 0.7f;
        yield return new WaitForSeconds(0.2f);
        Sparking1.GetComponent<AudioSource>().volume = 0f;
        Sparking2.GetComponent<AudioSource>().volume = 0f;
        Sparking3.GetComponent<AudioSource>().volume = 0f;
        Sparking4.GetComponent<AudioSource>().volume = 0f;
        yield return new WaitForSeconds(0.5f);
        RechargedRobot = true;
        YesStatus.text = "YES";
        YesStatus.color = Color.green;
    }

    private IEnumerator ScrewPanelSwitchDown()
    {
        yield return new WaitForSeconds(1f);
        PanelSwitch.GetComponent<Rigidbody>().isKinematic = false;
        PanelSwitch.layer = LayerMask.NameToLayer("Item");
        yield return new WaitForSeconds(7f);
        PanelSwitch.SetActive(false);
    }

    private IEnumerator ScrewPlattaGoingDownSpiderCellar()
    {
        yield return new WaitForSeconds(1.15f);
        ScrewPlattaSpiderCellar.Play("skruvLucka");
        yield return new WaitForSeconds(7f);
        ScrewPlattaSpiderCellar.gameObject.SetActive(false);
    }

    private void Start()
    {
        L1.material.color = Color.red;
        L2.material.color = Color.red;
        LightPC.material.color = Color.red;
        LightRemote.material.color = Color.red;

        if (Barb != null)
        {
            Barb.material.mainTexture = PlayerPrefs.GetInt("Textures") == 1 ? RopeNM : RopeN;
            Barb.material.mainTextureScale = new Vector2(Tilling1, 1f);
        }

        if (Barbwire != null)
        {
            Barbwire.transform.localPosition = new Vector3(138.145f, ValueWireY, -105.0274f);
            Barbwire.transform.localScale = new Vector3(0.6335936f, 0.6335936f, ScaleBarbWire);
        }
        if (Hink != null) Hink.transform.localPosition = new Vector3(138.145f, ValueHinkCurrentY, -105.0274f);
        if (WinchHandleThere != null) WinchHandleThere.transform.localEulerAngles = new Vector3(0f, 50f, ValueWinchZ);
        if (WheelHold != null) WheelHold.transform.localEulerAngles = new Vector3(0f, 50f, WheelCurrentValZ);
        if (FuelMeterUI != null) FuelMeterUI.fillAmount = FuelMeter;

        int el = PlayerPrefs.GetInt("EL");
        int ver = PlayerPrefs.GetInt("CURVERSION");
        int diff = PlayerPrefs.GetInt("Diff");

        if (el == 1 && ver != 0 && ver != 1 && ver != 2) _doorMode = 3;
        else if (ver == 0 || ver == 1 || ver == 2) _doorMode = 1;
        else if (diff == 0) _doorMode = 0;
        else if (diff == 1) _doorMode = 1;
        else if (diff == 2) _doorMode = 2;
        else if (diff == 3 || diff == 4 || diff == 5) _doorMode = 3;
        else _doorMode = -1;
    }

    public void StartRecharging()
    {
        IsRecharging = true;
        StartCoroutine(RechargeProcess());
    }

    private void Update()
    {
        if (Pic1.activeSelf && Pic2.activeSelf && Pic3.activeSelf && Pic4.activeSelf && !Days.ExtraDay)
        {
            Days.ExtraDay = true;
            Ray.StopSetOfTexts();
            RewardedT.SetActive(true);
            RewardedT.GetComponent<TextManager>().Add();
        }

        if (TankFuelled)
        {
            SetActiveIfChanged(FillSound, false);
            if (OpenedTank)
            {
                OpenedTank = false;
                FuelTank.Play("tanklockClose");
            }
        }
        else if (FillingTank)
        {
            SetActiveIfChanged(FillSound, true);
            FuelMeter += Time.deltaTime * SpeedFill;
            FuelMeterUI.fillAmount = FuelMeter;
            if (_fillSoundAudio != null) _fillSoundAudio.pitch += GasFill * Time.deltaTime;
            if (FuelMeter >= 1f) TankFuelled = true;
        }
        else
        {
            SetActiveIfChanged(FillSound, false);
        }

        if (!PlacedCogwheels && Cogwheel1.activeSelf && Cogwheel2.activeSelf)
        {
            LekhusHolder.GetComponent<Animation>().Play("openToyLock");
            CollLekhus.SetActive(false);
            PlacedCogwheels = true;
            Noise_Playhouse.SetActive(true);
        }

        if (!GotShotgun && P1.activeSelf && P2.activeSelf && P3.activeSelf)
        {
            DoneShotgun.SetActive(true);
            P1.SetActive(false);
            P2.SetActive(false);
            P3.SetActive(false);
            GotShotgun = true;
        }

        if (IsUpFully || !RotatingWinch)
        {
            SetActiveIfChanged(SoundEffectWinch, false);
        }
        else
        {
            SetActiveIfChanged(SoundEffectWinch, true);
            ValueHinkCurrentY += Time.deltaTime * HinkGetSpeed;
            ValueWinchZ += Time.deltaTime * SpeedWinchHandle;
            WheelCurrentValZ += Time.deltaTime * SpeedWheelMain;
            ScaleBarbWire -= Time.deltaTime * SpeedBarbWireScaleSpeed;
            Tilling1 -= Time.deltaTime * SpeedRevTilling;

            Hink.transform.localPosition = new Vector3(138.145f, ValueHinkCurrentY, -105.0274f);
            WinchHandleThere.transform.localEulerAngles = new Vector3(0f, 50f, ValueWinchZ);
            WheelHold.transform.localEulerAngles = new Vector3(0f, 50f, WheelCurrentValZ);
            Barbwire.transform.localScale = new Vector3(0.6335936f, 0.6335936f, ScaleBarbWire);
            Barb.material.mainTextureScale = new Vector2(Tilling1, 1f);

            if (ScaleBarbWire <= MaxBarbScale) IsUpFully = true;
            if (ScaleBarbWire < 1.5f) SpeedRevTilling = 0.18f;
        }

        if (!_fanStopped)
        {
            FanRotation += Time.deltaTime * SpeedRotateFan;
            Fan.transform.eulerAngles = new Vector3(0f, 90f, FanRotation);

            if (CutAtticWire)
            {
                SetActiveIfChanged(FanCollider, false);
                if (FanAudio.volume > 0f)
                    FanAudio.volume = Mathf.Max(0f, FanAudio.volume - Time.deltaTime);

                if (SpeedRotateFan <= 0f)
                {
                    SpeedRotateFan = 0f;
                    RotateFan = false;
                    if (FanAudio.volume <= 0f) _fanStopped = true;
                }
                else if (RotateFan)
                {
                    SpeedRotateFan -= Time.deltaTime * FanStopSpeed;
                }
            }
        }

        if (!IsDoorFree && PlankHit == 2f && UsedPadlockKey && CutWire1 && CutWire2)
        {
            switch (_doorMode)
            {
                case 0: IsDoorFree = true; break;
                case 1: if (UsedCode) IsDoorFree = true; break;
                case 2: if (UsedCode && UsedBattery) IsDoorFree = true; break;
                case 3: if (UsedCode && UsedBattery && OpenedExLock) IsDoorFree = true; break;
            }
        }

        if (!ScrewedPlattaSpiderCellar && ScrewsPLSpiderCellar == 4f)
        {
            ScrewedPlattaSpiderCellar = true;
            StartCoroutine(ScrewPlattaGoingDownSpiderCellar());
        }

        if (!ScrewedSwitchEX && ScrewsSwitchEX == 4f)
        {
            ScrewedSwitchEX = true;
            StartCoroutine(ScrewPanelSwitchDown());
        }

        if (!ScrewedOldHouse && ScrewsOldHouse == 2f)
        {
            ScrewedOldHouse = true;
            StartCoroutine(MetalRustdown());
        }
    }

    public void UseBattery()
    {
        BatteryPlaced.SetActive(true);
        BatteryAnim.Play("BatteryLockOpen");
        Instantiate(NoiseObj, BatteryPlaced.transform.position, BatteryPlaced.transform.rotation);
        BatterySpak.Stop();
        BatterySpak.Play("BattSpakOK");
        UsedBattery = true;
    }

    public void UseCode()
    {
        UsedCode = true;
        CodePad.GetComponent<Rigidbody>().isKinematic = false;
        CodeLock.GetComponent<Animation>().Play("DlockAnim");
    }

    public void UseElecKey()
    {
        usedElecKey = true;
        DoorPanel.GetComponent<Animation>().Play("OpenCoilDoor");
        DoorPanel.GetComponent<AudioSource>().Play();
    }

    public void UsePadlockKey()
    {
        UsedPadlockKey = true;
        HanglockDoor.GetComponent<Rigidbody>().isKinematic = false;
        HangBom.GetComponent<Rigidbody>().isKinematic = false;
    }

    public void UsePadlockKey2()
    {
        usedPadlockForPort = true;
        HangLockPort.GetComponent<Rigidbody>().isKinematic = false;
    }

    public void UsePlayhouse()
    {
        LekhusPadlock.GetComponent<Rigidbody>().isKinematic = false;
        LekhusDoor.EnabledAnim = true;
        LekhusDoor.name = "PlayHouseDoor";
        usedPlayhouseKey = true;
    }

    public void UseRustyPadlock()
    {
        UsedRustyPadlock = true;
        PadlockRusty.isKinematic = false;
    }

    public void UseSparkplug()
    {
        PlacedSparkplug.SetActive(true);
        usedSparkPlug = true;
        Noise_Spark.SetActive(true);
    }

    public void UseSpecialKey()
    {
        SlidingDoorAttic.GetComponent<Animation>().Play("vind2DoorOpen");
        AtticLockPlace.GetComponent<Animation>().Play("vind2LockOpen");
        UsedSpecialKey = true;
        DropFixDis.SetActive(false);
        Grandpa.Waypoints.Add(NewNavGranpa);
    }

    public void UseWPKey()
    {
        UsedWPKey = true;
        CrossBowDoor.Play("VapenDoorOpen");
        CrossBowDoor.GetComponent<AudioSource>().Play();
        WeaponCrossbow.GetComponent<Collider>().enabled = true;

        foreach (GameObject dart in DartsWeapon)
        {
            dart.GetComponent<Collider>().enabled = true;
        }

        Noise_WPLocker.SetActive(true);
    }

    public void WheelCrankRotate()
    {
        AiMom.AddNewNav();
        WheelCrankPlaced = true;
        WheelCrankAction.Play("SpiderGrindOpen");
    }

    public void WoodenStickPlaced()
    {
        PlacedStick = true;
        IronDoors.Play("RotateSpinLock");
    }
}