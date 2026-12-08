// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class EndSceneHolidays : MonoBehaviour
{
    public GameObject Santa;
    public Renderer SantaRenderer;
    public Color NewSantaColor;
    public Renderer TheEndTR;
    public Texture2D MerryCHText;
    public GameObject[] holidayPrideStuff;

    private void Update()
    {
        if (PlayerPrefs.GetInt("Holiday") == 2)
        {
            Santa.SetActive(true);
            Santa.GetComponent<Animator>().Play("Idle1");
            SantaRenderer.material.color = NewSantaColor;
            TheEndTR.material.mainTexture = MerryCHText;
        }

        if (PlayerPrefs.GetInt("Holiday") == 6)
        {
            for (int i = 0; i < holidayPrideStuff.Length; i++)
            {
                holidayPrideStuff[i].SetActive(true);
            }
        }
    }
}