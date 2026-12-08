// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class AudioPrewarm : MonoBehaviour
{
    public AudioClip[] Clip;

    private void Start()
    {
        for (int i = 0; i < Clip.Length; i++)
        {
            Clip[i].LoadAudioData();
        }

        Destroy(GetComponent<AudioPrewarm>());
    }
}