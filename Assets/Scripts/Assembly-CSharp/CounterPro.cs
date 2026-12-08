// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using TMPro;

public class CounterPro : MonoBehaviour
{
    public TMP_Text ListNumb;
    public float CurrentList = 1f;
    public GameObject NextB;
    public GameObject BackB;
    public GameObject L1;
    public GameObject L2;
    public GameObject L3;
    public GameObject L4;

    public void Back()
    {
        CurrentList -= 1f;
    }

    public void Next()
    {
        CurrentList += 1f;
    }

    private void Update()
    {
        if (CurrentList == 1f)
        {
            ListNumb.text = "1 / 4";
            BackB.SetActive(false);
            NextB.SetActive(true);
            L1.SetActive(true);
            L2.SetActive(false);
            L3.SetActive(false);
            L4.SetActive(false);
        }
        else if (CurrentList == 2f)
        {
            ListNumb.text = "2 / 4";
            BackB.SetActive(true);
            NextB.SetActive(true);
            L1.SetActive(false);
            L2.SetActive(true);
            L3.SetActive(false);
            L4.SetActive(false);
        }
        else if (CurrentList == 3f)
        {
            ListNumb.text = "3 / 4";
            BackB.SetActive(true);
            NextB.SetActive(true);
            L1.SetActive(false);
            L2.SetActive(false);
            L3.SetActive(true);
            L4.SetActive(false);
        }
        else if (CurrentList == 4f)
        {
            ListNumb.text = "4 / 4";
            BackB.SetActive(true);
            NextB.SetActive(false);
            L1.SetActive(false);
            L2.SetActive(false);
            L3.SetActive(false);
            L4.SetActive(true);
        }
    }
}