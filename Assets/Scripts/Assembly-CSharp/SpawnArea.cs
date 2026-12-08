// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SpawnArea
{
    public string areaName;
    public Transform[] freeSpots;
    public int maxItems = 1;
    public int currentItems;
    public List<Transform> usedSpots = new List<Transform>();
    public List<string> allowedItemNames = new List<string>();
    public string mandatoryItemName;
}