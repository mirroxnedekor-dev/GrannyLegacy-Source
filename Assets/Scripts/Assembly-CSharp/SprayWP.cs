// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class SprayWP : MonoBehaviour
{
    public GameObject PlayerStatus;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            PlayerStatus.GetComponent<PlayerStatus>().ScreenEffects.BlindedAction();
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        PlayerStatus = GameObject.Find("PlayerManage");
    }
}