// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class Hide : MonoBehaviour
{
    public PlayerStatus PlayerStatus;
    public bool RegularHide = true;
    public bool UnderStuffHide;
    public bool ClosetHiding;
    public AI_Granny Granny;
    public AI_Grandpa Grandpa;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag != "Player")
        {
            return;
        }

        if (RegularHide)
        {
            PlayerStatus.HidingFromHouseEnemy = true;
        }

        if (UnderStuffHide)
        {
            PlayerStatus.HidingUnderThings = true;
            Granny.PlayerPos = PlayerStatus.Player.transform.position;
            Grandpa.PlayerPos = PlayerStatus.Player.transform.position;

            if (!Granny.EnemyVision.Seeing && Granny.EnemyVision.TimerStopVision > 0.7f)
            {
                Granny.UnSeenPlayer = true;
            }

            if (!Grandpa.EnemyVision.Seeing && Grandpa.EnemyVision.TimerStopVision > 0.7f)
            {
                Grandpa.UnSeenPlayer = true;
            }
        }

        if (ClosetHiding)
        {
            if (!Granny.EnemyVision.Seeing && Granny.EnemyVision.TimerStopVision > 0.7f)
            {
                Granny.UnSeenPlayer = true;
            }

            if (Granny.EnemyVision.Seeing || Granny.IsAngry)
            {
                Granny.CanOpenClosets = true;
            }

            if (!Grandpa.EnemyVision.Seeing && Grandpa.EnemyVision.TimerStopVision > 0.7f)
            {
                Grandpa.UnSeenPlayer = true;
            }

            if (Grandpa.EnemyVision.Seeing || Grandpa.IsAngry)
            {
                Grandpa.CanOpenClosets = true;
            }

            PlayerStatus.HidingInClosets = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag != "Player")
        {
            return;
        }

        if (RegularHide)
        {
            PlayerStatus.HidingFromHouseEnemy = false;
        }

        if (UnderStuffHide)
        {
            PlayerStatus.HidingUnderThings = false;
        }

        if (ClosetHiding)
        {
            PlayerStatus.HidingInClosets = false;
        }

        Granny.CanOpenClosets = false;
        Granny.UnSeenPlayer = false;
        Grandpa.CanOpenClosets = false;
        Grandpa.UnSeenPlayer = false;
    }
}