// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using UnityEngine.AI;

public class NavAgentDrop : MonoBehaviour
{
    public NavMeshObstacle NavObstacle;
    public GameObject ParentDetectable;

    private void Update()
    {
        int layer;
        if (ParentDetectable != null)
        {
            layer = ParentDetectable.layer;
        }
        else
        {
            layer = transform.parent.gameObject.layer;
        }

        if (layer == LayerMask.GetMask("Door"))
        {
            NavObstacle.carving = false;
        }
        else
        {
            NavObstacle.carving = true;
        }
    }
}