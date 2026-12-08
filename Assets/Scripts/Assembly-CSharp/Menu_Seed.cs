// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Menu_Seed : MonoBehaviour
{
    public bool IsTypingSeed;
    public TMP_InputField SeedInput;
    public Toggle RandomToggle;
    public string SeedPrefKey = "GameSeed";
    public GameObject SavingOrNo;

    public void BeginTypingSeed()
    {
        if (RandomToggle != null && RandomToggle.isOn)
        {
            return;
        }
        IsTypingSeed = true;
        Cursor.visible = false;
        SeedInput.interactable = true;
        SeedInput.ActivateInputField();
        SeedInput.Select();
    }

    public void ExitTypingModeAndSave()
    {
        IsTypingSeed = false;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.Confined;
        string text = SeedInput.text.Trim();
        int result = 0;
        if (!string.IsNullOrEmpty(text))
        {
            int.TryParse(text, out result);
        }
        PlayerPrefs.SetInt(SeedPrefKey, result);
        PlayerPrefs.Save();
        SeedInput.interactable = false;
    }

    private void Start()
    {
        SeedInput.contentType = TMP_InputField.ContentType.IntegerNumber;
        SeedInput.characterLimit = 9;
        SeedInput.text = PlayerPrefs.GetInt(SeedPrefKey, 0).ToString();
        SeedInput.interactable = false;
        if (PlayerPrefs.GetInt("RandomSeed") == 1)
        {
            RandomToggle.isOn = true;
        }
        else
        {
            RandomToggle.isOn = false;
        }
    }

    private void Update()
    {
        PlayerPrefs.SetInt("RandomSeed", RandomToggle.isOn ? 1 : 0);
        PlayerPrefs.Save();
        if (!IsTypingSeed)
        {
            SavingOrNo.SetActive(false);
            return;
        }
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Escape))
        {
            ExitTypingModeAndSave();
        }
        SavingOrNo.SetActive(true);
    }
}