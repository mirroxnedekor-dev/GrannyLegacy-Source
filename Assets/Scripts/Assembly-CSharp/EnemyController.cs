// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using TMPro;

public class EnemyController : MonoBehaviour
{
    public GameObject GrannyStuff;
    public GameObject GrandpaStuff;
    public GameObject Grandpa;
    public GameObject Granny;
    public GameObject Slendrina;
    public GameObject MomCrawl;
    public GameObject MoFmBody;
    public GameObject MomSpider;
    public Transform PositionSpawnMom;
    public GameObject MomPutDownSound;
    public GameObject ActivateTriggers;
    public Transform MomSpiderPosSend;
    public FallingHolder FallingHolder;
    public bool PutDownMom;
    public bool MomKilled;
    public GameObject DollFreezeMom;
    public GameObject MomFullBody;
    public GameObject SpiderKey;
    public HE_Spawn SpawnCheck;
    public Transform Pos1Granny;
    public Transform Pos2Granny;
    public Transform Pos3Granny;
    public Transform Pos4Granny;
    public Transform Pos1Grandpa;
    public Transform Pos2Grandpa;
    public Transform Pos3Grandpa;
    public Transform Pos4Grandpa;
    public Transform SlendrinaStartPos;
    public bool GrannyKilled;
    public float TimerGrannyRecover;
    public float MaxTimerRecoverGranny = 60f;
    public TMP_Text GrannyGoneText;
    public bool GrandpaKilled;
    public float TimerGrandpaRecover;
    public float MaxTimerRecoverGrandpa = 60f;
    public TMP_Text GrandpaGoneText;
    public Transform RagdollPSGranny;
    public GameObject RagdollGranny;
    public GameObject GrannyFreezeDoll;
    public Transform RagdollPSGrandpa;
    public Transform RagdollPSGrandpaBed;
    public GameObject RagdollGrandpa;
    public GameObject GrandpaFreezeDoll;
    public GameObject GrandpaBed;
    public GameObject ShotgunGrandpaBed;
    public float TimerInBed;
    public float MaxBedSleep = 30f;
    public GameObject ShotgunGrandpa;
    public TeddyHunt TH;
    public SaunaDeath SDeath;
    public GameObject N1;
    public GameObject N2;
    public EnemyFootstep EF1;
    public EnemyFootstep EF2;
    public GameObject CanePBed;
    public Escapes ES;
    public Transform Bedroom1Spot;
    public Transform Bedroom2Spot;
    public Transform Bedroom3Spot;
    public Transform CouchSpot;
    public Transform ShotgunBedSpot_1;
    public Transform ShotgunBedSpot_2;
    public Transform ShotgunBedSpot_3;
    public Transform ShotgunCouchSpot;
    public AudioSource MomRoarDeath;
    public WeightController WC;
    public GameObject PepperHand;
    public GameObject CrossbowHand;
    public float spawnSelected;
    public bool speedrunAdditionSpawnOn;
    public GameObject MomBody;

    public void CrawlFaster()
    {
        if (!MomKilled)
        {
            MomBody.SetActive(false);
            ActivateTriggers.SetActive(false);
            MomCrawl.SetActive(true);
            MomCrawl.GetComponent<Animation>().Play("MomCrawl");
            MomCrawl.GetComponent<Animation>()["MomCrawl"].speed = 20f;
            StartCoroutine(DisableRoarAfterCrawlFaster());
        }
    }

    private IEnumerator DisableRoarAfterCrawlFaster()
    {
        yield return new WaitForSeconds(5f);
        MomRoarDeath.enabled = false;
    }

    public void EnemyRearrange()
    {
        Granny.GetComponent<NavMeshAgent>().enabled = false;
        Granny.GetComponent<NavMeshAgent>().baseOffset = -0.15f;
        Granny.transform.position = Pos1Granny.position;
        Granny.SetActive(false);

        Grandpa.GetComponent<NavMeshAgent>().enabled = false;
        Grandpa.GetComponent<NavMeshAgent>().baseOffset = -0.15f;
        Grandpa.transform.position = Pos1Granny.position;
        Grandpa.SetActive(false);
    }

