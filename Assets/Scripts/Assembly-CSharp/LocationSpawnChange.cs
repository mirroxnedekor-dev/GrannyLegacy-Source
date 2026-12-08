// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class LocationSpawnChange : MonoBehaviour
{
    public HE_Spawn HE;
    public float LocationPoint;

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            if (LocationPoint == 1f)
            {
                HE.Floor1 = true;
                HE.Floor2 = false;
                HE.CellarFloor = false;
                HE.OldHouseFloor = false;
            }
            if (LocationPoint == 2f)
            {
                HE.Floor1 = false;
                HE.Floor2 = true;
                HE.CellarFloor = false;
                HE.OldHouseFloor = false;
            }
            if (LocationPoint == 3f)
            {
                HE.Floor1 = false;
                HE.Floor2 = false;
                HE.CellarFloor = true;
                HE.OldHouseFloor = false;
            }
            if (LocationPoint == 4f)
            {
                HE.Floor1 = false;
                HE.Floor2 = false;
                HE.CellarFloor = false;
                HE.OldHouseFloor = true;
            }
        }
    }
}