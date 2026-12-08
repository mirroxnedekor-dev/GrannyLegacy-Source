// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class SpiderCellarEscape : MonoBehaviour
{
    public Escapes Escapes;
    public bool Stopped;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player" && !Stopped)
        {
            Escapes.EscapeCellar();
            Stopped = true;
        }
    }
}