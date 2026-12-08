// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class EasterEgg : MonoBehaviour
{
    public GameObject Ammo;
    public GameObject Dart;
    public GameObject BearTrap;
    public GameObject BearTrapNM;
    public GameObject Explosion;
    public GameObject GranpaRag;
    public AudioClip Sound;
    public AudioClip EasterEggBump;
    public AudioClip fart;
    public GameObject Bum;
    public bool EggOpened;
    public bool BumpingOn;
    public float TimesBumped;
    public float LaunchBumpForce;

    private void OnCollisionEnter(Collision collision)
    {
        if (BumpingOn)
        {
            TimesBumped += 1f;
            Vector3 velDir = GetComponent<Rigidbody>().velocity.normalized;
            Vector3 normal = collision.contacts[0].normal;
            Vector3 dir = (Vector3.Reflect(velDir, normal) + Random.insideUnitSphere * 0.6f).normalized;
            dir.y = Mathf.Clamp(dir.y, -0.2f, 0.5f);
            GetComponent<Rigidbody>().velocity = dir * LaunchBumpForce;
            AudioSource.PlayClipAtPoint(EasterEggBump, transform.position);
        }
    }

    public void RandomGift()
    {
        AudioSource.PlayClipAtPoint(Sound, transform.position);
        Instantiate(Bum, transform.position, transform.rotation);

        switch (Random.Range(0, 6))
        {
            case 0:
                if (PlayerPrefs.GetInt("Diff") != 4 && PlayerPrefs.GetInt("Diff") != 5)
                {
                    Instantiate(GranpaRag, transform.position, transform.rotation);
                    Destroy(gameObject);
                    return;
                }
                AudioSource.PlayClipAtPoint(fart, transform.position);
                Destroy(gameObject);
                return;

            case 1:
                Instantiate(Dart, transform.position, transform.rotation);
                Destroy(gameObject);
                return;

            case 2:
                Instantiate(Explosion, transform.position, transform.rotation);
                Destroy(gameObject);
                return;

            case 3:
                if (PlayerPrefs.GetInt("Diff") != 4 && PlayerPrefs.GetInt("Diff") != 5)
                {
                    Instantiate(Ammo, transform.position, transform.rotation);
                    Instantiate(Ammo, transform.position, transform.rotation);
                    Instantiate(Ammo, transform.position, transform.rotation);
                    Instantiate(Ammo, transform.position, transform.rotation);
                    Instantiate(Ammo, transform.position, transform.rotation);
                    Instantiate(Ammo, transform.position, transform.rotation);
                    Instantiate(Ammo, transform.position, transform.rotation);
                    Destroy(gameObject);
                    return;
                }
                AudioSource.PlayClipAtPoint(fart, transform.position);
                Destroy(gameObject);
                return;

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
                return;

            case 5:
            case 6:
                if (PlayerPrefs.GetInt("Diff") != 4 && PlayerPrefs.GetInt("Diff") != 5)
                {
                    Instantiate(Ammo, transform.position, transform.rotation);
                    Destroy(gameObject);
                    return;
                }
                AudioSource.PlayClipAtPoint(fart, transform.position);
                Destroy(gameObject);
                return;
        }
    }

    public void StartEggBumping()
    {
        BumpingOn = true;
        GetComponent<Rigidbody>().isKinematic = false;
        GetComponent<Rigidbody>().AddForce(transform.forward * LaunchBumpForce, ForceMode.Impulse);
    }

    private void Update()
    {
        if (!EggOpened)
        {
            if (TimesBumped > 10f)
            {
                EggOpened = true;
                RandomGift();
            }

            if (!EggOpened)
            {
                if (GetComponent<Rigidbody>().velocity.magnitude < 1.5f && BumpingOn)
                {
                    Vector3 dir = (Random.onUnitSphere + transform.forward * 0.3f).normalized;
                    dir.y = Mathf.Clamp(dir.y, -0.2f, 0.5f);
                    GetComponent<Rigidbody>().AddForce(dir * LaunchBumpForce, ForceMode.Impulse);
                }
            }
        }
    }
}