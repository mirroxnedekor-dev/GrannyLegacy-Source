// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using TMPro;

public class Days : MonoBehaviour
{
    public GameObject ShakeCam;
    public GameObject GroundC;
    public GameObject Player;
    public GameObject CamN;
    public Transform PositionPlayerBack;
    public float CurrentDay;
    public bool ExtraDay;
    public float FadeSpeedText;
    public Image BlackScreen;
    public AudioSource AudioHold;
    public AudioClip DayTextPopup;
    public Animation PlayerBedAnim;
    public GameObject BedNoise;
    public GameObject UIElements;
    public Image Text_Day1;
    public Image Text_Day2;
    public Image Text_Day3;
    public Image Text_Day4;
    public Image Text_Day5;
    public Image Text_Day5Final;
    public Image Text_Day6;
    public bool BeganDay;
    public GameObject Day4Blood;
    public GameObject BedBlood;
    public AudioClip HuntClassic;
    public AudioClip HuntDefault;
    public AudioClip HuntG2;
    public AudioClip HuntG3;
    public AudioClip HuntDefaultNM;
    public AudioClip HuntG2NM;
    public AudioClip HuntG3NM;
    public AudioClip OutNM;
    public AudioClip SeeNM;
    public AudioSource SeeEnemy;
    public AudioSource HuntSource;
    public AudioSource IGSource;
    public AudioSource OutSource;
    public GameObject SpiderAtticSpray;
    public GameObject SpiderMomSpray;
    public SkinnedMeshRenderer SpiderAtticSMR;
    public SkinnedMeshRenderer SpiderMomSMR;
    public GameObject SpiderWall;
    public GameObject SpiderWebs;
    public AudioClip BGNM;
    public GameObject PauseManager;
    public GameObject OldWater;
    public GameObject NMStuff;
    public Material Normal;
    public Material NM;
    public GameObject BatteryMain;
    public GameObject CodeMain;
    public GameObject Codes;
    public GameObject Batteries;
    public GameObject NormalLock;
    public GameObject ExtremeLock;
    public GameObject HardLock;
    public GameObject EasyFeature;
    public GameObject NormalFeature;
    public GameObject ExtremeFeature;
    public GameObject ImpossibleFeature;
    public GameObject HollowFeature;
    public GameObject Texts;
    public BGManager BGManager;
    public ScreenEffects ScreenEffects;
    public Exit_SC Exit_SC;
    public PickRay RayPick;
    public AnimatedStuff Drawer1;
    public AnimatedStuff Drawer2;
    public AnimatedStuff Drawer3;
    public AnimatedStuff Drawer4;
    public AnimatedStuff Drawer5;
    public AnimatedStuff Drawer6;
    public AnimatedStuff Drawer7;
    public AnimatedStuff Drawer8;
    public AnimatedStuff Closet1;
    public AnimatedStuff Closet2;
    public AnimatedStuff Closet3;
    public AnimatedStuff Door1;
    public AnimatedStuff Door2;
    public AnimatedStuff Door3;
    public AnimatedStuff Door4;
    public AnimatedStuff Door5;
    public AnimatedStuff Door6;
    public AnimatedStuff Door7;
    public AnimatedStuff Door8;
    public AnimatedStuff Door9;
    public AnimatedStuff Door10;
    public AnimatedStuff Door11;
    public AnimatedStuff Door12;
    public AnimatedStuff Fridge;
    public AnimatedStuff Cabinet1;
    public AnimatedStuff Cabinet2;
    public AnimatedStuff Cabinet3;
    public AnimatedStuff Cabinet4;
    public AnimatedStuff Cabinet5;
    public AnimatedStuff Cabinet6;
    public AnimatedStuff Dulap1;
    public AnimatedStuff Dulap2;
    public AnimatedStuff Dulap3;
    public AnimatedStuff Dulap4;
    public AnimatedStuff Locker;
    public AnimatedStuff Playhouse;
    public AnimatedStuff OldCabinet;
    public EnemyController EC;
    public Furniture Furni;
    public RayRemoveTraps RemoveRay;
    public float ValueFade;
    public GameObject BCam1;
    public GameObject BCam2;
    public GameObject BCam3;
    public ParticleSystem PepperEffect;
    public ParticleSystem PepperEffectGranny;
    public NavMeshObstacle ObstacleSauna;
    public Gameovers GOvers;
    public GameObject NMStuff2;
    public GameObject NoiseTRN;
    public GameObject FlashActiv;
    public ftLightmapsStorage ftLS;
    public GameObject NumberPads;
    public GameObject PepperSpray;
    public GameObject ClosetDoor1;
    public GameObject ClosetDoor2;
    public TriggerFall BathroomFallHatch;
    public GameObject BackyardBoxDoor;
    public GameObject CoffinBackyard;
    public BackdoorManage BackdoorManag;
    public GameObject LightBulbs;
    public GameObject AmmoSetSh2;
    public GameObject Bed1HideTrigger;
    public GameObject Bed2HideTrigger;
    public GameObject Bed3HideTrigger;
    public GameObject Dart1;
    public GameObject Dart2;
    public GameObject Webs;
    public GameObject[] SpidersHallo;
    public GameObject GridExtreme;
    public GameObject[] GridImpossible;
    private float _lastValueFade = -1f;
    private GameObject _bedParent;

    private void Awake()
    {
        if (PlayerBedAnim != null && PlayerBedAnim.transform.parent != null)
            _bedParent = PlayerBedAnim.transform.parent.gameObject;
    }

    private void CamFOVReset()
    {
        switch (PlayerPrefs.GetInt("FOV"))
        {
            case 0:
                CamN.GetComponent<Camera>().fieldOfView = 60f;
                return;
            case 1:
                CamN.GetComponent<Camera>().fieldOfView = 65f;
                return;
            case 2:
                CamN.GetComponent<Camera>().fieldOfView = 70f;
                return;
            case 3:
                CamN.GetComponent<Camera>().fieldOfView = 75f;
                return;
            case 4:
                CamN.GetComponent<Camera>().fieldOfView = 80f;
                return;
            case 5:
                CamN.GetComponent<Camera>().fieldOfView = 85f;
                return;
            case 6:
                CamN.GetComponent<Camera>().fieldOfView = 90f;
                return;
            case 7:
                CamN.GetComponent<Camera>().fieldOfView = 95f;
                return;
        }
    }

