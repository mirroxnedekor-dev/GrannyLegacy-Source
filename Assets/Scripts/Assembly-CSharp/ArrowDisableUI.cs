// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using UnityEngine.UI;

public class ArrowDisableUI : MonoBehaviour
{
    public Button Other;
    public Button ThisB;

    private void Update()
    {
        ThisB.interactable = Other.interactable;
    }
}