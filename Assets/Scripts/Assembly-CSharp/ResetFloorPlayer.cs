// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class ResetFloorPlayer : MonoBehaviour
{
    public GameObject Player;
    public Transform PositionPlayerToBasement;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            Player.GetComponent<CharacterController>().enabled = false;
            Player.transform.position = PositionPlayerToBasement.position;
            Player.GetComponent<CharacterController>().enabled = true;
        }
    }
}