    public void DisableCaught()
    {
        EC.Granny.GetComponent<AI_Granny>().CaughtPlayer = false;
        EC.Grandpa.GetComponent<AI_Grandpa>().CaughtPlayer = false;
    }

    public void DoorsClose()
    {
        Drawer1.AttemptClose();
        Drawer2.AttemptClose();
        Drawer3.AttemptClose();
        Drawer4.AttemptClose();
        Drawer5.AttemptClose();
        Drawer6.AttemptClose();
        Drawer7.AttemptClose();
        Drawer8.AttemptClose();
        Closet1.AttemptClose();
        Closet2.AttemptClose();
        Closet3.AttemptClose();
        Door1.AttemptClose();
        Door2.AttemptClose();
        Door3.AttemptClose();
        Door4.AttemptClose();
        Door5.AttemptClose();
        Door6.AttemptClose();
        Door7.AttemptClose();
        Door8.AttemptClose();
        Door9.AttemptClose();
        Door10.AttemptClose();
        Door11.AttemptClose();
        Door12.AttemptClose();
        Fridge.AttemptClose();
        Cabinet1.AttemptClose();
        Cabinet2.AttemptClose();
        Cabinet3.AttemptClose();
        Cabinet4.AttemptClose();
        Cabinet5.AttemptClose();
        Cabinet6.AttemptClose();
        Dulap1.AttemptClose();
        Dulap2.AttemptClose();
        Dulap3.AttemptClose();
        Dulap4.AttemptClose();
        Locker.AttemptClose();
        Playhouse.AttemptClose();
        OldCabinet.AttemptClose();
    }

    public void KillRagdolls()
    {
        GameObject grannyFreezeDoll = GameObject.Find("GrannyFreezeDoll(Clone)");
        if (grannyFreezeDoll != null)
        {
            GameObject.Find("GrannyFreeze").GetComponent<Freeze_Granny>().DestructionRagdolls();
        }

        GameObject grandpaFreezeDoll = GameObject.Find("GrandpaFreezeDoll(Clone)");
        if (grandpaFreezeDoll != null)
        {
            GameObject.Find("TriggerBreakDoll").GetComponent<Freeze_Grandpa>().DestructionRagdolls();
        }

        foreach (GameObject obj in GameObject.FindGameObjectsWithTag("Shotgun2"))
        {
            Destroy(obj);
        }

        GameObject grannyRagdoll = GameObject.Find("GrannyRagdoll(Clone)");
        if (grannyRagdoll != null)
        {
            Destroy(grannyRagdoll);
        }

        GameObject grandpaRagdoll = GameObject.Find("GranpaRagdoll(Clone)");
        if (grandpaRagdoll != null)
        {
            Destroy(grandpaRagdoll);
        }

        if (PlayerPrefs.GetInt("Granny") == 1 || PlayerPrefs.GetInt("Diff") == 3 || PlayerPrefs.GetInt("Diff") == 4 || PlayerPrefs.GetInt("Diff") == 5)
        {
            if (PlayerPrefs.GetInt("GrannyWP") == 1)
            {
                GameObject crossbow = GameObject.Find("Crossbow");
                if (crossbow != null)
                {
                    Destroy(crossbow);
                }
            }

            if (PlayerPrefs.GetInt("GrannyWP") == 2)
            {
                GameObject pepperSpray = GameObject.Find("PepperSpray");
                if (pepperSpray != null)
                {
                    Destroy(pepperSpray);
                }
            }
        }
    }

    public void NoiseObjectsKilled()
    {
        foreach (GameObject obj in GameObject.FindGameObjectsWithTag("noiseobject"))
        {
            Destroy(obj);
        }

        foreach (GameObject obj in GameObject.FindGameObjectsWithTag("noiseobiect"))
        {
            Destroy(obj);
        }

        foreach (GameObject obj in GameObject.FindGameObjectsWithTag("BearTrapActivated"))
        {
            Destroy(obj);
        }
    }

