// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class ItemPresetSetup : MonoBehaviour
{
    public ObjectsManager OM;
    public Transform NewPosition;
    public Transform PositionMain_P1;
    public Transform PositionExtra_P1;
    public Transform PositionMain_P2;
    public Transform PositionExtra_P2;
    public Transform PositionMain_P3;
    public Transform PositionExtra_P3;
    public Transform PositionMain_P4;
    public Transform PositionExtra_P4;
    public Transform PositionMain_P5;
    public Transform PositionExtra_P5;

    private void Start()
    {
        if (PlayerPrefs.GetInt("FlashL") == 0)
        {
            if (OM.PresetChoosenCurrent == 0f)
            {
                NewPosition = (PlayerPrefs.GetInt("Extras") == 1) ? PositionExtra_P1 : PositionMain_P1;
            }
            else if (OM.PresetChoosenCurrent == 1f)
            {
                NewPosition = (PlayerPrefs.GetInt("Extras") == 1) ? PositionExtra_P2 : PositionMain_P2;
            }
            else if (OM.PresetChoosenCurrent == 2f)
            {
                NewPosition = (PlayerPrefs.GetInt("Extras") == 1) ? PositionExtra_P3 : PositionMain_P3;
            }
            else if (OM.PresetChoosenCurrent == 3f)
            {
                NewPosition = (PlayerPrefs.GetInt("Extras") == 1) ? PositionExtra_P4 : PositionMain_P4;
            }
            else if (OM.PresetChoosenCurrent == 4f)
            {
                NewPosition = (PlayerPrefs.GetInt("Extras") == 1) ? PositionExtra_P5 : PositionMain_P5;
            }

            transform.position = NewPosition.position;
            transform.rotation = NewPosition.rotation;
        }
    }
}