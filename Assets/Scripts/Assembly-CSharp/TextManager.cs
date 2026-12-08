// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class TextManager : MonoBehaviour
{
    public float TimeF = 5f;
    public float Max = 1.7f;
    public float ActualTextAmount = 4f;

    public void Add()
    {
        TimeF = ActualTextAmount;
    }

    public void Stop()
    {
        TimeF = 0f;
        gameObject.SetActive(false);
    }

    private void Update()
    {
        TimeF -= Time.deltaTime * Max;
        if (TimeF < 0f)
        {
            gameObject.SetActive(false);
        }
    }
}