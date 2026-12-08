// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class SmokeAmmo : MonoBehaviour
{
    public Rigidbody rigid;
    public ParticleSystem e;
    public bool canGoOff;

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(1f);
        canGoOff = true;
    }

    private void Update()
    {
        if (canGoOff && rigid.velocity.magnitude < 0.1f && !e.isStopped)
        {
            e.loop = false;
        }
    }
}