// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class ScrewDart : MonoBehaviour
{
    public bool Hit;
    public GameObject Can;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "arrow" && !Hit)
        {
            gameObject.layer = LayerMask.NameToLayer("Item");
            Can.layer = LayerMask.NameToLayer("Default");
            Hit = true;
        }
    }

    public void processKnocked()
    {
        gameObject.layer = LayerMask.NameToLayer("Item");
        if (Can != null)
        {
            Can.layer = LayerMask.NameToLayer("Default");
        }

        Hit = true;
    }
}