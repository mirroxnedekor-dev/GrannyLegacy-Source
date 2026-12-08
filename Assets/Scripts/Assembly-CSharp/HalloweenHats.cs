// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class HalloweenHats : MonoBehaviour
{
    public Renderer DisRenderer;
    public GameObject HalloweenObject;
    public GameObject MarchObject;
    public GameObject BeachObject;
    public GameObject ValentineObject;
    public GameObject EasterObject;
    public bool ConstantlyChecking;

    private void Start()
    {
        if (PlayerPrefs.GetInt("Holiday") == 7)
        {
            DisRenderer.enabled = false;
            BeachObject.SetActive(true);
            HalloweenObject.SetActive(false);
            MarchObject.SetActive(false);
            ValentineObject.SetActive(false);
            EasterObject.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 6)
        {
            DisRenderer.enabled = false;
            BeachObject.SetActive(false);
            HalloweenObject.SetActive(false);
            MarchObject.SetActive(false);
            ValentineObject.SetActive(false);
            EasterObject.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 5)
        {
            DisRenderer.enabled = false;
            EasterObject.SetActive(true);
            HalloweenObject.SetActive(false);
            MarchObject.SetActive(false);
            BeachObject.SetActive(false);
            ValentineObject.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 4)
        {
            DisRenderer.enabled = false;
            MarchObject.SetActive(true);
            HalloweenObject.SetActive(false);
            BeachObject.SetActive(false);
            ValentineObject.SetActive(false);
            EasterObject.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 3)
        {
            DisRenderer.enabled = false;
            ValentineObject.SetActive(true);
            MarchObject.SetActive(false);
            BeachObject.SetActive(false);
            HalloweenObject.SetActive(false);
            EasterObject.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 2)
        {
            DisRenderer.enabled = true;
            HalloweenObject.SetActive(false);
            MarchObject.SetActive(false);
            BeachObject.SetActive(false);
            ValentineObject.SetActive(false);
            EasterObject.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 1)
        {
            DisRenderer.enabled = false;
            HalloweenObject.SetActive(true);
            MarchObject.SetActive(false);
            BeachObject.SetActive(false);
            ValentineObject.SetActive(false);
            EasterObject.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 0)
        {
            DisRenderer.enabled = false;
            MarchObject.SetActive(false);
            BeachObject.SetActive(false);
            ValentineObject.SetActive(false);
            EasterObject.SetActive(false);
            HalloweenObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (!ConstantlyChecking)
        {
            return;
        }

        if (PlayerPrefs.GetInt("Holiday") == 7)
        {
            DisRenderer.enabled = false;
            BeachObject.SetActive(true);
            HalloweenObject.SetActive(false);
            MarchObject.SetActive(false);
            ValentineObject.SetActive(false);
            EasterObject.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 6)
        {
            DisRenderer.enabled = false;
            BeachObject.SetActive(false);
            HalloweenObject.SetActive(false);
            MarchObject.SetActive(false);
            ValentineObject.SetActive(false);
            EasterObject.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 5)
        {
            DisRenderer.enabled = false;
            EasterObject.SetActive(true);
            HalloweenObject.SetActive(false);
            MarchObject.SetActive(false);
            BeachObject.SetActive(false);
            ValentineObject.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 4)
        {
            DisRenderer.enabled = false;
            MarchObject.SetActive(true);
            HalloweenObject.SetActive(false);
            BeachObject.SetActive(false);
            ValentineObject.SetActive(false);
            EasterObject.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 3)
        {
            DisRenderer.enabled = false;
            ValentineObject.SetActive(true);
            MarchObject.SetActive(false);
            BeachObject.SetActive(false);
            HalloweenObject.SetActive(false);
            EasterObject.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 2)
        {
            DisRenderer.enabled = true;
            HalloweenObject.SetActive(false);
            MarchObject.SetActive(false);
            BeachObject.SetActive(false);
            ValentineObject.SetActive(false);
            EasterObject.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 1)
        {
            DisRenderer.enabled = false;
            HalloweenObject.SetActive(true);
            MarchObject.SetActive(false);
            BeachObject.SetActive(false);
            ValentineObject.SetActive(false);
            EasterObject.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 0)
        {
            DisRenderer.enabled = false;
            MarchObject.SetActive(false);
            BeachObject.SetActive(false);
            ValentineObject.SetActive(false);
            EasterObject.SetActive(false);
            HalloweenObject.SetActive(false);
        }
    }
}