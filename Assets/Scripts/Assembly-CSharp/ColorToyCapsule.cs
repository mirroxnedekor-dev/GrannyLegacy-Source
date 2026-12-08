// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;
using TMPro;

public class ColorToyCapsule : MonoBehaviour
{
    public struct Tier
    {
        public string name;
        public float chance;
        public string[] items;
    }

    public GameObject TextNotEnough;
    public Animation AnimatedToyCapsule;
    public GameObject InsertCoin;
    public GameObject BackB;
    public GameObject InvB;
    public GameObject Pliers;
    public GameObject Screwdriver;
    public GameObject CarKey;
    public GameObject ChainCutter;
    public GameObject WeaponKey;
    public TMP_Text ItemText;
    public Texture2D CarKey_Rainbow;
    public Texture2D CarKey_Pink;
    public Texture2D CarKey_Purple;
    public Texture2D CarKey_Red;
    public Texture2D CarKey_Yellow;
    public Texture2D CarKey_Orange;
    public Texture2D CarKey_Green;
    public Texture2D CarKey_Blue;
    public Texture2D CarKey_Gray;
    public Texture2D CarKey_Brown;
    public Texture2D WPKey_Rainbow;
    public Texture2D WPKey_Pink;
    public Texture2D WPKey_Purple;
    public Texture2D WPKey_Red;
    public Texture2D WPKey_Yellow;
    public Texture2D WPKey_Orange;
    public Texture2D WPKey_Green;
    public Texture2D WPKey_Blue;
    public Texture2D WPKey_Gray;
    public Texture2D WPKey_Brown;
    public Texture2D Pliers_Rainbow;
    public Texture2D Pliers_Pink;
    public Texture2D Pliers_Purple;
    public Texture2D Pliers_Red;
    public Texture2D Pliers_Yellow;
    public Texture2D Pliers_Orange;
    public Texture2D Pliers_Green;
    public Texture2D Pliers_Blue;
    public Texture2D Pliers_Gray;
    public Texture2D Pliers_Brown;
    public Texture2D ChainCutter_Rainbow;
    public Texture2D ChainCutter_Pink;
    public Texture2D ChainCutter_Purple;
    public Texture2D ChainCutter_Red;
    public Texture2D ChainCutter_Yellow;
    public Texture2D ChainCutter_Orange;
    public Texture2D ChainCutter_Green;
    public Texture2D ChainCutter_Blue;
    public Texture2D ChainCutter_Gray;
    public Texture2D ChainCutter_Brown;
    public Texture2D Screwdriver_Rainbow;
    public Texture2D Screwdriver_Pink;
    public Texture2D Screwdriver_Purple;
    public Texture2D Screwdriver_Red;
    public Texture2D Screwdriver_Yellow;
    public Texture2D Screwdriver_Orange;
    public Texture2D Screwdriver_Green;
    public Texture2D Screwdriver_Blue;
    public Texture2D Screwdriver_Gray;
    public Texture2D Screwdriver_Brown;
    public bool GiveCoinBack;
    public TMP_Text ColorRarityText;
    public GameJoltMenu gamejoltMenuScript;
    public Tier[] tiers;

    public void ActivateItem(string itemName, string Color)
    {
        GameObject target = null;
        string type = null;

        if (itemName == "CarKey")
        {
            CarKey.SetActive(true);
            type = "CarKey";
            target = CarKey;
        }
        else if (itemName == "WPKey")
        {
            WeaponKey.SetActive(true);
            type = "WPKey";
            target = WeaponKey;
        }
        else if (itemName == "Screwdriver")
        {
            Screwdriver.SetActive(true);
            type = "Screwdriver";
            target = Screwdriver;
        }
        else if (itemName == "Pliers")
        {
            Pliers.SetActive(true);
            type = "Pliers";
            target = Pliers;
        }
        else if (itemName == "ChainCutter")
        {
            ChainCutter.SetActive(true);
            type = "ChainCutter";
            target = ChainCutter;
        }

        Texture tex = GetTextureByColor(Color, type);
        target.GetComponent<Renderer>().material.mainTexture = tex;
    }

    public float ActiveChance()
    {
        float total = 0f;

        foreach (Tier tier in tiers)
        {
            total += AdjustedChance(tier);
        }

        return total;
    }

