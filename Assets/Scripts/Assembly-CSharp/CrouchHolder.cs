// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class CrouchHolder : MonoBehaviour
{
    public CharacterController controller;
    public MobileFPS FPS2;
    public FallingHolder HolderF;
    public FootStep StepsHold;
    public KeyCode CrouchKey;
    public Transform checkGround;
    public Animation Cam;
    public Animation Anim;
    public AnimationClip ResetAnimation;
    public AudioClip C;
    public AudioClip S;
    public AudioSource Hold;
    public bool On1;
    public bool On2;
    public bool isCrouching;
    public bool IsCrouched;
    public bool Starter = true;
    public bool Disabled;
    public Transform UpCheck;
    public float RadiusSphere = 0.5f;
    public float RadiusSphere2 = 0.5f;
    public float RadiusSphere3 = 2f;
    public bool IsBelow;
    public LayerMask MasksCrouch;
    public Vector3 originalCenter;
    public float originalHeight;
    public Vector3 originalPosition;

    public bool CanStandUp()
    {
        float radius = controller.radius;
        Vector3 basePos = transform.position + controller.center;
        Vector3 point1 = basePos + Vector3.up * radius;
        Vector3 point2 = basePos + Vector3.up * (originalHeight - radius);
        return !Physics.CheckCapsule(point1, point2, radius, MasksCrouch, QueryTriggerInteraction.Ignore);
    }

    public void CheckForObstaclesAbove()
    {
        RaycastHit hit;
        RaycastHit hit2;
        bool firstHit = Physics.SphereCast(UpCheck.position, RadiusSphere, Vector3.up, out hit, 1f);
        IsBelow = firstHit;
        IsBelow = firstHit | Physics.SphereCast(UpCheck.position, RadiusSphere2 * 1.5f, Vector3.up, out hit2, 1f);
    }

    private IEnumerator Crouch()
    {
        yield return new WaitForSeconds(Anim.GetClip("PlayerHukarSig").length);
        Starter = true;
    }

    public void CrouchStopJumpscare()
    {
        IsCrouched = false;
        Hold.PlayOneShot(S);
        Starter = false;
        On2 = true;
        isCrouching = false;
        Anim["PlayerReserSig"].speed = 1.5f;
        Anim.Play("PlayerReserSig");
        StartCoroutine(Stand());
        FPS2.IsCrouched = false;
    }

    private IEnumerator Stand()
    {
        yield return new WaitForSeconds(Anim.GetClip("PlayerReserSig").length);
        Starter = true;
    }

    private void Start()
    {
        originalCenter = controller.center;
        originalHeight = controller.height;

        if (PlayerPrefs.GetInt("GlitchesAndShit") == 1)
        {
            Anim.RemoveClip("PlayerReserSig");
            Anim.AddClip(ResetAnimation, "PlayerReserSig");
        }
    }

    public void StartCrouch()
    {
        if (Starter)
        {
            Starter = false;
            Hold.PlayOneShot(C);
            isCrouching = true;
            Anim.Play("PlayerHukarSig");
            StartCoroutine(Crouch());
            FPS2.IsCrouched = true;
        }
    }

    public void StopCrouch()
    {
        if (Starter)
        {
            IsCrouched = false;
            Hold.PlayOneShot(S);
            Starter = false;
            On2 = true;
            isCrouching = false;
            Anim["PlayerReserSig"].speed = 1f;
            Anim.Play("PlayerReserSig");
            StartCoroutine(Stand());
            FPS2.IsCrouched = false;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(CrouchKey) && !HolderF.isLanding && !HolderF.isFalling && !Disabled && !Paused.IsPaused)
        {
            if (!IsCrouched)
            {
                if (Starter)
                {
                    StartCrouch();
                    IsCrouched = true;
                }
            }
            else if (Starter)
            {
                if (PlayerPrefs.GetInt("GlitchesAndShit") != 0)
                {
                    if (!IsBelow)
                    {
                        StopCrouch();
                        IsCrouched = false;
                    }
                }
                else if (CanStandUp())
                {
                    StopCrouch();
                    IsCrouched = false;
                }
            }
        }

        CheckForObstaclesAbove();

        RaycastHit hit;
        if (Physics.Raycast(checkGround.transform.position, Vector3.down, out hit, 1f))
        {
            Debug.DrawRay(checkGround.transform.position, Vector3.down * hit.distance, Color.yellow);

            if (hit.collider.CompareTag("grus"))
            {
                StepsHold.Outside = true;
                StepsHold.House = false;
                StepsHold.Water = false;
            }
            else if (hit.collider.CompareTag("golv"))
            {
                StepsHold.Outside = false;
                StepsHold.House = true;
                StepsHold.Water = false;
            }
            else if (hit.collider.CompareTag("water"))
            {
                StepsHold.Outside = false;
                StepsHold.House = false;
                StepsHold.Water = true;
            }
            else if (hit.collider.CompareTag("Noice"))
            {
                StepsHold.Outside = false;
                StepsHold.House = true;
                StepsHold.Water = false;
            }
        }
    }

    public void WhichFloor(bool outside, bool house, bool water)
    {
        StepsHold.Outside = outside;
        StepsHold.House = house;
        StepsHold.Water = water;
    }
}