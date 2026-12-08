// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class UndeadBunnyAnimator : MonoBehaviour
{
    public UndeadBunny UB;

    public void Launch()
    {
        UB.RandomWaypoint();
    }

    public void Stop()
    {
        UB.StopTravel();
    }
}