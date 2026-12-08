// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class FloorPiece : MonoBehaviour
{
    public Collider SelfPiece;
    public Collider[] OtherPieces;

    public void CollisionIsTrue()
    {
        foreach (Collider collider in OtherPieces)
        {
            Physics.IgnoreCollision(SelfPiece, collider, false);
        }
    }

    private void Start()
    {
        foreach (Collider collider in OtherPieces)
        {
            Physics.IgnoreCollision(SelfPiece, collider, true);
        }
    }
}