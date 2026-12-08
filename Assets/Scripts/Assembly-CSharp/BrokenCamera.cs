// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class BrokenCamera : MonoBehaviour
{
    public bool Initiated;
    public GameObject Components;

    private void Start()
    {
        if (!Initiated)
        {
            Initiated = true;
            gameObject.SetActive(false);
        }
    }
}