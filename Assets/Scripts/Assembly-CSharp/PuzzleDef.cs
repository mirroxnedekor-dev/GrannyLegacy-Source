// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PuzzleDef
{
    public string puzzleName;
    public Transform spawnPoint;
    public List<string> allowedItemNames = new List<string>();
    public List<string> excludeItemNames = new List<string>();
    public int Priority = 16;
    public List<string> requiredItemNames = new List<string>();
    public List<PuzzleForbiddenCombo> forbiddenCombos = new List<PuzzleForbiddenCombo>();
    public List<string> containedItems = new List<string>();
}