// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class GrannyCarEnding : MonoBehaviour
{
    public Animation GrannyAnim;
    public float SpeedWalk = 1.7f;

    public void EndGrannyWalk()
    {
        GrannyAnim.CrossFade("idle_3", 0.8f);
    }

    public void GrannyWalk()
    {
        GrannyAnim.Play("Granny_Wander");
        GrannyAnim["Granny_Wander"].speed = SpeedWalk;
    }
}