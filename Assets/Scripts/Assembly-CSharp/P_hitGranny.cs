// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class P_hitGranny : MonoBehaviour
{
    public AI_Granny Granny;

    public void HitAttempt()
    {
        if (!Granny.PepperedEnemy && !Granny.IsDying && !Granny.CaughtPlayer)
        {
            Granny.PepperHit();
        }
    }
}