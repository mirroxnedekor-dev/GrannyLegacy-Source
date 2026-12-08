// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using UnityEngine.UI;

public class ToggleOn_CertainColor : MonoBehaviour
{
    public Image ItemImage;
    public string ItemColoredPref;
    public int PrefIntSpecific;
    public Color SpecificColorChoosen;
    public string SpecificNameForColorPref;
    public bool IsRainbow;
    public float TimerRainbow;

    private void Start()
    {
        if (PlayerPrefs.GetInt(ItemColoredPref) == PrefIntSpecific)
        {
            ItemImage.color = SpecificColorChoosen;
            GetComponent<Toggle>().isOn = true;
        }
    }

    private void Update()
    {
        if (GetComponent<Toggle>().isOn)
        {
            ItemImage.color = SpecificColorChoosen;
            PlayerPrefs.SetInt(ItemColoredPref, PrefIntSpecific);

            if (IsRainbow)
            {
                TimerRainbow += Time.deltaTime;
                if (TimerRainbow > 0.3f)
                {
                    TimerRainbow = 0f;

                    if (SpecificColorChoosen == Color.cyan)
                    {
                        SpecificColorChoosen = Color.red;
                    }
                    else if (SpecificColorChoosen == Color.red)
                    {
                        SpecificColorChoosen = Color.yellow;
                    }
                    else if (SpecificColorChoosen == Color.magenta)
                    {
                        SpecificColorChoosen = Color.white;
                    }
                    else if (SpecificColorChoosen == Color.yellow)
                    {
                        SpecificColorChoosen = Color.magenta;
                    }
                    else if (SpecificColorChoosen == Color.white)
                    {
                        SpecificColorChoosen = Color.blue;
                    }
                    else if (SpecificColorChoosen == Color.blue)
                    {
                        SpecificColorChoosen = Color.green;
                    }
                    else if (SpecificColorChoosen == Color.green)
                    {
                        SpecificColorChoosen = Color.cyan;
                    }
                }
            }
        }

        if (PlayerPrefs.GetInt(SpecificNameForColorPref) == 1)
        {
            GetComponent<Toggle>().interactable = true;
        }
    }
}