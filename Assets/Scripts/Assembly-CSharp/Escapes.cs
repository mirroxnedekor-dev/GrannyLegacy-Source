// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using com.ootii.Actors.BoneControllers;

public class Escapes : MonoBehaviour
{
    public GameObject RobotParent;
    public Transform PosSpawn;
    public GameObject ChestDoor;
    public GameObject MobileFPS;
    public PickRay Ray;
    public Image Black;
    public GameObject SpaceT;
    public GameObject HandHold;
    public GameObject MasterK;
    public GameObject UIElem;
    public GameObject Texts;
    public BGManager BG;
    public GameObject GrannyS;
    public GameObject GrandpaS;
    public GameObject SpiderCellarMusic;
    public GameObject MomSpider;
    public Animation MomAnim;
    public BoneController BoneControllerMom;
    public Transform PlayerTarget;
    public GameObject GrannyInCave;
    public Transform MomNewPos;
    public Animation CellarCam;
    public GameObject TheEndT;
    public ScreenEffects ScreenEffects;
    public GameObject SoundAttic;
    public Animation RoboAnim;
    public EnemyController EC;
    public GameObject Granny;
    public GameObject Grandpa;
    public Transform PosGrannyEnd;
    public Transform PosGrandpaEnd;
    public Transform PosGrannyEndSC;
    public Transform PosGrannyEndCar;
    public Transform PosGrandpaEndCar;
    public Transform CarGrannyParentTransform;
    public Transform CarGrandpaParentTransform;
    public GameObject Cane;
    public GameObject Shotgun;
    public GameObject CamGranny;
    public GameObject CamNoGranny;
    public GameObject CamPlayerCar;
    public Paused PauseLogic;
    public GameObject GrandpaCarCutsceneRun;
    public bool DiedOnce;
    public bool UsedWPOnce;
    public bool SeenOnce;
    public GameObject BloodScreens;
    public Transform MomBodyRSpider;
    public GameObject UINew;
    public GameObject TimerUISwitch;
    public PlayerStatus PS;
    public HPA HPA;
    public GameObject TeddyRoboPipe;