    public void GrandpaDeath(bool Poisoned)
    {
        NavOBSDisable();
        int diff = PlayerPrefs.GetInt("Diff");
        Instantiate(N2, RagdollPSGrandpa.transform.position, RagdollPSGrandpa.transform.rotation);
        GrandpaKilled = true;
        GameObject ragdoll = Instantiate(RagdollGrandpa, RagdollPSGrandpa.transform.position, RagdollPSGrandpa.transform.rotation);
        TH.AlwaysAngry2 = false;
        Grandpa.GetComponent<AI_Grandpa>().DeadDisable();
        Grandpa.SetActive(false);

        switch (diff)
        {
            case 0:
                MaxTimerRecoverGrandpa = 120f;
                GrandpaGoneText.text = "Grandpa is now gone for 2 minutes";
                ragdoll.GetComponent<R_Grandpa>().TimerGone = 60f;
                break;
            case 1:
                MaxTimerRecoverGrandpa = 60f;
                GrandpaGoneText.text = "Grandpa is now gone for 1 minute";
                ragdoll.GetComponent<R_Grandpa>().TimerGone = 30f;
                break;
            case 2:
                MaxTimerRecoverGrandpa = 30f;
                GrandpaGoneText.text = "Grandpa is now gone for 30 seconds ";
                ragdoll.GetComponent<R_Grandpa>().TimerGone = 15f;
                break;
            case 3:
                MaxTimerRecoverGrandpa = 15f;
                GrandpaGoneText.text = "Grandpa is now gone for 15 seconds ";
                ragdoll.GetComponent<R_Grandpa>().TimerGone = 7.5f;
                break;
            case 4:
                MaxTimerRecoverGrandpa = 7.5f;
                GrandpaGoneText.text = "Grandpa is now gone for 7.5 seconds ";
                ragdoll.GetComponent<R_Grandpa>().TimerGone = 3.75f;
                break;
            case 5:
                MaxTimerRecoverGrandpa = 3f;
                GrandpaGoneText.text = "Grandpa is now gone for 3 seconds ";
                ragdoll.GetComponent<R_Grandpa>().TimerGone = 1f;
                break;
        }

        GrandpaGoneText.GetComponent<TextManager>().Add();
        GrandpaGoneText.gameObject.SetActive(true);
        ES.UsedWPOnce = true;

        if (Poisoned)
        {
            ragdoll.GetComponent<R_Grandpa>().Poisoned = true;
        }
    }

    public void GrandpaDeathS()
    {
        NavOBSDisable();
        int diff = PlayerPrefs.GetInt("Diff");
        Instantiate(N2, RagdollPSGrandpa.transform.position, RagdollPSGrandpa.transform.rotation);
        GrandpaKilled = true;
        GameObject ragdoll = Instantiate(RagdollGrandpa, RagdollPSGrandpa.transform.position, RagdollPSGrandpa.transform.rotation);
        TH.AlwaysAngry2 = false;

        foreach (Transform t in Grandpa.GetComponentsInChildren<Transform>(true))
        {
            Dart dart = t.GetComponent<Dart>();
            if (dart != null)
            {
                dart.InitiateDrop();
            }
        }

        Grandpa.GetComponent<AI_Grandpa>().DeadDisable();
        Grandpa.SetActive(false);

        switch (diff)
        {
            case 0:
                MaxTimerRecoverGrandpa = 150f;
                GrandpaGoneText.text = "Grandpa is now gone for 2 minutes and 30 seconds";
                ragdoll.GetComponent<R_Grandpa>().TimerGone = 60f;
                break;
            case 1:
                MaxTimerRecoverGrandpa = 90f;
                GrandpaGoneText.text = "Grandpa is now gone for 1 minute and 30 seconds";
                ragdoll.GetComponent<R_Grandpa>().TimerGone = 30f;
                break;
            case 2:
                MaxTimerRecoverGrandpa = 60f;
                GrandpaGoneText.text = "Grandpa is now gone for 1 minute ";
                ragdoll.GetComponent<R_Grandpa>().TimerGone = 15f;
                break;
            case 3:
                MaxTimerRecoverGrandpa = 30f;
                GrandpaGoneText.text = "Grandpa is now gone for 30 seconds ";
                ragdoll.GetComponent<R_Grandpa>().TimerGone = 7.5f;
                break;
            case 4:
                MaxTimerRecoverGrandpa = 15f;
                GrandpaGoneText.text = "Grandpa is now gone for 15 seconds ";
                ragdoll.GetComponent<R_Grandpa>().TimerGone = 3.75f;
                break;
            case 5:
                MaxTimerRecoverGrandpa = 7.5f;
                GrandpaGoneText.text = "Grandpa is now gone for 7.5 seconds ";
                ragdoll.GetComponent<R_Grandpa>().TimerGone = 3.5f;
                break;
        }

        GrandpaGoneText.GetComponent<TextManager>().Add();
        GrandpaGoneText.gameObject.SetActive(true);
        ES.UsedWPOnce = true;
    }

