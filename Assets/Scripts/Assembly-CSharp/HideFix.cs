// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class HideFix : MonoBehaviour
{
    public PlayerStatus PlayerStatus;
    public Transform PosFixPlayerOn;
    public AI_Granny Granny;
    public AI_Grandpa Grandpa;
    public float DistancePlayerDetected = 2f;
    public Transform PlayerTransform;
    public LayerMask RaycastMask;
    public bool isPlayerHidden;
    public bool InTR;
    public bool ForBY;
    public BGManager BGM;

    public void EnterHideState()
    {
        isPlayerHidden = true;
        Granny.PlayerSpot = PosFixPlayerOn.transform;
        Grandpa.PlayerSpot = PosFixPlayerOn.transform;
    }

    public void ExitHideState()
    {
        isPlayerHidden = false;
        Granny.PlayerSpot = Granny.Player.transform;
        Grandpa.PlayerSpot = Grandpa.Player.transform;
    }

    private void Update()
    {
        if (PlayerTransform == null)
        {
            return;
        }

        float distance = Vector3.Distance(transform.position, PlayerTransform.position);
        Vector3 direction = (PlayerTransform.position - transform.position).normalized;
        bool hit = Physics.Raycast(transform.position, direction, distance, RaycastMask);

        if (distance > DistancePlayerDetected)
        {
            hit = false;
        }

        if (!hit || InTR)
        {
            if (isPlayerHidden)
            {
                ExitHideState();
            }
            return;
        }

        if (!ForBY)
        {
            if (!isPlayerHidden)
            {
                EnterHideState();
            }
            return;
        }

        if (!BGM.InOutside)
        {
            if (isPlayerHidden)
            {
                ExitHideState();
            }
        }
        else if (!isPlayerHidden)
        {
            EnterHideState();
        }
    }
}