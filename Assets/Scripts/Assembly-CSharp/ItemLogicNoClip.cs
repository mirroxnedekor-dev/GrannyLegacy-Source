// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class ItemLogicNoClip : MonoBehaviour
{
    public string otherGameObjectNameIgnore;

    private void Start()
    {
        if (string.IsNullOrEmpty(otherGameObjectNameIgnore))
        {
            return;
        }

        GameObject target = GameObject.Find(otherGameObjectNameIgnore);
        if (target == null)
        {
            return;
        }

        Collider targetCol = target.GetComponentInParent<Collider>();
        MeshCollider myCol = GetComponent<MeshCollider>();

        if (targetCol != null && myCol != null)
        {
            Physics.IgnoreCollision(targetCol, myCol);
        }
    }
}