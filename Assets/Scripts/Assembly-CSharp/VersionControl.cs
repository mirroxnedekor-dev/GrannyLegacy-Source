// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections.Generic;
using UnityEngine;

public class VersionControl : MonoBehaviour
{
    public GameObject Grid10;
    public GameObject Grid17;
    public GameObject AtticTree;
    public AudioClip W1;
    public AudioClip W2;
    public AudioClip W3;
    public AudioClip W4;
    public FootStep ST;
    public GameObject SpiderHatch;
    public GameObject Pepper;
    public GameObject Door;
    public GameObject RemoteLock;
    public GameObject RemoteDel;
    public GameObject BloodHand;
    public GameObject Window;
    public GameObject MomSwitch;
    public GameObject MomMoving;
    public EnemyController EC;
    public GameObject CardBoards;
    public GameObject Box1;
    public GameObject Box2;
    public GameObject Plank;
    public GameObject Pieces;
    public AI_Granny AI;
    public AI_Grandpa AI2;
    public Transform[] NavsGranny;
    public Transform[] NavsGrandpa;
    public GameObject CodesBatterys;
    public GameObject DoorAttic;
    public GameObject Screw;
    public GameObject GridBY;
    public GameObject[] DisableOneSixObjects;
    public GameObject[] DisableOneFiveObjects;
    public GameObject[] DisableOneFourObjects;
    public GameObject[] DisableOneThreeObjects;
    public GameObject[] DisableOneTwoObjects;
    public GameObject MeatDoor;
    public GameObject CodeP2;
    public GameObject BatteryP3;
    public Transform CodeSpawnP2;
    public Transform BatterySpawnP3;
    public GameObject PepperSprayDisable;
    public GameObject SmallDoorRemote;
    public GameObject RemotePart1;
    public GameObject RemotePart2;
    public GameObject SpecialLock;
    public GameObject EnginePartsCar;
    public ObjectsManager HO;
    public GameObject LeverMom;
    public GameObject CarControlsUI;
    public GameObject CuttingPliersP2;
    public Transform GrandpaSpawnPos4;
    public Vector3 NewGrandpaSpotPos4;
    public Transform GrandpaSpawnNav2;
    public Vector3 NewGrandpaNav2;
    public BackdoorManage BackdoorManag;
    public GameObject HoleGrid_Garage;
    public GameObject HoleGrid_Attic;
    public GameObject HoleGrid_BY;
    public GameObject MasterKeyMelonOFF;
    public GameObject PadlockKeyMelonOFF;
    public GameObject PadlockKeyMelonOFF2;
    public GameObject ButtonTeddyRoom;
    public Transform GrandpaSpawnPos1;
    public Transform GrandpaSpawnPos3;
    public Vector3 GrandpaSP1New;
    public Vector3 GrandpaSP3New;
    public GameObject WBox1;
    public GameObject WBox2;
    public Transform Nav4Grandpa;
    public GameObject YouCantEscapeText;

    public void RemoveNavGrandpa(string n)
    {
        AI2.Waypoints.RemoveAll(t => t != null && t.name == n);
    }

    public void RemoveNavGranny(string n)
    {
        AI.Waypoints.RemoveAll(t => t != null && t.name == n);
    }

