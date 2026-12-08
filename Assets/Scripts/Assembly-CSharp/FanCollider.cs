// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class FanCollider : MonoBehaviour
{
    public bool Interactable;
    public ScreenEffects SE;
    public AudioClip HurtSound;

    private IEnumerator FanHand()
    {
        yield return new WaitForSeconds(5f);
        Interactable = true;
    }

    public void Hurt()
    {
        AudioSource.PlayClipAtPoint(HurtSound, transform.position);
        SE.FanHurt();
        StartCoroutine(FanHand());
        Interactable = false;
    }
}