    public void GrandpaDeathSBed()
    {
        NavOBSDisable();
        int diff = PlayerPrefs.GetInt("Diff");
        Instantiate(N2, RagdollPSGrandpa.transform.position, RagdollPSGrandpa.transform.rotation);
        GrandpaKilled = true;
        GameObject ragdoll = Instantiate(RagdollGrandpa, RagdollPSGrandpaBed.transform.position, RagdollPSGrandpaBed.transform.rotation);
        TH.AlwaysAngry2 = false;
        GrandpaBed.SetActive(false);
        Grandpa.GetComponent<AI_Grandpa>().DeadDisable();
        Grandpa.SetActive(false);

        switch (diff)
        {
            case 0:
                MaxTimerRecoverGrandpa = 150f;
                GrandpaGoneText.text = "Grandpa is now gone for 2 minutes and 30 seconds";
                ragdoll.GetComponent<R_Grandpa>().TimerGone = 60f;
                break;
            case 1:
                MaxTimerRecoverGrandpa = 90f;
                GrandpaGoneText.text = "Grandpa is now gone for 1 minute and 30 seconds";
                ragdoll.GetComponent<R_Grandpa>().TimerGone = 30f;
                break;
            case 2:
                MaxTimerRecoverGrandpa = 60f;
                GrandpaGoneText.text = "Grandpa is now gone for 1 minute ";
                ragdoll.GetComponent<R_Grandpa>().TimerGone = 15f;
                break;
            case 3:
                MaxTimerRecoverGrandpa = 30f;
                GrandpaGoneText.text = "Grandpa is now gone for 30 seconds ";
                ragdoll.GetComponent<R_Grandpa>().TimerGone = 7.5f;
                break;
            case 4:
                MaxTimerRecoverGrandpa = 15f;
                GrandpaGoneText.text = "Grandpa is now gone for 15 seconds ";
                ragdoll.GetComponent<R_Grandpa>().TimerGone = 3.75f;
                break;
            case 5:
                MaxTimerRecoverGrandpa = 7.5f;
                GrandpaGoneText.text = "Grandpa is now gone for 7.5 seconds ";
                ragdoll.GetComponent<R_Grandpa>().TimerGone = 3f;
                break;
        }

        GrandpaGoneText.GetComponent<TextManager>().Add();
        GrandpaGoneText.gameObject.SetActive(true);
        ES.UsedWPOnce = true;
    }

    public void GrandpaFrozeDeath()
    {
        NavOBSDisable();
        int diff = PlayerPrefs.GetInt("Diff");
        Instantiate(N2, RagdollPSGrandpa.transform.position, RagdollPSGrandpa.transform.rotation);
        GrandpaKilled = true;
        GameObject doll = Instantiate(GrandpaFreezeDoll, RagdollPSGrandpa.transform.position, RagdollPSGrandpa.transform.rotation);
        TH.AlwaysAngry2 = false;
        Grandpa.GetComponent<AI_Grandpa>().DeadDisable();
        Grandpa.SetActive(false);

        switch (diff)
        {
            case 0:
                MaxTimerRecoverGrandpa = 120f;
                GrandpaGoneText.text = "Grandpa is now gone for 2 minutes";
                doll.GetComponentInChildren<Freeze_Grandpa>().TimerGone = 60f;
                break;
            case 1:
                MaxTimerRecoverGrandpa = 60f;
                GrandpaGoneText.text = "Grandpa is now gone for 1 minute";
                doll.GetComponentInChildren<Freeze_Grandpa>().TimerGone = 30f;
                break;
            case 2:
                MaxTimerRecoverGrandpa = 30f;
                GrandpaGoneText.text = "Grandpa is now gone for 30 seconds ";
                doll.GetComponentInChildren<Freeze_Grandpa>().TimerGone = 15f;
                break;
            case 3:
                MaxTimerRecoverGrandpa = 15f;
                GrandpaGoneText.text = "Grandpa is now gone for 15 seconds ";
                doll.GetComponentInChildren<Freeze_Grandpa>().TimerGone = 7.5f;
                break;
            case 4:
                MaxTimerRecoverGrandpa = 7.5f;
                GrandpaGoneText.text = "Grandpa is now gone for 7.5 seconds ";
                doll.GetComponentInChildren<Freeze_Grandpa>().TimerGone = 3.75f;
                break;
            case 5:
                MaxTimerRecoverGrandpa = 3f;
                GrandpaGoneText.text = "Grandpa is now gone for 3 seconds ";
                doll.GetComponentInChildren<Freeze_Grandpa>().TimerGone = 1f;
                break;
        }

        GrandpaGoneText.GetComponent<TextManager>().Add();
        GrandpaGoneText.gameObject.SetActive(true);
        ES.UsedWPOnce = true;
    }

