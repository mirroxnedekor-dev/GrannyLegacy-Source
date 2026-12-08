// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class HE_Spawn : MonoBehaviour
{
    public bool Floor1;
    public bool Floor2;
    public bool CellarFloor;
    public bool OldHouseFloor;

    public void EnterCellar()
    {
        Floor1 = false;
        Floor2 = false;
        CellarFloor = true;
        OldHouseFloor = false;
    }

    public void EnterF1()
    {
        Floor1 = true;
        Floor2 = false;
        CellarFloor = false;
        OldHouseFloor = false;
    }

    public void EnterF2()
    {
        Floor1 = false;
        Floor2 = true;
        CellarFloor = false;
        OldHouseFloor = false;
    }

    public void EnterOldH()
    {
        Floor1 = false;
        Floor2 = false;
        CellarFloor = false;
        OldHouseFloor = true;
    }
}