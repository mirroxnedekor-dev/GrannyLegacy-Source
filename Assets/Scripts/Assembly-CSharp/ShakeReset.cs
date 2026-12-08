// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class ShakeReset : MonoBehaviour
{
    public void ResetLogic()
    {
        transform.eulerAngles = new Vector3(0f, 0f, 0f);
    }
}