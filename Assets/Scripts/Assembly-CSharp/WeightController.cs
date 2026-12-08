// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class WeightController : MonoBehaviour
{
    public float Weight;
    public float WeightFade = 2.5f;
    public float MaxWeight;
    public TMP_Text TextKG;
    public float WeightUnlock = 5f;
    public Renderer Lamp;
    public float previousWeight;
    public AudioClip AddedWeight;
    public AudioClip RemovedWeight;
    public AudioSource AS;
    public Animation OpenDoor;
    public bool StillIntact = true;
    public bool IfOpen;
    public bool DoneIt;
    public bool ShotgunInPlace;
    public Dictionary<string, float> ItemWeights;
    public HashSet<ItemSeedData> CurrentItems = new HashSet<ItemSeedData>();

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out ItemSeedData item))
        {
            if (!CurrentItems.Contains(item) && ItemWeights.TryGetValue(item.itemName, out float weight))
            {
                CurrentItems.Add(item);
                MaxWeight += weight;
                if (StillIntact)
                {
                    AS.PlayOneShot(AddedWeight);
                }
            }
        }
        else if (other.gameObject.tag == "Shotgun2")
        {
            MaxWeight += 2.2f;
            ShotgunInPlace = true;
            if (StillIntact)
            {
                AS.PlayOneShot(AddedWeight);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out ItemSeedData item))
        {
            RemoveItem(item);
        }
        else if (other.gameObject.tag == "Shotgun2")
        {
            MaxWeight -= 2.2f;
            ShotgunInPlace = false;
            if (StillIntact)
            {
                AS.PlayOneShot(RemovedWeight);
            }
        }
    }

    public void RemoveItem(ItemSeedData item)
    {
        if (CurrentItems.Contains(item) && ItemWeights.TryGetValue(item.itemName, out float weight))
        {
            CurrentItems.Remove(item);
            MaxWeight -= weight;
            if (StillIntact)
            {
                AS.PlayOneShot(RemovedWeight);
            }
        }
    }

    public void RevSH2()
    {
        if (ShotgunInPlace)
        {
            ShotgunInPlace = false;
            MaxWeight -= 2.2f;
            if (StillIntact)
            {
                AS.PlayOneShot(RemovedWeight);
            }
        }
    }

    private void Start()
    {
        previousWeight = Weight;
        UpdateWeightText();

        ItemWeights = new Dictionary<string, float>
        {
            { "Crossbow", 2f },
            { "Pliers", 0.5f },
            { "Battery", 1f },
            { "Gas", 2f },
            { "BirdSeed", 0.5f },
            { "Book", 0.5f },
            { "Winch", 1f },
            { "CarBattery", 3f },
            { "ChainCutter", 2.7f },
            { "ElectricBaton", 0.5f },
            { "Hammer", 1f },
            { "Melon", 1.5f },
            { "Screwdriver", 1f },
            { "RegShotgun", 2f },
            { "Shotgun_Trigger", 1f },
            { "Shotgun_Buttstock", 1f },
            { "Shotgun_Barrel", 1f },
            { "Message", 1f },
            { "Engine", 3.5f },
            { "WheelCrank", 1f },
            { "WoodenStick", 1f },
            { "Wrench", 1f },
            { "Vase", 1f },
            { "Vase2", 1f },
            { "FreezeTrap", 1.5f },
            { "PoisonTrap", 1.5f },
            { "Plank", 3.5f },
            { "Meat", 0.8f },
            { "GRVase", 1f }
        };
    }

    private void Update()
    {
        if (StillIntact)
        {
            if (MaxWeight > Weight)
            {
                Weight += Time.deltaTime * WeightFade;
            }
            else if (Weight > MaxWeight)
            {
                Weight -= Time.deltaTime * WeightFade;
            }

            if (Mathf.Abs(previousWeight - Weight) > 0.01f)
            {
                UpdateWeightText();
                previousWeight = Weight;
            }

            if (Weight < WeightUnlock)
            {
                Lamp.material.color = Color.red;
                return;
            }

            Lamp.material.color = Color.green;
            if (!IfOpen)
            {
                IfOpen = true;
                OpenDoor.Play("OpenItemLucka");
            }
        }
    }

    private void UpdateWeightText()
    {
        TextKG.text = string.Format("{0:F1} KG", Weight);
    }
}