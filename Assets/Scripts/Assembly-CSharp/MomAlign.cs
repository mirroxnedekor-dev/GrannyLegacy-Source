// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using UnityEngine.AI;

public class MomAlign : MonoBehaviour
{
    public NavMeshAgent agent;
    public float RotMax = 3f;
    public Transform Target;
    public LayerMask Layer;

    public void AlignToGround()
    {
        if (Physics.Raycast(Target.position + Vector3.up * 0.5f, Vector3.down, out RaycastHit hitInfo, 2f, Layer))
        {
            Quaternion quaternion = Quaternion.FromToRotation(Target.up, hitInfo.normal) * Target.rotation;
            Quaternion b = Quaternion.Euler(quaternion.eulerAngles.x, Target.eulerAngles.y, Target.eulerAngles.z);
            Target.rotation = Quaternion.Lerp(Target.rotation, b, Time.deltaTime * RotMax);
        }
    }

    private void Update()
    {
        if (agent.isOnNavMesh)
        {
            AlignToGround();
        }
    }
}