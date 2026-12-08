// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class RepositionThings : MonoBehaviour
{
    public Vector3 NewPosition;
    public bool Coloring;
    public Renderer Obj;

    private void Start()
    {
        transform.localPosition = NewPosition;
        if (Coloring)
        {
            Obj.material.color = new Color(0.745283f, 0.745283f, 0.745283f, 1f);
        }
    }
}