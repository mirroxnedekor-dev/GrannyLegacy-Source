// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class OldWoodTransferSH : MonoBehaviour
{
    private void Start()
    {
        GetComponent<Renderer>().material.shader = Shader.Find("Standard");
        Destroy(GetComponent<OldWoodTransferSH>());
    }
}