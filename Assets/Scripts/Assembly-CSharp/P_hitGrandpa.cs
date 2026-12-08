// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class P_hitGrandpa : MonoBehaviour
{
    public AI_Grandpa Grandpa;

    public void HitAttempt()
    {
        if (!Grandpa.PepperedEnemy && !Grandpa.IsDying && !Grandpa.CaughtPlayer)
        {
            Grandpa.PepperHit();
        }
    }
}