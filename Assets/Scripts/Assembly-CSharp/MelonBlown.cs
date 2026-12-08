// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class MelonBlown : MonoBehaviour
{
    public Transform ItemStuffPoint;
    public GameObject ItemStuff;

    private void Start()
    {
        ItemStuff.transform.parent = null;
        ItemStuff.transform.position = ItemStuffPoint.position;
        ItemStuff.transform.rotation = ItemStuffPoint.rotation;
    }
}