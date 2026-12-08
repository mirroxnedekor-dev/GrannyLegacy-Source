// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class GroundFollower : MonoBehaviour
{
    public float HeightOffset = 0.05f;
    public float MaxRayDistance = 10.0f;
    public LayerMask GroundMask;

    private void Update()
    {
        if (Physics.Raycast(transform.position + Vector3.up * 0.5f, Vector3.down, out RaycastHit hit, MaxRayDistance, GroundMask))
        {
            Vector3 pos = transform.position;
            pos.y = hit.point.y + HeightOffset;
            transform.position = pos;
        }
    }
}