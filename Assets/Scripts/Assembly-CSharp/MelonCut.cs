// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class MelonCut : MonoBehaviour
{
    public GameObject Melon;
    public GameObject DeadMelon;
    public GameObject Noice;
    public GameObject CutArea;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "GuillotineBlade")
        {
            if (Melon.activeSelf)
            {
                Instantiate(Noice, transform.position, transform.rotation);
                Melon.SetActive(false);
                DeadMelon.SetActive(true);
            }
            else
            {
                Instantiate(Noice, transform.position, transform.rotation);
            }
            CutArea.SetActive(false);
        }
    }
}