    public void GrandpaySleep(int SpotChoosen)
    {
        Grandpa.SetActive(false);

        switch (SpotChoosen)
        {
            case 1:
                GrandpaBed.transform.position = Bedroom1Spot.position;
                GrandpaBed.transform.rotation = Bedroom1Spot.rotation;
                ShotgunGrandpaBed.transform.position = ShotgunBedSpot_1.position;
                ShotgunGrandpaBed.transform.rotation = ShotgunBedSpot_1.rotation;
                break;
            case 2:
                GrandpaBed.transform.position = Bedroom2Spot.position;
                GrandpaBed.transform.rotation = Bedroom2Spot.rotation;
                ShotgunGrandpaBed.transform.position = ShotgunBedSpot_2.position;
                ShotgunGrandpaBed.transform.rotation = ShotgunBedSpot_2.rotation;
                break;
            case 3:
                GrandpaBed.transform.position = Bedroom3Spot.position;
                GrandpaBed.transform.rotation = Bedroom3Spot.rotation;
                ShotgunGrandpaBed.transform.position = ShotgunBedSpot_3.position;
                ShotgunGrandpaBed.transform.rotation = ShotgunBedSpot_3.rotation;
                break;
            case 4:
                GrandpaBed.transform.position = CouchSpot.position;
                GrandpaBed.transform.rotation = CouchSpot.rotation;
                ShotgunGrandpaBed.transform.position = ShotgunCouchSpot.position;
                ShotgunGrandpaBed.transform.rotation = ShotgunCouchSpot.rotation;
                break;
        }

        GrandpaBed.SetActive(true);
    }

    public void GrannyDeath(bool Poisoned)
    {
        NavOBSDisable();
        int diff = PlayerPrefs.GetInt("Diff");
        Instantiate(N1, RagdollPSGranny.transform.position, RagdollPSGranny.transform.rotation);
        GrannyKilled = true;
        GameObject ragdoll = Instantiate(RagdollGranny, RagdollPSGranny.transform.position, RagdollPSGranny.transform.rotation);
        TH.AlwaysAngry1 = false;
        Granny.GetComponent<AI_Granny>().DeadDisable();
        Granny.SetActive(false);

        switch (diff)
        {
            case 0:
                MaxTimerRecoverGranny = 120f;
                GrannyGoneText.text = "Granny is now gone for 2 minutes";
                ragdoll.GetComponent<R_Granny>().TimerGone = 60f;
                break;
            case 1:
                MaxTimerRecoverGranny = 60f;
                GrannyGoneText.text = "Granny is now gone for 1 minute";
                ragdoll.GetComponent<R_Granny>().TimerGone = 30f;
                break;
            case 2:
                MaxTimerRecoverGranny = 30f;
                GrannyGoneText.text = "Granny is now gone for 30 seconds ";
                ragdoll.GetComponent<R_Granny>().TimerGone = 15f;
                break;
            case 3:
                MaxTimerRecoverGranny = 15f;
                GrannyGoneText.text = "Granny is now gone for 15 seconds ";
                ragdoll.GetComponent<R_Granny>().TimerGone = 7.5f;
                break;
            case 4:
                MaxTimerRecoverGranny = 7.5f;
                GrannyGoneText.text = "Granny is now gone for 7.5 seconds ";
                ragdoll.GetComponent<R_Granny>().TimerGone = 3.75f;
                break;
            case 5:
                MaxTimerRecoverGranny = 3f;
                GrannyGoneText.text = "Granny is now gone for 3 seconds ";
                ragdoll.GetComponent<R_Granny>().TimerGone = 1f;
                break;
        }

        GrannyGoneText.GetComponent<TextManager>().Add();
        GrannyGoneText.gameObject.SetActive(true);
        ES.UsedWPOnce = true;

        if (Poisoned)
        {
            ragdoll.GetComponent<R_Granny>().Poisoned = true;
        }

        Granny.GetComponent<AI_Granny>().AtDishes = false;
        Granny.GetComponent<AI_Granny>().DishesDone.SetActive(false);
    }

