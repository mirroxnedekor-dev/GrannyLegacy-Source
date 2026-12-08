// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class HideCloset : MonoBehaviour
{
    public PlayerStatus PlayerStatus;
    public AI_Granny Granny;
    public AI_Grandpa Grandpa;
    public ClosetUnhid UnHidScript;

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag != "Player")
        {
            return;
        }

        if (!UnHidScript.Hid)
        {
            UnHidScript.Hid = true;

            if (!Granny.EnemyVision.Seeing && Granny.EnemyVision.TimerStopVision > 0.7f)
            {
                Granny.UnSeenPlayer = true;
            }

            if (!Grandpa.EnemyVision.Seeing && Grandpa.EnemyVision.TimerStopVision > 0.7f)
            {
                Grandpa.UnSeenPlayer = true;
            }

            if (Granny.EnemyVision.Seeing || Granny.IsAngry)
            {
                Granny.CanOpenClosets = true;
            }

            if (Grandpa.EnemyVision.Seeing || Grandpa.IsAngry)
            {
                Grandpa.CanOpenClosets = true;
            }

            PlayerStatus.HidingInClosets = true;
        }

        if (!UnHidScript.Hid)
        {
            return;
        }

        if (Granny.EnemyVision.Seeing || Granny.IsAngry)
        {
            Granny.CanOpenClosets = true;
        }
        else if (!PlayerStatus.HidingInClosets || !Granny.CanOpenClosets)
        {
            Granny.CanOpenClosets = false;
        }

        if (Grandpa.EnemyVision.Seeing || Grandpa.IsAngry)
        {
            Grandpa.CanOpenClosets = true;
        }
        else if (!PlayerStatus.HidingInClosets || !Grandpa.CanOpenClosets)
        {
            Grandpa.CanOpenClosets = false;
        }
    }
}