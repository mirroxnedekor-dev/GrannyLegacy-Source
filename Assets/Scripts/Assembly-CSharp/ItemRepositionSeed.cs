// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

public class ItemRepositionSeed : MonoBehaviour
{
    public bool RepositionedItem;
    public Transform Pliers;
    public Transform MasterKey;
    public Transform Hammer;
    public Transform PDKey;
    public Transform Code;
    public Transform SafeKey;
    public Transform WPKey;
    public Transform Battery;
    public Transform Winch;
    public Transform Melon;
    public Transform PlayHouseKey;
    public Transform RedCog;
    public Transform OrangeCog;
    public Transform Barrel;
    public Transform Buttstock;
    public Transform Trigger;
    public Transform CarKey;
    public Transform SparkPlug;
    public Transform Gas;
    public Transform Engine;
    public Transform CarBattery;
    public Transform Wrench;
    public Transform Book;
    public Transform Meat;
    public Transform SPKey;
    public Transform Remote;
    public Transform BirdSeed;
    public Transform WheelCrank;
    public Transform ChainCutter;
    public Transform WoodenStick;
    public Transform RustyKey;
    public Transform RoboData;
    public Transform Baton;
    public Transform ECKey;
    public Transform Fuse;
    public bool Rigid;
    public Dictionary<string, ValueTuple<Transform, string>> itemMap;

    public void Awake()
    {
        itemMap = new Dictionary<string, ValueTuple<Transform, string>>
        {
            { "Pliers", new ValueTuple<Transform, string>(Pliers, "SpotReposition_Pliers") },
            { "MasterKey", new ValueTuple<Transform, string>(MasterKey, "SpotReposition_MasterKey") },
            { "Hammer", new ValueTuple<Transform, string>(Hammer, "SpotReposition_Hammer") },
            { "PDKey", new ValueTuple<Transform, string>(PDKey, "SpotReposition_PDKey") },
            { "Code", new ValueTuple<Transform, string>(Code, "SpotReposition_Code") },
            { "SafeKey", new ValueTuple<Transform, string>(SafeKey, "SpotReposition_SafeKey") },
            { "WPKey", new ValueTuple<Transform, string>(WPKey, "SpotReposition_WPKey") },
            { "Battery", new ValueTuple<Transform, string>(Battery, "SpotReposition_Battery") },
            { "Winch", new ValueTuple<Transform, string>(Winch, "SpotReposition_Winch") },
            { "Melon", new ValueTuple<Transform, string>(Melon, "SpotReposition_Melon") },
            { "PlayKey", new ValueTuple<Transform, string>(PlayHouseKey, "SpotReposition_PlayHouseKey") },
            { "RedCog", new ValueTuple<Transform, string>(RedCog, "SpotReposition_Cogs") },
            { "OrangeCog", new ValueTuple<Transform, string>(OrangeCog, "SpotReposition_Cogs") },
            { "Shotgun_Barrel", new ValueTuple<Transform, string>(Barrel, "SpotReposition_Barrel") },
            { "Shotgun_Buttstock", new ValueTuple<Transform, string>(Buttstock, "SpotReposition_Buttstock") },
            { "Shotgun_Trigger", new ValueTuple<Transform, string>(Trigger, "SpotReposition_Trigger") },
            { "CarKey", new ValueTuple<Transform, string>(CarKey, "SpotReposition_CarKey") },
            { "SparkPlug", new ValueTuple<Transform, string>(SparkPlug, "SpotReposition_SparkPlug") },
            { "Gas", new ValueTuple<Transform, string>(Gas, "SpotReposition_Gas") },
            { "Engine", new ValueTuple<Transform, string>(Engine, "SpotReposition_Engine") },
            { "CarBattery", new ValueTuple<Transform, string>(CarBattery, "SpotReposition_CarBattery") },
            { "Wrench", new ValueTuple<Transform, string>(Wrench, "SpotReposition_Wrench") },
            { "Book", new ValueTuple<Transform, string>(Book, "SpotReposition_Book") },
            { "Meat", new ValueTuple<Transform, string>(Meat, "SpotReposition_Meat") },
            { "SPKey", new ValueTuple<Transform, string>(SPKey, "SpotReposition_SPKey") },
            { "Remote", new ValueTuple<Transform, string>(Remote, "SpotReposition_Remote") },
            { "BirdSeed", new ValueTuple<Transform, string>(BirdSeed, "SpotReposition_Seed") },
            { "WheelCrank", new ValueTuple<Transform, string>(WheelCrank, "SpotReposition_WheelCrank") },
            { "ChainCutter", new ValueTuple<Transform, string>(ChainCutter, "SpotReposition_ChainCutter") },
            { "WoodenStick", new ValueTuple<Transform, string>(WoodenStick, "SpotReposition_Stick") },
            { "RustyKey", new ValueTuple<Transform, string>(RustyKey, "SpotReposition_RustyKey") },
            { "RoboData", new ValueTuple<Transform, string>(RoboData, "SpotReposition_Data") },
            { "ElectricBaton", new ValueTuple<Transform, string>(Baton, "SpotReposition_Baton") },
            { "CabinetKey", new ValueTuple<Transform, string>(ECKey, "SpotReposition_ECKey") },
            { "Fuse", new ValueTuple<Transform, string>(Fuse, "SpotReposition_Fuse") }
        };
    }

    public Transform FindChildByName(Transform parent, string name)
    {
        foreach (Transform child in parent)
        {
            if (child.name == name)
            {
                return child;
            }
        }
        return null;
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Item") && !RepositionedItem)
        {
            ItemSeedData component = other.GetComponent<ItemSeedData>();
            if (component == null)
            {
                return;
            }

            if (itemMap.TryGetValue(component.itemName, out ValueTuple<Transform, string> value))
            {
                Transform child = FindChildByName(transform, value.Item2);
                if (child != null && value.Item1 != null)
                {
                    value.Item1.position = child.position;
                    value.Item1.rotation = child.rotation;
                    RepositionedItem = true;
                }
            }

            if (Rigid)
            {
                other.GetComponent<Rigidbody>().isKinematic = false;
            }
        }
    }
}