    public void ElimBody()
    {
        BloodScreens.SetActive(false);

        GameObject grannyFreezeDoll = GameObject.Find("GrannyFreezeDoll(Clone)");
        if (grannyFreezeDoll != null)
        {
            Destroy(grannyFreezeDoll);
        }

        GameObject grandpaFreezeDoll = GameObject.Find("GrandpaFreezeDoll(Clone)");
        if (grandpaFreezeDoll != null)
        {
            Destroy(grandpaFreezeDoll);
        }

        GameObject shotgun = GameObject.Find("Shotgun(Clone)");
        if (shotgun != null)
        {
            Destroy(shotgun);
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
    }

    public void EscapeCar()
    {
        PauseLogic.enabled = false;
        GrannyS.SetActive(false);
        GrandpaS.SetActive(false);
        BG.ChaseNormal.gameObject.SetActive(false);
        BG.HouseMusic.gameObject.SetActive(false);
        BG.CellarMusic.gameObject.SetActive(false);
        MobileFPS.GetComponent<CrouchHolder>().enabled = false;
        MobileFPS.GetComponent<FallingHolder>().enabled = false;
        MobileFPS.GetComponent<MobileFPS>().AbleToMove = false;
        MobileFPS.GetComponent<MobileFPS>().isAllowedToMove = false;
        Ray.enabled = false;
        SpaceT.SetActive(false);
        HandHold.SetActive(false);
        MasterK.SetActive(false);
        UIElem.SetActive(false);
        Texts.SetActive(false);
        EscapeCoinsEarn();
        CamPlayerCar.SetActive(false);

        if (PlayerPrefs.GetInt("Granny") == 1)
        {
            GrannyS.SetActive(true);
            EC.GrannyKilled = false;
            Granny.SetActive(true);
            Granny.GetComponent<NavMeshAgent>().enabled = false;
            Granny.GetComponent<AI_Granny>().EnemyVision.enabled = false;
            Granny.GetComponent<AI_Granny>().BC.enabled = false;
            Granny.GetComponent<AI_Granny>().EyeLock.SetActive(false);
            Granny.GetComponent<AI_Granny>().Anim.CrossFade(Granny.GetComponent<AI_Granny>().WalkAnim.name);
            Granny.GetComponent<AI_Granny>().enabled = false;
            Granny.transform.position = PosGrannyEndCar.position;
            Granny.transform.rotation = PosGrannyEndCar.rotation;
            Granny.transform.parent = CarGrannyParentTransform;
        }

        if (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2)
        {
            GrandpaS.SetActive(true);
            EC.GrandpaKilled = false;
            Grandpa.SetActive(true);
            Grandpa.GetComponent<NavMeshAgent>().enabled = false;
            Grandpa.GetComponent<AI_Grandpa>().EnemyVision.enabled = false;
            Grandpa.GetComponent<AI_Grandpa>().BC.enabled = false;
            Grandpa.GetComponent<AI_Grandpa>().Skin.sharedMesh = Grandpa.GetComponent<AI_Grandpa>().MeshGood;
            Grandpa.GetComponent<AI_Grandpa>().Skin.material.shader = Grandpa.GetComponent<AI_Grandpa>().OldShader;
            Grandpa.GetComponent<AI_Grandpa>().Skin.material.color = Grandpa.GetComponent<AI_Grandpa>().OldColor;
            Grandpa.GetComponent<AI_Grandpa>().Anim.CrossFade(Grandpa.GetComponent<AI_Grandpa>().WalkAnim.name);
            Grandpa.GetComponent<AI_Grandpa>().Anim.GetComponent<EnemyFootstep>().CurrentGround = 2f;
            Grandpa.GetComponent<AI_Grandpa>().enabled = false;
            Grandpa.transform.position = PosGrandpaEndCar.position;
            Grandpa.transform.rotation = PosGrandpaEndCar.rotation;
            Grandpa.transform.parent = CarGrandpaParentTransform;
            GrandpaCarCutsceneRun.SetActive(true);

            if (PlayerPrefs.GetInt("Grandpa") == 1)
            {
                Cane.SetActive(true);
                Shotgun.SetActive(false);
            }
            else if (PlayerPrefs.GetInt("Grandpa") == 2)
            {
                Cane.SetActive(false);
                Shotgun.SetActive(true);
            }
        }

        if (PlayerPrefs.GetInt("Granny") == 1)
        {
            CamGranny.SetActive(true);
        }
        else
        {
            CamNoGranny.SetActive(true);
        }

        StartCoroutine(WaitCar());

        if (PlayerPrefs.GetInt("GlitchesAndShit") == 0)
        {
            if (PlayerPrefs.GetInt("Diff") == 3)
            {
                PlayerPrefs.SetInt("EX_Car", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 0 && (PlayerPrefs.GetInt("Granny") == 1 || PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("EASY_Escape", 1);
                PlayerPrefs.SetInt("EASY_Car", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 1)
            {
                if (PlayerPrefs.GetInt("Granny") == 1 || PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2)
                {
                    PlayerPrefs.SetInt("NOR_Escape", 1);
                }
                if ((PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2) && PlayerPrefs.GetInt("Granny") != 1)
                {
                    PlayerPrefs.SetInt("NOR_Grandpa", 1);
                }
                if (PlayerPrefs.GetInt("Granny") == 1 && (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
                {
                    PlayerPrefs.SetInt("NOR_Both", 1);
                }
            }
            if (PlayerPrefs.GetInt("Diff") == 2 && (PlayerPrefs.GetInt("Granny") == 1 || PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("HARD_Car", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 4 && (PlayerPrefs.GetInt("Granny") == 1 || PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("IM_Car", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 3 && PlayerPrefs.GetInt("Granny") == 1 && (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("EX_Both", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 3 && !SeenOnce)
            {
                PlayerPrefs.SetInt("Unseen", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 3 && !UsedWPOnce)
            {
                PlayerPrefs.SetInt("NoWP", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 4 && !DiedOnce)
            {
                PlayerPrefs.SetInt("NoDie", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 2 && !DiedOnce && PlayerPrefs.GetInt("Granny") == 1 && (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("HARD_NoDyingBoth", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 2 && (PlayerPrefs.GetInt("Granny") == 1 || PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("HARD_Car", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 4 && PlayerPrefs.GetInt("Granny") == 1 && (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("IM_Both", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 2 && PlayerPrefs.GetInt("Granny") == 1 && (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("HARD_Both", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 5 && PlayerPrefs.GetInt("Granny") == 1)
            {
                PlayerPrefs.SetInt("HOL_Esc", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 4 && !SeenOnce)
            {
                PlayerPrefs.SetInt("IM_NoSee", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 4 && !UsedWPOnce)
            {
                PlayerPrefs.SetInt("IM_NoWP", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 5 && PlayerPrefs.GetInt("Granny") == 1 && (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("HOL_Both", 1);
            }
            if (HPA.SetHolRoutesUp)
            {
                PlayerPrefs.SetInt("HOL_AllRoutesExtrasBoth", 1);
            }
        }

        ElimBody();
        RenderSettings.fog = false;
        TimerUISwitch.transform.parent = UINew.transform;
        PS.TimerStopped = true;

        if (PlayerPrefs.GetInt("Teddied") == 1)
        {
            TeddyRoboPipe.SetActive(true);
        }
    }

    public void EscapeCellar()
    {
        PauseLogic.enabled = false;
        MomSpider.GetComponent<MomAlign>().enabled = false;
        MomSpider.GetComponent<AI_MomSpider>().Eyes.ScreamSee.SetActive(false);
        MomSpider.GetComponent<AI_MomSpider>().Eyes.enabled = false;
        MomSpider.GetComponent<AI_MomSpider>().enabled = false;
        MomSpider.GetComponent<NavMeshAgent>().enabled = false;
        MomSpider.transform.position = MomNewPos.position;
        MomSpider.transform.rotation = MomNewPos.rotation;
        BoneControllerMom.GetMotor<LookAtMotor>()._TargetTransform = PlayerTarget;
        BoneControllerMom.enabled = true;
        MomBodyRSpider.transform.localRotation = new Quaternion(0f, 0f, 0f, 0f);
        MomAnim.CrossFade("MomIdle");
        GrannyS.SetActive(false);
        GrandpaS.SetActive(false);
        BG.GrannyHunting = false;
        BG.MomHunting = false;
        BG.HouseMusic.gameObject.SetActive(false);
        BG.CellarMusic.gameObject.SetActive(false);
        MobileFPS.GetComponent<CrouchHolder>().enabled = false;
        MobileFPS.GetComponent<FallingHolder>().enabled = false;
        MobileFPS.GetComponent<MobileFPS>().AbleToMove = false;
        MobileFPS.GetComponent<MobileFPS>().isAllowedToMove = false;
        Ray.enabled = false;
        SpaceT.SetActive(false);
        HandHold.SetActive(false);
        MasterK.SetActive(false);
        UIElem.SetActive(false);
        Texts.SetActive(false);
        SpiderCellarMusic.SetActive(true);
        EscapeCoinsEarn();
        ScreenEffects.NormalSee = false;
        Black.CrossFadeAlpha(1f, 0.4f, false);
        StartCoroutine(WaitCellar());

        if (PlayerPrefs.GetInt("GlitchesAndShit") == 0)
        {
            if (PlayerPrefs.GetInt("Diff") == 3)
            {
                PlayerPrefs.SetInt("EX_Pipe", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 0 && (PlayerPrefs.GetInt("Granny") == 1 || PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("EASY_Escape", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 1)
            {
                if (PlayerPrefs.GetInt("Granny") == 1 || PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2)
                {
                    PlayerPrefs.SetInt("NOR_Escape", 1);
                }
                if ((PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2) && PlayerPrefs.GetInt("Granny") != 1)
                {
                    PlayerPrefs.SetInt("NOR_Grandpa", 1);
                }
                if (PlayerPrefs.GetInt("Granny") == 1 && (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
                {
                    PlayerPrefs.SetInt("NOR_Both", 1);
                }
            }
            if (PlayerPrefs.GetInt("Diff") == 4 && (PlayerPrefs.GetInt("Granny") == 1 || PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("IM_Pipe", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 2 && (PlayerPrefs.GetInt("Granny") == 1 || PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("HARD_Pipe", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 3 && PlayerPrefs.GetInt("Granny") == 1 && (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("EX_Both", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 3 && !SeenOnce)
            {
                PlayerPrefs.SetInt("Unseen", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 3 && !UsedWPOnce)
            {
                PlayerPrefs.SetInt("NoWP", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 4 && !DiedOnce)
            {
                PlayerPrefs.SetInt("NoDie", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 2 && !DiedOnce && PlayerPrefs.GetInt("Granny") == 1 && (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("HARD_NoDyingBoth", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 4 && PlayerPrefs.GetInt("Granny") == 1 && (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("IM_Both", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 2 && PlayerPrefs.GetInt("Granny") == 1 && (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("HARD_Both", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 5 && PlayerPrefs.GetInt("Granny") == 1)
            {
                PlayerPrefs.SetInt("HOL_Esc", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 4 && !SeenOnce)
            {
                PlayerPrefs.SetInt("IM_NoSee", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 4 && !UsedWPOnce)
            {
                PlayerPrefs.SetInt("IM_NoWP", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 5 && PlayerPrefs.GetInt("Granny") == 1 && (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("HOL_Both", 1);
            }
            if (HPA.SetHolRoutesUp)
            {
                PlayerPrefs.SetInt("HOL_AllRoutesExtrasBoth", 1);
            }
        }

        ElimBody();
        TimerUISwitch.transform.parent = UINew.transform;
        PS.TimerStopped = true;

        if (PlayerPrefs.GetInt("Teddied") == 1)
        {
            TeddyRoboPipe.SetActive(true);
        }
    }

    public void EscapeCoinsEarn()
    {
        float @float = PlayerPrefs.GetFloat("Coins", 0f);
        float num = @float;

        if (PlayerPrefs.GetInt("Diff") == 0)
        {
            float num2 = (PlayerPrefs.GetInt("Granny") == 1 || PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2) ? (@float + 2f) : (@float + 1f);
            PlayerPrefs.SetFloat("Coins", num2);
            if (PlayerPrefs.GetInt("SlendrinaEnemy") == 1)
            {
                PlayerPrefs.SetFloat("Coins", num2 + 0.5f);
            }
        }
        else if (PlayerPrefs.GetInt("Diff") == 1)
        {
            float num3 = (PlayerPrefs.GetInt("Granny") == 1 || PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2) ? (@float + 3f) : (@float + 1.5f);
            PlayerPrefs.SetFloat("Coins", num3);
            if (PlayerPrefs.GetInt("SlendrinaEnemy") == 1)
            {
                PlayerPrefs.SetFloat("Coins", num3 + 0.75f);
            }
        }
        else if (PlayerPrefs.GetInt("Diff") == 2)
        {
            float num4 = (PlayerPrefs.GetInt("Granny") == 1 || PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2) ? (@float + 4f) : (@float + 2f);
            PlayerPrefs.SetFloat("Coins", num4);
            if (PlayerPrefs.GetInt("SlendrinaEnemy") == 1)
            {
                PlayerPrefs.SetFloat("Coins", num4 + 1f);
            }
        }
        else if (PlayerPrefs.GetInt("Diff") == 3)
        {
            if (PlayerPrefs.GetInt("Granny") == 1 && PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2)
            {
                num = @float + 6.5f;
                PlayerPrefs.SetFloat("Coins", num);
            }
            else if (PlayerPrefs.GetInt("Granny") == 1 || PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2)
            {
                num = @float + 5f;
                PlayerPrefs.SetFloat("Coins", num);
            }
            if (PlayerPrefs.GetInt("SlendrinaEnemy") == 1)
            {
                PlayerPrefs.SetFloat("Coins", num + 1.5f);
            }
        }
        else if (PlayerPrefs.GetInt("Diff") == 4)
        {
            if (PlayerPrefs.GetInt("Granny") == 1 && PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2)
            {
                num = @float + 8.5f;
                PlayerPrefs.SetFloat("Coins", num);
            }
            else if (PlayerPrefs.GetInt("Granny") == 1 || PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2)
            {
                num = @float + 7f;
                PlayerPrefs.SetFloat("Coins", num);
            }
            if (PlayerPrefs.GetInt("SlendrinaEnemy") == 1)
            {
                PlayerPrefs.SetFloat("Coins", num + 2f);
            }
        }
        else if (PlayerPrefs.GetInt("Diff") == 5)
        {
            if (PlayerPrefs.GetInt("Granny") == 1 && PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2)
            {
                num = @float + 12.5f;
                PlayerPrefs.SetFloat("Coins", num);
            }
            else if (PlayerPrefs.GetInt("Granny") == 1 || PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2)
            {
                num = @float + 10f;
                PlayerPrefs.SetFloat("Coins", num);
            }
            if (PlayerPrefs.GetInt("SlendrinaEnemy") == 1)
            {
                PlayerPrefs.SetFloat("Coins", num + 3f);
            }
        }
    }

    public void EscapeDoor()
    {
        PauseLogic.enabled = false;
        GrannyS.SetActive(false);
        GrandpaS.SetActive(false);
        BG.GrannyHunting = false;
        BG.HouseMusic.gameObject.SetActive(false);
        BG.CellarMusic.gameObject.SetActive(false);
        MobileFPS.GetComponent<CrouchHolder>().enabled = false;
        MobileFPS.GetComponent<FallingHolder>().enabled = false;
        MobileFPS.GetComponent<MobileFPS>().AbleToMove = false;
        MobileFPS.GetComponent<MobileFPS>().isAllowedToMove = false;
        Ray.enabled = false;
        SpaceT.SetActive(false);
        HandHold.SetActive(false);
        MasterK.SetActive(false);
        UIElem.SetActive(false);
        Texts.SetActive(false);
        EscapeCoinsEarn();
        Black.CrossFadeAlpha(1f, 0.1f, false);
        StartCoroutine(WaitDoor());

        if (PlayerPrefs.GetInt("GlitchesAndShit") == 0)
        {
            if (PlayerPrefs.GetInt("Diff") == 3)
            {
                PlayerPrefs.SetInt("EX_Door", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 0 && (PlayerPrefs.GetInt("Granny") == 1 || PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("EASY_Escape", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 1)
            {
                if (PlayerPrefs.GetInt("Granny") == 1 || PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2)
                {
                    PlayerPrefs.SetInt("NOR_Escape", 1);
                }
                if ((PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2) && PlayerPrefs.GetInt("Granny") != 1)
                {
                    PlayerPrefs.SetInt("NOR_Grandpa", 1);
                }
                if (PlayerPrefs.GetInt("Granny") == 1 && (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
                {
                    PlayerPrefs.SetInt("NOR_Both", 1);
                }
            }
            if (PlayerPrefs.GetInt("Diff") == 3 && PlayerPrefs.GetInt("Granny") == 1 && (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("EX_Both", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 3 && !SeenOnce)
            {
                PlayerPrefs.SetInt("Unseen", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 3 && !UsedWPOnce)
            {
                PlayerPrefs.SetInt("NoWP", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 4 && !DiedOnce)
            {
                PlayerPrefs.SetInt("NoDie", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 2 && !DiedOnce && PlayerPrefs.GetInt("Granny") == 1 && (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("HARD_NoDyingBoth", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 4 && PlayerPrefs.GetInt("Granny") == 1 && (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("IM_Both", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 4 && (PlayerPrefs.GetInt("Granny") == 1 || PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("IM_Door", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 2 && PlayerPrefs.GetInt("Granny") == 1 && (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("HARD_Both", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 5 && PlayerPrefs.GetInt("Granny") == 1)
            {
                PlayerPrefs.SetInt("HOL_Esc", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 4 && !SeenOnce)
            {
                PlayerPrefs.SetInt("IM_NoSee", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 4 && !UsedWPOnce)
            {
                PlayerPrefs.SetInt("IM_NoWP", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 5 && PlayerPrefs.GetInt("Granny") == 1 && (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("HOL_Both", 1);
            }
            if (HPA.SetHolRoutesUp)
            {
                PlayerPrefs.SetInt("HOL_AllRoutesExtrasBoth", 1);
            }
        }

        ElimBody();
        TimerUISwitch.transform.parent = UINew.transform;
        PS.TimerStopped = true;
    }

    public void EscapeRobo()
    {
        PauseLogic.enabled = false;
        GrannyS.SetActive(false);
        GrandpaS.SetActive(false);
        BG.GrannyHunting = false;
        BG.HouseMusic.gameObject.SetActive(false);
        BG.CellarMusic.gameObject.SetActive(false);
        MobileFPS.GetComponent<CrouchHolder>().enabled = false;
        MobileFPS.GetComponent<FallingHolder>().enabled = false;
        MobileFPS.GetComponent<MobileFPS>().AbleToMove = false;
        MobileFPS.GetComponent<MobileFPS>().isAllowedToMove = false;
        Ray.enabled = false;
        SpaceT.SetActive(false);
        HandHold.SetActive(false);
        MasterK.SetActive(false);
        UIElem.SetActive(false);
        Texts.SetActive(false);
        EscapeCoinsEarn();
        ScreenEffects.NormalSee = false;
        Black.CrossFadeAlpha(1f, 0.4f, false);
        StartCoroutine(RoboGrandparents());
        StartCoroutine(WaitRobo());

        if (PlayerPrefs.GetInt("GlitchesAndShit") == 0)
        {
            if (PlayerPrefs.GetInt("Diff") == 3)
            {
                PlayerPrefs.SetInt("EX_Robo", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 2 && PlayerPrefs.GetInt("Granny") == 1 && (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("HARD_BothRobo", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 3 && PlayerPrefs.GetInt("Granny") == 1 && (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("EX_BothRobo", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 1)
            {
                if (PlayerPrefs.GetInt("Granny") == 1 || PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2)
                {
                    PlayerPrefs.SetInt("NOR_Escape", 1);
                    PlayerPrefs.SetInt("NOR_Robo", 1);
                }
                if ((PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2) && PlayerPrefs.GetInt("Granny") != 1)
                {
                    PlayerPrefs.SetInt("NOR_Grandpa", 1);
                }
                if (PlayerPrefs.GetInt("Granny") == 1 && (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
                {
                    PlayerPrefs.SetInt("NOR_Both", 1);
                }
            }
            if (PlayerPrefs.GetInt("Diff") == 0 && (PlayerPrefs.GetInt("Granny") == 1 || PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("EASY_Escape", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 3 && PlayerPrefs.GetInt("Granny") == 1 && (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("EX_Both", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 3 && !SeenOnce)
            {
                PlayerPrefs.SetInt("Unseen", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 3 && !UsedWPOnce)
            {
                PlayerPrefs.SetInt("NoWP", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 4 && !DiedOnce)
            {
                PlayerPrefs.SetInt("NoDie", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 2 && !DiedOnce && PlayerPrefs.GetInt("Granny") == 1 && (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("HARD_NoDyingBoth", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 4 && (PlayerPrefs.GetInt("Granny") == 1 || PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("IM_Robo", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 5 && (PlayerPrefs.GetInt("Granny") == 1 || PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("HOL_Robo", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 4 && PlayerPrefs.GetInt("Granny") == 1 && (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("IM_Both", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 2 && PlayerPrefs.GetInt("Granny") == 1 && (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("HARD_Both", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 5 && PlayerPrefs.GetInt("Granny") == 1)
            {
                PlayerPrefs.SetInt("HOL_Esc", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 4 && !SeenOnce)
            {
                PlayerPrefs.SetInt("IM_NoSee", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 4 && !UsedWPOnce)
            {
                PlayerPrefs.SetInt("IM_NoWP", 1);
            }
            if (PlayerPrefs.GetInt("Diff") == 5 && PlayerPrefs.GetInt("Granny") == 1 && (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                PlayerPrefs.SetInt("HOL_Both", 1);
            }
            if (HPA.SetHolRoutesUp)
            {
                PlayerPrefs.SetInt("HOL_AllRoutesExtrasBoth", 1);
            }
        }

        ElimBody();
        TimerUISwitch.transform.parent = UINew.transform;
        PS.TimerStopped = true;

        if (PlayerPrefs.GetInt("Teddied") == 1)
        {
            TeddyRoboPipe.SetActive(true);
        }
    }

    private IEnumerator RoboGrandparents()
    {
        yield return new WaitForSeconds(8f);

        if (PlayerPrefs.GetInt("Granny") == 1)
        {
            GrannyS.SetActive(true);
            EC.GrannyKilled = false;
            Granny.SetActive(true);
            Granny.GetComponent<NavMeshAgent>().enabled = false;
            Granny.GetComponent<AI_Granny>().EnemyVision.enabled = false;
            Granny.GetComponent<AI_Granny>().BC.enabled = false;
            Granny.GetComponent<AI_Granny>().EyeLock.SetActive(false);
            Granny.GetComponent<AI_Granny>().Anim.CrossFade(Granny.GetComponent<AI_Granny>().Search.name);
            Granny.GetComponent<AI_Granny>().enabled = false;
            Granny.transform.position = PosGrannyEnd.position;
            Granny.transform.rotation = PosGrannyEnd.rotation;
        }

        if (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2)
        {
            GrandpaS.SetActive(true);
            EC.GrandpaKilled = false;
            Grandpa.SetActive(true);
            Grandpa.GetComponent<NavMeshAgent>().enabled = false;
            Grandpa.GetComponent<AI_Grandpa>().EnemyVision.enabled = false;
            Grandpa.GetComponent<AI_Grandpa>().BC.enabled = false;
            Grandpa.GetComponent<AI_Grandpa>().Skin.sharedMesh = Grandpa.GetComponent<AI_Grandpa>().MeshGood;
            Grandpa.GetComponent<AI_Grandpa>().Skin.material.shader = Grandpa.GetComponent<AI_Grandpa>().OldShader;
            Grandpa.GetComponent<AI_Grandpa>().Skin.material.color = Grandpa.GetComponent<AI_Grandpa>().OldColor;
            Grandpa.GetComponent<AI_Grandpa>().Anim.CrossFade(Grandpa.GetComponent<AI_Grandpa>().Search.name);
            Grandpa.GetComponent<AI_Grandpa>().enabled = false;
            Grandpa.transform.position = PosGrandpaEnd.position;
            Grandpa.transform.rotation = PosGrandpaEnd.rotation;
        }
    }

    private void Start()
    {
        RobotParent.transform.position = PosSpawn.position;
        ChestDoor.SetActive(false);
    }

    private IEnumerator WaitCar()
    {
        yield return new WaitForSeconds(8.5f);
        Black.CrossFadeAlpha(1f, 2f, false);
        yield return new WaitForSeconds(3f);
        TheEndT.SetActive(true);
        yield return new WaitForSeconds(4f);
        TheEndT.SetActive(false);
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene("Menu");
    }

    private IEnumerator WaitCellar()
    {
        yield return new WaitForSeconds(1.3f);
        MobileFPS.SetActive(false);
        Black.CrossFadeAlpha(0f, 1.5f, false);
        CellarCam.gameObject.SetActive(true);

        if (PlayerPrefs.GetInt("Granny") == 1)
        {
            CellarCam.Play("escapeSceneCam");
            GrannyS.SetActive(true);
            EC.GrannyKilled = false;
            Granny.SetActive(true);
            Granny.GetComponent<NavMeshAgent>().enabled = false;
            Granny.GetComponent<AI_Granny>().EnemyVision.enabled = false;
            Granny.GetComponent<AI_Granny>().BC.enabled = false;
            Granny.GetComponent<AI_Granny>().EyeLock.SetActive(false);
            Granny.GetComponent<AI_Granny>().Anim.Play("Granny_SpiderCellarEnd");
            Granny.GetComponent<AI_Granny>().enabled = false;
            Granny.transform.position = PosGrannyEndSC.position;
            Granny.transform.rotation = PosGrannyEndSC.rotation;
        }
        else
        {
            CellarCam.Play("escapeSceneCamNoGranny");
        }

        yield return new WaitForSeconds(13f);
        Black.CrossFadeAlpha(1f, 2f, false);
        yield return new WaitForSeconds(3f);
        TheEndT.SetActive(true);
        yield return new WaitForSeconds(4f);
        TheEndT.SetActive(false);
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene("Menu");
    }

    private IEnumerator WaitDoor()
    {
        yield return new WaitForSeconds(5f);
        SceneManager.LoadScene("EndScene");
    }

    private IEnumerator WaitRobo()
    {
        yield return new WaitForSeconds(1.3f);
        RenderSettings.fog = false;
        RoboAnim.Play("EscapeRobot");
        HandHold.SetActive(false);
        SoundAttic.SetActive(false);
        Black.CrossFadeAlpha(0f, 1.5f, false);
        yield return new WaitForSeconds(16f);
        Black.CrossFadeAlpha(1f, 2f, false);
        yield return new WaitForSeconds(3f);
        TheEndT.SetActive(true);
        yield return new WaitForSeconds(4f);
        TheEndT.SetActive(false);
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene("Menu");
    }
}