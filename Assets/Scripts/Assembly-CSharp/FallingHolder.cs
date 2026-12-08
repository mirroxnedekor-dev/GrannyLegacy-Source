// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class FallingHolder : MonoBehaviour
{
    public CharacterController ch;
    public MobileFPS FPS;
    public PlayerStatus PlayerStatus;
    public PickRay Ray1;
    public DoorRay Ray2;
    public Animation playerAnimation;
    public float FallDurationHold = 1f;
    public float FallChecker = 1f;
    public float FallMega = 3.5f;
    public float Speed = 0.3f;
    public float groundCheckDis = 0.2f;
    public LayerMask groundLayer;
    public GameObject LandSound;
    public AudioSource Falling;
    public AudioSource LandTiny;
    public bool CanFallSound;
    public bool isFalling;
    public bool isLanding;
    public bool Fell;
    public bool Damaged;
    public bool DeathFall;
    public float fallDuration;
    public float DurateCan;
    public Transform Cam;
    public bool CanCamSmooth;
    public Transform CamPivot;
    public GameObject BloodSplashHead;

    public void CheckForLanding()
    {
        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hitInfo, groundCheckDis))
        {
            HandleLanding();
        }
    }

    public void HandleLanding()
    {
        isLanding = true;
        FPS.ReserRotation();
        LandSound.SetActive(true);
        CanFallSound = false;
        isFalling = false;
        Falling.volume = 0f;
        fallDuration = 0f;
        FPS.isAllowedToMove = false;
        CanCamSmooth = true;
        FPS.CanFade = true;
        playerAnimation.Play("playerLandBad");
        if (GetComponent<CrouchHolder>().isCrouching)
        {
            GetComponent<CrouchHolder>().StopCrouch();
        }
        StartCoroutine(WaitForAnimationEnd());
    }

    public void TestStop()
    {
        LandSound.SetActive(false);
        CanCamSmooth = false;
        FPS.ResetRotation();
        FPS.CanFade = false;
        fallDuration = 0f;
        isLanding = false;
        Damaged = false;
    }

    private void Update()
    {
        if (DurateCan > 0.5f)
        {
            Falling.volume = 0.25f;
        }

        if (ch.isGrounded || FPS.InElev)
        {
            DurateCan = 0f;
            if (fallDuration > FallMega)
            {
                if (!Fell && DeathFall)
                {
                    CanFallSound = false;
                    isFalling = false;
                    Falling.volume = 0f;
                    fallDuration = 0f;
                    DurateCan = 0f;
                    PlayerStatus.NormalDeath();
                    PlayerStatus.DamageFeet();
                }
            }
            else if (fallDuration > FallDurationHold)
            {
                if (!Damaged)
                {
                    Damaged = true;
                    HandleLanding();
                    CanFallSound = false;
                    isFalling = false;
                    DurateCan = 0f;
                    if (PlayerPrefs.GetInt("Diff") == 4 || PlayerPrefs.GetInt("Diff") == 5)
                    {
                        Ray1.CheckItemDropping();
                        Instantiate(BloodSplashHead, CamPivot.position, Quaternion.identity);
                    }
                }
            }
            else if (fallDuration > FallChecker)
            {
                if (GetComponent<CrouchHolder>().isCrouching)
                {
                    GetComponent<CrouchHolder>().StopCrouch();
                }
                LandTiny.Play();
                CanFallSound = false;
                isFalling = false;
                Falling.volume = 0f;
                fallDuration = 0f;
                DurateCan = 0f;
            }
            else
            {
                CanFallSound = false;
                isFalling = false;
                fallDuration = 0f;
                Falling.volume = 0f;
            }
        }
        else if (!isLanding)
        {
            isFalling = true;
            fallDuration += Time.deltaTime * Speed;
            CanFallSound = true;
            DurateCan += Time.deltaTime * 4f;
            if (fallDuration > FallMega && !DeathFall && !Damaged)
            {
                Damaged = true;
                HandleLanding();
                CanFallSound = false;
                isFalling = false;
                DurateCan = 0f;
                if (PlayerPrefs.GetInt("Diff") == 4 || PlayerPrefs.GetInt("Diff") == 5)
                {
                    Ray1.CheckItemDropping();
                    Instantiate(BloodSplashHead, CamPivot.position, Quaternion.identity);
                }
            }
        }

        if (isLanding)
        {
            if (GetComponent<CrouchHolder>().isCrouching)
            {
                GetComponent<CrouchHolder>().StopCrouch();
            }
        }
    }

    private IEnumerator WaitForAnimationEnd()
    {
        yield return new WaitForSeconds(playerAnimation.GetClip("playerLandBad").length);
        LandSound.SetActive(false);
        FPS.isAllowedToMove = true;
        CanCamSmooth = false;
        FPS.ResetRotation();
        FPS.CanFade = false;
        fallDuration = 0f;
        yield return new WaitForSeconds(0.2f);
        Ray1.buttonClicked = false;
        Ray1.buttonClicked2 = false;
        Ray2.buttonClicked = false;
        isLanding = false;
        Damaged = false;
    }
}