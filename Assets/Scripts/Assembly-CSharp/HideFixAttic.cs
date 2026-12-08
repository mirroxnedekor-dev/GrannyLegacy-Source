// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class HideFixAttic : MonoBehaviour
{
    public PlayerStatus PlayerStatus;
    public Transform PosFixPlayerOn;
    public AI_Granny Granny;
    public AI_Grandpa Grandpa;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag != "Player")
        {
            return;
        }

        PlayerStatus.HidingUnderThings = true;
        Granny.PlayerPos = PosFixPlayerOn.transform.position;
        Grandpa.PlayerPos = PosFixPlayerOn.transform.position;

        if (!Granny.EnemyVision.Seeing && Granny.EnemyVision.TimerStopVision > 0.7f)
        {
            Granny.UnSeenPlayer = true;
        }

        if (!Grandpa.EnemyVision.Seeing && Grandpa.EnemyVision.TimerStopVision > 0.7f)
        {
            Grandpa.UnSeenPlayer = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag != "Player")
        {
            return;
        }

        PlayerStatus.HidingUnderThings = false;
        Granny.CanOpenClosets = false;
        Granny.UnSeenPlayer = false;
        Grandpa.CanOpenClosets = false;
        Grandpa.UnSeenPlayer = false;
    }
}