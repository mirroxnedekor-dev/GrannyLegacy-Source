// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class FSP_ContinuousRotation : MonoBehaviour
{
    public float X;
    public float Y;
    public float Z;
    public bool local;

    private void Update()
    {
        if (local)
        {
            transform.Rotate(Time.deltaTime * X, Time.deltaTime * Y, Time.deltaTime * Z);
            return;
        }

        transform.Rotate(Time.deltaTime * X, Time.deltaTime * Y, Time.deltaTime * Z, Space.World);
    }
}