// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class Eyes_MomSpider : MonoBehaviour
{
    public Camera CameraView;
    public float ViewRange = 100f;
    public GameObject Player;
    public bool IsChasing;
    public bool Seeing;
    public float TimerStopVision;
    public float MaxVisionConvinced = 4f;
    public float SquareMagnitude;
    public GameObject ScreamSee;
    public PlayerStatus PlayerStatus;
    public AI_MomSpider AI;
    public LayerMask LayerIgnore;

    public void FixedUpdate()
    {
        if (PlayerPrefs.GetInt("Diff") == 0)
        {
            ViewRange = 500f;
            MaxVisionConvinced = 4f;
        }
        else if (PlayerPrefs.GetInt("Diff") == 1)
        {
            ViewRange = 900f;
            MaxVisionConvinced = 6f;
        }
        else if (PlayerPrefs.GetInt("Diff") == 2)
        {
            ViewRange = 1200f;
            MaxVisionConvinced = 7f;
        }
        else if (PlayerPrefs.GetInt("Diff") == 3)
        {
            ViewRange = 1500f;
            MaxVisionConvinced = 8f;
        }
        else if (PlayerPrefs.GetInt("Diff") == 4)
        {
            ViewRange = 1500f;
            MaxVisionConvinced = 10f;
        }
        else if (PlayerPrefs.GetInt("Diff") == 5)
        {
            ViewRange = 2500f;
            MaxVisionConvinced = 13f;
        }

        SquareMagnitude = (Player.transform.position - transform.position).sqrMagnitude;
        Vector3 vector = CameraView.WorldToViewportPoint(Player.transform.position);
        bool flag = vector.z > 0f && vector.x > 0f && vector.x < 1f && vector.y > 0f && vector.y < 1f;

        if (Physics.Linecast(transform.position, Player.transform.position, out RaycastHit hitInfo, LayerIgnore) && hitInfo.collider.tag == "Player" && !PlayerStatus.HidingFromMom && AI.SC.Entered_SC)
        {
            if (ViewRange > SquareMagnitude && flag)
            {
                AI.IsChasing = true;
                if (!IsChasing)
                {
                    AI.ChaseAction();
                    if (!AI.IsHit)
                    {
                        ScreamSee.SetActive(true);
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
                TimerStopVision = 0f;
                return;
            }
            TimerStopVision += Time.deltaTime;
            if (TimerStopVision >= MaxVisionConvinced)
            {
                TimerStopVision = 0f;
                if (!AI.IsEating)
                {
                    AI.IsChasing = false;
                    AI.BC.enabled = false;
                    AI.ScreenEffects.NormalSee = false;
                    AI.BG.MomHunting = false;
                    AI.Eyes.IsChasing = false;
                    AI.Eyes.ScreamSee.SetActive(false);
                    AI.ChooseWaypoint();
                    AI.IsWalking = true;
                    AI.IsIdle = false;
                    AI.RunningToPoint = false;
                    if (AI.CapableOfWebs)
                    {
                        AI.WebPregnant = true;
                    }
                }
                IsChasing = false;
                ScreamSee.SetActive(false);
            }
        }
    }
}