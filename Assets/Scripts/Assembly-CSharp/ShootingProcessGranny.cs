// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class ShootingProcessGranny : MonoBehaviour
{
    public Transform SpraySP;
    public GameObject SprayEnergy;
    public float ForceSendSprayEnergy = 15f;
    public ParticleSystem SprayEffect;
    public Transform DartSP;
    public GameObject DartShoot;
    public float ForceSend;
    public AudioSource ShootDartS;
    public GameObject Uncharged;
    public GameObject Charged;
    public GameObject DartIn;
    public AI_Granny AI;
    public Transform Player;
    public Transform PlayerLeft;
    public Transform PlayerRight;
    public Animation Anim;

    public void ShootDart()
    {
        int r = Random.Range(0, 2);
        if (r == 0)
        {
            DartSP.LookAt(PlayerLeft.position);
        }
        else if (r == 1)
        {
            DartSP.LookAt(PlayerRight.position);
        }

        GameObject dart = Instantiate(DartShoot, DartSP.position, DartSP.rotation);
        dart.GetComponent<Rigidbody>().AddForce(dart.transform.forward * ForceSend, ForceMode.Impulse);
        ShootDartS.Play();
    }

    private void Start()
    {
        Anim["UsePepperSpray"].speed = 1.1f;
        Anim["ShootDart"].speed = 1.1f;

        if (PlayerPrefs.GetInt("GrannyWP") == 0)
        {
            GetComponent<ShootingProcessGranny>().enabled = false;
        }

        switch (PlayerPrefs.GetInt("Diff"))
        {
            case 0:
                Anim["ShootDart"].speed = 1.1f;
                break;
            case 1:
                Anim["ShootDart"].speed = 1.3f;
                break;
            case 2:
                Anim["ShootDart"].speed = 1.4f;
                break;
            case 3:
                Anim["ShootDart"].speed = 1.8f;
                break;
            case 4:
                Anim["ShootDart"].speed = 2.3f;
                break;
            case 5:
                Anim["ShootDart"].speed = 2.5f;
                break;
        }
    }

    private void Update()
    {
        SpraySP.LookAt(Player.position);
        if (!Anim.IsPlaying("ShootDart"))
        {
            Uncharged.SetActive(false);
            Charged.SetActive(true);
            DartIn.SetActive(true);
        }
    }

    public void UseSpray()
    {
        GameObject energy = Instantiate(SprayEnergy, SpraySP.position, SpraySP.rotation);
        energy.GetComponent<Rigidbody>().AddForce(energy.transform.forward * ForceSendSprayEnergy, ForceMode.Impulse);
        SprayEffect.Play();
        SprayEffect.GetComponent<AudioSource>().Play();
    }
}