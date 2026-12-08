// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class OpenPresent : MonoBehaviour
{
    public GameObject Ammo;
    public GameObject Dart;
    public GameObject BearTrap;
    public GameObject BearTrapNM;
    public GameObject Explosion;
    public GameObject GranpaRag;
    public AudioClip Sound;
    public GameObject Bum;

    public void RandomGift()
    {
        AudioSource.PlayClipAtPoint(Sound, transform.position);
        Instantiate(Bum, transform.position, transform.rotation);
        int num = Random.Range(0, 6);
        switch (num)
        {
            case 0:
                Instantiate(GranpaRag, transform.position, transform.rotation);
                Destroy(gameObject);
                break;
            case 1:
                Instantiate(Dart, transform.position, transform.rotation);
                Destroy(gameObject);
                break;
            case 2:
                Instantiate(Explosion, transform.position, transform.rotation);
                Destroy(gameObject);
                break;
            case 3:
                Instantiate(Ammo, transform.position, transform.rotation);
                Instantiate(Ammo, transform.position, transform.rotation);
                Instantiate(Ammo, transform.position, transform.rotation);
                Instantiate(Ammo, transform.position, transform.rotation);
                Instantiate(Ammo, transform.position, transform.rotation);
                Instantiate(Ammo, transform.position, transform.rotation);
                Instantiate(Ammo, transform.position, transform.rotation);
                Destroy(gameObject);
                break;
            case 4:
                if (PlayerPrefs.GetInt("Textures") == 1)
                {
                    Instantiate(BearTrapNM, transform.position, transform.rotation);
                }
                else
                {
                    Instantiate(BearTrap, transform.position, transform.rotation);
                }
                Destroy(gameObject);
                break;
            case 5:
                Instantiate(Ammo, transform.position, transform.rotation);
                Destroy(gameObject);
                break;
        }
    }
}