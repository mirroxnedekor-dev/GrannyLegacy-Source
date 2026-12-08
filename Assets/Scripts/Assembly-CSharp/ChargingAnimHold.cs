// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class ChargingAnimHold : MonoBehaviour
{
    public PickRay Ray;
    public bool IsLoading;
    public PlayerStatus Status;
    public GameObject Item;

    public void GivePoints()
    {
        Ray.ChargePoints = 2f;
    }

    public void PlayIt()
    {
        GetComponent<Animation>().Play("RechargeBaton");
    }

    public void RayPickBaton()
    {
        if (!Status.Killed)
        {
            Ray.PickBaton();
            return;
        }

        Instantiate(Item, transform.position, transform.rotation).GetComponent<ItemSpawn>().CountItem = 12f;
    }

    public void StopCharge()
    {
        IsLoading = false;
    }
}