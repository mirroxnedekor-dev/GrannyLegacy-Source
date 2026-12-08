// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class PlayerVsEnemyCollisionTrigger : MonoBehaviour
{
    public Collider player;
    public Collider[] collidersAvoid;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag != "Player")
        {
            return;
        }

        foreach (Collider col in collidersAvoid)
        {
            Physics.IgnoreCollision(player, col, true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag != "Player")
        {
            return;
        }

        foreach (Collider col in collidersAvoid)
        {
            Physics.IgnoreCollision(player, col, false);
        }
    }

    public void TurnBackOn()
    {
        foreach (Collider col in collidersAvoid)
        {
            Physics.IgnoreCollision(player, col, false);
        }
    }
}