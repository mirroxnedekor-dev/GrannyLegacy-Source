// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class SoundInitiate : MonoBehaviour
{
    public AudioSource Audio;
    public AudioClip Clip1;
    public AudioClip Clip2;
    public AudioClip Clip3;
    public Animation ItemSpin;
    public ParticleSystem P;
    public GameObject ItemText;

    public void SoundPlay1()
    {
        Audio.pitch = 1f;
        Audio.PlayOneShot(Clip1);
    }

    public void SoundPlay2()
    {
        Audio.pitch = 1f;
        Audio.PlayOneShot(Clip2);
    }

    public void SoundPlay3()
    {
        Audio.pitch = 1.4f;
        Audio.PlayOneShot(Clip3);
        ItemSpin.Play("SpinItem");
        P.Play();
        ItemText.SetActive(true);
    }
}