// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class TriggerBackgroundNoise : MonoBehaviour
{
    public BGManager BGManager;
    public bool Attic;
    public bool Outside;
    public bool Inside;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            if (Attic)
            {
                BGManager.InAttic = true;
                BGManager.InHouse = false;
                BGManager.InOutside = false;
            }
            else if (Outside)
            {
                BGManager.InAttic = false;
                BGManager.InHouse = false;
                BGManager.InOutside = true;
            }
            else if (Inside)
            {
                BGManager.InAttic = false;
                BGManager.InHouse = true;
                BGManager.InOutside = false;
            }
        }
    }
}