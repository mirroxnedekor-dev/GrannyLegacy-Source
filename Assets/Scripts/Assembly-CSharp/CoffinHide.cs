// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using UnityEngine.UI;

public class CoffinHide : MonoBehaviour
{
    public PlayerStatus PlayerStatus;
    public float Coffin = 1f;
    public bool InCoffin;
    public bool NearCoffin;
    public Image ButtonSprite;
    public Sprite InSprite;
    public Sprite OutSprite;
    public GameObject CoffinDoor;
    public float MaxDown = 176.7f;
    public float MaxUp = -75.669f;
    public float YValue = 180f;
    public float ZValue = -90f;
    public float ValueCoffinCurrent = -75.669f;
    public float SpeedCoffinChange = 45f;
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
    public PlayerStatus StatusPL;
    public Eyes_Granny GrannyEye;
    public Eyes_Grandpa GrandpaEye;
    public AI_Slendrina AISlendrina;

    public void GetOutM()
    {
        GrannyEye.PlayerSpotted = false;
        Player.SetActive(true);
        Handheld.Head = OriginalCam;
        TimerAgain = 0f;

        if (Coffin == 1f)
        {
            PlayerStatus.InCoffinBackyard = false;
        }
        else if (Coffin == 2f)
        {
            PlayerStatus.InCoffinAttic = false;
        }

        Canvas.enabled = true;
        Player.GetComponent<CrouchHolder>().StopCrouch();
        CamInside.SetActive(false);
        InCoffin = false;
        Audio.PlayOneShot(GetOut);
        GrannyEye.PlayerSpotted = false;
        GrandpaEye.PlayerSpotted = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            NearCoffin = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            NearCoffin = false;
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

        CoffinDoor.transform.localEulerAngles = new Vector3(ValueCoffinCurrent, YValue, ZValue);

        if (Coffin == 1f)
        {
            if (!InCoffin)
            {
                ButtonSprite.sprite = InSprite;
                if (ValueCoffinCurrent <= MaxUp && Time.timeScale != 15f)
                {
                    ValueCoffinCurrent += Time.deltaTime * SpeedCoffinChange;
                }
            }
            else
            {
                ButtonSprite.sprite = OutSprite;
                if (ValueCoffinCurrent > MaxDown && Time.timeScale != 15f)
                {
                    ValueCoffinCurrent -= Time.deltaTime * SpeedCoffinChange;
                }
            }
        }
        else if (Coffin == 2f)
        {
            if (InCoffin)
            {
                ButtonSprite.sprite = OutSprite;
                if (ValueCoffinCurrent <= MaxDown && Time.timeScale != 15f)
                {
                    ValueCoffinCurrent += Time.deltaTime * SpeedCoffinChange;
                }
            }
            else
            {
                ButtonSprite.sprite = InSprite;
                if (ValueCoffinCurrent > MaxUp && Time.timeScale != 15f)
                {
                    ValueCoffinCurrent -= Time.deltaTime * SpeedCoffinChange;
                }
            }
        }

        if (!NearCoffin || StatusPL.IsJumpscared || StatusPL.Killed || !StatusPL.Player.GetComponent<CrouchHolder>().Starter || AISlendrina.PlayerCaughtAttention)
        {
            ButtonSprite.gameObject.SetActive(false);
            return;
        }

        ButtonSprite.gameObject.SetActive(true);

        if (InCoffin)
        {
            if (Input.GetKeyUp(KeyCode.R) && TimerAgain > 0.9f && !Paused.IsPaused)
            {
                GetOutM();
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

            if (Coffin == 1f)
            {
                PlayerStatus.InCoffinBackyard = true;
            }
            else if (Coffin == 2f)
            {
                PlayerStatus.InCoffinAttic = true;
            }

            Canvas.enabled = false;
            TimerAgain = 0f;
            Handheld.Head = CamHand;
            CamInside.SetActive(true);
            InCoffin = true;
            Audio.PlayOneShot(GetIn);
        }
    }
}