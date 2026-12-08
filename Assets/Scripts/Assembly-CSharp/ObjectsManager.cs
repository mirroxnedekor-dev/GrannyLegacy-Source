// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class ObjectsManager : MonoBehaviour
{
    public GameObject AreaCover;
    public GameObject AreaCoverSubBasement;
    public GameObject ElectricCoil;
    public GameObject OmGiStuff;
    public GameObject[] ExtrasItems;
    public GameObject Preset1O;
    public GameObject Preset2O;
    public GameObject Preset3O;
    public GameObject Preset4O;
    public GameObject Preset5O;
    public GameObject Preset1First;
    public GameObject Preset2First;
    public GameObject Preset3First;
    public GameObject Preset4First;
    public GameObject BatteryPL1;
    public GameObject BatteryPL2;
    public GameObject BatteryPL3;
    public GameObject BatteryPL4;
    public GameObject BatteryPL5;
    public GameObject GuillotinePL1;
    public GameObject GuillotinePL2;
    public GameObject GuillotinePL3;
    public GameObject GuillotinePL4;
    public GameObject GuillotinePL5;
    public GameObject AllItemsMelon;
    public GameObject BatterysCodes;
    public GameObject MainItems;
    public GameObject CodePL1;
    public GameObject CodePL2;
    public GameObject CodePL3;
    public GameObject CodePL4;
    public GameObject CodePL5;
    public GameObject NumberPad1;
    public GameObject NumberPad2;
    public Transform[] PositionsNumberPad;
    public GameObject PaintingBedroom;
    public Transform PaintingBedroomRepos;
    public Transform ObjectResetPointOld;
    public Transform ObjResetPoint;
    public float NumberChoosen;
    public GameObject GrandpaVase;
    public Transform[] VasePositionsGrandpa;
    public GameObject Crossbow;
    public GameObject CrossbowOnly;
    public GameObject PTrap;
    public GameObject FTrap;
    public Transform[] SpawnsPoison;
    public GameObject AmmoThere;
    public GameObject TB1;
    public GameObject TB2;
    public GameObject TB3;
    public GameObject TB4;
    public Transform[] TB1_POSES;
    public Transform[] TB2_POSES;
    public Transform[] TB3_POSES;
    public Transform[] TB4_POSES;
    public GameObject Pieces;
    public GameObject FirstVer;
    public GameObject OldVer;
    public GameObject WeaponKeyP4OneFour;
    public GameObject CuttingPliersP2Old;
    public GameObject WPKeyFourCompartment;
    public float PresetChoosenCurrent;
    public Transform SetPic3ToSpotPos;
    public Transform SetPic4ToSpotPos;
    public Transform PicturePos_3;
    public Transform PicturePos_4_1;
    public Transform PicturePos_4_2;
    public Transform SetVaseToHousePos;
    public Transform SpiderCellarVasePos;
    public Transform SewerVasePos1;
    public Transform SewerVasePos2;
    public Transform SewerVasePos3;
    public Transform AtticVasePos1;
    public Transform AtticVasePos2;
    public Transform BackyardVasePos;
    public Transform CellarVasePos;
    public GameObject Seed_Main;
    public GameObject Seed_Extra;
    public GameObject Seed_17;
    public GameObject Seed_16;
    public GameObject Seed_15;
    public GameObject Seed_14;
    public GameObject Seed_13;
    public GameObject Seed_12;
    public GameObject Seed_11;
    public GameObject Seed_10;
    public GameObject SeedStuff;
    public GameObject[] DisableOneSevenObjects;
    public GameObject[] DisableOneSixObjects;
    public GameObject[] DisableOneFiveObjects;
    public GameObject[] DisableOneFourObjects;
    public GameObject[] DisableOneThreeObjects;
    public GameObject[] DisableOneTwoObjects;
    public GameObject[] DisableOneOneObjects;
    public GameObject[] DisableOneZeroObjects;
    public Transform PtrapSafe;
    public RemoteRat RemoteRatHang1;
    public RemoteRat RemoteRatHang2;
    public GameObject Spray;

    private void Start()
    {
        if (PlayerPrefs.GetInt("Extras") == 0)
        {
            OmGiStuff.SetActive(false);
            if (PlayerPrefs.GetInt("CURVERSION") == 8)
            {
                AllItemsMelon.SetActive(false);
                BatterysCodes.SetActive(false);
                MainItems.SetActive(true);
                if (PlayerPrefs.GetInt("FlashL") == 1)
                {
                    SeedStuff.SetActive(true);
                    Seed_Main.SetActive(true);
                }
            }
            else if (PlayerPrefs.GetInt("CURVERSION") == 7)
            {
                if (PlayerPrefs.GetInt("FlashL") == 1)
                {
                    SeedStuff.SetActive(true);
                    Seed_17.SetActive(true);
                    BatterysCodes.SetActive(false);
                    AllItemsMelon.SetActive(false);
                    MainItems.SetActive(true);
                    foreach (GameObject gameObject in DisableOneSevenObjects)
                    {
                        gameObject.SetActive(false);
                    }
                }
                else
                {
                    OldVer.SetActive(true);
                }

                SpiderCellarVasePos.position = SetVaseToHousePos.position;
                BackyardVasePos.position = SetVaseToHousePos.position;
            }
            else if (PlayerPrefs.GetInt("CURVERSION") == 6)
            {
                if (PlayerPrefs.GetInt("FlashL") == 1)
                {
                    SeedStuff.SetActive(true);
                    Seed_16.SetActive(true);
                    BatterysCodes.SetActive(false);
                    AllItemsMelon.SetActive(false);
                    MainItems.SetActive(true);
                    foreach (GameObject gameObject in DisableOneSevenObjects)
                    {
                        gameObject.SetActive(false);
                    }
                    foreach (GameObject gameObject in DisableOneSixObjects)
                    {
                        gameObject.SetActive(false);
                    }
                }
                else
                {
                    OldVer.SetActive(true);
                }

                SewerVasePos1.position = SetVaseToHousePos.position;
                SewerVasePos2.position = SetVaseToHousePos.position;
                SewerVasePos3.position = SetVaseToHousePos.position;
                SpiderCellarVasePos.position = SetVaseToHousePos.position;
                BackyardVasePos.position = SetVaseToHousePos.position;
            }
            else if (PlayerPrefs.GetInt("CURVERSION") == 5)
            {
                if (PlayerPrefs.GetInt("FlashL") == 1)
                {
                    SeedStuff.SetActive(true);
                    Seed_15.SetActive(true);
                    BatterysCodes.SetActive(false);
                    AllItemsMelon.SetActive(false);
                    MainItems.SetActive(true);
                    foreach (GameObject gameObject in DisableOneSevenObjects)
                    {
                        gameObject.SetActive(false);
                    }
                    foreach (GameObject gameObject in DisableOneSixObjects)
                    {
                        gameObject.SetActive(false);
                    }
                    foreach (GameObject gameObject in DisableOneFiveObjects)
                    {
                        gameObject.SetActive(false);
                    }
                }
                else
                {
                    OldVer.SetActive(true);
                }

                SewerVasePos1.position = SetVaseToHousePos.position;
                SewerVasePos2.position = SetVaseToHousePos.position;
                SewerVasePos3.position = SetVaseToHousePos.position;
                SpiderCellarVasePos.position = SetVaseToHousePos.position;
                BackyardVasePos.position = SetVaseToHousePos.position;
            }
            else if (PlayerPrefs.GetInt("CURVERSION") == 4)
            {
                if (PlayerPrefs.GetInt("FlashL") == 1)
                {
                    SeedStuff.SetActive(true);
                    Seed_14.SetActive(true);
                    BatterysCodes.SetActive(false);
                    AllItemsMelon.SetActive(false);
                    MainItems.SetActive(true);
                    foreach (GameObject gameObject in DisableOneSevenObjects)
                    {
                        gameObject.SetActive(false);
                    }
                    foreach (GameObject gameObject in DisableOneSixObjects)
                    {
                        gameObject.SetActive(false);
                    }
                    foreach (GameObject gameObject in DisableOneFiveObjects)
                    {
                        gameObject.SetActive(false);
                    }
                    foreach (GameObject gameObject in DisableOneFourObjects)
                    {
                        gameObject.SetActive(false);
                    }
                }
                else
                {
                    OldVer.SetActive(true);
                }

                PaintingBedroom.transform.position = PaintingBedroomRepos.position;
                PaintingBedroom.transform.rotation = PaintingBedroomRepos.rotation;
                AtticVasePos1.position = SetVaseToHousePos.position;
                AtticVasePos2.position = SetVaseToHousePos.position;
                SewerVasePos1.position = SetVaseToHousePos.position;
                SewerVasePos2.position = SetVaseToHousePos.position;
                SewerVasePos3.position = SetVaseToHousePos.position;
                SpiderCellarVasePos.position = SetVaseToHousePos.position;
                BackyardVasePos.position = SetVaseToHousePos.position;
            }
            else if (PlayerPrefs.GetInt("CURVERSION") == 3)
            {
                if (PlayerPrefs.GetInt("FlashL") == 1)
                {
                    SeedStuff.SetActive(true);
                    Seed_13.SetActive(true);
                    BatterysCodes.SetActive(false);
                    AllItemsMelon.SetActive(false);
                    MainItems.SetActive(true);
                    foreach (GameObject gameObject in DisableOneSevenObjects)
                    {
                        gameObject.SetActive(false);
                    }
                    foreach (GameObject gameObject in DisableOneSixObjects)
                    {
                        gameObject.SetActive(false);
                    }
                    foreach (GameObject gameObject in DisableOneFiveObjects)
                    {
                        gameObject.SetActive(false);
                    }
                    foreach (GameObject gameObject in DisableOneFourObjects)
                    {
                        gameObject.SetActive(false);
                    }
                    foreach (GameObject gameObject in DisableOneThreeObjects)
                    {
                        gameObject.SetActive(false);
                    }
                }
                else
                {
                    OldVer.SetActive(true);
                }

                PaintingBedroom.transform.position = PaintingBedroomRepos.position;
                PaintingBedroom.transform.rotation = PaintingBedroomRepos.rotation;
                AtticVasePos1.position = SetVaseToHousePos.position;
                AtticVasePos2.position = SetVaseToHousePos.position;
                SewerVasePos1.position = SetVaseToHousePos.position;
                SewerVasePos2.position = SetVaseToHousePos.position;
                SewerVasePos3.position = SetVaseToHousePos.position;
                SpiderCellarVasePos.position = SetVaseToHousePos.position;
                BackyardVasePos.position = SetVaseToHousePos.position;
            }
            else if (PlayerPrefs.GetInt("CURVERSION") == 2)
            {
                if (PlayerPrefs.GetInt("FlashL") == 1)
                {
                    SeedStuff.SetActive(true);
                    Seed_12.SetActive(true);
                    BatterysCodes.SetActive(false);
                    AllItemsMelon.SetActive(false);
                    MainItems.SetActive(true);
                    foreach (GameObject gameObject in DisableOneSevenObjects)
                    {
                        gameObject.SetActive(false);
                    }
                    foreach (GameObject gameObject in DisableOneSixObjects)
                    {
                        gameObject.SetActive(false);
                    }
                    foreach (GameObject gameObject in DisableOneFiveObjects)
                    {
                        gameObject.SetActive(false);
                    }
                    foreach (GameObject gameObject in DisableOneFourObjects)
                    {
                        gameObject.SetActive(false);
                    }
                    foreach (GameObject gameObject in DisableOneThreeObjects)
                    {
                        gameObject.SetActive(false);
                    }
                    foreach (GameObject gameObject in DisableOneTwoObjects)
                    {
                        gameObject.SetActive(false);
                    }
                }
                else
                {
                    OldVer.SetActive(true);
                }

                PaintingBedroom.transform.position = PaintingBedroomRepos.position;
                PaintingBedroom.transform.rotation = PaintingBedroomRepos.rotation;
                ObjResetPoint.position = ObjectResetPointOld.position;
                PicturePos_3.position = SetPic3ToSpotPos.position;
                PicturePos_4_1.position = SetPic4ToSpotPos.position;
                PicturePos_4_2.position = SetPic4ToSpotPos.position;
                AtticVasePos1.position = SetVaseToHousePos.position;
                AtticVasePos2.position = SetVaseToHousePos.position;
                SewerVasePos1.position = SetVaseToHousePos.position;
                SewerVasePos2.position = SetVaseToHousePos.position;
                SewerVasePos3.position = SetVaseToHousePos.position;
                SpiderCellarVasePos.position = SetVaseToHousePos.position;
                BackyardVasePos.position = SetVaseToHousePos.position;
            }
            else if (PlayerPrefs.GetInt("CURVERSION") == 1)
            {
                if (PlayerPrefs.GetInt("FlashL") == 1)
                {
                    SeedStuff.SetActive(true);
                    Seed_11.SetActive(true);
                    BatterysCodes.SetActive(false);
                    AllItemsMelon.SetActive(false);
                    MainItems.SetActive(true);
                    foreach (GameObject gameObject in DisableOneSevenObjects)
                    {
                        gameObject.SetActive(false);
                    }
                    foreach (GameObject gameObject in DisableOneSixObjects)
                    {
                        gameObject.SetActive(false);
                    }
                    foreach (GameObject gameObject in DisableOneFiveObjects)
                    {
                        gameObject.SetActive(false);
                    }
                    foreach (GameObject gameObject in DisableOneFourObjects)
                    {
                        gameObject.SetActive(false);
                    }
                    foreach (GameObject gameObject in DisableOneThreeObjects)
                    {
                        gameObject.SetActive(false);
                    }
                    foreach (GameObject gameObject in DisableOneTwoObjects)
                    {
                        gameObject.SetActive(false);
                    }
                    foreach (GameObject gameObject in DisableOneOneObjects)
                    {
                        gameObject.SetActive(false);
                    }
                }
                else
                {
                    OldVer.SetActive(true);
                }

                PaintingBedroom.transform.position = PaintingBedroomRepos.position;
                PaintingBedroom.transform.rotation = PaintingBedroomRepos.rotation;
                ObjResetPoint.position = ObjectResetPointOld.position;
                PicturePos_3.position = SetPic3ToSpotPos.position;
                PicturePos_4_1.position = SetPic4ToSpotPos.position;
                PicturePos_4_2.position = SetPic4ToSpotPos.position;
                AtticVasePos1.position = SetVaseToHousePos.position;
                AtticVasePos2.position = SetVaseToHousePos.position;
                SewerVasePos1.position = SetVaseToHousePos.position;
                SewerVasePos2.position = SetVaseToHousePos.position;
                SewerVasePos3.position = SetVaseToHousePos.position;
                SpiderCellarVasePos.position = SetVaseToHousePos.position;
                BackyardVasePos.position = SetVaseToHousePos.position;
            }
            else if (PlayerPrefs.GetInt("CURVERSION") == 0)
            {
                if (PlayerPrefs.GetInt("FlashL") != 1)
                {
                    FirstVer.SetActive(true);
                }
                else
                {
                    SeedStuff.SetActive(true);
                    Seed_10.SetActive(true);
                    BatterysCodes.SetActive(false);
                    AllItemsMelon.SetActive(false);
                    MainItems.SetActive(true);
                    foreach (GameObject gameObject in DisableOneSevenObjects)
                    {
                        gameObject.SetActive(false);
                    }
                    foreach (GameObject gameObject in DisableOneSixObjects)
                    {
                        gameObject.SetActive(false);
                    }
                    foreach (GameObject gameObject in DisableOneFiveObjects)
                    {
                        gameObject.SetActive(false);
                    }
                    foreach (GameObject gameObject in DisableOneFourObjects)
                    {
                        gameObject.SetActive(false);
                    }
                    foreach (GameObject gameObject in DisableOneThreeObjects)
                    {
                        gameObject.SetActive(false);
                    }
                    foreach (GameObject gameObject in DisableOneTwoObjects)
                    {
                        gameObject.SetActive(false);
                    }
                    foreach (GameObject gameObject in DisableOneOneObjects)
                    {
                        gameObject.SetActive(false);
                    }
                    foreach (GameObject gameObject in DisableOneZeroObjects)
                    {
                        gameObject.SetActive(false);
                    }
                }

                PaintingBedroom.transform.position = PaintingBedroomRepos.position;
                PaintingBedroom.transform.rotation = PaintingBedroomRepos.rotation;
                ObjResetPoint.position = ObjectResetPointOld.position;
                CellarVasePos.position = SetVaseToHousePos.position;
                PicturePos_3.position = SetPic3ToSpotPos.position;
                PicturePos_4_1.position = SetPic4ToSpotPos.position;
                PicturePos_4_2.position = SetPic4ToSpotPos.position;
                AtticVasePos1.position = SetVaseToHousePos.position;
                AtticVasePos2.position = SetVaseToHousePos.position;
                SewerVasePos1.position = SetVaseToHousePos.position;
                SewerVasePos2.position = SetVaseToHousePos.position;
                SewerVasePos3.position = SetVaseToHousePos.position;
                SpiderCellarVasePos.position = SetVaseToHousePos.position;
                BackyardVasePos.position = SetVaseToHousePos.position;
            }

            ElectricCoil.SetActive(false);
        }
        else
        {
            foreach (GameObject gameObject in ExtrasItems)
            {
                gameObject.SetActive(true);
            }

            MainItems.SetActive(true);
            AllItemsMelon.SetActive(false);
            BatterysCodes.SetActive(false);
            AreaCover.SetActive(false);
            AreaCoverSubBasement.SetActive(false);

            if (PlayerPrefs.GetInt("FlashL") == 1)
            {
                SeedStuff.SetActive(true);
                Seed_Extra.SetActive(true);
            }
        }

        AmmoThere.SetActive(true);

        if (PlayerPrefs.GetInt("Diff") == 0 || PlayerPrefs.GetInt("Diff") == 1)
        {
            Pieces.SetActive(true);
            int num = Random.Range(0, TB1_POSES.Length);
            int num2 = Random.Range(0, TB2_POSES.Length);
            int num3 = Random.Range(0, TB3_POSES.Length);
            int num4 = Random.Range(0, TB4_POSES.Length);

            TB1.transform.position = TB1_POSES[num].position;
            TB1.transform.rotation = TB1_POSES[num].rotation;

            TB2.transform.position = TB2_POSES[num2].position;
            TB2.transform.rotation = TB2_POSES[num2].rotation;

            TB3.transform.position = TB3_POSES[num3].position;
            TB3.transform.rotation = TB3_POSES[num3].rotation;

            TB4.transform.position = TB4_POSES[num4].position;
            TB4.transform.rotation = TB4_POSES[num4].rotation;
        }

        if (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2)
        {
            GrandpaVase.SetActive(true);
            int num5 = Random.Range(0, VasePositionsGrandpa.Length);
            GrandpaVase.transform.position = VasePositionsGrandpa[num5].position;
        }

        if (PlayerPrefs.GetInt("PresetChoosin") != 0)
        {
            if (PlayerPrefs.GetInt("PresetChoosin") == 1)
            {
                int num6 = Random.Range(0, 5);
                if (num6 == 0)
                {
                    BatteryPL1.SetActive(true);
                    CodePL1.SetActive(true);
                    GuillotinePL1.SetActive(true);
                    PlayerPrefs.SetInt("Preset", 1);
                    PlayerPrefs.Save();
                    Preset1First.SetActive(true);
                    Preset1O.SetActive(true);
                    PresetChoosenCurrent = 0f;
                }
                else if (num6 == 1)
                {
                    BatteryPL2.SetActive(true);
                    CodePL2.SetActive(true);
                    GuillotinePL2.SetActive(true);
                    PlayerPrefs.SetInt("Preset", 2);
                    PlayerPrefs.Save();
                    Preset2First.SetActive(true);
                    Preset2O.SetActive(true);
                    PresetChoosenCurrent = 1f;
                }
                else if (num6 == 2)
                {
                    BatteryPL3.SetActive(true);
                    CodePL3.SetActive(true);
                    GuillotinePL3.SetActive(true);
                    PlayerPrefs.SetInt("Preset", 3);
                    PlayerPrefs.Save();
                    Preset3First.SetActive(true);
                    Preset3O.SetActive(true);
                    PresetChoosenCurrent = 2f;
                }
                else if (num6 == 3)
                {
                    BatteryPL4.SetActive(true);
                    CodePL4.SetActive(true);
                    GuillotinePL4.SetActive(true);
                    PlayerPrefs.SetInt("Preset", 4);
                    PlayerPrefs.Save();
                    Preset4First.SetActive(true);
                    Preset4O.SetActive(true);
                    PresetChoosenCurrent = 3f;
                }
                else if (num6 == 4)
                {
                    BatteryPL5.SetActive(true);
                    CodePL5.SetActive(true);
                    GuillotinePL5.SetActive(true);
                    PlayerPrefs.SetInt("Preset", 0);
                    PlayerPrefs.Save();
                    Preset4First.SetActive(true);
                    Preset5O.SetActive(true);
                    PresetChoosenCurrent = 4f;
                }
            }
            else if (PlayerPrefs.GetInt("PresetChoosin") == 2)
            {
                BatteryPL1.SetActive(true);
                CodePL1.SetActive(true);
                GuillotinePL1.SetActive(true);
                PlayerPrefs.SetInt("Preset", 1);
                PlayerPrefs.Save();
                Preset1First.SetActive(true);
                Preset1O.SetActive(true);
                PresetChoosenCurrent = 0f;
            }
            else if (PlayerPrefs.GetInt("PresetChoosin") == 3)
            {
                BatteryPL2.SetActive(true);
                CodePL2.SetActive(true);
                GuillotinePL2.SetActive(true);
                PlayerPrefs.SetInt("Preset", 2);
                PlayerPrefs.Save();
                Preset2First.SetActive(true);
                Preset2O.SetActive(true);
                PresetChoosenCurrent = 1f;
            }
            else if (PlayerPrefs.GetInt("PresetChoosin") == 4)
            {
                BatteryPL3.SetActive(true);
                CodePL3.SetActive(true);
                GuillotinePL3.SetActive(true);
                PlayerPrefs.SetInt("Preset", 3);
                PlayerPrefs.Save();
                Preset3First.SetActive(true);
                Preset3O.SetActive(true);
                PresetChoosenCurrent = 2f;
            }
            else if (PlayerPrefs.GetInt("PresetChoosin") == 5)
            {
                BatteryPL4.SetActive(true);
                CodePL4.SetActive(true);
                GuillotinePL4.SetActive(true);
                PlayerPrefs.SetInt("Preset", 4);
                PlayerPrefs.Save();
                Preset4First.SetActive(true);
                Preset4O.SetActive(true);
                PresetChoosenCurrent = 3f;
            }
            else if (PlayerPrefs.GetInt("PresetChoosin") == 6)
            {
                BatteryPL5.SetActive(true);
                CodePL5.SetActive(true);
                GuillotinePL5.SetActive(true);
                PlayerPrefs.SetInt("Preset", 0);
                PlayerPrefs.Save();
                Preset1First.SetActive(true);
                Preset5O.SetActive(true);
                PresetChoosenCurrent = 4f;
            }
        }
        else if (PlayerPrefs.GetInt("Preset") == 0)
        {
            BatteryPL1.SetActive(true);
            CodePL1.SetActive(true);
            GuillotinePL1.SetActive(true);
            PlayerPrefs.SetInt("Preset", 1);
            PlayerPrefs.Save();
            Preset1First.SetActive(true);
            Preset1O.SetActive(true);
            PresetChoosenCurrent = 0f;
        }
        else if (PlayerPrefs.GetInt("Preset") == 1)
        {
            BatteryPL2.SetActive(true);
            CodePL2.SetActive(true);
            GuillotinePL2.SetActive(true);
            PlayerPrefs.SetInt("Preset", 2);
            PlayerPrefs.Save();
            Preset2First.SetActive(true);
            Preset2O.SetActive(true);
            PresetChoosenCurrent = 1f;
        }
        else if (PlayerPrefs.GetInt("Preset") == 2)
        {
            BatteryPL3.SetActive(true);
            CodePL3.SetActive(true);
            GuillotinePL3.SetActive(true);
            PlayerPrefs.SetInt("Preset", 3);
            PlayerPrefs.Save();
            Preset3First.SetActive(true);
            Preset3O.SetActive(true);
            PresetChoosenCurrent = 2f;
        }
        else if (PlayerPrefs.GetInt("Preset") == 3)
        {
            BatteryPL4.SetActive(true);
            CodePL4.SetActive(true);
            GuillotinePL4.SetActive(true);
            PlayerPrefs.SetInt("Preset", 4);
            PlayerPrefs.Save();
            Preset4First.SetActive(true);
            Preset4O.SetActive(true);
            PresetChoosenCurrent = 3f;
        }
        else if (PlayerPrefs.GetInt("Preset") == 4)
        {
            BatteryPL5.SetActive(true);
            CodePL5.SetActive(true);
            GuillotinePL5.SetActive(true);
            PlayerPrefs.SetInt("Preset", 0);
            PlayerPrefs.Save();
            Preset1First.SetActive(true);
            Preset5O.SetActive(true);
            PresetChoosenCurrent = 4f;
        }

        if (PositionsNumberPad.Length != 0)
        {
            int num7 = Random.Range(0, PositionsNumberPad.Length);
            NumberPad1.transform.position = PositionsNumberPad[num7].position;
            NumberPad1.transform.rotation = PositionsNumberPad[num7].rotation;
            NumberPad2.transform.position = PositionsNumberPad[num7].position;
            NumberPad2.transform.rotation = PositionsNumberPad[num7].rotation;
        }

        int num8 = Random.Range(0, 2);
        if (num8 == 0)
        {
            RemoteRatHang1.TheOne = true;
        }
        else if (num8 == 1)
        {
            RemoteRatHang2.TheOne = true;
        }

        if (PlayerPrefs.GetInt("GrannyWP") == 1 && PlayerPrefs.GetInt("Granny") == 1)
        {
            CrossbowOnly.SetActive(false);
        }
        if (PlayerPrefs.GetInt("GrannyWP") == 2 && PlayerPrefs.GetInt("Granny") == 1)
        {
            Spray.SetActive(false);
        }

        int curVer = PlayerPrefs.GetInt("CURVERSION");
        if ((curVer == 4 || curVer == 3) && PlayerPrefs.GetInt("FlashL") == 0)
        {
            if (CuttingPliersP2Old != null)
            {
                CuttingPliersP2Old.SetActive(PresetChoosenCurrent == 1f);
            }

            if (PresetChoosenCurrent == 3f && WeaponKeyP4OneFour != null)
            {
                GuillotinePL4.SetActive(false);
                WeaponKeyP4OneFour.SetActive(true);
                WPKeyFourCompartment.SetActive(false);
            }
        }
    }

    public void SwitchOneFourVersion()
    {
        GuillotinePL4.SetActive(false);
        WeaponKeyP4OneFour.SetActive(true);
        WPKeyFourCompartment.SetActive(false);
    }
}