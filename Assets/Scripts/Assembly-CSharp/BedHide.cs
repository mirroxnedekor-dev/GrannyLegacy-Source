// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using UnityEngine.UI;

public class BedHide : MonoBehaviour
{
    public PlayerStatus PlayerStatus;
    public float Bed = 1.0f;
    public bool InBed;
    public bool NearBed;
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
    public float MaxAgain = 2.0f;
    public FollowHand Handheld;
    public Canvas Canvas;
    public PickRay RayP;
    public PlayerStatus StatusPL;
    public Eyes_Granny GrannyEye;
    public Eyes_Grandpa GrandpaEye;
    public AI_Slendrina AISlendrina;

    public void DisableDeath()
    {
        Handheld.Head = OriginalCam;
        TimerAgain = 0f;
        Canvas.enabled = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            NearBed = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            NearBed = false;
        }
    }

    private void Update()
    {
        if (TimerAgain < MaxAgain)
        {
            TimerAgain += Time.deltaTime;
            ButtonSprite.enabled = false;
        }
        else
        {
            ButtonSprite.enabled = true;
        }

        ButtonSprite.sprite = InBed ? OutSprite : InSprite;

        if (!NearBed || StatusPL.IsJumpscared || StatusPL.Killed
            || !StatusPL.Player.GetComponent<CrouchHolder>().Starter
            || AISlendrina.PlayerCaughtAttention)
        {
            ButtonSprite.gameObject.SetActive(false);
            return;
        }

        ButtonSprite.gameObject.SetActive(true);

        if (InBed)
        {
            if (Input.GetKeyUp(KeyCode.R) && TimerAgain > 0.9f && !Paused.IsPaused)
            {
                Player.SetActive(true);
                Handheld.Head = OriginalCam;
                TimerAgain = 0f;

                if (Bed == 1.0f)
                {
                    PlayerStatus.InBed1 = false;
                }
                else if (Bed == 2.0f)
                {
                    PlayerStatus.InBed2 = false;
                }
                else if (Bed == 3.0f)
                {
                    PlayerStatus.InBed3 = false;
                }

                Canvas.enabled = true;
                Player.GetComponent<CrouchHolder>().StopCrouch();
                CamInside.SetActive(false);
                InBed = false;
                Audio.PlayOneShot(GetOut);
                GrannyEye.PlayerSpotted = false;
                GrandpaEye.PlayerSpotted = false;
            }
        }
        else if (Input.GetKeyUp(KeyCode.R) && TimerAgain > 0.9f && !Paused.IsPaused)
        {
            if (GrannyEye.Seeing && GrannyEye.TimerStopVision < 0.7f)
            {
                GrannyEye.PlayerSpotted = true;
            }
            else if (!GrannyEye.Seeing && GrannyEye.TimerStopVision > 0.7f)
            {
                GrannyEye.AI.UnSeenPlayer = true;
            }

            if (GrandpaEye.Seeing && GrandpaEye.TimerStopVision < 0.7f)
            {
                GrandpaEye.PlayerSpotted = true;
            }
            else if (!GrandpaEye.Seeing && GrandpaEye.TimerStopVision > 0.7f)
            {
                GrandpaEye.AI.UnSeenPlayer = true;
            }

            RayP.T_HighlightItem.SetActive(false);
            Player.SetActive(false);
            Player.GetComponent<MobileFPS>().ResetRotation();
            Player.transform.position = PlayerNewPos.position;
            Player.transform.rotation = PlayerNewPos.rotation;

            if (Bed == 1.0f)
            {
                PlayerStatus.InBed1 = true;
            }
            else if (Bed == 2.0f)
            {
                PlayerStatus.InBed2 = true;
            }
            else if (Bed == 3.0f)
            {
                PlayerStatus.InBed3 = true;
            }

            Canvas.enabled = false;
            TimerAgain = 0f;
            Handheld.Head = CamHand;
            CamInside.SetActive(true);
            InBed = true;
            Audio.PlayOneShot(GetIn);
        }
    }
}