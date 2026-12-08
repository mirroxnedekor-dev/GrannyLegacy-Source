// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class FreeSpotRule : MonoBehaviour
{
    public bool deactivateSpotSpawn;
    public bool specificAreaOnly;
    public float itemsWithinSame;
    public float itemsWithinMax = 2f;
    public FreeSpotRule[] linkedSpots = new FreeSpotRule[0];
}