// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using UnityEngine.UI;

public class EndCam4 : MonoBehaviour
{
    public Image Black;
    public Gameovers GO;
    public AudioSource Slap;
    public GameObject BearTrap;
    public GameObject BearTrapNM;
    public AudioClip C1;
    public AudioClip C2;
    public AudioClip Laugh;
    public Animation GrandpaAnim;
    public GameObject AtticNoise;

    public void AtticFanNoiseBegone()
    {
        AtticNoise.SetActive(false);
    }

    public void BearTrapTrigger()
    {
        BearTrap.GetComponent<Animation>().Play("Beartrap");
        BearTrap.GetComponent<AudioSource>().PlayOneShot(C1);
        BearTrapNM.GetComponent<Animation>().Play("Beartrap");
        BearTrapNM.GetComponent<AudioSource>().PlayOneShot(C2);
    }

    public void Fade()
    {
        GO.Fadin = true;
    }

    public void FadeOut()
    {
        GO.Fadin = false;
    }

    public void GrandpaShootEnd()
    {
        if (PlayerPrefs.GetInt("Grandpa") == 2)
        {
            GrandpaAnim.CrossFade("shootGun");
        }
    }

    public void GrannyLaugh()
    {
        AudioSource.PlayClipAtPoint(Laugh, transform.position);
    }

    public void Send()
    {
        GO.EndProcess();
    }

    public void SoundPlay()
    {
        Slap.Play();
    }

    private void Start()
    {
        if (PlayerPrefs.GetInt("Textures") == 1)
        {
            BearTrapNM.SetActive(true);
        }
        else
        {
            BearTrap.SetActive(true);
        }
    }
}