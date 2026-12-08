// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class Camera_FovSave : MonoBehaviour
{
    private void Start()
    {
        switch (PlayerPrefs.GetInt("FOV"))
        {
            case 0:
                GetComponent<Camera>().fieldOfView = 60.0f;
                break;
            case 1:
                GetComponent<Camera>().fieldOfView = 65.0f;
                break;
            case 2:
                GetComponent<Camera>().fieldOfView = 70.0f;
                break;
            case 3:
                GetComponent<Camera>().fieldOfView = 75.0f;
                break;
            case 4:
                GetComponent<Camera>().fieldOfView = 80.0f;
                break;
            case 5:
                GetComponent<Camera>().fieldOfView = 85.0f;
                break;
            case 6:
                GetComponent<Camera>().fieldOfView = 90.0f;
                break;
            case 7:
                GetComponent<Camera>().fieldOfView = 95.0f;
                break;
        }

        Destroy(GetComponent<Camera_FovSave>());

        if (PlayerPrefs.GetInt("OcclusionCullingOP") == 0)
        {
            GetComponent<Camera>().useOcclusionCulling = false;
        }
    }
}