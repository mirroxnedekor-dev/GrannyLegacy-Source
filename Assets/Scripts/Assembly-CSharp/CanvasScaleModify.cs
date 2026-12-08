// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using UnityEngine.UI;

public class CanvasScaleModify : MonoBehaviour
{
    public CanvasScaler CS;
    public float ultrawideAspect = 2f;

    private void Awake()
    {
        float aspect = (float)Screen.width / Screen.height;
        if (aspect >= ultrawideAspect)
        {
            CS.matchWidthOrHeight = 1f;
        }
        else
        {
            CS.matchWidthOrHeight = 0f;
        }
    }
}