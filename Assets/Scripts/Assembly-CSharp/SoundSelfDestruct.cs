// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class SoundSelfDestruct : MonoBehaviour
{
    public bool AbleToDestruct;
    public AudioSource Audio;

    private void Update()
    {
        if (AbleToDestruct && Audio != null && !Audio.isPlaying)
        {
            Destroy(gameObject);
        }
    }
}