    private void Start()
    {
        if (PlayerPrefs.GetInt("CURVERSION") == 0)
        {
            SpiderHatch.SetActive(false);
            Door.name = "SmallDoor";
            Pepper.SetActive(false);
            RemoteLock.SetActive(false);
            RemoteDel.SetActive(false);
            BloodHand.SetActive(false);
            BackdoorManag.enabled = false;
            BackdoorManag.gameObject.name = "BYDoorUnable";
            Window.transform.localEulerAngles = new Vector3(-90f, -87.73f, 88f);
            Window.name = "WindowNoBackyard";
            MomSwitch.SetActive(false);
            EC.Pos2Granny = EC.Pos1Granny;
            EC.Pos4Granny = EC.Pos3Granny;
            EC.Pos1Grandpa = EC.Pos2Grandpa;
            EC.Pos3Grandpa = EC.Pos2Grandpa;
            EC.Pos4Grandpa = EC.Pos2Grandpa;
            CardBoards.SetActive(false);
            Box1.SetActive(false);
            Box2.SetActive(false);
            Plank.SetActive(false);
            Pieces.SetActive(false);

            if (AI.Waypoints != null)
            {
                AI.Waypoints.Clear();
            }

            if (AI2.Waypoints != null)
            {
                AI2.Waypoints.Clear();
            }

            Screw.SetActive(false);

            if (AI.Waypoints == null)
            {
                AI.Waypoints = new List<Transform>();
            }

            if (AI2.Waypoints == null)
            {
                AI2.Waypoints = new List<Transform>();
            }

            foreach (Transform t in NavsGranny)
            {
                AI.Waypoints.Add(t);
            }

            foreach (Transform t in NavsGrandpa)
            {
                AI2.Waypoints.Add(t);
            }

            Nav4Grandpa.position = GrandpaSP1New;
            DoorAttic.SetActive(false);
            CodesBatterys.SetActive(false);
            WBox1.SetActive(false);
            WBox2.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("CURVERSION") == 1)
        {
            ST.S1 = W1;
            ST.S2 = W2;
            ST.S3 = W3;
            ST.S4 = W4;
            MomMoving.SetActive(false);
            Grid10.SetActive(false);
            SpiderHatch.SetActive(false);
            MeatDoor.name = "MeatDoorUnavailable";
            SmallDoorRemote.name = "SmallDoor";
            PepperSprayDisable.SetActive(false);

            foreach (GameObject obj in DisableOneSixObjects)
            {
                obj.SetActive(false);
            }

            foreach (GameObject obj in DisableOneFiveObjects)
            {
                obj.SetActive(false);
            }

            foreach (GameObject obj in DisableOneFourObjects)
            {
                obj.SetActive(false);
            }

            foreach (GameObject obj in DisableOneThreeObjects)
            {
                obj.SetActive(false);
            }

            foreach (GameObject obj in DisableOneTwoObjects)
            {
                obj.SetActive(false);
            }

            CarControlsUI.SetActive(false);
            RemotePart1.SetActive(false);
            RemotePart2.SetActive(false);
            EnginePartsCar.SetActive(false);
            SpecialLock.SetActive(false);
            LeverMom.SetActive(false);
            CodeP2.transform.position = CodeSpawnP2.transform.position;
            CodeP2.transform.rotation = CodeSpawnP2.transform.rotation;
            BatteryP3.transform.position = BatterySpawnP3.transform.position;
            BatteryP3.transform.rotation = BatterySpawnP3.transform.rotation;
            GridBY.name = "GridUnableToUse";
            GrandpaSpawnPos4.localPosition = NewGrandpaSpotPos4;
            GrandpaSpawnNav2.localPosition = NewGrandpaNav2;
            BackdoorManag.enabled = false;
            BackdoorManag.gameObject.name = "BYDoorUnable";
            BloodHand.SetActive(false);
            Window.transform.localEulerAngles = new Vector3(-90f, -87.73f, 88f);
            Window.name = "WindowNoBackyard";
            HoleGrid_Garage.SetActive(true);
            HoleGrid_Garage.gameObject.transform.parent = null;
            HoleGrid_Attic.SetActive(true);
            HoleGrid_Attic.gameObject.transform.parent = null;
            HoleGrid_BY.SetActive(true);
            HoleGrid_BY.gameObject.transform.parent = null;
            MasterKeyMelonOFF.SetActive(true);
            PadlockKeyMelonOFF.SetActive(true);
            PadlockKeyMelonOFF2.SetActive(true);
            ButtonTeddyRoom.SetActive(false);
            DoorAttic.SetActive(false);
            RemoveNavGranny("Nav11");
            RemoveNavGrandpa("Nav11");
            RemoveNavGranny("Nav15");
            RemoveNavGranny("Nav16");
            RemoveNavGrandpa("Nav8");
            RemoveNavGranny("Nav12");
            RemoveNavGrandpa("Nav4");
            GrandpaSpawnPos1.position = GrandpaSP1New;
            GrandpaSpawnPos3.position = GrandpaSP3New;
            Nav4Grandpa.position = GrandpaSP1New;
            WBox1.SetActive(false);
            WBox2.SetActive(false);
            Pieces.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("CURVERSION") == 2)
        {
            ST.S1 = W1;
            ST.S2 = W2;
            ST.S3 = W3;
            ST.S4 = W4;
            MomMoving.SetActive(false);
            Grid10.SetActive(false);
            SpiderHatch.SetActive(false);
            MeatDoor.name = "MeatDoorUnavailable";
            SmallDoorRemote.name = "SmallDoor";
            PepperSprayDisable.SetActive(false);

            foreach (GameObject obj in DisableOneSixObjects)
            {
                obj.SetActive(false);
            }

            foreach (GameObject obj in DisableOneFiveObjects)
            {
                obj.SetActive(false);
            }

            foreach (GameObject obj in DisableOneFourObjects)
            {
                obj.SetActive(false);
            }

            foreach (GameObject obj in DisableOneThreeObjects)
            {
                obj.SetActive(false);
            }

            foreach (GameObject obj in DisableOneTwoObjects)
            {
                obj.SetActive(false);
            }

            CarControlsUI.SetActive(false);
            RemotePart1.SetActive(false);
            RemotePart2.SetActive(false);
            EnginePartsCar.SetActive(false);
            SpecialLock.SetActive(false);
            LeverMom.SetActive(false);
            CodeP2.transform.position = CodeSpawnP2.transform.position;
            CodeP2.transform.rotation = CodeSpawnP2.transform.rotation;
            BatteryP3.transform.position = BatterySpawnP3.transform.position;
            BatteryP3.transform.rotation = BatterySpawnP3.transform.rotation;
            GridBY.name = "GridUnableToUse";
            GrandpaSpawnPos4.localPosition = NewGrandpaSpotPos4;
            GrandpaSpawnNav2.localPosition = NewGrandpaNav2;
            BackdoorManag.enabled = false;
            BackdoorManag.gameObject.name = "BYDoorUnable";
            BloodHand.SetActive(false);
            Window.transform.localEulerAngles = new Vector3(-90f, -87.73f, 88f);
            Window.name = "WindowNoBackyard";
            HoleGrid_Garage.SetActive(true);
            HoleGrid_Garage.gameObject.transform.parent = null;
            HoleGrid_BY.SetActive(true);
            HoleGrid_BY.gameObject.transform.parent = null;
            MasterKeyMelonOFF.SetActive(true);
            PadlockKeyMelonOFF.SetActive(true);
            PadlockKeyMelonOFF2.SetActive(true);
            RemoveNavGranny("Nav11");
            RemoveNavGrandpa("Nav11");
            RemoveNavGranny("Nav15");
            RemoveNavGranny("Nav16");
            RemoveNavGrandpa("Nav8");
            GrandpaSpawnPos1.position = GrandpaSP1New;
            GrandpaSpawnPos3.position = GrandpaSP3New;
            WBox1.SetActive(false);
            WBox2.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("CURVERSION") == 3)
        {
            ST.S1 = W1;
            ST.S2 = W2;
            ST.S3 = W3;
            ST.S4 = W4;
            MomMoving.SetActive(false);
            Grid10.SetActive(false);
            SpiderHatch.SetActive(false);
            MeatDoor.name = "MeatDoorUnavailable";
            SmallDoorRemote.name = "SmallDoor";
            PepperSprayDisable.SetActive(false);

            foreach (GameObject obj in DisableOneSixObjects)
            {
                obj.SetActive(false);
            }

            foreach (GameObject obj in DisableOneFiveObjects)
            {
                obj.SetActive(false);
            }

            foreach (GameObject obj in DisableOneFourObjects)
            {
                obj.SetActive(false);
            }

            foreach (GameObject obj in DisableOneThreeObjects)
            {
                obj.SetActive(false);
            }

            CarControlsUI.SetActive(false);
            RemotePart1.SetActive(false);
            RemotePart2.SetActive(false);
            EnginePartsCar.SetActive(false);
            SpecialLock.SetActive(false);
            LeverMom.SetActive(false);
            CodeP2.transform.position = CodeSpawnP2.transform.position;
            CodeP2.transform.rotation = CodeSpawnP2.transform.rotation;
            BatteryP3.transform.position = BatterySpawnP3.transform.position;
            BatteryP3.transform.rotation = BatterySpawnP3.transform.rotation;
            GridBY.name = "GridUnableToUse";
            GrandpaSpawnPos4.localPosition = NewGrandpaSpotPos4;
            GrandpaSpawnNav2.localPosition = NewGrandpaNav2;
            HoleGrid_Garage.SetActive(true);
            HoleGrid_Garage.gameObject.transform.parent = null;
            RemoveNavGranny("Nav11");
            RemoveNavGrandpa("Nav11");
            GrandpaSpawnPos1.position = GrandpaSP1New;
        }
        else if (PlayerPrefs.GetInt("CURVERSION") == 4)
        {
            ST.S1 = W1;
            ST.S2 = W2;
            ST.S3 = W3;
            ST.S4 = W4;
            MomMoving.SetActive(false);
            Grid10.SetActive(false);
            SpiderHatch.SetActive(false);
            MeatDoor.name = "MeatDoorUnavailable";
            SmallDoorRemote.name = "SmallDoor";
            PepperSprayDisable.SetActive(false);

            foreach (GameObject obj in DisableOneSixObjects)
            {
                obj.SetActive(false);
            }

            foreach (GameObject obj in DisableOneFiveObjects)
            {
                obj.SetActive(false);
            }

            foreach (GameObject obj in DisableOneFourObjects)
            {
                obj.SetActive(false);
            }

            CarControlsUI.SetActive(false);
            RemotePart1.SetActive(false);
            RemotePart2.SetActive(false);
            EnginePartsCar.SetActive(false);
            SpecialLock.SetActive(false);
            LeverMom.SetActive(false);
            CodeP2.transform.position = CodeSpawnP2.transform.position;
            CodeP2.transform.rotation = CodeSpawnP2.transform.rotation;
            BatteryP3.transform.position = BatterySpawnP3.transform.position;
            BatteryP3.transform.rotation = BatterySpawnP3.transform.rotation;
            GridBY.name = "GridUnableToUse";
            GrandpaSpawnPos4.localPosition = NewGrandpaSpotPos4;
            GrandpaSpawnNav2.localPosition = NewGrandpaNav2;
            YouCantEscapeText.SetActive(true);
        }
        else if (PlayerPrefs.GetInt("CURVERSION") == 5)
        {
            ST.S1 = W1;
            ST.S2 = W2;
            ST.S3 = W3;
            ST.S4 = W4;
            MomMoving.SetActive(false);
            Grid10.SetActive(false);
            SpiderHatch.SetActive(false);
            MeatDoor.name = "MeatDoorUnavailable";
            SmallDoorRemote.name = "SmallDoor";
            PepperSprayDisable.SetActive(false);

            foreach (GameObject obj in DisableOneSixObjects)
            {
                obj.SetActive(false);
            }

            foreach (GameObject obj in DisableOneFiveObjects)
            {
                obj.SetActive(false);
            }

            RemotePart1.SetActive(false);
            RemotePart2.SetActive(false);
            CodeP2.transform.position = CodeSpawnP2.transform.position;
            CodeP2.transform.rotation = CodeSpawnP2.transform.rotation;
            BatteryP3.transform.position = BatterySpawnP3.transform.position;
            BatteryP3.transform.rotation = BatterySpawnP3.transform.rotation;
            GridBY.name = "GridUnableToUse";
            GrandpaSpawnPos4.localPosition = NewGrandpaSpotPos4;
            GrandpaSpawnNav2.localPosition = NewGrandpaNav2;
        }
        else if (PlayerPrefs.GetInt("CURVERSION") == 6)
        {
            ST.S1 = W1;
            ST.S2 = W2;
            ST.S3 = W3;
            ST.S4 = W4;
            MomMoving.SetActive(false);
            Grid10.SetActive(false);
            SpiderHatch.SetActive(false);
            MeatDoor.name = "MeatDoorUnavailable";

            foreach (GameObject obj in DisableOneSixObjects)
            {
                obj.SetActive(false);
            }

            CodeP2.transform.position = CodeSpawnP2.transform.position;
            CodeP2.transform.rotation = CodeSpawnP2.transform.rotation;
            BatteryP3.transform.position = BatterySpawnP3.transform.position;
            BatteryP3.transform.rotation = BatterySpawnP3.transform.rotation;
            GridBY.name = "GridUnableToUse";
            GrandpaSpawnPos4.localPosition = NewGrandpaSpotPos4;
            GrandpaSpawnNav2.localPosition = NewGrandpaNav2;
        }
        else if (PlayerPrefs.GetInt("CURVERSION") == 7)
        {
            ST.S1 = W1;
            ST.S2 = W2;
            ST.S3 = W3;
            ST.S4 = W4;
            MomMoving.SetActive(false);
            Grid10.SetActive(false);
            SpiderHatch.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("CURVERSION") == 8)
        {
            Grid17.SetActive(false);
            Grid10.SetActive(false);
        }

        if (PlayerPrefs.GetInt("Extras") == 0)
        {
            AtticTree.SetActive(false);
        }
    }
}