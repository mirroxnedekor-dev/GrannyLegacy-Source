// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class Eyes_Grandpa : MonoBehaviour
{
    public Camera CameraView;
    public float ViewRange = 100f;
    public GameObject Player;
    public bool IsChasing;
    public bool Seeing;
    public float TimerStopVision;
    public float MaxVisionConvinced = 4f;
    public AudioSource Talk;
    public AudioClip[] YappingClips;
    public float SquareMagnitude;
    public PlayerStatus PlayerStatus;
    public AI_Grandpa AI;
    public Enter_SC SC;
    public bool PlayerSpotted;
    public GameObject NoiseObjGranny;
    public AudioSource SeeS;
    public Escapes E;
    public HideVision HV;
    public float OriginalGrandpaPitch = 1f;

    public void FixedUpdate()
    {
        if (PlayerPrefs.GetInt("Diff") == 0)
        {
            ViewRange = 500f;
            if (AI.PlayerStatus.HidingUnderThings || HV.HidingOnTop)
            {
                MaxVisionConvinced = 3f;
            }
            else
            {
                MaxVisionConvinced = 6f;
            }
        }
        else if (PlayerPrefs.GetInt("Diff") == 1 || HV.HidingOnTop)
        {
            ViewRange = 900f;
            if (AI.PlayerStatus.HidingUnderThings)
            {
                MaxVisionConvinced = 4f;
            }
            else
            {
                MaxVisionConvinced = 8f;
            }
        }
        else if (PlayerPrefs.GetInt("Diff") == 2 || HV.HidingOnTop)
        {
            ViewRange = 1200f;
            if (AI.PlayerStatus.HidingUnderThings)
            {
                MaxVisionConvinced = 5f;
            }
            else
            {
                MaxVisionConvinced = 10f;
            }
        }
        else if (PlayerPrefs.GetInt("Diff") == 3 || HV.HidingOnTop)
        {
            ViewRange = 1500f;
            if (AI.PlayerStatus.HidingUnderThings)
            {
                MaxVisionConvinced = 5.5f;
            }
            else
            {
                MaxVisionConvinced = 12f;
            }
        }
        else if (PlayerPrefs.GetInt("Diff") == 4 || HV.HidingOnTop)
        {
            ViewRange = 1500f;
            if (AI.PlayerStatus.HidingUnderThings)
            {
                MaxVisionConvinced = 6f;
            }
            else
            {
                MaxVisionConvinced = 16f;
            }
        }
        else if (PlayerPrefs.GetInt("Diff") == 5 || HV.HidingOnTop)
        {
            ViewRange = 2500f;
            if (AI.PlayerStatus.HidingUnderThings)
            {
                MaxVisionConvinced = 7.5f;
            }
            else
            {
                MaxVisionConvinced = 20f;
            }
        }

        if (!AI.IsDying)
        {
            Talk.pitch = OriginalGrandpaPitch;
            Talk.volume = 0.25f;
        }
        else
        {
            if (Talk.pitch > 0f)
            {
                Talk.pitch -= Time.deltaTime * 0.2f;
            }
            else if (Talk.pitch < 0f)
            {
                Talk.pitch = 0f;
            }
            Talk.volume -= Time.deltaTime * 0.25f;
        }

        SquareMagnitude = (Player.transform.position - transform.position).sqrMagnitude;
        Vector3 vector = CameraView.WorldToViewportPoint(Player.transform.position);
        bool flag = vector.z > 0f && vector.x > 0f && vector.x < 1f && vector.y > 0f && vector.y < 1f;

        if (Physics.Linecast(transform.position, Player.transform.position, out RaycastHit hitInfo) && hitInfo.collider.tag == "Player" && !SC.Entered_SC && !AI.IsBlind)
        {
            if (ViewRange > SquareMagnitude && flag)
            {
                AI.IsChasing = true;
                if (!IsChasing)
                {
                    if (!AI.IsDying)
                    {
                        int num = Random.Range(0, YappingClips.Length);
                        Instantiate(NoiseObjGranny, AI.gameObject.transform.position, AI.gameObject.transform.rotation);
                        Talk.PlayOneShot(YappingClips[num]);
                    }
                    AI.ChaseAction();
                    if (!AI.Ally.gameObject.activeSelf || !AI.Ally.IsChasing)
                    {
                        if (PlayerPrefs.GetInt("Chase") == 3)
                        {
                            SeeS.Play();
                        }
                    }
                    if (!AI.IsDying)
                    {
                        E.SeenOnce = true;
                    }
                }
                IsChasing = true;
                Seeing = true;
            }
        }
        else
        {
            Seeing = false;
        }

        if (AI.IsChasing && !AI.IsAngry)
        {
            if (Seeing)
            {
                AI.UnSeenPlayer = false;
                TimerStopVision = 0f;
            }
            else
            {
                TimerStopVision += Time.deltaTime;
                if (TimerStopVision >= MaxVisionConvinced)
                {
                    TimerStopVision = 0f;
                    AI.StopChase();
                    IsChasing = false;
                }
            }
        }
    }
}