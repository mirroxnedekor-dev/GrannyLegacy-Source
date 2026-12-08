// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class CowlegRuin : MonoBehaviour
{
    public GameObject RuinParts;
    public GameObject EffectRuin;

    public void RuinMeat()
    {
        RuinParts.SetActive(true);
        RuinParts.transform.parent = null;
        Instantiate(EffectRuin, RuinParts.transform);
        Destroy(gameObject);
    }
}