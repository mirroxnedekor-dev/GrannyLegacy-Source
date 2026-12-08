// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class AttachToConstrainedParent : MonoBehaviour
{
    public Transform parent;
    public bool forceIt;
    public Vector3 localPos;
    public bool attached;

    private void LateUpdate()
    {
        if (attached)
        {
            transform.position = parent.TransformPoint(localPos);
        }

        if (forceIt)
        {
            for (int i = 0; i < transform.childCount; i++)
            {
                Transform child = transform.GetChild(i);
                child.localPosition = new Vector3(child.localPosition.x, 0f, child.localPosition.z);
            }
        }
    }

    private void Start()
    {
        localPos = parent.InverseTransformPoint(transform.position);
        attached = true;
    }
}