    private void Start()
    {
        StartCoroutine(StartDays());

        if (PlayerPrefs.GetInt("Arachno") == 1)
        {
            SpiderWebs.SetActive(false);
            SpiderWall.SetActive(false);
            SpiderAtticSMR.enabled = false;
            SpiderMomSMR.enabled = false;
            for (int i = 0; i < SpidersHallo.Length; i++)
            {
                SpidersHallo[i].SetActive(false);
            }
            Webs.SetActive(false);
            SpiderMomSpray.SetActive(true);
            SpiderAtticSpray.SetActive(true);
        }

        if (PlayerPrefs.GetInt("EL") != 1 || PlayerPrefs.GetInt("CURVERSION") == 0 || PlayerPrefs.GetInt("CURVERSION") == 1 || PlayerPrefs.GetInt("CURVERSION") == 2)
        {
            if (PlayerPrefs.GetInt("CURVERSION") != 0 && PlayerPrefs.GetInt("CURVERSION") != 1 && PlayerPrefs.GetInt("CURVERSION") != 2)
            {
                if (PlayerPrefs.GetInt("Diff") == 0)
                {
                    NormalLock.SetActive(false);
                    NormalFeature.SetActive(false);
                    ExtremeFeature.SetActive(false);
                    ImpossibleFeature.SetActive(false);
                    ExtremeLock.SetActive(false);
                    HardLock.SetActive(false);
                }
                else if (PlayerPrefs.GetInt("Diff") == 1)
                {
                    ExtremeFeature.SetActive(false);
                    Codes.SetActive(true);
                    ImpossibleFeature.SetActive(false);
                    ExtremeLock.SetActive(false);
                    HardLock.SetActive(false);
                }
                else if (PlayerPrefs.GetInt("Diff") == 2)
                {
                    EasyFeature.SetActive(false);
                    HardLock.SetActive(true);
                    Codes.SetActive(true);
                    Batteries.SetActive(true);
                    ExtremeFeature.SetActive(false);
                    ImpossibleFeature.SetActive(false);
                    ExtremeLock.SetActive(false);
                }
                else if (PlayerPrefs.GetInt("Diff") == 3)
                {
                    NoiseTRN.SetActive(false);
                    EasyFeature.SetActive(false);
                    NormalFeature.SetActive(false);
                    ExtremeFeature.SetActive(true);
                    ExtremeLock.SetActive(true);
                    HardLock.SetActive(true);
                    Codes.SetActive(true);
                    Batteries.SetActive(true);
                    ImpossibleFeature.SetActive(false);
                    RenderSettings.fog = true;
                    RenderSettings.fogEndDistance = 13.5f;
                }
                else if (PlayerPrefs.GetInt("Diff") == 4)
                {
                    NoiseTRN.SetActive(false);
                    EasyFeature.SetActive(false);
                    NormalFeature.SetActive(false);
                    ExtremeFeature.SetActive(true);
                    ImpossibleFeature.SetActive(true);
                    Codes.SetActive(true);
                    Batteries.SetActive(true);
                    ExtremeLock.SetActive(true);
                    HardLock.SetActive(true);
                    RenderSettings.fog = true;
                    RenderSettings.fogEndDistance = 7.4f;
                }
                else if (PlayerPrefs.GetInt("Diff") == 5)
                {
                    NormalFeature.SetActive(false);
                    EasyFeature.SetActive(false);
                    ExtremeFeature.SetActive(true);
                    ImpossibleFeature.SetActive(true);
                    HollowFeature.SetActive(true);
                    PepperSpray.SetActive(false);
                    ClosetDoor2.SetActive(false);
                    ClosetDoor1.SetActive(false);
                    BathroomFallHatch.enabled = false;
                    BathroomFallHatch.GetComponentInChildren<SoundTrigger>().enabled = false;
                    BackyardBoxDoor.SetActive(false);
                    CoffinBackyard.SetActive(false);
                    Bed1HideTrigger.SetActive(false);
                    Bed2HideTrigger.SetActive(false);
                    Bed3HideTrigger.SetActive(false);
                    Codes.SetActive(true);
                    Batteries.SetActive(true);
                    RenderSettings.fog = true;
                    RenderSettings.fogEndDistance = 7.4f;
                    AmmoSetSh2.SetActive(false);
                    Dart1.SetActive(false);
                    Dart2.SetActive(false);
                }
            }
            else
            {
                ExtremeFeature.SetActive(false);
                Codes.SetActive(true);
                ImpossibleFeature.SetActive(false);
                ExtremeLock.SetActive(false);
                HardLock.SetActive(false);

                if (PlayerPrefs.GetInt("Diff") == 0)
                {
                    NormalFeature.SetActive(false);
                }
                else if (PlayerPrefs.GetInt("Diff") == 1)
                {
                    ExtremeFeature.SetActive(false);
                }
                else if (PlayerPrefs.GetInt("Diff") == 2)
                {
                    EasyFeature.SetActive(false);
                }

                if (PlayerPrefs.GetInt("Diff") == 3)
                {
                    RenderSettings.fog = true;
                    RenderSettings.fogEndDistance = 13.5f;
                    ExtremeFeature.SetActive(true);
                    GridExtreme.SetActive(false);
                    NormalFeature.SetActive(false);
                }
                else if (PlayerPrefs.GetInt("Diff") == 4)
                {
                    RenderSettings.fog = true;
                    RenderSettings.fogEndDistance = 7.4f;
                    ExtremeFeature.SetActive(true);
                    ImpossibleFeature.SetActive(true);
                    for (int i = 0; i < GridImpossible.Length; i++)
                    {
                        GridImpossible[i].SetActive(false);
                    }
                    GridExtreme.SetActive(false);
                    NormalFeature.SetActive(false);
                }
                else if (PlayerPrefs.GetInt("Diff") == 5)
                {
                    HollowFeature.SetActive(true);
                    NormalFeature.SetActive(false);
                    ExtremeFeature.SetActive(true);
                    ImpossibleFeature.SetActive(true);
                    for (int i = 0; i < GridImpossible.Length; i++)
                    {
                        GridImpossible[i].SetActive(false);
                    }
                    GridExtreme.SetActive(false);
                    PepperSpray.SetActive(false);
                    ClosetDoor2.SetActive(false);
                    ClosetDoor1.SetActive(false);
                    BathroomFallHatch.enabled = false;
                    BathroomFallHatch.GetComponentInChildren<SoundTrigger>().enabled = false;
                    BackyardBoxDoor.SetActive(false);
                    CoffinBackyard.SetActive(false);
                    Bed1HideTrigger.SetActive(false);
                    Bed2HideTrigger.SetActive(false);
                    Bed3HideTrigger.SetActive(false);
                    RenderSettings.fog = true;
                    RenderSettings.fogEndDistance = 7.4f;
                    AmmoSetSh2.SetActive(false);
                    Dart1.SetActive(false);
                    Dart2.SetActive(false);
                }
            }

            if (PlayerPrefs.GetInt("CURVERSION") != 8)
            {
                NumberPads.SetActive(false);
            }
        }
        else
        {
            ExtremeLock.SetActive(true);
            HardLock.SetActive(true);
            NormalLock.SetActive(true);
            Codes.SetActive(true);
            Batteries.SetActive(true);

            if (PlayerPrefs.GetInt("Diff") == 0)
            {
                NormalFeature.SetActive(false);
                ExtremeFeature.SetActive(false);
                ImpossibleFeature.SetActive(false);
            }
            else if (PlayerPrefs.GetInt("Diff") == 1)
            {
                ExtremeFeature.SetActive(false);
                Codes.SetActive(true);
                ImpossibleFeature.SetActive(false);
            }
            else if (PlayerPrefs.GetInt("Diff") == 2)
            {
                EasyFeature.SetActive(false);
                Codes.SetActive(true);
                Batteries.SetActive(true);
                ExtremeFeature.SetActive(false);
                ImpossibleFeature.SetActive(false);
            }
            else if (PlayerPrefs.GetInt("Diff") == 3)
            {
                NormalFeature.SetActive(false);
                EasyFeature.SetActive(false);
                ExtremeFeature.SetActive(true);
                ImpossibleFeature.SetActive(false);
                RenderSettings.fog = true;
                RenderSettings.fogEndDistance = 13.5f;
            }
            else if (PlayerPrefs.GetInt("Diff") == 4)
            {
                NormalFeature.SetActive(false);
                EasyFeature.SetActive(false);
                ExtremeFeature.SetActive(true);
                ImpossibleFeature.SetActive(true);
                RenderSettings.fog = true;
                RenderSettings.fogEndDistance = 7.4f;
            }
            else if (PlayerPrefs.GetInt("Diff") == 5)
            {
                NormalFeature.SetActive(false);
                EasyFeature.SetActive(false);
                ExtremeFeature.SetActive(true);
                ImpossibleFeature.SetActive(true);
                HollowFeature.SetActive(true);
                PepperSpray.SetActive(false);
                ClosetDoor2.SetActive(false);
                ClosetDoor1.SetActive(false);
                BathroomFallHatch.enabled = false;
                BathroomFallHatch.GetComponentInChildren<SoundTrigger>().enabled = false;
                BackyardBoxDoor.SetActive(false);
                CoffinBackyard.SetActive(false);
                Bed1HideTrigger.SetActive(false);
                Bed2HideTrigger.SetActive(false);
                Bed3HideTrigger.SetActive(false);
                RenderSettings.fog = true;
                RenderSettings.fogEndDistance = 6f;
                AmmoSetSh2.SetActive(false);
                Dart1.SetActive(false);
                Dart2.SetActive(false);
            }
        }

        if (PlayerPrefs.GetInt("Diff") != 3 && PlayerPrefs.GetInt("Diff") != 4 && PlayerPrefs.GetInt("Diff") != 5)
        {
            if (PlayerPrefs.GetInt("Dark") == 1)
            {
                RenderSettings.fog = true;
                RenderSettings.fogEndDistance = 13.5f;
            }
            else
            {
                RenderSettings.fog = false;
            }
        }

        if (PlayerPrefs.GetInt("Textures") != 1)
        {
            if (PlayerPrefs.GetInt("Chase") == 0)
            {
                HuntSource.clip = HuntDefault;
            }
            else if (PlayerPrefs.GetInt("Chase") == 1)
            {
                HuntSource.clip = HuntClassic;
                HuntSource.pitch = 1.1f;
            }
            else if (PlayerPrefs.GetInt("Chase") == 2)
            {
                HuntSource.clip = HuntG2;
            }
            else if (PlayerPrefs.GetInt("Chase") == 3)
            {
                HuntSource.clip = HuntG3;
            }

            if (PlayerPrefs.GetInt("Diff") == 3 || PlayerPrefs.GetInt("Diff") == 4 || PlayerPrefs.GetInt("Diff") == 5 || PlayerPrefs.GetInt("Dark") == 1)
            {
                RenderSettings.skybox = null;
            }
            else
            {
                RenderSettings.skybox = Normal;
            }
        }
        else
        {
            IGSource.clip = BGNM;
            PepperEffect.startColor = new Color(1f, 0f, 0f, 1f);
            PepperEffectGranny.startColor = new Color(1f, 0f, 0f, 1f);

            if (PlayerPrefs.GetInt("Chase") == 0 || PlayerPrefs.GetInt("Chase") == 1)
            {
                HuntSource.clip = HuntDefaultNM;
            }
            else if (PlayerPrefs.GetInt("Chase") == 2)
            {
                HuntSource.clip = HuntG2NM;
            }
            else if (PlayerPrefs.GetInt("Chase") == 3)
            {
                HuntSource.clip = HuntG3NM;
            }

            SeeEnemy.clip = SeeNM;
            OutSource.clip = OutNM;
            OutSource.gameObject.SetActive(false);

            if (PlayerPrefs.GetInt("Diff") != 3 && PlayerPrefs.GetInt("Diff") != 4 && PlayerPrefs.GetInt("Diff") != 5 && PlayerPrefs.GetInt("Dark") != 1)
            {
                RenderSettings.skybox = NM;
            }
            else
            {
                RenderSettings.skybox = null;
            }

            NMStuff.SetActive(true);
            OldWater.SetActive(false);
        }

        PlayerPrefs.GetInt("FlashL");

        if (PlayerPrefs.GetInt("LightsHouse") == 1)
        {
            LightBulbs.SetActive(true);
        }
    }

