// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameJolt.API;
using GameJolt.UI;
using TMPro;

public class GameJoltMenu : MonoBehaviour
{
    public TMP_Text UsernameText;
    public bool AvailableToTrophy = true;
    public bool sessionSynced;
    public string[] tierNames = new string[]
    {
        "Rainbow", "Pink", "Purple", "Red", "Yellow",
        "Orange", "Green", "Blue", "Grey", "Brown"
    };
    public string[] itemNames = new string[]
    {
        "CarKey", "WPKey", "Screwdriver", "Pliers", "ChainCutter"
    };

    private IEnumerator AvailabilityGone()
    {
        yield return new WaitForSeconds(6.0f);
        AvailableToTrophy = false;
    }

    private string KeyGrabTrophyID(int id)
    {
        switch (id)
        {
            case 283414: return "SlendrinaUnlock";
            case 283415: return "EX_Robo";
            case 283416: return "EX_Both";
            case 283417: return "IM_Both";
            case 283418: return "NoDie";
            case 283419: return "IM_NoWP";
            case 283420: return "HOL_Esc";
            case 283421: return "HOL_AllRoutesExtrasBoth";
            case 283687: return "HARD_Pipe";
            case 283688: return "HARD_Car";
            case 283689: return "HARD_BothRobo";
            case 283690: return "HARD_NoDyingBoth";
            case 283691: return "EX_Car";
            case 283692: return "EX_Pipe";
            case 283693: return "EX_Door";
            case 283694: return "Unseen";
            case 283695: return "NoWP";
            case 283696: return "EX_BothRobo";
            case 283697: return "EX_AllRouteNo";
            case 283698: return "EX_AllRouteYes";
            case 283699: return "IM_Door";
            case 283700: return "IM_Car";
            case 283701: return "IM_Pipe";
            case 283702: return "IM_Robo";
            case 283703: return "IM_NoSee";
            case 283704: return "HOL_Robo";
            case 283705: return "HOL_Both";
            default: return null;
        }
    }

    public void SignInStart()
    {
        GameJoltUI.Instance.ShowSignIn();
    }

    public void SkinToCloud(string newSkinKey)
    {
        if (GameJoltAPI.Instance.CurrentUser != null)
        {
            DataStore.Get("unlocked_skins", false, cloudJson =>
            {
                CloudSkinData data = new CloudSkinData();
                data.skinKeys = new List<string>();
                if (!string.IsNullOrEmpty(cloudJson))
                {
                    data = JsonUtility.FromJson<CloudSkinData>(cloudJson);
                }

                if (!data.skinKeys.Contains(newSkinKey))
                {
                    data.skinKeys.Add(newSkinKey);
                    string json = JsonUtility.ToJson(data);
                    DataStore.Set("unlocked_skins", json, false, success =>
                    {
                        if (success)
                        {
                            Debug.Log("Cloud saved new skin unlock: " + newSkinKey);
                        }
                    });
                }
            });
        }
    }

    private void Start()
    {
        StartCoroutine(AvailabilityGone());
    }

    public void UnlockTrophy(int t)
    {
        Trophies.Unlock(t);
    }

