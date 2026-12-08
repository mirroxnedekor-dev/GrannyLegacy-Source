// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class SantaTV : MonoBehaviour
{
    public GameObject TVVid;
    public bool CanActivate;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player" && CanActivate)
        {
            TVVid.SetActive(true);
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (!CanActivate)
        {
            Destroy(gameObject);
        }
    }
}