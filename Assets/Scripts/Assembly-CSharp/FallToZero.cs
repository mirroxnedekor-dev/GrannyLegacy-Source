// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class FallToZero : MonoBehaviour
{
    public FallingHolder FH;
    public FallZeroCheck FZC;
    public bool Working = true;
    public float DurationMaxedOut = 0.35f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player" && FZC.OnCloset && Working)
        {
            FH.DurateCan = DurationMaxedOut;
            FH.fallDuration = DurationMaxedOut;
            Working = false;
            StartCoroutine(TimerFunction());
        }
    }

    private IEnumerator TimerFunction()
    {
        yield return new WaitForSeconds(1f);
        Working = true;
    }
}