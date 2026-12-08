// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using UnityEngine.Animations;

public class ParentStatusObject : MonoBehaviour
{
    public int VersionPlayerPrefs1;
    public Transform o;
    public bool Assign;
    public Transform ParentAssign;

    private void Start()
    {
        if (PlayerPrefs.GetInt("CURVERSION") == VersionPlayerPrefs1 && PlayerPrefs.GetInt("FlashL") == 0)
        {
            if (!Assign)
            {
                o.parent = null;
                return;
            }

            ParentConstraint constraint = o.GetComponent<ParentConstraint>();
            if (constraint != null)
            {
                Destroy(constraint);
            }

            o.parent = ParentAssign;
        }
    }
}