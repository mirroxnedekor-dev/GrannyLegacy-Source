// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;
using TMPro;

public class LoadingDetail : MonoBehaviour
{
    public TMP_Text Text;

    private void Start()
    {
        StartCoroutine(TimerGo());
    }

    private IEnumerator TimerGo()
    {
        Text.text = "Loading.";
        yield return new WaitForSeconds(0.1f);
        Text.text = "Loading..";
        yield return new WaitForSeconds(0.1f);
        Text.text = "Loading...";
        yield return new WaitForSeconds(0.1f);
        Text.text = "Loading.";
        yield return new WaitForSeconds(0.1f);
        Text.text = "Loading..";
        yield return new WaitForSeconds(0.1f);
        Text.text = "Loading...";
        yield return new WaitForSeconds(0.1f);
        StartCoroutine(TimerGo());
    }
}