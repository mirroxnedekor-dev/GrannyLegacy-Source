// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class TeddyHalloween : MonoBehaviour
{
    public Texture2D TeddyHallo;
    public GameObject Glasses;
    public GameObject March;
    public GameObject Valentine;
    public GameObject BunnyEars;

    private void Start()
    {
        int holiday = PlayerPrefs.GetInt("Holiday");

        if (holiday == 7 || holiday == 6)
        {
            Glasses.SetActive(true);
            transform.GetComponent<MeshRenderer>().enabled = false;
        }
        else if (holiday == 5)
        {
            BunnyEars.SetActive(true);
            transform.GetComponent<MeshRenderer>().enabled = false;
        }
        else if (holiday == 4)
        {
            March.SetActive(true);
            transform.GetComponent<MeshRenderer>().enabled = false;
        }
        else if (holiday == 3)
        {
            Valentine.SetActive(true);
            transform.GetComponent<MeshRenderer>().enabled = false;
        }
        else if (holiday != 2 && holiday == 1)
        {
            transform.parent.gameObject.GetComponent<Renderer>().material.mainTexture = TeddyHallo;
            transform.GetComponent<MeshRenderer>().enabled = false;
        }
    }
}