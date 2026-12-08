// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;
using TMPro;

public class CarManager : MonoBehaviour
{
    public float WallHealth = 3f;
    public Texture2D Wall1;
    public Texture2D Wall2;
    public Texture2D Wall3;
    public Texture2D Wall1NM;
    public Texture2D Wall2NM;
    public Texture2D Wall3NM;
    public Renderer WallR;
    public GameObject CrashMotorHuv;
    public GameObject EngineStartSound;
    public GameObject EngineWave;
    public AudioSource EngineOffBacked;
    public AudioSource CarReverse;
    public AudioSource CarForward;
    public GameObject KeyInserted;
    public AudioSource FrontDamageWall;
    public GameObject MotorHuvDown;
    public GameObject CarHitTriggersKillGranny;
    public GameObject CarHitTriggersKillGranny1;
    public GameObject CarHitTriggersKillGranny2;
    public Animation PlayerHeadAnim;
    public Animation CarAnim;
    public HandlePuzzles Puzzles;
    public ParticleSystem DustEffect;
    public GameObject BrokenWallPieces;
    public GameObject EscapeMusicP1;
    public Escapes EscapeManager;
    public bool CarMoving;
    public bool Forward = true;
    public bool CarOn;
    public CarHide CarHide;
    public GameObject HandKeyCheck;
    public PickRay RayP;
    public bool SmashedWallFirst;
    public GameObject StartB;
    public GameObject ReverseB;
    public GameObject ForwardB;
    public GameObject CarGoes;
    public KeyCode StartKey = KeyCode.F;
    public KeyCode ReverseKey = KeyCode.S;
    public KeyCode ForwardKey = KeyCode.W;

    public void HitBack()
    {
        EngineOffBacked.Play();
        PlayerHeadAnim.CrossFade("HeadBackward");
    }

    public void HitWall()
    {
        if (WallHealth != 1f)
        {
            CrashMotorHuv.SetActive(true);
            MotorHuvDown.GetComponent<BoxCollider>().enabled = true;
            MotorHuvDown.GetComponent<Rigidbody>().isKinematic = false;
            MotorHuvDown.name = "MotorhuvIsDanger";
            PlayerHeadAnim.Play("HeadForward");
            DustEffect.Play();
            CarForward.Stop();
            FrontDamageWall.Play();
        }
        else
        {
            PlayerHeadAnim.Play("HeadForward");
            WallR.gameObject.SetActive(false);
            BrokenWallPieces.SetActive(true);
            EngineWave.SetActive(false);
            DustEffect.Play();
            FrontDamageWall.Play();
            CarForward.Stop();
            CarGoes.SetActive(true);
            CarHitTriggersKillGranny1.SetActive(false);
            CarHitTriggersKillGranny2.SetActive(false);
            EscapeManager.EscapeCar();
        }

        WallHealth -= 1f;
    }

    private IEnumerator TimerBackward(AnimationClip Clip)
    {
        CarAnim.Play(Clip.name);
        yield return new WaitForSeconds(Clip.length);
        CarMoving = false;
    }

    private IEnumerator TimerForward(AnimationClip Clip)
    {
        CarAnim.Play(Clip.name);
        yield return new WaitForSeconds(Clip.length);
        if (WallHealth != 0f)
        {
            CarMoving = false;
        }
    }

    private void Update()
    {
        CarHitTriggersKillGranny.SetActive(CarMoving);

        if (!CarHide.InCar)
        {
            ReverseB.SetActive(false);
            ForwardB.SetActive(false);
            StartB.SetActive(false);
        }
        else
        {
            if (!CarOn || CarMoving)
            {
                ReverseB.SetActive(false);
                ForwardB.SetActive(false);
            }
            else if (Forward)
            {
                ForwardB.SetActive(false);
                ReverseB.SetActive(true);
                if (Input.GetKeyDown(ReverseKey))
                {
                    CarMoving = true;
                    Forward = false;
                    string clipName;
                    if (!SmashedWallFirst)
                    {
                        SmashedWallFirst = true;
                        clipName = "CarReverse";
                    }
                    else
                    {
                        clipName = "CarReverse2";
                    }
                    StartCoroutine(TimerBackward(CarAnim.GetClip(clipName)));
                    CarReverse.Play();
                }
            }
            else
            {
                ForwardB.SetActive(true);
                ReverseB.SetActive(false);
                if (Input.GetKeyDown(ForwardKey))
                {
                    CarMoving = true;
                    Forward = true;
                    if (WallHealth == 1f)
                    {
                        StartCoroutine(TimerForward(CarAnim.GetClip("CarEscape")));
                        EscapeMusicP1.SetActive(true);
                        CarForward.Play();
                    }
                    else
                    {
                        StartCoroutine(TimerForward(CarAnim.GetClip("CarForward")));
                        CarForward.Play();
                    }
                }
            }

            if (!HandKeyCheck.activeSelf)
            {
                StartB.SetActive(false);
            }
            else
            {
                StartB.SetActive(true);
                if (Puzzles.PlacedEnginePart
                    && Puzzles.PlacedCarBattery
                    && Puzzles.usedSparkPlug
                    && Puzzles.openedPort
                    && Puzzles.SkruvEngine == 6f
                    && Puzzles.TankFuelled)
                {
                    if (Input.GetKeyDown(StartKey))
                    {
                        CarOn = true;
                        RayP.Drop1.SetActive(false);
                        KeyInserted.SetActive(true);
                        HandKeyCheck.SetActive(false);
                        EngineStartSound.SetActive(true);
                        EngineWave.SetActive(true);
                    }
                }
                else if (Input.GetKeyDown(StartKey))
                {
                    RayP.T_NeedShit.SetActive(true);
                    RayP.T_NeedShit.GetComponent<TMP_Text>().text = "I cannot start the car yet";
                    RayP.T_NeedShit.GetComponent<TextManager>().Add();
                }
            }
        }

        if (WallHealth == 3f)
        {
            if (PlayerPrefs.GetInt("Textures") == 1)
            {
                WallR.material.mainTexture = Wall1NM;
            }
            else if (PlayerPrefs.GetInt("Textures") == 0)
            {
                WallR.material.mainTexture = Wall1;
            }
        }
        else if (WallHealth == 2f)
        {
            if (PlayerPrefs.GetInt("Textures") == 1)
            {
                WallR.material.mainTexture = Wall2NM;
            }
            else if (PlayerPrefs.GetInt("Textures") == 0)
            {
                WallR.material.mainTexture = Wall2;
            }
        }
        else if (WallHealth == 1f)
        {
            if (PlayerPrefs.GetInt("Textures") == 1)
            {
                WallR.material.mainTexture = Wall3NM;
            }
            else if (PlayerPrefs.GetInt("Textures") == 0)
            {
                WallR.material.mainTexture = Wall3;
            }
        }
    }
}