// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class VersionControlItemChange : MonoBehaviour
{
    public int VersionPlayerPrefs1;
    public int VersionPlayerPrefs2;
    public int VersionPlayerPrefs3;
    public Transform[] ObjectsToReposition;

    private void Start()
    {
        if (PlayerPrefs.GetInt("FlashL") == 0 &&
            (PlayerPrefs.GetInt("CURVERSION") == VersionPlayerPrefs1 ||
             PlayerPrefs.GetInt("CURVERSION") == VersionPlayerPrefs2 ||
             PlayerPrefs.GetInt("CURVERSION") == VersionPlayerPrefs3))
        {
            foreach (Transform obj in ObjectsToReposition)
            {
                obj.transform.position = transform.position;
                obj.transform.rotation = transform.rotation;
            }
        }
    }
}