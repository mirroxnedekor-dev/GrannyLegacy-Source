// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class ShotgunHandSounds : MonoBehaviour
{
    public AudioClip Reload;
    public AudioClip Load;
    public AudioClip Shoot;
    public GameObject Casing;
    public Transform CasingShot;
    public float ForceShoot = 20f;

    public void CasingShell()
    {
        GameObject casing = Instantiate(Casing, CasingShot.position, CasingShot.rotation);
        casing.GetComponent<Rigidbody>().AddForce(casing.transform.forward * ForceShoot, ForceMode.Impulse);
    }

    public void LoadSound()
    {
        GetComponent<AudioSource>().PlayOneShot(Load);
    }

    public void ReloadSound()
    {
        GetComponent<AudioSource>().PlayOneShot(Reload);
    }

    public void ShootSound()
    {
        AudioSource.PlayClipAtPoint(Shoot, transform.position);
        CasingShell();
    }
}