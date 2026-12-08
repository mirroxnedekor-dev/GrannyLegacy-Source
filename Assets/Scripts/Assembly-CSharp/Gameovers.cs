// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Gameovers : MonoBehaviour
{
    public GameObject Scene1;
    public GameObject Scene2;
    public GameObject Scene3;
    public GameObject Scene4;
    public Animation RoboAnim;
    public GameObject Sensors;
    public GameObject GrannyCar;
    public Transform Car;
    public Transform CarRepos;
    public Animation Door;
    public GameObject GrannyThere;
    public GameObject Granpa;
    public Transform PosGrannyStairs;
    public Transform PosGrannyEnd_Backyard;
    public Transform PosGrannyEnd_Attic;
    public Transform PosGrandpaStairs;
    public Transform PosGrandpaEnd_Basement;
    public Transform PosGrandpaEnd_Basement_2;
    public Transform PosGrandpaEnd_Backyard;
    public Transform PosGrandpaEnd_Garage;
    public Transform PosGrandpaEnd_Robot;
    public GameObject BG;
    public GameObject OldB;
    public bool Fadin;
    public Image Black;
    public Color BlackColor;
    public bool AbleBlack;
    public float Speed = 2f;
    public float Speed2 = 1.5f;
    public GameObject TextEnd;
    public GameObject BGN;
    public GameObject MainUIElem;
    public GameObject MomSpiderDeactivate;
    public Transform HeadAtticGO;
    public Transform HeadGarageGO;
    public Transform HeadBasementGO;
    public Transform HeadBasementGO_2;
    public Transform HeadRobotGO;
    public Transform HeadBackyardGO;
    public Renderer[] GrannyWPs;
    public GameObject Oldteeth;
    public GameObject Creepyteeth;
    public ScreenEffects SE;
    private float _lastBlackAlpha = -1f;

    public void BasementSwitchGrandpaPosition()
    {
        Granpa.GetComponent<AI_Grandpa>().enabled = true;
        Granpa.GetComponent<AI_Grandpa>().SetNewBoneControllerStare(HeadBasementGO_2);
        Granpa.GetComponent<AI_Grandpa>().enabled = false;
        Granpa.GetComponent<AI_Grandpa>().BC.enabled = true;
        Granpa.transform.position = PosGrandpaEnd_Basement_2.position;
        Granpa.transform.rotation = PosGrandpaEnd_Basement_2.rotation;
    }

    public void DisableGrannyWPs()
    {
        foreach (Renderer wp in GrannyWPs)
        {
            wp.enabled = false;
        }
    }

    private IEnumerator EndOver()
    {
        yield return new WaitForSeconds(2f);
        TextEnd.SetActive(true);
        yield return new WaitForSeconds(4f);
        TextEnd.GetComponent<Image>().CrossFadeAlpha(0f, 1.5f, false);
        yield return new WaitForSeconds(3.5f);
        SceneManager.LoadScene("Menu");
    }

    public void EndProcess()
    {
        StartCoroutine(EndOver());
    }

    public void GameOverCall()
    {
        GameObject obj1 = GameObject.Find("GrannyFreezeDoll(Clone)");
        if (obj1 != null)
        {
            Destroy(obj1);
        }

        GameObject obj2 = GameObject.Find("GrandpaFreezeDoll(Clone)");
        if (obj2 != null)
        {
            Destroy(obj2);
        }

        GameObject obj3 = GameObject.Find("Shotgun(Clone)");
        if (obj3 != null)
        {
            Destroy(obj3);
        }

        GameObject obj4 = GameObject.Find("GrannyRagdoll(Clone)");
        if (obj4 != null)
        {
            Destroy(obj4);
        }

        GameObject obj5 = GameObject.Find("GranpaRagdoll(Clone)");
        if (obj5 != null)
        {
            Destroy(obj5);
        }

        GrannyThere.SetActive(false);
        Granpa.SetActive(false);
        OldB.SetActive(false);
        Black.gameObject.SetActive(true);
        BG.SetActive(false);
        AbleBlack = true;
        MomSpiderDeactivate.SetActive(false);
        StartCoroutine(GameOverStart());
        RenderSettings.fog = false;
        MainUIElem.SetActive(false);
    }

    private IEnumerator GameOverStart()
    {
        yield return new WaitForSeconds(0f);

        if (PlayerPrefs.GetInt("Granny") != 1 &&
            PlayerPrefs.GetInt("Diff") != 3 &&
            PlayerPrefs.GetInt("Diff") != 4 &&
            PlayerPrefs.GetInt("Diff") != 5)
        {
            SceneManager.LoadScene("Menu");
        }
        else
        {
            int which = PlayerPrefs.GetInt("GameOverWhich");

            if (which == 0)
            {
                GrannyThere.SetActive(true);
                GrannyThere.GetComponent<AI_Granny>().EnemyVision.enabled = false;
                GrannyThere.GetComponent<AI_Granny>().Agent.enabled = false;
                GrannyThere.GetComponent<AI_Granny>().Anim.Play(GrannyThere.GetComponent<AI_Granny>().Idle.name);
                GrannyThere.GetComponent<AI_Granny>().enabled = false;
                GrannyThere.transform.position = PosGrannyStairs.position;
                GrannyThere.transform.rotation = PosGrannyStairs.rotation;
                Oldteeth.SetActive(false);
                Creepyteeth.SetActive(true);

                BGN.GetComponent<BGManager>().InAttic = false;
                BGN.GetComponent<BGManager>().InCellar = false;
                BGN.GetComponent<BGManager>().InHouse = false;
                BGN.GetComponent<BGManager>().InOutside = false;
                BGN.GetComponent<BGManager>().CellarMusic.gameObject.SetActive(false);

                Door["SmallDoorOpen_0"].speed = 10f;
                Door.Play("SmallDoorOpen_0");
                Scene1.SetActive(true);
                PlayerPrefs.SetInt("GameOverWhich", 1);

                if (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2)
                {
                    Granpa.SetActive(true);
                    Granpa.GetComponent<AI_Grandpa>().EnemyVision.enabled = false;
                    Granpa.GetComponent<AI_Grandpa>().Agent.enabled = false;
                    Granpa.GetComponent<AI_Grandpa>().Anim.Play(Granpa.GetComponent<AI_Grandpa>().Idle.name);
                    Granpa.GetComponent<AI_Grandpa>().SetNewBoneControllerStare(HeadBasementGO);
                    Granpa.GetComponent<AI_Grandpa>().enabled = false;
                    Granpa.GetComponent<AI_Grandpa>().BC.enabled = true;

                    if (PlayerPrefs.GetInt("Grandpa") == 1)
                    {
                        Granpa.GetComponent<AI_Grandpa>().Cane.SetActive(true);
                    }
                    else if (PlayerPrefs.GetInt("Grandpa") == 2)
                    {
                        Granpa.GetComponent<AI_Grandpa>().Shotgun.SetActive(true);
                    }

                    Granpa.transform.position = PosGrandpaEnd_Basement.position;
                    Granpa.transform.rotation = PosGrandpaEnd_Basement.rotation;
                }
            }
            else if (which == 1)
            {
                Scene2.SetActive(true);
                GrannyThere.SetActive(true);
                GrannyThere.GetComponent<AI_Granny>().EnemyVision.enabled = false;
                GrannyThere.GetComponent<AI_Granny>().Agent.enabled = false;
                GrannyThere.GetComponent<AI_Granny>().enabled = false;
                GrannyThere.transform.position = PosGrannyEnd_Backyard.position;
                GrannyThere.transform.rotation = PosGrannyEnd_Backyard.rotation;
                Oldteeth.SetActive(false);
                Creepyteeth.SetActive(true);
                DisableGrannyWPs();

                BGN.GetComponent<BGManager>().InAttic = false;
                BGN.GetComponent<BGManager>().InCellar = false;
                BGN.GetComponent<BGManager>().InHouse = false;
                BGN.GetComponent<BGManager>().InOutside = false;
                BGN.GetComponent<BGManager>().CellarMusic.gameObject.SetActive(false);

                PlayerPrefs.SetInt("GameOverWhich", 2);

                if (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2)
                {
                    Granpa.SetActive(true);
                    Granpa.GetComponent<AI_Grandpa>().EnemyVision.enabled = false;
                    Granpa.GetComponent<AI_Grandpa>().Agent.enabled = false;
                    Granpa.GetComponent<AI_Grandpa>().Anim.Play(Granpa.GetComponent<AI_Grandpa>().Idle.name);
                    Granpa.GetComponent<AI_Grandpa>().SetNewBoneControllerStare(HeadBackyardGO);
                    Granpa.GetComponent<AI_Grandpa>().enabled = false;
                    Granpa.GetComponent<AI_Grandpa>().BC.enabled = true;

                    if (PlayerPrefs.GetInt("Grandpa") == 1)
                    {
                        Granpa.GetComponent<AI_Grandpa>().Cane.SetActive(true);
                    }
                    else if (PlayerPrefs.GetInt("Grandpa") == 2)
                    {
                        Granpa.GetComponent<AI_Grandpa>().Shotgun.SetActive(true);
                    }

                    Granpa.transform.position = PosGrandpaEnd_Backyard.position;
                    Granpa.transform.rotation = PosGrandpaEnd_Backyard.rotation;
                }
            }
            else if (which == 2)
            {
                Sensors.SetActive(false);
                Car.position = CarRepos.position;
                Scene3.SetActive(true);

                BGN.GetComponent<BGManager>().InAttic = false;
                BGN.GetComponent<BGManager>().InCellar = false;
                BGN.GetComponent<BGManager>().InHouse = true;
                BGN.GetComponent<BGManager>().InOutside = false;
                BGN.GetComponent<BGManager>().CellarMusic.gameObject.SetActive(false);

                PlayerPrefs.SetInt("GameOverWhich", 3);

                if (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2)
                {
                    Granpa.SetActive(true);
                    Granpa.GetComponent<AI_Grandpa>().EnemyVision.enabled = false;
                    Granpa.GetComponent<AI_Grandpa>().Agent.enabled = false;
                    Granpa.GetComponent<AI_Grandpa>().Anim.Play(Granpa.GetComponent<AI_Grandpa>().Idle.name);
                    Granpa.GetComponent<AI_Grandpa>().SetNewBoneControllerStare(HeadGarageGO);
                    Granpa.GetComponent<AI_Grandpa>().enabled = false;
                    Granpa.GetComponent<AI_Grandpa>().BC.enabled = true;

                    if (PlayerPrefs.GetInt("Grandpa") == 1)
                    {
                        Granpa.GetComponent<AI_Grandpa>().Cane.SetActive(true);
                    }
                    else if (PlayerPrefs.GetInt("Grandpa") == 2)
                    {
                        Granpa.GetComponent<AI_Grandpa>().Shotgun.SetActive(true);
                    }

                    Granpa.transform.position = PosGrandpaEnd_Garage.position;
                    Granpa.transform.rotation = PosGrandpaEnd_Garage.rotation;
                }
            }
            else if (which == 3)
            {
                if (PlayerPrefs.GetInt("Grandpa") == 1)
                {
                    Granpa.SetActive(true);
                    Granpa.GetComponent<AI_Grandpa>().EnemyVision.enabled = false;
                    Granpa.GetComponent<AI_Grandpa>().Agent.enabled = false;
                    Granpa.GetComponent<AI_Grandpa>().Anim.Play(Granpa.GetComponent<AI_Grandpa>().Idle.name);
                    Granpa.GetComponent<AI_Grandpa>().SetNewBoneControllerStare(HeadAtticGO);
                    Granpa.GetComponent<AI_Grandpa>().enabled = false;
                    Granpa.GetComponent<AI_Grandpa>().BC.enabled = true;
                    Granpa.GetComponent<AI_Grandpa>().Cane.SetActive(true);
                    Granpa.transform.position = PosGrandpaStairs.position;
                    Granpa.transform.rotation = PosGrandpaStairs.rotation;
                }
                else if (PlayerPrefs.GetInt("Grandpa") == 2)
                {
                    Granpa.SetActive(true);
                    Granpa.GetComponent<AI_Grandpa>().EnemyVision.enabled = false;
                    Granpa.GetComponent<AI_Grandpa>().Agent.enabled = false;
                    Granpa.GetComponent<AI_Grandpa>().Anim.Play(Granpa.GetComponent<AI_Grandpa>().Idle.name);
                    Granpa.GetComponent<AI_Grandpa>().SetNewBoneControllerStare(HeadAtticGO);
                    Granpa.GetComponent<AI_Grandpa>().enabled = false;
                    Granpa.GetComponent<AI_Grandpa>().BC.enabled = true;
                    Granpa.GetComponent<AI_Grandpa>().Shotgun.SetActive(true);
                    Granpa.transform.position = PosGrandpaStairs.position;
                    Granpa.transform.rotation = PosGrandpaStairs.rotation;
                }

                Scene4.SetActive(true);
                GrannyThere.SetActive(true);
                GrannyThere.GetComponent<AI_Granny>().EnemyVision.enabled = false;
                GrannyThere.GetComponent<AI_Granny>().Agent.enabled = false;
                GrannyThere.GetComponent<AI_Granny>().Anim.Play("GameOver_AtticPush");
                GrannyThere.GetComponent<AI_Granny>().enabled = false;
                GrannyThere.transform.position = PosGrannyEnd_Attic.position;
                GrannyThere.transform.rotation = PosGrannyEnd_Attic.rotation;
                Oldteeth.SetActive(false);
                Creepyteeth.SetActive(true);
                DisableGrannyWPs();

                BGN.GetComponent<BGManager>().InAttic = false;
                BGN.GetComponent<BGManager>().InCellar = false;
                BGN.GetComponent<BGManager>().InHouse = false;
                BGN.GetComponent<BGManager>().InOutside = false;
                BGN.GetComponent<BGManager>().CellarMusic.gameObject.SetActive(false);

                PlayerPrefs.SetInt("GameOverWhich", 4);
            }
            else if (which == 4)
            {
                if (PlayerPrefs.GetInt("Extras") != 1)
                {
                    GrannyThere.SetActive(true);
                    GrannyThere.GetComponent<AI_Granny>().EnemyVision.enabled = false;
                    GrannyThere.GetComponent<AI_Granny>().Agent.enabled = false;
                    GrannyThere.GetComponent<AI_Granny>().Anim.Play(GrannyThere.GetComponent<AI_Granny>().Idle.name);
                    GrannyThere.GetComponent<AI_Granny>().enabled = false;
                    GrannyThere.transform.position = PosGrannyStairs.position;
                    GrannyThere.transform.rotation = PosGrannyStairs.rotation;

                    BGN.GetComponent<BGManager>().InAttic = false;
                    BGN.GetComponent<BGManager>().InCellar = false;
                    BGN.GetComponent<BGManager>().InHouse = false;
                    BGN.GetComponent<BGManager>().InOutside = false;
                    BGN.GetComponent<BGManager>().CellarMusic.gameObject.SetActive(false);

                    Door["SmallDoorOpen_0"].speed = 10f;
                    Door.Play("SmallDoorOpen_0");
                    Scene1.SetActive(true);
                    PlayerPrefs.SetInt("GameOverWhich", 1);

                    if (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2)
                    {
                        Granpa.SetActive(true);
                        Granpa.GetComponent<AI_Grandpa>().EnemyVision.enabled = false;
                        Granpa.GetComponent<AI_Grandpa>().Agent.enabled = false;
                        Granpa.GetComponent<AI_Grandpa>().Anim.Play(Granpa.GetComponent<AI_Grandpa>().Idle.name);
                        Granpa.GetComponent<AI_Grandpa>().SetNewBoneControllerStare(HeadBasementGO);
                        Granpa.GetComponent<AI_Grandpa>().enabled = false;
                        Granpa.GetComponent<AI_Grandpa>().BC.enabled = true;

                        if (PlayerPrefs.GetInt("Grandpa") == 1)
                        {
                            Granpa.GetComponent<AI_Grandpa>().Cane.SetActive(true);
                        }
                        else if (PlayerPrefs.GetInt("Grandpa") == 2)
                        {
                            Granpa.GetComponent<AI_Grandpa>().Shotgun.SetActive(true);
                        }

                        Granpa.transform.position = PosGrandpaEnd_Basement.position;
                        Granpa.transform.rotation = PosGrandpaEnd_Basement.rotation;
                    }
                }
                else
                {
                    RoboAnim.Play("GameOverRobot");

                    BGN.GetComponent<BGManager>().InAttic = true;
                    BGN.GetComponent<BGManager>().InCellar = false;
                    BGN.GetComponent<BGManager>().InHouse = false;
                    BGN.GetComponent<BGManager>().InOutside = false;
                    BGN.GetComponent<BGManager>().CellarMusic.gameObject.SetActive(false);

                    PlayerPrefs.SetInt("GameOverWhich", 0);

                    if (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2)
                    {
                        Granpa.SetActive(true);
                        Granpa.GetComponent<AI_Grandpa>().EnemyVision.enabled = false;
                        Granpa.GetComponent<AI_Grandpa>().Agent.enabled = false;
                        Granpa.GetComponent<AI_Grandpa>().Anim.Play(Granpa.GetComponent<AI_Grandpa>().Idle.name);
                        Granpa.GetComponent<AI_Grandpa>().SetNewBoneControllerStare(HeadRobotGO);
                        Granpa.GetComponent<AI_Grandpa>().enabled = false;
                        Granpa.GetComponent<AI_Grandpa>().BC.enabled = true;

                        if (PlayerPrefs.GetInt("Grandpa") == 1)
                        {
                            Granpa.GetComponent<AI_Grandpa>().Cane.SetActive(true);
                        }
                        else if (PlayerPrefs.GetInt("Grandpa") == 2)
                        {
                            Granpa.GetComponent<AI_Grandpa>().Shotgun.SetActive(true);
                        }

                        Granpa.transform.position = PosGrandpaEnd_Robot.position;
                        Granpa.transform.rotation = PosGrandpaEnd_Robot.rotation;
                    }
                }
            }
        }

        GameObject prd = GameObject.Find("P_R_D(Clone)");
        if (prd != null)
        {
            Destroy(prd);
        }

        SE.V.intensity.value = 0f;
        SE.G.intensity.value = 0f;
        SE.Blinded = false;
    }

    private void Update()
    {
        if (!AbleBlack) return;

        if (Fadin) BlackColor.a = Mathf.Max(0f, BlackColor.a - Time.deltaTime * Speed);
        else BlackColor.a = Mathf.Min(1f, BlackColor.a + Time.deltaTime * Speed2);

        if (_lastBlackAlpha != BlackColor.a)
        {
            _lastBlackAlpha = BlackColor.a;
            Black.color = BlackColor;
        }
    }
}