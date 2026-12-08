// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class VentTriggerPush : MonoBehaviour
{
    public Animation Vent;
    public GameObject SoundVent;

    public void HitI()
    {
        Vent.Play("VentSnurra");
        SoundVent.SetActive(true);
        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            HitI();
        }
    }
}