    private void Update()
    {
        if (GameJoltAPI.Instance != null && GameJoltAPI.Instance.CurrentUser != null)
        {
            UsernameText.text = "Signed in as: " + GameJoltAPI.Instance.CurrentUser.Name;

            if (!sessionSynced)
            {
                sessionSynced = true;

                Trophies.Get(trophies =>
                {
                    if (trophies == null)
                    {
                        return;
                    }

                    bool changed = false;
                    for (int i = 0; i < trophies.Length; i++)
                    {
                        if (trophies[i].Unlocked)
                        {
                            string key = KeyGrabTrophyID(trophies[i].ID);
                            if (!string.IsNullOrEmpty(key) && PlayerPrefs.GetInt(key) != 1)
                            {
                                PlayerPrefs.SetInt(key, 1);
                                changed = true;
                            }
                        }
                    }

                    if (changed)
                    {
                        PlayerPrefs.Save();
                    }
                });

                DataStore.Get("unlocked_skins", false, cloudJson =>
                {
                    bool changedLocal = false;
                    CloudSkinData data = new CloudSkinData();
                    data.skinKeys = new List<string>();

                    if (!string.IsNullOrEmpty(cloudJson))
                    {
                        data = JsonUtility.FromJson<CloudSkinData>(cloudJson);
                        foreach (string skinKey in data.skinKeys)
                        {
                            if (PlayerPrefs.GetInt(skinKey, 0) != 1)
                            {
                                PlayerPrefs.SetInt(skinKey, 1);
                                changedLocal = true;
                            }
                        }

                        if (changedLocal)
                        {
                            PlayerPrefs.Save();
                        }
                    }

                    bool changedCloud = false;
                    for (int i = 0; i < tierNames.Length; i++)
                    {
                        for (int j = 0; j < itemNames.Length; j++)
                        {
                            string fullKey = tierNames[i] + "_" + itemNames[j];
                            if (PlayerPrefs.GetInt(fullKey, 0) == 1 && !data.skinKeys.Contains(fullKey))
                            {
                                data.skinKeys.Add(fullKey);
                                changedCloud = true;
                            }
                        }
                    }

                    if (changedCloud)
                    {
                        string json = JsonUtility.ToJson(data);
                        DataStore.Set("unlocked_skins", json, false, success => { });
                    }
                });
            }
        }
        else
        {
            UsernameText.text = "Not signed in";
            sessionSynced = false;
        }

        if (!AvailableToTrophy || GameJoltAPI.Instance == null || GameJoltAPI.Instance.CurrentUser == null)
        {
            return;
        }

        if (PlayerPrefs.GetInt("NoDie") == 1 && GameJoltAPI.Instance.CurrentUser != null)
            Trophies.Unlock(283418);
        if (PlayerPrefs.GetInt("EX_Robo") == 1 && GameJoltAPI.Instance.CurrentUser != null)
            Trophies.Unlock(283415);
        if (PlayerPrefs.GetInt("EX_Both") == 1 && GameJoltAPI.Instance.CurrentUser != null)
            Trophies.Unlock(283416);
        if (PlayerPrefs.GetInt("IM_Both") == 1 && GameJoltAPI.Instance.CurrentUser != null)
            Trophies.Unlock(283417);
        if (PlayerPrefs.GetInt("HOL_Esc") == 1 && GameJoltAPI.Instance.CurrentUser != null)
            Trophies.Unlock(283420);
        if (PlayerPrefs.GetInt("SlendrinaUnlock") == 1 && GameJoltAPI.Instance.CurrentUser != null)
            Trophies.Unlock(283414);
        if (PlayerPrefs.GetInt("IM_NoWP") == 1 && GameJoltAPI.Instance.CurrentUser != null)
            Trophies.Unlock(283419);
        if (PlayerPrefs.GetInt("HOL_AllRoutesExtrasBoth") == 1 && GameJoltAPI.Instance.CurrentUser != null)
            Trophies.Unlock(283421);

        if (PlayerPrefs.GetInt("EX_Door") == 1)
            Trophies.Unlock(283693);
        if (PlayerPrefs.GetInt("EX_Car") == 1)
            Trophies.Unlock(283691);
        if (PlayerPrefs.GetInt("EX_Pipe") == 1)
            Trophies.Unlock(283692);
        if (PlayerPrefs.GetInt("Unseen") == 1)
            Trophies.Unlock(283694);
        if (PlayerPrefs.GetInt("NoWP") == 1)
            Trophies.Unlock(283695);
        if (PlayerPrefs.GetInt("HARD_Pipe") == 1)
            Trophies.Unlock(283687);
        if (PlayerPrefs.GetInt("HARD_Car") == 1)
            Trophies.Unlock(283688);
        if (PlayerPrefs.GetInt("HARD_BothRobo") == 1)
            Trophies.Unlock(283689);
        if (PlayerPrefs.GetInt("HARD_NoDyingBoth") == 1)
            Trophies.Unlock(283690);
        if (PlayerPrefs.GetInt("EX_BothRobo") == 1)
            Trophies.Unlock(283696);
        if (PlayerPrefs.GetInt("EX_AllRouteNo") == 1)
            Trophies.Unlock(283697);
        if (PlayerPrefs.GetInt("EX_AllRouteYes") == 1)
            Trophies.Unlock(283698);
        if (PlayerPrefs.GetInt("IM_Door") == 1)
            Trophies.Unlock(283699);
        if (PlayerPrefs.GetInt("IM_Car") == 1)
            Trophies.Unlock(283700);
        if (PlayerPrefs.GetInt("IM_Pipe") == 1)
            Trophies.Unlock(283701);
        if (PlayerPrefs.GetInt("IM_Robo") == 1)
            Trophies.Unlock(283702);
        if (PlayerPrefs.GetInt("IM_NoSee") == 1)
            Trophies.Unlock(283703);
        if (PlayerPrefs.GetInt("HOL_Robo") == 1)
            Trophies.Unlock(283704);
        if (PlayerPrefs.GetInt("HOL_Both") == 1)
            Trophies.Unlock(283705);
    }
}