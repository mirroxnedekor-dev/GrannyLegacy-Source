// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class Cardboard_Reposition : MonoBehaviour
{
    public Rigidbody Rigidbody;
    public Transform RepositionTransform;

    private void Start()
    {
        transform.position = RepositionTransform.position;
        transform.rotation = RepositionTransform.rotation;
        Rigidbody.isKinematic = false;
    }
}