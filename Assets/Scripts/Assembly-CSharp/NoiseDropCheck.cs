// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class NoiseDropCheck : MonoBehaviour
{
    public bool CanRepos;
    public Transform RespawnPoint;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "noiseobject" || other.gameObject.tag == "noiseobiect")
        {
            if (CanRepos)
            {
                other.gameObject.transform.position = RespawnPoint.position;
            }
        }
    }
}