    public float AdjustedChance(Tier tier)
    {
        if (IsTierFullyUnlocked(tier))
        {
            return tier.chance * 0.1f;
        }

        return tier.chance;
    }

    public void AttemptInsertCoin()
    {
        if (AnimatedToyCapsule.isPlaying)
        {
            return;
        }

        float coins = PlayerPrefs.GetFloat("Coins", 0f);
        if (coins < 0.5f)
        {
            TextNotEnough.GetComponent<TextManager>().Add();
            TextNotEnough.SetActive(true);
            return;
        }

        PlayerPrefs.SetFloat("Coins", coins - 0.5f);
        InvB.SetActive(false);
        BackB.SetActive(false);
        InsertCoin.SetActive(false);
        AnimatedToyCapsule.Play("TakeOutBall");
        UnlockCertainSkin();
        StartCoroutine(TimerToyCapsule());
    }

    public Texture GetTextureByColor(string color, string Type)
    {
        if (Type == "CarKey")
        {
            switch (color)
            {
                case "Brown":
                    return CarKey_Brown;
                case "Grey":
                    return CarKey_Gray;
                case "Rainbow":
                    return CarKey_Rainbow;
                case "Orange":
                    return CarKey_Orange;
                case "Pink":
                    return CarKey_Pink;
                case "Red":
                    return CarKey_Red;
                case "Green":
                    return CarKey_Green;
                case "Purple":
                    return CarKey_Purple;
                case "Yellow":
                    return CarKey_Yellow;
                case "Blue":
                    return CarKey_Blue;
            }
        }
        else if (Type == "WPKey")
        {
            switch (color)
            {
                case "Brown":
                    return WPKey_Brown;
                case "Grey":
                    return WPKey_Gray;
                case "Rainbow":
                    return WPKey_Rainbow;
                case "Orange":
                    return WPKey_Orange;
                case "Pink":
                    return WPKey_Pink;
                case "Red":
                    return WPKey_Red;
                case "Green":
                    return WPKey_Green;
                case "Purple":
                    return WPKey_Purple;
                case "Yellow":
                    return WPKey_Yellow;
                case "Blue":
                    return WPKey_Blue;
            }
        }
        else if (Type == "Screwdriver")
        {
            switch (color)
            {
                case "Brown":
                    return Screwdriver_Brown;
                case "Grey":
                    return Screwdriver_Gray;
                case "Rainbow":
                    return Screwdriver_Rainbow;
                case "Orange":
                    return Screwdriver_Orange;
                case "Pink":
                    return Screwdriver_Pink;
                case "Red":
                    return Screwdriver_Red;
                case "Green":
                    return Screwdriver_Green;
                case "Purple":
                    return Screwdriver_Purple;
                case "Yellow":
                    return Screwdriver_Yellow;
                case "Blue":
                    return Screwdriver_Blue;
            }
        }
        else if (Type == "Pliers")
        {
            switch (color)
            {
                case "Brown":
                    return Pliers_Brown;
                case "Grey":
                    return Pliers_Gray;
                case "Rainbow":
                    return Pliers_Rainbow;
                case "Orange":
                    return Pliers_Orange;
                case "Pink":
                    return Pliers_Pink;
                case "Red":
                    return Pliers_Red;
                case "Green":
                    return Pliers_Green;
                case "Purple":
                    return Pliers_Purple;
                case "Yellow":
                    return Pliers_Yellow;
                case "Blue":
                    return Pliers_Blue;
            }
        }
        else if (Type == "ChainCutter")
        {
            switch (color)
            {
                case "Brown":
                    return ChainCutter_Brown;
                case "Grey":
                    return ChainCutter_Gray;
                case "Rainbow":
                    return ChainCutter_Rainbow;
                case "Orange":
                    return ChainCutter_Orange;
                case "Pink":
                    return ChainCutter_Pink;
                case "Red":
                    return ChainCutter_Red;
                case "Green":
                    return ChainCutter_Green;
                case "Purple":
                    return ChainCutter_Purple;
                case "Yellow":
                    return ChainCutter_Yellow;
                case "Blue":
                    return ChainCutter_Blue;
            }
        }

        return null;
    }

    public bool IsTierFullyUnlocked(Tier tier)
    {
        foreach (string item in tier.items)
        {
            if (PlayerPrefs.GetInt(tier.name + "_" + item, 0) == 0)
            {
                return false;
            }
        }

        return true;
    }

