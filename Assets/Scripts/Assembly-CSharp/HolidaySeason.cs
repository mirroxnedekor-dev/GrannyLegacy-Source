// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class HolidaySeason : MonoBehaviour
{
    public GameObject[] HolidayStuff;
    public bool EnableIt;

    private void Start()
    {
        if (PlayerPrefs.GetInt("Holiday") == 0)
        {
            for (int i = 0; i < HolidayStuff.Length; i++)
            {
                HolidayStuff[i].SetActive(false);
            }
        }
        else
        {
            for (int i = 0; i < HolidayStuff.Length; i++)
            {
                HolidayStuff[i].SetActive(true);
            }
        }
    }
}