// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using UnityEngine.AI;

public class SaunaNoiseFix : MonoBehaviour
{
    public SaunaDeath Sdeath;
    public Transform RespawnPoint;
    public Transform RespawnPointNo;
    public NavMeshObstacle Obstacle;

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "noiseobject" || other.gameObject.tag == "noiseobiect")
        {
            if (Sdeath.Sauna.PutHandle || Sdeath.Sauna.Closed)
            {
                other.gameObject.transform.position = RespawnPointNo.position;
            }
            else
            {
                other.gameObject.transform.position = RespawnPoint.position;
            }
        }
    }
}