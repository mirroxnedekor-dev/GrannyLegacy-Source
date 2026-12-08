// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class RandomRadioTrack : MonoBehaviour
{
    public AudioSource audio;
    public AudioClip[] funnySounds;

    private void Start()
    {
        audio.clip = funnySounds[Random.Range(0, funnySounds.Length)];
        audio.Play();
    }
}