    public void GrannyDeathS()
    {
        int diff = PlayerPrefs.GetInt("Diff");
        Instantiate(N1, RagdollPSGranny.transform.position, RagdollPSGranny.transform.rotation);
        GrannyKilled = true;
        NavOBSDisable();
        GameObject ragdoll = Instantiate(RagdollGranny, RagdollPSGranny.transform.position, RagdollPSGranny.transform.rotation);
        TH.AlwaysAngry1 = false;

        foreach (Transform t in Granny.GetComponentsInChildren<Transform>(true))
        {
            Dart dart = t.GetComponent<Dart>();
            if (dart != null)
            {
                dart.InitiateDrop();
            }
        }

        Granny.GetComponent<AI_Granny>().DeadDisable();
        Granny.SetActive(false);

        switch (diff)
        {
            case 0:
                MaxTimerRecoverGranny = 150f;
                GrannyGoneText.text = "Granny is now gone for 2 minutes and 30 seconds";
                ragdoll.GetComponent<R_Granny>().TimerGone = 60f;
                break;
            case 1:
                MaxTimerRecoverGranny = 90f;
                GrannyGoneText.text = "Granny is now gone for 1 minute and 30 seconds";
                ragdoll.GetComponent<R_Granny>().TimerGone = 30f;
                break;
            case 2:
                MaxTimerRecoverGranny = 60f;
                GrannyGoneText.text = "Granny is now gone for 1 minute ";
                ragdoll.GetComponent<R_Granny>().TimerGone = 15f;
                break;
            case 3:
                MaxTimerRecoverGranny = 30f;
                GrannyGoneText.text = "Granny is now gone for 30 seconds ";
                ragdoll.GetComponent<R_Granny>().TimerGone = 7.5f;
                break;
            case 4:
                MaxTimerRecoverGranny = 15f;
                GrannyGoneText.text = "Granny is now gone for 15 seconds ";
                ragdoll.GetComponent<R_Granny>().TimerGone = 3.75f;
                break;
            case 5:
                MaxTimerRecoverGranny = 7.5f;
                GrannyGoneText.text = "Granny is now gone for 7.5 seconds ";
                ragdoll.GetComponent<R_Granny>().TimerGone = 3.5f;
                break;
        }

        GrannyGoneText.GetComponent<TextManager>().Add();
        GrannyGoneText.gameObject.SetActive(true);
        ES.UsedWPOnce = true;
        Granny.GetComponent<AI_Granny>().AtDishes = false;
        Granny.GetComponent<AI_Granny>().DishesDone.SetActive(false);
    }

    public void GrannyFrozeDeath()
    {
        NavOBSDisable();
        int diff = PlayerPrefs.GetInt("Diff");
        Instantiate(N1, RagdollPSGranny.transform.position, RagdollPSGranny.transform.rotation);
        GrannyKilled = true;
        GameObject doll = Instantiate(GrannyFreezeDoll, RagdollPSGranny.transform.position, RagdollPSGranny.transform.rotation);
        TH.AlwaysAngry1 = false;
        Granny.GetComponent<AI_Granny>().DeadDisable();
        Granny.SetActive(false);

        switch (diff)
        {
            case 0:
                MaxTimerRecoverGranny = 120f;
                GrannyGoneText.text = "Granny is now gone for 2 minutes";
                doll.GetComponentInChildren<Freeze_Granny>().TimerGone = 60f;
                break;
            case 1:
                MaxTimerRecoverGranny = 60f;
                GrannyGoneText.text = "Granny is now gone for 1 minute";
                doll.GetComponentInChildren<Freeze_Granny>().TimerGone = 30f;
                break;
            case 2:
                MaxTimerRecoverGranny = 30f;
                GrannyGoneText.text = "Granny is now gone for 30 seconds ";
                doll.GetComponentInChildren<Freeze_Granny>().TimerGone = 15f;
                break;
            case 3:
                MaxTimerRecoverGranny = 15f;
                GrannyGoneText.text = "Granny is now gone for 15 seconds ";
                doll.GetComponentInChildren<Freeze_Granny>().TimerGone = 7.5f;
                break;
            case 4:
                MaxTimerRecoverGranny = 7.5f;
                GrannyGoneText.text = "Granny is now gone for 7.5 seconds ";
                doll.GetComponentInChildren<Freeze_Granny>().TimerGone = 3.75f;
                break;
            case 5:
                MaxTimerRecoverGranny = 3f;
                GrannyGoneText.text = "Granny is now gone for 3 seconds ";
                doll.GetComponentInChildren<Freeze_Granny>().TimerGone = 1f;
                break;
        }

        GrannyGoneText.GetComponent<TextManager>().Add();
        GrannyGoneText.gameObject.SetActive(true);
        ES.UsedWPOnce = true;
    }

