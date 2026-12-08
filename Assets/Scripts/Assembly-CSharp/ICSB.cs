// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class ICSB : MonoBehaviour
{
    public GameObject ShotgunHand;
    public GameObject ShotgunDHand;
    public GameObject ObjectCover;

    private void Update()
    {
        if (ObjectCover.activeSelf)
        {
            if (ShotgunHand.activeSelf || ShotgunDHand.activeSelf)
            {
                ObjectCover.SetActive(false);
            }
        }
        else if (!ShotgunHand.activeSelf && !ShotgunDHand.activeSelf)
        {
            ObjectCover.SetActive(true);
        }
    }
}