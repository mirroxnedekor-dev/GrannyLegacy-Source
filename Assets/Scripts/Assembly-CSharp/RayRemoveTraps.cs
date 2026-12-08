// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using UnityEngine.UI;

public class RayRemoveTraps : MonoBehaviour
{
    public float RaycastDis = 5f;
    public GameObject TrapRemoval;
    public AudioClip KillTrap;
    public AudioClip KillTrapNM;
    public bool Trapped;
    public float ValueClock;
    public float SpeedRev = 0.2f;
    public Image FillBar;
    public ScreenEffects ScreenEffects;
    public GameObject Player;
    public PlayerStatus PlayerStatus;
    public LayerMask LS;
    public KeyCode KeyInteract;

    private void Update()
    {
        FillBar.fillAmount = ValueClock;

        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out hit, RaycastDis, LS)
            && !Paused.IsPaused
            && !Player.GetComponent<FallingHolder>().isFalling
            && !Player.GetComponent<FallingHolder>().isFalling
            && !PlayerStatus.IsJumpscared)
        {
            if (hit.collider.gameObject.tag == "BearTrapActivated"
                && hit.collider.GetComponent<BearTrapLogic>().TrappedPlayer
                && !hit.collider.GetComponent<BearTrapLogic>().ItemCaughtIt
                && Trapped)
            {
                TrapRemoval.SetActive(true);
                if (Input.GetKey(KeyInteract))
                {
                    ValueClock += Time.deltaTime * hit.collider.GetComponent<BearTrapLogic>().removeSpeed;
                    if (ValueClock >= 1f)
                    {
                        AudioClip clip = PlayerPrefs.GetInt("Textures") == 1 ? KillTrapNM : KillTrap;
                        AudioSource.PlayClipAtPoint(clip, hit.collider.transform.position);
                        Trapped = false;
                        Destroy(hit.collider.gameObject);
                        ScreenEffects.Hurt = false;
                        Player.GetComponent<MobileFPS>().AbleToMove = true;
                    }
                }
                else
                {
                    ValueClock = 0f;
                }
            }
            else if (hit.collider.gameObject.name == "WebTrap"
                && !hit.collider.GetComponent<WebLogic>().Anim.isPlaying)
            {
                TrapRemoval.SetActive(true);
                if (Input.GetKey(KeyCode.F))
                {
                    hit.collider.GetComponent<WebLogic>().RemoveAttempt();
                }
                else
                {
                    ValueClock = 0f;
                }
            }
            else
            {
                ValueClock = 0f;
                TrapRemoval.SetActive(false);
            }
        }
        else
        {
            ValueClock = 0f;
            TrapRemoval.SetActive(false);
        }
    }
}