    public void MomFreed()
    {
        Rigidbody[] componentsInChildren = MomBody.GetComponentsInChildren<Rigidbody>();
        PutDownMom = true;
        MomPutDownSound.SetActive(true);
        ActivateTriggers.SetActive(true);

        for (int i = 0; i < componentsInChildren.Length; i++)
        {
            componentsInChildren[i].isKinematic = false;
        }
    }

    public void MomFroze()
    {
        MomKilled = true;
        MomCrawl.GetComponent<Animation>().enabled = false;
        StartCoroutine(TimerFreeze());
    }

    public void MomShoot()
    {
        MomCrawl.GetComponent<Animation>().Play("MomDie");
        MomKilled = true;
    }

    public void MurderNoise1()
    {
        foreach (GameObject obj in GameObject.FindGameObjectsWithTag("noiseobject"))
        {
            if (obj != gameObject)
            {
                Destroy(obj);
            }
        }
    }

    public void MurderNoise2()
    {
        foreach (GameObject obj in GameObject.FindGameObjectsWithTag("noiseobiect"))
        {
            if (obj != gameObject)
            {
                Destroy(obj);
            }
        }
    }

    public void NavOBSDisable()
    {
        SDeath.Sauna.Door.GetComponent<NavMeshObstacle>().carving = false;
    }

    public void SlendrinaSpawn()
    {
        if (PlayerPrefs.GetInt("Teddied") != 1 && PlayerPrefs.GetInt("SlendrinaEnemy") == 1)
        {
            Slendrina.SetActive(true);
            Slendrina.transform.position = SlendrinaStartPos.position;
            Slendrina.GetComponent<AI_Slendrina>().EnemySpawn();
        }
    }

    public void SpawnGrandpa()
    {
        Grandpa.GetComponent<AI_Grandpa>().IsWalking = false;
        Grandpa.GetComponent<AI_Grandpa>().IsIdle = false;
        Grandpa.GetComponent<AI_Grandpa>().NeedsToBirthTrap = false;
        Grandpa.GetComponent<AI_Grandpa>().IsSearching = false;
        Grandpa.GetComponent<AI_Grandpa>().IsChasing = false;
        Grandpa.GetComponent<AI_Grandpa>().UnSeenPlayer = false;
        Grandpa.GetComponent<AI_Grandpa>().SaunaLocked = false;
        Grandpa.GetComponent<AI_Grandpa>().IsFollowingSound = false;
        Grandpa.GetComponent<AI_Grandpa>().IsInSauna = false;
        Grandpa.GetComponent<AI_Grandpa>().IsDying = false;
        Grandpa.GetComponent<AI_Grandpa>().TimerInDangerSauna = 0f;
        Grandpa.GetComponent<AI_Grandpa>().TimerInSauna = 0f;
        Grandpa.GetComponent<AI_Grandpa>().ResetCertainTimer();
        Grandpa.GetComponent<AI_Grandpa>().PlayerClose = false;
        Grandpa.GetComponent<NavMeshAgent>().enabled = false;
        Grandpa.GetComponent<AI_Grandpa>().Anim.Play(Grandpa.GetComponent<AI_Grandpa>().Idle.name);
        Grandpa.GetComponent<AI_Grandpa>().Anim.GetComponent<ShootLogic>().Shooting = false;
        Grandpa.SetActive(true);
        MurderNoise2();
        SDeath.GrandpaIn = false;

        if (speedrunAdditionSpawnOn)
        {
            if (spawnSelected == 0f)
            {
                Grandpa.transform.position = Pos1Grandpa.position;
            }
            else if (spawnSelected == 1f)
            {
                Grandpa.transform.position = Pos2Grandpa.position;
            }
            else if (spawnSelected == 2f)
            {
                Grandpa.transform.position = Pos3Grandpa.position;
            }
            else if (spawnSelected == 3f)
            {
                Grandpa.transform.position = Pos4Grandpa.position;
            }
            speedrunAdditionSpawnOn = false;
        }
        else if (SpawnCheck.Floor1)
        {
            int num = Random.Range(1, 3);
            if (num == 1)
            {
                Grandpa.transform.position = Pos2Grandpa.position;
            }
            else if (num == 2)
            {
                Grandpa.transform.position = Pos4Grandpa.position;
            }
        }
        else if (SpawnCheck.Floor2)
        {
            int num = Random.Range(1, 4);
            if (num == 1)
            {
                Grandpa.transform.position = Pos1Grandpa.position;
            }
            else if (num == 2)
            {
                Grandpa.transform.position = Pos3Grandpa.position;
            }
            else if (num == 3)
            {
                Grandpa.transform.position = Pos4Grandpa.position;
            }
        }
        else if (SpawnCheck.CellarFloor)
        {
            int num = Random.Range(1, 4);
            if (num == 1)
            {
                Grandpa.transform.position = Pos1Grandpa.position;
            }
            else if (num == 2)
            {
                Grandpa.transform.position = Pos2Grandpa.position;
            }
            else if (num == 3)
            {
                Grandpa.transform.position = Pos4Grandpa.position;
            }
        }
        else if (SpawnCheck.OldHouseFloor)
        {
            int num = Random.Range(1, 4);
            if (num == 1)
            {
                Grandpa.transform.position = Pos1Grandpa.position;
            }
            else if (num == 2)
            {
                Grandpa.transform.position = Pos3Grandpa.position;
            }
            else if (num == 3)
            {
                Grandpa.transform.position = Pos2Grandpa.position;
            }
        }

        GrandpaKilled = false;
        TimerGrandpaRecover = 0f;
        Grandpa.GetComponent<AI_Grandpa>().IsBlind = false;
        Grandpa.GetComponent<AI_Grandpa>().PepperedEnemy = false;
        Grandpa.GetComponent<AI_Grandpa>().EnemyVision.IsChasing = false;
        Grandpa.GetComponent<NavMeshAgent>().enabled = true;
        Grandpa.GetComponent<AI_Grandpa>().EnemyVision.enabled = true;
        Grandpa.GetComponent<AI_Grandpa>().CaughtPlayer = false;
        EF2.InWater = false;
        Grandpa.GetComponent<AI_Grandpa>().ChooseWaypoint();
        Grandpa.GetComponent<AI_Grandpa>().Anim.GetComponent<EnemyFootstep>().CurrentGround = 1f;

        if (PlayerPrefs.GetInt("Grandpa") == 2)
        {
            WC.RevSH2();
        }
    }

