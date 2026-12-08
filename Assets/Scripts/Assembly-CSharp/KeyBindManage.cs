// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class KeyBindManage : MonoBehaviour
{
    public GameObject PrimaryB;
    public GameObject SecondaryB;
    public GameObject DropB;
    public GameObject CrouchB;
    public GameObject ShootB;
    public KeyCode PrimaryInteraction;
    public KeyCode SecondaryInteraction;
    public KeyCode Dropping;
    public KeyCode Crouching;
    public KeyCode Shooting;
    public float CurrentKeyBindTab;
    public List<KeyCode> allowedKeys;
    public bool WaitingForKey;
    public KeyCode NewKey;
    public GameObject KeyBindMenu;
    public Button RebindPrimaryB;
    public Button RebindSecondaryB;
    public Button RebindDropB;
    public Button RebindCrouchB;
    public Button RebindShootB;
    public GameObject PressEnterText;
    public Button[] BackButton;
    public PickRay PickRay;
    public DoorRay DoorRay;
    public CrouchHolder CrouchHolder;
    public RayRemoveTraps BearRay;
    public TMP_Text PrimaryText;
    public TMP_Text SecondaryText;
    public TMP_Text DropText;
    public TMP_Text CrouchText;
    public TMP_Text ShootText;

    public void BackOrNextTab(int i)
    {
        if (i != 0)
        {
            CurrentKeyBindTab += 1f;
        }
        else
        {
            CurrentKeyBindTab -= 1f;
        }

        if (CurrentKeyBindTab > 4f)
        {
            CurrentKeyBindTab = 0f;
        }
        else if (CurrentKeyBindTab < 0f)
        {
            CurrentKeyBindTab = 4f;
        }
    }

    public void ConfirmNewKey()
    {
        WaitingForKey = false;
        if (CurrentKeyBindTab == 0f)
        {
            PrimaryInteraction = NewKey;
            if (PickRay != null)
            {
                PickRay.MainInteract = NewKey;
            }
            if (DoorRay != null)
            {
                DoorRay.InteractKey = NewKey;
            }
            PlayerPrefs.SetString("PrimaryInt_KEY", NewKey.ToString());
        }
        else if (CurrentKeyBindTab == 1f)
        {
            SecondaryInteraction = NewKey;
            if (BearRay != null)
            {
                BearRay.KeyInteract = NewKey;
            }
            PlayerPrefs.SetString("SecondaryInt_KEY", NewKey.ToString());
        }
        else if (CurrentKeyBindTab == 2f)
        {
            Dropping = NewKey;
            if (PickRay != null)
            {
                PickRay.DropKey = NewKey;
            }
            PlayerPrefs.SetString("Dropping_KEY", NewKey.ToString());
        }
        else if (CurrentKeyBindTab == 3f)
        {
            Crouching = NewKey;
            if (CrouchHolder != null)
            {
                CrouchHolder.CrouchKey = NewKey;
            }
            PlayerPrefs.SetString("Crouch_KEY", NewKey.ToString());
        }
        else if (CurrentKeyBindTab == 4f)
        {
            Shooting = NewKey;
            if (PickRay != null)
            {
                PickRay.ShootKey = NewKey;
            }
            PlayerPrefs.SetString("WP_KEY", NewKey.ToString());
        }

        PlayerPrefs.Save();
        foreach (Button button in BackButton)
        {
            button.interactable = true;
        }
        PressEnterText.SetActive(false);
    }

    public void DetectKeyPress()
    {
        foreach (KeyCode keyCode in Enum.GetValues(typeof(KeyCode)))
        {
            if (Input.GetKeyDown(keyCode))
            {
                if (keyCode == KeyCode.Return || keyCode == KeyCode.KeypadEnter)
                {
                    ConfirmNewKey();
                    return;
                }

                NewKey = keyCode;
                PressEnterText.SetActive(true);

                if (CurrentKeyBindTab == 0f)
                {
                    if (PrimaryText != null)
                    {
                        PrimaryText.text = NewKey.ToString();
                    }
                }
                else if (CurrentKeyBindTab == 1f)
                {
                    if (SecondaryText != null)
                    {
                        SecondaryText.text = NewKey.ToString();
                    }
                }
                else if (CurrentKeyBindTab == 2f)
                {
                    if (DropText != null)
                    {
                        DropText.text = NewKey.ToString();
                    }
                }
                else if (CurrentKeyBindTab == 3f)
                {
                    if (CrouchText != null)
                    {
                        CrouchText.text = NewKey.ToString();
                    }
                }
                else if (CurrentKeyBindTab == 4f)
                {
                    if (ShootText != null)
                    {
                        ShootText.text = NewKey.ToString();
                    }
                }
            }
        }
    }

    private void Start()
    {
        if (Enum.TryParse<KeyCode>(PlayerPrefs.GetString("PrimaryInt_KEY"), out KeyCode result))
        {
            PickRay.MainInteract = result;
            DoorRay.InteractKey = result;
        }
        if (Enum.TryParse<KeyCode>(PlayerPrefs.GetString("SecondaryInt_KEY"), out KeyCode result2))
        {
            BearRay.KeyInteract = result2;
        }
        if (Enum.TryParse<KeyCode>(PlayerPrefs.GetString("Dropping_KEY"), out KeyCode result3))
        {
            PickRay.DropKey = result3;
        }
        if (Enum.TryParse<KeyCode>(PlayerPrefs.GetString("Crouch_KEY"), out KeyCode result4))
        {
            CrouchHolder.CrouchKey = result4;
        }
        if (Enum.TryParse<KeyCode>(PlayerPrefs.GetString("WP_KEY"), out KeyCode result5))
        {
            PickRay.ShootKey = result5;
        }

        PrimaryText.text = PlayerPrefs.GetString("PrimaryInt_KEY");
        SecondaryText.text = PlayerPrefs.GetString("SecondaryInt_KEY");
        DropText.text = PlayerPrefs.GetString("Dropping_KEY");
        CrouchText.text = PlayerPrefs.GetString("Crouch_KEY");
        ShootText.text = PlayerPrefs.GetString("WP_KEY");
    }

    public void StartRebind(int i)
    {
        if (WaitingForKey)
        {
            return;
        }
        WaitingForKey = true;
        NewKey = KeyCode.None;
        foreach (Button button in BackButton)
        {
            button.interactable = false;
        }
        if (CurrentKeyBindTab == 0f)
        {
            if (PrimaryText != null)
            {
                PrimaryText.text = "Press a key...";
            }
        }
        else if (CurrentKeyBindTab == 1f)
        {
            if (SecondaryText != null)
            {
                SecondaryText.text = "Press a key...";
            }
        }
        else if (CurrentKeyBindTab == 2f)
        {
            if (DropText != null)
            {
                DropText.text = "Press a key...";
            }
        }
        else if (CurrentKeyBindTab == 3f)
        {
            if (CrouchText != null)
            {
                CrouchText.text = "Press a key...";
            }
        }
        else if (CurrentKeyBindTab == 4f)
        {
            if (ShootText != null)
            {
                ShootText.text = "Press a key...";
            }
        }
    }

    private void Update()
    {
        if (CurrentKeyBindTab == 0f && !PrimaryB.activeSelf)
        {
            PrimaryB.SetActive(true);
            SecondaryB.SetActive(false);
            DropB.SetActive(false);
            CrouchB.SetActive(false);
            ShootB.SetActive(false);
        }
        if (CurrentKeyBindTab == 1f && !SecondaryB.activeSelf)
        {
            PrimaryB.SetActive(false);
            SecondaryB.SetActive(true);
            DropB.SetActive(false);
            CrouchB.SetActive(false);
            ShootB.SetActive(false);
        }
        if (CurrentKeyBindTab == 2f && !DropB.activeSelf)
        {
            PrimaryB.SetActive(false);
            SecondaryB.SetActive(false);
            DropB.SetActive(true);
            CrouchB.SetActive(false);
            ShootB.SetActive(false);
        }
        if (CurrentKeyBindTab == 3f && !CrouchB.activeSelf)
        {
            PrimaryB.SetActive(false);
            SecondaryB.SetActive(false);
            DropB.SetActive(false);
            CrouchB.SetActive(true);
            ShootB.SetActive(false);
        }
        if (CurrentKeyBindTab == 4f && !ShootB.activeSelf)
        {
            PrimaryB.SetActive(false);
            SecondaryB.SetActive(false);
            DropB.SetActive(false);
            CrouchB.SetActive(false);
            ShootB.SetActive(true);
        }

        if (WaitingForKey)
        {
            DetectKeyPress();
        }
    }
}