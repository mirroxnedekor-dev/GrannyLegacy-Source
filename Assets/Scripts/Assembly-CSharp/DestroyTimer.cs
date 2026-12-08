// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class DestroyTimer : MonoBehaviour
{
    public float TimeW = 10f;

    private void Start()
    {
        StartCoroutine(TimerGoes());
    }

    private IEnumerator TimerGoes()
    {
        yield return new WaitForSeconds(TimeW);

        if (gameObject.transform.parent != null)
        {
            Destroy(gameObject.transform.parent.gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}