// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections.Generic;
using UnityEngine;

public class ItemSeedData : MonoBehaviour
{
    public string itemName;
    [Tooltip("1=escape-only, 2=escape+puzzle, 3=puzzle-only, 3=free")]
    public int category = 3;
    public List<string> containedItems = new List<string>();

    public void OnDestroy()
    {
        WeightController weightController = FindObjectOfType<WeightController>();
        if (weightController != null)
        {
            weightController.RemoveItem(this);
        }
    }
}