    public void SpawnGranny()
    {
        Granny.GetComponent<AI_Granny>().IsWalking = false;
        Granny.GetComponent<AI_Granny>().IsIdle = false;
        Granny.GetComponent<AI_Granny>().NeedsToBirthTrap = false;
        Granny.GetComponent<AI_Granny>().IsSearching = false;
        Granny.GetComponent<AI_Granny>().IsChasing = false;
        Granny.GetComponent<AI_Granny>().UnSeenPlayer = false;
        Granny.GetComponent<AI_Granny>().SaunaLocked = false;
        Granny.GetComponent<AI_Granny>().IsFollowingSound = false;
        Granny.GetComponent<AI_Granny>().IsInSauna = false;
        Granny.GetComponent<AI_Granny>().IsDying = false;
        Granny.GetComponent<AI_Granny>().TimerInDangerSauna = 0f;
        Granny.GetComponent<AI_Granny>().TimerInSauna = 0f;
        Granny.GetComponent<AI_Granny>().ResetCertainTimer();
        Granny.GetComponent<AI_Granny>().PlayerClose = false;
        Granny.GetComponent<NavMeshAgent>().enabled = false;
        Granny.GetComponent<AI_Granny>().Anim.Play(Granny.GetComponent<AI_Granny>().Idle.name);
        Granny.SetActive(true);
        SDeath.GrannyIn = false;
        MurderNoise1();

        if (speedrunAdditionSpawnOn)
        {
            if (spawnSelected == 0f)
            {
                Granny.transform.position = Pos1Granny.position;
            }
            else if (spawnSelected == 1f)
            {
                Granny.transform.position = Pos2Granny.position;
            }
            else if (spawnSelected == 2f)
            {
                Granny.transform.position = Pos3Granny.position;
            }
            else if (spawnSelected == 3f)
            {
                Granny.transform.position = Pos4Granny.position;
            }
            speedrunAdditionSpawnOn = false;
        }
        else if (SpawnCheck.Floor1)
        {
            int num = Random.Range(1, 3);
            if (num == 1)
            {
                Granny.transform.position = Pos2Granny.position;
            }
            else if (num == 2)
            {
                Granny.transform.position = Pos4Granny.position;
            }
        }
        else if (SpawnCheck.Floor2)
        {
            int num = Random.Range(1, 4);
            if (num == 1)
            {
                Granny.transform.position = Pos1Granny.position;
            }
            else if (num == 2)
            {
                Granny.transform.position = Pos3Granny.position;
            }
            else if (num == 3)
            {
                Granny.transform.position = Pos4Granny.position;
            }
        }
        else if (SpawnCheck.CellarFloor)
        {
            int num = Random.Range(1, 4);
            if (num == 1)
            {
                Granny.transform.position = Pos1Granny.position;
            }
            else if (num == 2)
            {
                Granny.transform.position = Pos2Granny.position;
            }
            else if (num == 3)
            {
                Granny.transform.position = Pos4Granny.position;
            }
        }
        else if (SpawnCheck.OldHouseFloor)
        {
            int num = Random.Range(1, 4);
            if (num == 1)
            {
                Granny.transform.position = Pos1Granny.position;
            }
            else if (num == 2)
            {
                Granny.transform.position = Pos2Granny.position;
            }
            else if (num == 3)
            {
                Granny.transform.position = Pos3Granny.position;
            }
        }

        GrannyKilled = false;
        TimerGrannyRecover = 0f;
        Granny.GetComponent<AI_Granny>().IsBlind = false;
        Granny.GetComponent<AI_Granny>().PepperedEnemy = false;
        EF1.InWater = false;
        Granny.GetComponent<AI_Granny>().EnemyVision.IsChasing = false;
        Granny.GetComponent<NavMeshAgent>().enabled = true;
        Granny.GetComponent<AI_Granny>().EnemyVision.enabled = true;
        Granny.GetComponent<AI_Granny>().CaughtPlayer = false;
        Granny.GetComponent<AI_Granny>().ChooseWaypoint();
        Granny.GetComponent<AI_Granny>().Anim.GetComponent<EnemyFootstep>().CurrentGround = 1f;
        Granny.GetComponent<AI_Granny>().AtDishes = false;
    }

