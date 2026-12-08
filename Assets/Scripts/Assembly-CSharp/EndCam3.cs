// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using UnityEngine.UI;

public class EndCam3 : MonoBehaviour
{
    public Image Black;
    public Gameovers GO;
    public GameObject Start;
    public GameObject Wave;
    public AudioSource Reverse;
    public AudioSource Forward;
    public Animation Car;
    public AnimationClip Front;
    public AnimationClip Back;
    public GameObject GrannyInCar;
    public GameObject SparkPut;
    public GameObject EnginePut;
    public GameObject BatteryPut;
    public GameObject CarHood;
    public GameObject SlendrinaSpiritCar;

    public void Fade()
    {
        GO.Fadin = true;
    }

    public void FadeOut()
    {
        GO.Fadin = false;
    }

    public void ForwardE()
    {
        Forward.Play();
        Car["CarForward"].speed = 0.7f;
        Car.Play(Front.name);
    }

    public void ReverseE()
    {
        Reverse.Play();
        Car.Play(Back.name);
    }

    public void Send()
    {
        GO.EndProcess();
    }

    public void SpawnHer()
    {
        GrannyInCar.SetActive(true);
    }

    public void StartCar()
    {
        Start.SetActive(true);
        Wave.SetActive(true);
        SparkPut.SetActive(false);
        EnginePut.SetActive(false);
        BatteryPut.SetActive(false);

        if (CarHood != null)
        {
            CarHood.SetActive(false);
        }

        SlendrinaSpiritCar.SetActive(true);
    }
}