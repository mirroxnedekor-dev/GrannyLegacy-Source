// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerStatus : MonoBehaviour
{
    public GameObject Player;
    public PickRay PickRay;
    public Days Days;
    public GameObject TimerUI;
    public float TimerCurrentRun;
    public TMP_Text TimerText;
    public GameObject BedAwakenBody;
    public GameObject UIMain;
    public GameObject TextUI;
    public Image BlackScreen;
    public GameObject RagdollPlayer;
    public Transform SpawnRagdollPos;
    public Transform SpawnRagdollPos2;
    public GameObject BloodSpatterHit;
    public bool CanBloodSpatter;
    public ScreenEffects ScreenEffects;
    public FlashLightManager FLM;
    public bool IsJumpscared;
    public bool Killed;
    public AudioClip SoundHurt;
    public bool LookAtSpider;
    public bool LookAtGranny;
    public bool LookAtGrandpa;
    public float LookSpeed = 15f;
    public GameObject PauseSet;
    public GameObject GrannyPLook;
    public GameObject GrandpaPLook;
    public GameObject SpiderPLook;
    public GameObject Camera;
    public GameObject CameraPivot;
    public Vector3 FinalLookDirection;
    public GameObject MomPlayer;
    public float MaxFOV = 50f;
    public float SpeedFOVFade = 4f;
    public Camera PlayerCam;
    public bool HidingFromMom;
    public bool HidingUnderThings;
    public bool HidingInClosets;
    public bool HidingFromHouseEnemy;
    public GameObject TeddyHand;
    public bool HasTeddy;
    public bool InCoffinBackyard;
    public bool InCoffinAttic;
    public bool InBed1;
    public bool InBed2;
    public bool InBed3;
    public bool InCar;
    public CoffinHide CoffinHide1;
    public CoffinHide CoffinHide2;
    public CarHide CarHide;
    public BedHide BedHide1;
    public BedHide BedHide2;
    public BedHide BedHide3;
    public Transform BedCam1;
    public Transform BedCam2;
    public Transform BedCam3;
    public GameObject Granny;
    public GameObject Grandpa;
    public TeddyHunt TH;
    public EnemyController EC;
    public GameObject E1;
    public GameObject E2;
    public Escapes Escapedo;
    public ClosetUnhid CUnh1;
    public ClosetUnhid CUnh2;
    public ClosetUnhid CUnh3;
    public ClosetUnhid CUnh4;
    public bool TimerStopped;
    public HideVision HV;
    public Animation ShakeAnim;
    public Eyes_Granny EyesGranny;
    public Eyes_Grandpa EyesGrandpa;
    public PlayerVsEnemyCollisionTrigger PVE;
    private bool _showGameTimer;
    private bool _timerColorSetRed;

    private void Awake()
    {
        _showGameTimer = PlayerPrefs.GetInt("GameTimer", 0) == 1;
        if (TimerUI != null) TimerUI.SetActive(_showGameTimer);
    }

    public void DamageFeet()
    {
        AudioSource.PlayClipAtPoint(SoundHurt, Player.transform.position);
        ScreenEffects.BloodScreenHit.gameObject.SetActive(true);
    }

    public void DamageSpider()
    {
        ScreenEffects.BloodBitenScreen.gameObject.SetActive(true);
    }

    private IEnumerator DeathCount()
    {
        yield return new WaitForSeconds(3.5f);
        BlackScreen.CrossFadeAlpha(1f, 1f, false);
        yield return new WaitForSeconds(1.5f);

        BedHide1.NearBed = false;
        BedHide2.NearBed = false;
        BedHide3.NearBed = false;
        InBed1 = false;
        InBed2 = false;
        InBed3 = false;
        InCar = false;
        InCoffinBackyard = false;
        InCoffinAttic = false;

        CarHide.NearCar = false;
        CoffinHide1.NearCoffin = false;
        CoffinHide2.NearCoffin = false;

        LookAtGranny = false;
        LookAtGrandpa = false;
        LookAtSpider = false;

        HidingFromMom = false;
        HidingUnderThings = false;
        HidingInClosets = false;
        HidingFromHouseEnemy = false;
        IsJumpscared = false;

        Days.StartNew();
        Killed = false;
        ScreenEffects.NormalSee = false;
        ScreenEffects.BloodBitenScreen.gameObject.SetActive(false);

        CUnh1.Hid = false;
        CUnh2.Hid = false;
        CUnh3.Hid = false;
        CUnh4.Hid = false;
        HV.HidingOnTop = false;
        EyesGranny.PlayerSpotted = false;
        EyesGrandpa.PlayerSpotted = false;
        ScreenEffects.Blinded = false;
        PVE.TurnBackOn();
    }

    private IEnumerator DeathCountBed(float Timer)
    {
        IsJumpscared = true;
        yield return new WaitForSeconds(Timer);
        BlackScreen.CrossFadeAlpha(1f, 1f, false);
        yield return new WaitForSeconds(2f);
        Player.SetActive(true);
        PickRay.DeathAction();
        yield return new WaitForSeconds(0.01f);
        Player.SetActive(false);
        yield return new WaitForSeconds(2f);

        BedHide1.DisableDeath();
        BedHide2.DisableDeath();
        BedHide3.DisableDeath();
        BedHide1.InBed = false;
        BedHide2.InBed = false;
        BedHide3.InBed = false;
        BedHide1.NearBed = false;
        BedHide2.NearBed = false;
        BedHide3.NearBed = false;
        CarHide.NearCar = false;
        InBed1 = false;
        InBed2 = false;
        InBed3 = false;
        InCar = false;
        InCoffinBackyard = false;
        InCoffinAttic = false;

        CoffinHide1.NearCoffin = false;
        CoffinHide2.NearCoffin = false;
        LookAtGranny = false;
        LookAtGrandpa = false;
        LookAtSpider = false;

        HidingFromMom = false;
        HidingUnderThings = false;
        HidingInClosets = false;
        HidingFromHouseEnemy = false;
        IsJumpscared = false;

        Days.StartNew();
        Killed = false;
        ScreenEffects.NormalSee = false;
        ScreenEffects.BloodBitenScreen.gameObject.SetActive(false);

        CUnh1.Hid = false;
        CUnh2.Hid = false;
        CUnh3.Hid = false;
        CUnh4.Hid = false;
        HV.HidingOnTop = false;
        EyesGranny.PlayerSpotted = false;
        EyesGrandpa.PlayerSpotted = false;

        if (PlayerPrefs.GetInt("FlashLightIsOn") == 1)
        {
            FLM.DisableFlashlightStatus();
        }

        ScreenEffects.Blinded = false;
    }

    public void GrandpaCaughtYou()
    {
        if (!Killed)
        {
            PlayerGettingStopped();
            EC.GrandpaBed.SetActive(false);
            EC.GrannyKilled = false;
            EC.GrandpaKilled = false;
            LookAtGrandpa = true;
            IsJumpscared = true;
        }
    }

    public void GrandpaCaughtYouBed()
    {
        if (!Killed)
        {
            StartCoroutine(DeathCountBed(2.1f));
            EC.GrandpaBed.SetActive(false);
            EC.GrannyKilled = false;
            EC.GrandpaKilled = false;
            LookAtGrandpa = true;
            IsJumpscared = true;
        }
    }

    public void GrannyCaughtYou()
    {
        if (!Killed)
        {
            EC.GrannyKilled = false;
            EC.GrandpaBed.SetActive(false);
            EC.GrandpaKilled = false;
            PlayerGettingStopped();
            LookAtGranny = true;
            IsJumpscared = true;
        }
    }

    public void GrannyCaughtYouBed()
    {
        if (!Killed)
        {
            StartCoroutine(DeathCountBed(1.6f));
            EC.GrandpaBed.SetActive(false);
            EC.GrannyKilled = false;
            EC.GrandpaKilled = false;
            LookAtGranny = true;
            IsJumpscared = true;
        }
    }

    public void KnockDeath()
    {
        if (Killed)
        {
            return;
        }

        E1.SetActive(false);
        E2.SetActive(false);
        EC.GrannyKilled = false;
        EC.GrandpaKilled = false;
        Killed = true;
        PickRay.DeathAction();
        Player.SetActive(false);
        UIMain.SetActive(false);
        TextUI.SetActive(false);
        ScreenEffects.BloodScreenHit.gameObject.SetActive(true);

        Instantiate(RagdollPlayer, SpawnRagdollPos2.position, SpawnRagdollPos2.rotation);
        StartCoroutine(DeathCount());

        ScreenEffects.NormalSee = false;
        BedHide1.InBed = false;
        BedHide2.InBed = false;
        BedHide3.InBed = false;
        BedHide1.NearBed = false;
        BedHide2.NearBed = false;
        BedHide3.NearBed = false;

        InBed1 = false;
        InBed2 = false;
        InBed3 = false;
        InCar = false;
        InCoffinBackyard = false;
        InCoffinAttic = false;

        CarHide.NearCar = false;
        CoffinHide1.NearCoffin = false;
        CoffinHide2.NearCoffin = false;

        TH.AlwaysAngry1 = false;
        TH.AlwaysAngry2 = false;

        HidingFromMom = false;
        HidingUnderThings = false;
        HidingInClosets = false;
        HidingFromHouseEnemy = false;

        EC.GrandpaBed.SetActive(false);

        if (PlayerPrefs.GetInt("Granny") == 1)
        {
            Granny.GetComponent<AI_Granny>().StopAI();
        }

        if (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2)
        {
            Grandpa.GetComponent<AI_Grandpa>().StopAI();
        }

        Escapedo.DiedOnce = true;
        Days.FlashActiv.SetActive(false);

        if (PlayerPrefs.GetInt("FlashLightIsOn") == 1)
        {
            FLM.DisableFlashlightStatus();
        }

        if (CanBloodSpatter)
        {
            Instantiate(BloodSpatterHit, CameraPivot.transform.position, BloodSpatterHit.transform.rotation);
        }
    }

    public void MomDeath()
    {
        if (Killed)
        {
            return;
        }

        Killed = true;
        E1.SetActive(false);
        E2.SetActive(false);
        PickRay.DeathAction();
        Player.SetActive(false);
        UIMain.SetActive(false);
        TextUI.SetActive(false);
        MomPlayer.SetActive(true);
        TH.AlwaysAngry1 = false;
        TH.AlwaysAngry2 = false;
        EC.GrannyKilled = false;
        EC.GrandpaKilled = false;
        EC.GrandpaBed.SetActive(false);

        HidingFromMom = false;
        HidingUnderThings = false;
        HidingInClosets = false;
        HidingFromHouseEnemy = false;
        InBed1 = false;
        InBed2 = false;
        InBed3 = false;
        InCar = false;
        InCoffinBackyard = false;
        InCoffinAttic = false;

        StartCoroutine(MomDeathCount());

        if (PlayerPrefs.GetInt("Granny") == 1)
        {
            Granny.GetComponent<AI_Granny>().StopAI();
        }

        if (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2)
        {
            Grandpa.GetComponent<AI_Grandpa>().StopAI();
        }

        ScreenEffects.NormalSee = true;
        Escapedo.DiedOnce = true;
        Days.FlashActiv.SetActive(false);

        if (PlayerPrefs.GetInt("FlashLightIsOn") == 1)
        {
            FLM.DisableFlashlightStatus();
        }
    }

    private IEnumerator MomDeathCount()
    {
        yield return new WaitForSeconds(4.5f);
        BlackScreen.CrossFadeAlpha(1f, 1f, false);
        yield return new WaitForSeconds(4.5f);

        BedHide1.NearBed = false;
        BedHide2.NearBed = false;
        BedHide3.NearBed = false;
        CarHide.NearCar = false;
        CoffinHide1.NearCoffin = false;
        CoffinHide2.NearCoffin = false;
        IsJumpscared = false;

        Days.StartNew();
        Killed = false;
        ScreenEffects.NormalSee = false;
        ScreenEffects.BloodBitenScreen.gameObject.SetActive(false);
        HidingFromMom = false;
        HidingFromHouseEnemy = false;

        CUnh1.Hid = false;
        CUnh2.Hid = false;
        CUnh3.Hid = false;
        CUnh4.Hid = false;
        HV.HidingOnTop = false;
        EyesGranny.PlayerSpotted = false;
        EyesGrandpa.PlayerSpotted = false;
    }

    public void NormalDeath()
    {
        if (Killed)
        {
            return;
        }

        E1.SetActive(false);
        E2.SetActive(false);
        Killed = true;
        PickRay.DeathAction();
        Player.SetActive(false);
        UIMain.SetActive(false);
        TextUI.SetActive(false);
        ScreenEffects.BloodScreenHit.gameObject.SetActive(true);

        Instantiate(RagdollPlayer, SpawnRagdollPos.position, SpawnRagdollPos.transform.rotation);
        StartCoroutine(DeathCount());

        ScreenEffects.NormalSee = false;
        InBed1 = false;
        InBed2 = false;
        InBed3 = false;
        InCar = false;
        InCoffinBackyard = false;
        InCoffinAttic = false;

        BedHide1.InBed = false;
        BedHide2.InBed = false;
        BedHide3.InBed = false;
        BedHide1.NearBed = false;
        BedHide2.NearBed = false;
        BedHide3.NearBed = false;
        CarHide.NearCar = false;
        CoffinHide1.NearCoffin = false;
        CoffinHide2.NearCoffin = false;

        TH.AlwaysAngry1 = false;
        TH.AlwaysAngry2 = false;

        HidingFromMom = false;
        HidingUnderThings = false;
        HidingInClosets = false;
        HidingFromHouseEnemy = false;

        EC.GrannyKilled = false;
        EC.GrandpaKilled = false;
        EC.GrandpaBed.SetActive(false);

        if (PlayerPrefs.GetInt("Granny") == 1)
        {
            Granny.GetComponent<AI_Granny>().StopAI();
        }

        if (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2)
        {
            Grandpa.GetComponent<AI_Grandpa>().StopAI();
        }

        Escapedo.DiedOnce = true;
        Days.FlashActiv.SetActive(false);

        if (PlayerPrefs.GetInt("FlashLightIsOn") == 1)
        {
            FLM.DisableFlashlightStatus();
        }
    }

    public void PlayerGettingStopped()
    {
        IsJumpscared = true;
        Player.GetComponent<MobileFPS>().isAllowedToMove = false;
        Player.GetComponent<MobileFPS>().AbleToMove = false;

        CrouchHolder crouch = Player.GetComponent<CrouchHolder>();
        if (crouch.IsCrouched)
        {
            crouch.CrouchStopJumpscare();
        }
        if (crouch.isCrouching)
        {
            crouch.CrouchStopJumpscare();
        }

        crouch.Disabled = true;
    }

    public void SpawnRagdoll()
    {
        Vector3 forward = CameraPivot.transform.forward;
        if (forward.sqrMagnitude < 0.0001f)
        {
            forward = Player.transform.forward;
        }

        Quaternion rot = Quaternion.LookRotation(forward);
        Instantiate(RagdollPlayer, SpawnRagdollPos2.position, rot);
    }

    private void Update()
    {
        HasTeddy = TeddyHand.activeSelf;

        if (LookAtGrandpa)
        {
            if (PlayerCam.fieldOfView > MaxFOV)
                PlayerCam.fieldOfView -= SpeedFOVFade * Time.deltaTime;

            Vector3 targetDir = GrandpaPLook.transform.position - CameraPivot.transform.position;
            CameraPivot.transform.rotation = Quaternion.Slerp(CameraPivot.transform.rotation, Quaternion.LookRotation(targetDir), Time.deltaTime * 20f);
        }

        if (LookAtGranny)
        {
            if (PlayerCam.fieldOfView > MaxFOV)
                PlayerCam.fieldOfView -= SpeedFOVFade * Time.deltaTime;

            Vector3 targetDir = GrannyPLook.transform.position - CameraPivot.transform.position;
            CameraPivot.transform.rotation = Quaternion.Slerp(CameraPivot.transform.rotation, Quaternion.LookRotation(targetDir), Time.deltaTime * 20f);
            FinalLookDirection = targetDir.normalized;
        }

        if (LookAtSpider)
        {
            Vector3 targetDir = SpiderPLook.transform.position - CameraPivot.transform.position;
            CameraPivot.transform.rotation = Quaternion.Slerp(CameraPivot.transform.rotation, Quaternion.LookRotation(targetDir), Time.deltaTime * 15f);
        }

        if (!BedAwakenBody.activeSelf && !TimerStopped)
        {
            TimerCurrentRun += Time.deltaTime;
            if (_showGameTimer)
            {
                int minutes = (int)(TimerCurrentRun / 60f);
                int seconds = (int)(TimerCurrentRun % 60f);
                int milliseconds = (int)(TimerCurrentRun * 1000f % 1000f);
                TimerText.text = string.Format("{0:00}:{1:00}.{2:000}", minutes, seconds, milliseconds);
            }
        }
        else if (TimerStopped && !_timerColorSetRed)
        {
            _timerColorSetRed = true;
            TimerText.color = Color.red;
        }

        if (Input.GetKeyDown(KeyCode.L))
        {
            _showGameTimer = !_showGameTimer;
            PlayerPrefs.SetInt("GameTimer", _showGameTimer ? 1 : 0);
            if (TimerUI.activeSelf != _showGameTimer)
                TimerUI.SetActive(_showGameTimer);
        }
    }
}