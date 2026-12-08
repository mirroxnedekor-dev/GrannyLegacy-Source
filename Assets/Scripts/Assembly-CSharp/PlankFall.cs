// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class PlankFall : MonoBehaviour
{
    public AudioClip BreakSound;

    public void BreakPlank()
    {
        GetComponent<Rigidbody>().isKinematic = false;
        AudioSource.PlayClipAtPoint(BreakSound, transform.position);
        gameObject.AddComponent<OutlineCheck>();
        gameObject.name = "BrokePlank";
        gameObject.AddComponent<ItemSeedData>();
        GetComponent<ItemSeedData>().itemName = "Plank";
        gameObject.layer = LayerMask.NameToLayer("Item");
    }
}