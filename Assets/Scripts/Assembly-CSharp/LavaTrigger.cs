// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class LavaTrigger : MonoBehaviour
{
    public Lava L;
    public PlayerStatus PS;
    public AudioClip lavaDieSound;
    public FallingHolder FH;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            if (!PS.Killed && !PS.IsJumpscared)
            {
                PS.NormalDeath();
                L.GetComponent<AudioSource>().PlayOneShot(lavaDieSound);
                FH.TestStop();
                FH.isFalling = false;
            }
        }
    }
}