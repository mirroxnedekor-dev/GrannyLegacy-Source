// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class NoisePlayerPresent : MonoBehaviour
{
    public NoiseDropCheck DropCheck;

    private void OnTriggerExit(Collider Player)
    {
        if (Player.gameObject.tag == "Player")
        {
            DropCheck.CanRepos = false;
        }
    }

    private void OnTriggerStay(Collider Player)
    {
        if (Player.gameObject.tag == "Player")
        {
            DropCheck.CanRepos = true;
        }
    }
}