    public IEnumerator StartDays()
    {
        yield return new WaitForSeconds(2f);
        Cursor.visible = false;

        if (CurrentDay == 0f)
        {
            CurrentDay = 1f;
        }

        if (CurrentDay == 1f)
        {
            yield return new WaitForSeconds(3f);
            AudioHold.PlayOneShot(DayTextPopup);
            Text_Day1.gameObject.SetActive(true);
            BeganDay = true;
            yield return new WaitForSeconds(2f);
            NMStuff2.SetActive(false);
            BeganDay = false;
            BedNoise.SetActive(true);
            IGSource.gameObject.SetActive(true);
            PlayerBedAnim.GetComponent<Animation>().CrossFade("PlayerInBed");
            BlackScreen.CrossFadeAlpha(0f, 2.5f, false);
            yield return new WaitForSeconds(10.5f);
            OutSource.gameObject.SetActive(true);
            Text_Day1.gameObject.SetActive(false);
            PlayerBedAnim.transform.parent.gameObject.SetActive(false);
            BedNoise.SetActive(false);
            Player.SetActive(true);
            UIElements.SetActive(true);
            PauseManager.SetActive(true);
            DisableCaught();

            if (PlayerPrefs.GetInt("Diff") == 3 || PlayerPrefs.GetInt("Diff") == 4 || PlayerPrefs.GetInt("Diff") == 5)
            {
                PlayerPrefs.SetInt("Granny", 1);
                EC.SpawnGranny();
            }
            else if (PlayerPrefs.GetInt("Granny") == 1)
            {
                EC.SpawnGranny();
                PlayerPrefs.SetInt("Granny", 1);
                if (PlayerPrefs.GetInt("GrannyWP") == 1)
                {
                    EC.Granny.GetComponent<AI_Granny>().Crossbow.SetActive(true);
                }
                if (PlayerPrefs.GetInt("GrannyWP") == 2)
                {
                    EC.Granny.GetComponent<AI_Granny>().Spray.SetActive(true);
                }
            }
            else if (PlayerPrefs.GetInt("Grandpa") == 2)
            {
                EC.ShotgunGrandpa.SetActive(true);
                EC.SpawnGrandpa();
            }

            if (PlayerPrefs.GetInt("Grandpa") == 1)
            {
                EC.SpawnGrandpa();
            }
            else if (PlayerPrefs.GetInt("Grandpa") == 2)
            {
                EC.ShotgunGrandpa.SetActive(true);
                EC.SpawnGrandpa();
            }

            Time.timeScale = 1f;
            EC.SlendrinaSpawn();
        }
        else if (CurrentDay == 2f)
        {
            ObstacleSauna.carving = false;
            BCam1.SetActive(false);
            BCam2.SetActive(false);
            BCam3.SetActive(false);
            UIElements.SetActive(false);
            EC.SpawnCheck.Floor2 = true;
            EC.SpawnCheck.Floor1 = false;
            EC.SpawnCheck.CellarFloor = false;
            EC.SpawnCheck.OldHouseFloor = false;
            EC.GrannyKilled = false;
            EC.SDeath.GrannyPresence = false;
            EC.SDeath.GrandpaPresence = false;
            KillRagdolls();
            EC.GrannyGoneText.gameObject.SetActive(false);
            EC.GrandpaGoneText.gameObject.SetActive(false);
            DoorsClose();
            Furni.CleanUp();
            NoiseObjectsKilled();
            RemoveRay.Trapped = false;
            CamFOVReset();
            ScreenEffects.Hurt = false;
            ScreenEffects.Blood = 0f;
            EC.EnemyRearrange();
            Exit_SC.StopNewDay();
            BGManager.InHouse = true;
            BGManager.InOutside = false;
            BGManager.InAttic = false;
            BGManager.InCellar = false;
            BGManager.HouseMusic.gameObject.SetActive(true);
            GroundC.transform.localPosition = new Vector3(0f, -0.424f, 0f);
            ShakeCam.transform.localPosition = new Vector3(0f, 1.794f, 0f);
            Player.transform.position = PositionPlayerBack.position;
            Player.transform.eulerAngles = PositionPlayerBack.eulerAngles;
            Player.GetComponent<CharacterController>().center = new Vector3(0f, 0.63f, 0f);
            Player.GetComponent<CharacterController>().height = 2.45f;
            Player.GetComponent<CrouchHolder>().IsCrouched = false;
            Player.GetComponent<CrouchHolder>().isCrouching = false;
            Player.GetComponent<CrouchHolder>().Starter = true;
            Player.GetComponent<CrouchHolder>().Disabled = false;
            Player.GetComponent<MobileFPS>().InWeb = false;
            Player.GetComponent<MobileFPS>().InElev = false;
            Player.GetComponent<MobileFPS>().ResetRotation();
            Player.GetComponent<MobileFPS>().isAllowedToMove = true;
            Player.GetComponent<MobileFPS>().IsCrouched = false;
            Player.GetComponent<MobileFPS>().AbleToMove = true;
            Player.GetComponent<MobileFPS>().CamK = true;
            ScreenEffects.BloodScreenHit.gameObject.SetActive(false);
            PlayerBedAnim.transform.parent.gameObject.SetActive(true);
            yield return new WaitForSeconds(3f);
            AudioHold.PlayOneShot(DayTextPopup);
            Text_Day2.gameObject.SetActive(true);
            BeganDay = true;
            yield return new WaitForSeconds(2f);
            BeganDay = false;
            BedNoise.SetActive(true);
            IGSource.gameObject.SetActive(true);
            PlayerBedAnim.GetComponent<Animation>().CrossFade("PlayerInBed2");
            BlackScreen.CrossFadeAlpha(0f, 2.5f, false);
            yield return new WaitForSeconds(10.5f);
            OutSource.gameObject.SetActive(true);
            Text_Day2.gameObject.SetActive(false);
            PlayerBedAnim.transform.parent.gameObject.SetActive(false);
            BedNoise.SetActive(false);
            Player.SetActive(true);
            UIElements.SetActive(true);
            PauseManager.SetActive(true);
            Texts.SetActive(true);
            RayPick.T_NeedShit.SetActive(true);
            RayPick.T_NeedShit.GetComponent<TextManager>().Add();
            RayPick.T_NeedShit.GetComponent<TMP_Text>().text = "I have to leave this house";
            DisableCaught();

            if (PlayerPrefs.GetInt("Granny") == 1)
            {
                EC.SpawnGranny();
                if (PlayerPrefs.GetInt("GrannyWP") == 1)
                {
                    EC.Granny.GetComponent<AI_Granny>().Crossbow.SetActive(true);
                }
                if (PlayerPrefs.GetInt("GrannyWP") == 2)
                {
                    EC.Granny.GetComponent<AI_Granny>().Spray.SetActive(true);
                }
            }

            if (PlayerPrefs.GetInt("Grandpa") == 1)
            {
                EC.SpawnGrandpa();
            }
            else if (PlayerPrefs.GetInt("Grandpa") == 2)
            {
                EC.ShotgunGrandpa.SetActive(true);
                EC.SpawnGrandpa();
            }

            Time.timeScale = 1f;
            EC.SlendrinaSpawn();
        }
        else if (CurrentDay == 3f)
        {
            ObstacleSauna.carving = false;
            BCam1.SetActive(false);
            BCam2.SetActive(false);
            BCam3.SetActive(false);
            UIElements.SetActive(false);
            EC.SpawnCheck.Floor2 = true;
            EC.SpawnCheck.Floor1 = false;
            EC.SpawnCheck.CellarFloor = false;
            EC.SpawnCheck.OldHouseFloor = false;
            EC.GrannyKilled = false;
            EC.SDeath.GrannyPresence = false;
            EC.SDeath.GrandpaPresence = false;
            KillRagdolls();
            EC.GrannyGoneText.gameObject.SetActive(false);
            EC.GrandpaGoneText.gameObject.SetActive(false);
            DoorsClose();
            Furni.CleanUp();
            NoiseObjectsKilled();
            RemoveRay.Trapped = false;
            CamFOVReset();
            ScreenEffects.Hurt = false;
            ScreenEffects.Blood = 0f;
            EC.EnemyRearrange();
            Exit_SC.StopNewDay();
            BGManager.InHouse = true;
            BGManager.InOutside = false;
            BGManager.InAttic = false;
            BGManager.InCellar = false;
            BGManager.HouseMusic.gameObject.SetActive(true);
            GroundC.transform.localPosition = new Vector3(0f, -0.424f, 0f);
            ShakeCam.transform.localPosition = new Vector3(0f, 1.794f, 0f);
            Player.transform.position = PositionPlayerBack.position;
            Player.transform.eulerAngles = PositionPlayerBack.eulerAngles;
            Player.GetComponent<CharacterController>().center = new Vector3(0f, 0.63f, 0f);
            Player.GetComponent<CharacterController>().height = 2.45f;
            Player.GetComponent<CrouchHolder>().IsCrouched = false;
            Player.GetComponent<CrouchHolder>().Disabled = false;
            Player.GetComponent<CrouchHolder>().isCrouching = false;
            Player.GetComponent<CrouchHolder>().Starter = true;
            Player.GetComponent<MobileFPS>().InWeb = false;
            Player.GetComponent<MobileFPS>().InElev = false;
            Player.GetComponent<MobileFPS>().ResetRotation();
            Player.GetComponent<MobileFPS>().isAllowedToMove = true;
            Player.GetComponent<MobileFPS>().IsCrouched = false;
            Player.GetComponent<MobileFPS>().AbleToMove = true;
            Player.GetComponent<MobileFPS>().CamK = true;
            ScreenEffects.BloodScreenHit.gameObject.SetActive(false);
            PlayerBedAnim.transform.parent.gameObject.SetActive(true);
            yield return new WaitForSeconds(3f);
            AudioHold.PlayOneShot(DayTextPopup);
            Text_Day3.gameObject.SetActive(true);
            BeganDay = true;
            yield return new WaitForSeconds(2f);
            BeganDay = false;
            BedNoise.SetActive(true);
            IGSource.gameObject.SetActive(true);
            PlayerBedAnim.GetComponent<Animation>().CrossFade("PlayerInBed2");
            BlackScreen.CrossFadeAlpha(0f, 2.5f, false);
            yield return new WaitForSeconds(10.5f);
            OutSource.gameObject.SetActive(true);
            Text_Day3.gameObject.SetActive(false);
            PlayerBedAnim.transform.parent.gameObject.SetActive(false);
            BedNoise.SetActive(false);
            Player.SetActive(true);
            UIElements.SetActive(true);
            PauseManager.SetActive(true);
            Texts.SetActive(true);
            DisableCaught();

            if (PlayerPrefs.GetInt("Granny") == 1)
            {
                EC.SpawnGranny();
                if (PlayerPrefs.GetInt("GrannyWP") == 1)
                {
                    EC.Granny.GetComponent<AI_Granny>().Crossbow.SetActive(true);
                }
                if (PlayerPrefs.GetInt("GrannyWP") == 2)
                {
                    EC.Granny.GetComponent<AI_Granny>().Spray.SetActive(true);
                }
            }

            if (PlayerPrefs.GetInt("Grandpa") == 1)
            {
                EC.SpawnGrandpa();
            }
            else if (PlayerPrefs.GetInt("Grandpa") == 2)
            {
                EC.ShotgunGrandpa.SetActive(true);
                EC.SpawnGrandpa();
            }

            Time.timeScale = 1f;
            EC.SlendrinaSpawn();
        }
        else if (CurrentDay == 4f)
        {
            BedBlood.SetActive(true);
            Day4Blood.SetActive(true);
            ObstacleSauna.carving = false;
            BCam1.SetActive(false);
            BCam2.SetActive(false);
            BCam3.SetActive(false);
            UIElements.SetActive(false);
            EC.SpawnCheck.Floor2 = true;
            EC.SpawnCheck.Floor1 = false;
            EC.SpawnCheck.CellarFloor = false;
            EC.SpawnCheck.OldHouseFloor = false;
            EC.GrannyKilled = false;
            EC.SDeath.GrannyPresence = false;
            EC.SDeath.GrandpaPresence = false;
            KillRagdolls();
            EC.GrannyGoneText.gameObject.SetActive(false);
            EC.GrandpaGoneText.gameObject.SetActive(false);
            DoorsClose();
            Furni.CleanUp();
            NoiseObjectsKilled();
            RemoveRay.Trapped = false;
            CamFOVReset();
            ScreenEffects.Hurt = false;
            ScreenEffects.Blood = 0f;
            EC.EnemyRearrange();
            Exit_SC.StopNewDay();
            BGManager.InHouse = true;
            BGManager.InOutside = false;
            BGManager.InAttic = false;
            BGManager.InCellar = false;
            BGManager.HouseMusic.gameObject.SetActive(true);
            GroundC.transform.localPosition = new Vector3(0f, -0.424f, 0f);
            ShakeCam.transform.localPosition = new Vector3(0f, 1.794f, 0f);
            Player.transform.position = PositionPlayerBack.position;
            Player.transform.eulerAngles = PositionPlayerBack.eulerAngles;
            Player.GetComponent<CharacterController>().center = new Vector3(0f, 0.63f, 0f);
            Player.GetComponent<CharacterController>().height = 2.45f;
            Player.GetComponent<CrouchHolder>().IsCrouched = false;
            Player.GetComponent<CrouchHolder>().Disabled = false;
            Player.GetComponent<CrouchHolder>().isCrouching = false;
            Player.GetComponent<CrouchHolder>().Starter = true;
            Player.GetComponent<MobileFPS>().InWeb = false;
            Player.GetComponent<MobileFPS>().InElev = false;
            Player.GetComponent<MobileFPS>().ResetRotation();
            Player.GetComponent<MobileFPS>().isAllowedToMove = true;
            Player.GetComponent<MobileFPS>().IsCrouched = false;
            Player.GetComponent<MobileFPS>().AbleToMove = true;
            Player.GetComponent<MobileFPS>().CamK = true;
            ScreenEffects.BloodScreenHit.gameObject.SetActive(false);
            PlayerBedAnim.transform.parent.gameObject.SetActive(true);
            yield return new WaitForSeconds(3f);
            AudioHold.PlayOneShot(DayTextPopup);
            Text_Day4.gameObject.SetActive(true);
            BeganDay = true;
            yield return new WaitForSeconds(2f);
            BeganDay = false;
            BedNoise.SetActive(true);
            IGSource.gameObject.SetActive(true);
            PlayerBedAnim.GetComponent<Animation>().CrossFade("PlayerInBed3");
            BlackScreen.CrossFadeAlpha(0f, 2.5f, false);
            yield return new WaitForSeconds(10.5f);
            OutSource.gameObject.SetActive(true);
            Text_Day4.gameObject.SetActive(false);
            PlayerBedAnim.transform.parent.gameObject.SetActive(false);
            BedNoise.SetActive(false);
            Player.SetActive(true);
            UIElements.SetActive(true);
            PauseManager.SetActive(true);
            Texts.SetActive(true);
            DisableCaught();

            if (PlayerPrefs.GetInt("Granny") == 1)
            {
                EC.SpawnGranny();
                if (PlayerPrefs.GetInt("GrannyWP") == 1)
                {
                    EC.Granny.GetComponent<AI_Granny>().Crossbow.SetActive(true);
                }
                if (PlayerPrefs.GetInt("GrannyWP") == 2)
                {
                    EC.Granny.GetComponent<AI_Granny>().Spray.SetActive(true);
                }
            }

            if (PlayerPrefs.GetInt("Grandpa") == 1)
            {
                EC.SpawnGrandpa();
            }
            else if (PlayerPrefs.GetInt("Grandpa") == 2)
            {
                EC.ShotgunGrandpa.SetActive(true);
                EC.SpawnGrandpa();
            }

            Time.timeScale = 1f;
            EC.SlendrinaSpawn();
        }
        else if (CurrentDay == 5f)
        {
            Day4Blood.SetActive(true);
            ObstacleSauna.carving = false;
            BCam1.SetActive(false);
            BCam2.SetActive(false);
            BCam3.SetActive(false);
            UIElements.SetActive(false);
            EC.SpawnCheck.Floor2 = true;
            EC.SpawnCheck.Floor1 = false;
            EC.SpawnCheck.CellarFloor = false;
            EC.SpawnCheck.OldHouseFloor = false;
            EC.GrannyKilled = false;
            EC.SDeath.GrannyPresence = false;
            EC.SDeath.GrandpaPresence = false;
            KillRagdolls();
            EC.GrannyGoneText.gameObject.SetActive(false);
            EC.GrandpaGoneText.gameObject.SetActive(false);
            DoorsClose();
            Furni.CleanUp();
            NoiseObjectsKilled();
            RemoveRay.Trapped = false;
            CamFOVReset();
            ScreenEffects.Hurt = false;
            ScreenEffects.Blood = 0f;
            EC.EnemyRearrange();
            Exit_SC.StopNewDay();
            BGManager.InHouse = true;
            BGManager.InOutside = false;
            BGManager.InAttic = false;
            BGManager.InCellar = false;
            BGManager.HouseMusic.gameObject.SetActive(true);
            GroundC.transform.localPosition = new Vector3(0f, -0.424f, 0f);
            ShakeCam.transform.localPosition = new Vector3(0f, 1.794f, 0f);
            Player.transform.position = PositionPlayerBack.position;
            Player.transform.eulerAngles = PositionPlayerBack.eulerAngles;
            Player.GetComponent<CharacterController>().center = new Vector3(0f, 0.63f, 0f);
            Player.GetComponent<CharacterController>().height = 2.45f;
            Player.GetComponent<CrouchHolder>().IsCrouched = false;
            Player.GetComponent<CrouchHolder>().Disabled = false;
            Player.GetComponent<CrouchHolder>().isCrouching = false;
            Player.GetComponent<CrouchHolder>().Starter = true;
            Player.GetComponent<MobileFPS>().InWeb = false;
            Player.GetComponent<MobileFPS>().InElev = false;
            Player.GetComponent<MobileFPS>().ResetRotation();
            Player.GetComponent<MobileFPS>().isAllowedToMove = true;
            Player.GetComponent<MobileFPS>().IsCrouched = false;
            Player.GetComponent<MobileFPS>().AbleToMove = true;
            Player.GetComponent<MobileFPS>().CamK = true;
            ScreenEffects.BloodScreenHit.gameObject.SetActive(false);
            PlayerBedAnim.transform.parent.gameObject.SetActive(true);
            yield return new WaitForSeconds(3f);
            AudioHold.PlayOneShot(DayTextPopup);

            if (ExtraDay)
            {
                Text_Day5.gameObject.SetActive(true);
            }
            else
            {
                Text_Day5Final.gameObject.SetActive(true);
            }

            BeganDay = true;
            yield return new WaitForSeconds(2f);
            BeganDay = false;
            BedNoise.SetActive(true);
            IGSource.gameObject.SetActive(true);
            PlayerBedAnim.GetComponent<Animation>().CrossFade("PlayerInBed3");
            BlackScreen.CrossFadeAlpha(0f, 2.5f, false);
            yield return new WaitForSeconds(10.5f);
            OutSource.gameObject.SetActive(true);
            Text_Day5.gameObject.SetActive(false);
            Text_Day5Final.gameObject.SetActive(false);
            PlayerBedAnim.transform.parent.gameObject.SetActive(false);
            BedNoise.SetActive(false);
            Player.SetActive(true);
            UIElements.SetActive(true);
            PauseManager.SetActive(true);
            Texts.SetActive(true);
            DisableCaught();

            if (PlayerPrefs.GetInt("Granny") == 1)
            {
                EC.SpawnGranny();
                if (PlayerPrefs.GetInt("GrannyWP") == 1)
                {
                    EC.Granny.GetComponent<AI_Granny>().Crossbow.SetActive(true);
                }
                if (PlayerPrefs.GetInt("GrannyWP") == 2)
                {
                    EC.Granny.GetComponent<AI_Granny>().Spray.SetActive(true);
                }
            }

            if (PlayerPrefs.GetInt("Grandpa") == 1)
            {
                EC.SpawnGrandpa();
            }
            else if (PlayerPrefs.GetInt("Grandpa") == 2)
            {
                EC.ShotgunGrandpa.SetActive(true);
                EC.SpawnGrandpa();
            }

            Time.timeScale = 1f;
            EC.SlendrinaSpawn();
        }
        else if (CurrentDay == 6f)
        {
            Day4Blood.SetActive(true);
            ObstacleSauna.carving = false;
            BCam1.SetActive(false);
            BCam2.SetActive(false);
            BCam3.SetActive(false);
            UIElements.SetActive(false);
            EC.SpawnCheck.Floor2 = true;
            EC.SpawnCheck.Floor1 = false;
            EC.SpawnCheck.CellarFloor = false;
            EC.SpawnCheck.OldHouseFloor = false;
            EC.GrannyKilled = false;
            EC.SDeath.GrannyPresence = false;
            EC.SDeath.GrandpaPresence = false;
            KillRagdolls();
            EC.GrannyGoneText.gameObject.SetActive(false);
            EC.GrandpaGoneText.gameObject.SetActive(false);
            DoorsClose();
            Furni.CleanUp();
            NoiseObjectsKilled();
            RemoveRay.Trapped = false;
            CamFOVReset();
            ScreenEffects.Hurt = false;
            ScreenEffects.Blood = 0f;
            EC.EnemyRearrange();
            Exit_SC.StopNewDay();
            BGManager.InHouse = true;
            BGManager.InOutside = false;
            BGManager.InAttic = false;
            BGManager.InCellar = false;
            BGManager.HouseMusic.gameObject.SetActive(true);
            GroundC.transform.localPosition = new Vector3(0f, -0.424f, 0f);
            ShakeCam.transform.localPosition = new Vector3(0f, 1.794f, 0f);
            Player.transform.position = PositionPlayerBack.position;
            Player.transform.eulerAngles = PositionPlayerBack.eulerAngles;
            Player.GetComponent<CharacterController>().center = new Vector3(0f, 0.63f, 0f);
            Player.GetComponent<CharacterController>().height = 2.45f;
            Player.GetComponent<CrouchHolder>().IsCrouched = false;
            Player.GetComponent<CrouchHolder>().Disabled = false;
            Player.GetComponent<CrouchHolder>().isCrouching = false;
            Player.GetComponent<CrouchHolder>().Starter = true;
            Player.GetComponent<MobileFPS>().InWeb = false;
            Player.GetComponent<MobileFPS>().InElev = false;
            Player.GetComponent<MobileFPS>().ResetRotation();
            Player.GetComponent<MobileFPS>().isAllowedToMove = true;
            Player.GetComponent<MobileFPS>().IsCrouched = false;
            Player.GetComponent<MobileFPS>().AbleToMove = true;
            Player.GetComponent<MobileFPS>().CamK = true;
            ScreenEffects.BloodScreenHit.gameObject.SetActive(false);
            PlayerBedAnim.transform.parent.gameObject.SetActive(true);
            yield return new WaitForSeconds(3f);
            AudioHold.PlayOneShot(DayTextPopup);
            Text_Day6.gameObject.SetActive(true);
            BeganDay = true;
            yield return new WaitForSeconds(2f);
            BeganDay = false;
            BedNoise.SetActive(true);
            IGSource.gameObject.SetActive(true);
            PlayerBedAnim.GetComponent<Animation>().CrossFade("PlayerInBed");
            BlackScreen.CrossFadeAlpha(0f, 2.5f, false);
            yield return new WaitForSeconds(10.5f);
            OutSource.gameObject.SetActive(true);
            Text_Day6.gameObject.SetActive(false);
            PlayerBedAnim.transform.parent.gameObject.SetActive(false);
            BedNoise.SetActive(false);
            Player.SetActive(true);
            UIElements.SetActive(true);
            PauseManager.SetActive(true);
            Texts.SetActive(true);
            DisableCaught();

            if (PlayerPrefs.GetInt("Granny") == 1)
            {
                EC.SpawnGranny();
                if (PlayerPrefs.GetInt("GrannyWP") == 1)
                {
                    EC.Granny.GetComponent<AI_Granny>().Crossbow.SetActive(true);
                }
                if (PlayerPrefs.GetInt("GrannyWP") == 2)
                {
                    EC.Granny.GetComponent<AI_Granny>().Spray.SetActive(true);
                }
            }

            if (PlayerPrefs.GetInt("Grandpa") == 1)
            {
                EC.SpawnGrandpa();
            }
            else if (PlayerPrefs.GetInt("Grandpa") == 2)
            {
                EC.ShotgunGrandpa.SetActive(true);
                EC.SpawnGrandpa();
            }

            Time.timeScale = 1f;
            EC.SlendrinaSpawn();
        }
    }

