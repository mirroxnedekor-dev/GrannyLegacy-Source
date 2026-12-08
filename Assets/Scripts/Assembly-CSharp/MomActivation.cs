// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class MomActivation : MonoBehaviour
{
    public GameObject MomAppearS;
    public GameObject Mom;
    public GameObject MusicCellar;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            Mom.SetActive(true);
            MomAppearS.SetActive(true);
            MusicCellar.SetActive(true);
            Destroy(gameObject);
        }
    }
}