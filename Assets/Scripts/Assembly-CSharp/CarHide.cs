// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using UnityEngine.UI;

public class CarHide : MonoBehaviour
{
    public PlayerStatus PlayerStatus;
    public bool InCar;
    public bool NearCar;
    public Image ButtonSprite;
    public Sprite InSprite;
    public Sprite OutSprite;
    public AudioSource Audio;
    public AudioClip GetIn;
    public AudioClip GetOut;
    public Transform PlayerNewPos;
    public GameObject Player;
    public GameObject OriginalCam;
    public GameObject CamInside;
    public GameObject CamHand;
    public float TimerAgain;
    public float MaxAgain = 2f;
    public FollowHand Handheld;
    public Canvas Canvas;
    public PickRay RayP;
    public CarManager CarShit;
    public PlayerStatus StatusPL;
    public Eyes_Granny GrannyEye;
    public Eyes_Grandpa GrandpaEye;
    public AI_Slendrina AISlendrina;

    public void GetOutM()
    {
        Player.SetActive(true);
        Handheld.Head = OriginalCam;
        TimerAgain = 0f;
        PlayerStatus.InCar = false;
        Player.transform.position = PlayerNewPos.position;
        Player.transform.rotation = PlayerNewPos.rotation;
        Canvas.enabled = true;
        Player.GetComponent<CrouchHolder>().StopCrouch();
        CamInside.SetActive(false);
        InCar = false;
        NearCar = false;
        Audio.PlayOneShot(GetOut);
        GrannyEye.PlayerSpotted = false;
        GrandpaEye.PlayerSpotted = false;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            NearCar = false;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            NearCar = true;
        }
    }

    private void Update()
    {
        if (MaxAgain > TimerAgain)
        {
            TimerAgain += Time.deltaTime;
            ButtonSprite.enabled = false;
        }
        else
        {
            ButtonSprite.enabled = true;
        }

        if (InCar)
        {
            ButtonSprite.sprite = OutSprite;
        }
        else
        {
            ButtonSprite.sprite = InSprite;
        }

        if (!NearCar || CarShit.CarMoving || StatusPL.IsJumpscared || StatusPL.Killed || !StatusPL.Player.GetComponent<CrouchHolder>().Starter || AISlendrina.PlayerCaughtAttention)
        {
            ButtonSprite.gameObject.SetActive(false);
            return;
        }

        ButtonSprite.gameObject.SetActive(true);

        if (!InCar)
        {
            if (Input.GetKeyUp(KeyCode.R) && TimerAgain > 0.9f && !Paused.IsPaused)
            {
                if (GrannyEye.Seeing)
                {
                    if (GrannyEye.TimerStopVision < 0.7f)
                    {
                        GrannyEye.PlayerSpotted = true;
                    }
                }
                else if (GrannyEye.TimerStopVision > 0.7f)
                {
                    GrannyEye.AI.UnSeenPlayer = true;
                }

                if (GrandpaEye.Seeing)
                {
                    if (GrandpaEye.TimerStopVision < 0.7f)
                    {
                        GrandpaEye.PlayerSpotted = true;
                    }
                }
                else if (GrandpaEye.TimerStopVision > 0.7f)
                {
                    GrandpaEye.AI.UnSeenPlayer = true;
                }

                RayP.T_HighlightItem.SetActive(false);
                Player.SetActive(false);
                Player.GetComponent<MobileFPS>().ResetRotation();
                Player.transform.position = PlayerNewPos.position;
                Player.transform.rotation = PlayerNewPos.rotation;
                PlayerStatus.InCar = true;
                Canvas.enabled = false;
                TimerAgain = 0f;
                Handheld.Head = CamHand;
                CamInside.SetActive(true);
                InCar = true;
                Audio.PlayOneShot(GetIn);
            }
        }
        else if (Input.GetKeyUp(KeyCode.R) && TimerAgain > 0.9f && !Paused.IsPaused)
        {
            GetOutM();
        }
    }
}