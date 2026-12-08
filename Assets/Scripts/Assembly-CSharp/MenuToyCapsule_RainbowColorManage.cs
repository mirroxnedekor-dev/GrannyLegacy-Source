// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class MenuToyCapsule_RainbowColorManage : MonoBehaviour
{
    public GameObject RainbowGlow;
    public Renderer Renderer;
    public string SpecificName;

    private void Update()
    {
        if (Renderer.material.mainTexture != null && Renderer.material.mainTexture.name.StartsWith(SpecificName))
        {
            RainbowGlow.SetActive(true);
            return;
        }
        RainbowGlow.SetActive(false);
    }
}