    public void StartNew()
    {
        if (ExtraDay ? CurrentDay == 6f : CurrentDay == 5f)
        {
            GOvers.GameOverCall();
        }
        else
        {
            CurrentDay += 1f;
            StartCoroutine(StartDays());
        }

        Player.GetComponent<FallingHolder>().FallDurationHold = 1f;
        Player.GetComponent<FallingHolder>().DeathFall = false;

        if (EC.PutDownMom)
        {
            if (EC.MomCrawl.activeSelf)
            {
                EC.CrawlFaster();
            }
            else
            {
                EC.CrawlFaster();
            }
        }
    }

    private void Update()
    {
        float delta = Time.deltaTime * 2f;
        if (BeganDay)
        {
            if (ValueFade < 1f)
                ValueFade = Mathf.Min(1f, ValueFade + delta);
        }
        else
        {
            if (ValueFade > 0f)
                ValueFade = Mathf.Max(0f, ValueFade - delta);
        }

        if (ValueFade != _lastValueFade)
        {
            _lastValueFade = ValueFade;
            Color c = new Color(1f, 1f, 1f, ValueFade);
            Text_Day1.color = c;
            Text_Day2.color = c;
            Text_Day3.color = c;
            Text_Day4.color = c;
            Text_Day5.color = c;
            Text_Day5Final.color = c;
            Text_Day6.color = c;
        }

        if (_bedParent != null && _bedParent.activeSelf && !Paused.IsPaused && Input.GetKeyDown(KeyCode.B))
        {
            Time.timeScale = 15f;
        }

        if (NormalLock != null && !NormalLock.activeSelf && CodeMain.activeSelf)
        {
            CodeMain.SetActive(false);
        }

        if (HardLock != null && !HardLock.activeSelf && BatteryMain.activeSelf)
        {
            BatteryMain.SetActive(false);
        }
    }
}