    private void Start()
    {
        if (PlayerPrefs.GetInt("Granny") == 0 && PlayerPrefs.GetInt("Diff") != 3 && PlayerPrefs.GetInt("Diff") != 4 && PlayerPrefs.GetInt("Diff") != 5)
        {
            GrannyStuff.SetActive(false);
        }
        if (PlayerPrefs.GetInt("Grandpa") == 0)
        {
            GrandpaStuff.SetActive(false);
        }

        Grandpa.SetActive(false);
        Granny.SetActive(false);
        MomCrawl.SetActive(false);
        MomSpider.SetActive(false);
        MomSpider.transform.position = MomSpiderPosSend.position;
        MomBody.transform.localPosition = PositionSpawnMom.localPosition;

        if (PlayerPrefs.GetInt("Grandpa") == 1)
        {
            CanePBed.SetActive(true);
        }
    }

    public void StartCrawlingMom()
    {
        MomBody.SetActive(false);
        MomCrawl.SetActive(true);
        ActivateTriggers.SetActive(false);
    }

    private IEnumerator TimerFreeze()
    {
        yield return new WaitForSeconds(3f);
        SpiderKey.SetActive(true);
        SpiderKey.transform.parent = null;
        DollFreezeMom.SetActive(true);
        DollFreezeMom.transform.parent = null;
        MomFullBody.SetActive(false);
    }

    private void Update()
    {
        if (ActivateTriggers.activeSelf)
        {
            if (FallingHolder.isFalling)
            {
            }
        }

        if (GrannyKilled)
        {
            TimerGrannyRecover += Time.deltaTime;
            if (TimerGrannyRecover >= MaxTimerRecoverGranny)
            {
                TimerGrannyRecover = 0f;
                GrannyKilled = false;
                SpawnGranny();
            }
        }
        else
        {
            TimerGrannyRecover = 0f;
        }

        if (GrandpaKilled)
        {
            TimerGrandpaRecover += Time.deltaTime;
            if (TimerGrandpaRecover >= MaxTimerRecoverGrandpa)
            {
                TimerGrandpaRecover = 0f;
                GrandpaKilled = false;
                SpawnGrandpa();
            }
        }
        else
        {
            TimerGrandpaRecover = 0f;
        }

        if (GrandpaBed.activeSelf)
        {
            TimerInBed += Time.deltaTime;
            if (TimerInBed >= MaxBedSleep)
            {
                GrandpaBed.SetActive(false);
                Grandpa.GetComponent<AI_Grandpa>().IsBlind = false;
                MurderNoise2();
                Grandpa.SetActive(true);
                Grandpa.GetComponent<AI_Grandpa>().ChooseWaypoint();
            }
        }
        else
        {
            TimerInBed = 0f;
        }

        ShotgunGrandpaBed.SetActive(ShotgunGrandpa.activeSelf);

        if (CrossbowHand.activeSelf)
        {
            Granny.GetComponent<AI_Granny>().Crossbow.SetActive(false);
        }

        if (PepperHand.activeSelf)
        {
            Granny.GetComponent<AI_Granny>().Spray.SetActive(false);
        }
    }
}