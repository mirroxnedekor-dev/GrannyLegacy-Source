// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public List<ItemDefs> ItemDefs = new List<ItemDefs>();
    public AudioSource Audio;
    public GameObject ItemsPrefab;

    public void DropLogic()
    {
        foreach (ItemDefs item in ItemDefs)
        {
            if (item.handObject && item.handObject.activeSelf)
            {
                item.handObject.SetActive(false);

                if (ItemsPrefab && item.dropPoint)
                {
                    Instantiate(ItemsPrefab, item.dropPoint.position, item.dropPoint.rotation).GetComponent<ItemSpawn>().CountItem = item.itemInt;
                }
            }
        }
    }

    public ItemDefs GetItem(string itemName)
    {
        return ItemDefs.Find(x => x.itemName == itemName);
    }

    public ItemDefs GetItemDefByName(string name)
    {
        for (int i = 0; i < ItemDefs.Count; i++)
        {
            if (ItemDefs[i].itemName == name)
            {
                return ItemDefs[i];
            }
        }
        return null;
    }

    public void PickupItem(string itemName)
    {
        ItemDefs item = GetItem(itemName);
        DropLogic();

        if (item.handObject)
        {
            item.handObject.SetActive(true);
        }

        if (Audio && item.pickAudioClip != null)
        {
            Audio.PlayOneShot(item.pickAudioClip);
        }
    }
}