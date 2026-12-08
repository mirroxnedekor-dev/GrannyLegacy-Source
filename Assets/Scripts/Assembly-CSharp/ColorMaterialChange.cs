// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class ColorMaterialChange : MonoBehaviour
{
    public Renderer Renderer;
    public Color ColorSwitch;

    private void Start()
    {
        Renderer.material.color = ColorSwitch;
    }
}