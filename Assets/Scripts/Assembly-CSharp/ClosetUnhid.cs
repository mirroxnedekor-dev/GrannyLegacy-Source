// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class ClosetUnhid : MonoBehaviour
{
    public PlayerStatus PlayerStatus;
    public AI_Granny Granny;
    public AI_Grandpa Grandpa;
    public bool Hid;

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player" && Hid)
        {
            Hid = false;
            PlayerStatus.HidingInClosets = false;
            Granny.CanOpenClosets = false;
            Granny.UnSeenPlayer = false;
            Grandpa.CanOpenClosets = false;
            Grandpa.UnSeenPlayer = false;
        }
    }
}