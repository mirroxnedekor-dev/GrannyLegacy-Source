// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using TMPro;

public class DropdownSample : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI text;

    [SerializeField]
    private TMP_Dropdown dropdownWithoutPlaceholder;

    [SerializeField]
    private TMP_Dropdown dropdownWithPlaceholder;

    public void OnButtonClick()
    {
        if (dropdownWithPlaceholder.value > -1)
        {
            text.text = "Selected values:\n" + dropdownWithoutPlaceholder.value + " - " + dropdownWithPlaceholder.value;
        }
        else
        {
            text.text = "Error: Please make a selection";
        }
    }
}