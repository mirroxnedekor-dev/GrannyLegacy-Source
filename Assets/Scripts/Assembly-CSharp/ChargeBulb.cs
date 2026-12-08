// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class ChargeBulb : MonoBehaviour
{
    public GameObject Zap;
    public Renderer Lamp;

    private void Start()
    {
        Lamp.material.color = Color.red;
    }

    public void ZapIT()
    {
        Zap.SetActive(true);
        Lamp.material.color = Color.green;
    }
}