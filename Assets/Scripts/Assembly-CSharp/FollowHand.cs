// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class FollowHand : MonoBehaviour
{
    private Vector3 OffSet;
    public GameObject Head;
    public float RotateSpeed = 3f;

    private void LateUpdate()
    {
        transform.position = OffSet + Head.transform.position;
        transform.rotation = Quaternion.Slerp(transform.rotation, Head.transform.rotation, Time.deltaTime * RotateSpeed);
    }

    private void Start()
    {
        OffSet = transform.position - Head.transform.position;
    }
}