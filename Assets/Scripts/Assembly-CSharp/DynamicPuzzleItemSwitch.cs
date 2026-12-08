// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class DynamicPuzzleItemSwitch : MonoBehaviour
{
    public Transform PositionSwitch1;
    public Transform PositionSwitch2;
    public GameObject OtherObjectToSwitch;
    public float DisableChance = 50f;

    private void Start()
    {
        if (PlayerPrefs.GetInt("FlashLUnable") == 1)
        {
            if (Random.Range(0f, 100f) < DisableChance)
            {
                transform.position = PositionSwitch1.position;
                transform.rotation = PositionSwitch1.rotation;
                OtherObjectToSwitch.transform.position = PositionSwitch2.position;
                OtherObjectToSwitch.transform.rotation = PositionSwitch2.rotation;
            }

            Destroy(GetComponent<DynamicPuzzleItemSwitch>());
        }
        else
        {
            Destroy(GetComponent<DynamicPuzzleItemSwitch>());
        }
    }
}