    private void Start()
    {
        tiers = new Tier[]
        {
            new Tier
            {
                name = "Rainbow",
                chance = 0.388f,
                items = new string[] { "CarKey", "WPKey", "Screwdriver", "Pliers", "ChainCutter" }
            },
            new Tier
            {
                name = "Pink",
                chance = 2.34f,
                items = new string[] { "CarKey", "WPKey", "Screwdriver", "Pliers", "ChainCutter" }
            },
            new Tier
            {
                name = "Purple",
                chance = 5.412f,
                items = new string[] { "CarKey", "WPKey", "Screwdriver", "Pliers", "ChainCutter" }
            },
            new Tier
            {
                name = "Red",
                chance = 6.977f,
                items = new string[] { "CarKey", "WPKey", "Screwdriver", "Pliers", "ChainCutter" }
            },
            new Tier
            {
                name = "Yellow",
                chance = 6.977f,
                items = new string[] { "CarKey", "WPKey", "Screwdriver", "Pliers", "ChainCutter" }
            },
            new Tier
            {
                name = "Orange",
                chance = 8.527f,
                items = new string[] { "CarKey", "WPKey", "Screwdriver", "Pliers", "ChainCutter" }
            },
            new Tier
            {
                name = "Green",
                chance = 10.853f,
                items = new string[] { "CarKey", "WPKey", "Screwdriver", "Pliers", "ChainCutter" }
            },
            new Tier
            {
                name = "Blue",
                chance = 13.953f,
                items = new string[] { "CarKey", "WPKey", "Screwdriver", "Pliers", "ChainCutter" }
            },
            new Tier
            {
                name = "Grey",
                chance = 18.605f,
                items = new string[] { "CarKey", "WPKey", "Screwdriver", "Pliers", "ChainCutter" }
            },
            new Tier
            {
                name = "Brown",
                chance = 25.969f,
                items = new string[] { "CarKey", "WPKey", "Screwdriver", "Pliers", "ChainCutter" }
            }
        };

        UpdateRarityUI();
    }

    private IEnumerator TimerToyCapsule()
    {
        yield return new WaitForSeconds(7f);

        InvB.SetActive(true);
        BackB.SetActive(true);
        InsertCoin.SetActive(true);
        CarKey.SetActive(false);
        Pliers.SetActive(false);
        Screwdriver.SetActive(false);
        WeaponKey.SetActive(false);
        ChainCutter.SetActive(false);
        ItemText.gameObject.SetActive(false);
        UpdateRarityUI();

        if (GiveCoinBack)
        {
            PlayerPrefs.SetFloat("Coins", PlayerPrefs.GetFloat("Coins", 0f) + 0.25f);
        }
    }

    public void UnlockCertainSkin()
    {
        float total = ActiveChance();
        float roll = Random.Range(0f, total);
        float cumulative = 0f;

        foreach (Tier tier in tiers)
        {
            cumulative += AdjustedChance(tier);
            if (cumulative >= roll)
            {
                string chosenItem = tier.items[Random.Range(0, tier.items.Length)];
                string key = tier.name + "_" + chosenItem;
                ActivateItem(chosenItem, tier.name);

                if (chosenItem == "WPKey")
                {
                    ItemText.text = ">" + tier.name + " Weapon Key <";
                }
                else if (chosenItem == "ChainCutter")
                {
                    ItemText.text = ">" + tier.name + " Chain Cutter <";
                }
                else if (chosenItem == "CarKey")
                {
                    ItemText.text = ">" + tier.name + " Car Key <";
                }
                else
                {
                    ItemText.text = ">" + tier.name + " " + chosenItem + " <";
                }

                if (PlayerPrefs.GetInt(key, 0) == 1)
                {
                    GiveCoinBack = true;
                    return;
                }

                GiveCoinBack = false;
                PlayerPrefs.SetInt(key, 1);
                PlayerPrefs.Save();
                gamejoltMenuScript.SkinToCloud(key);
                return;
            }
        }
    }

    public void UpdateRarityUI()
    {
        float total = ActiveChance();
        string text = "Color Rarity :\n";

        foreach (Tier tier in tiers)
        {
            float percent = AdjustedChance(tier) / total * 100f;
            text += string.Format("- {0} ({1:F1}%)\n", tier.name, percent);
        }

        ColorRarityText.text = text;
    }
}