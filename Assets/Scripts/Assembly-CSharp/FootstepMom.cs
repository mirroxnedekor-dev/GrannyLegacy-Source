// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class FootstepMom : MonoBehaviour
{
    public AudioSource Audio;
    public AudioClip[] Steps;

    public void Step()
    {
        Audio.PlayOneShot(Steps[Random.Range(0, Steps.Length)]);
    }
}