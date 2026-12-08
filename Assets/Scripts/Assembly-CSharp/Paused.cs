// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class Paused : MonoBehaviour
{
    public GameObject pauseMenu;
    public Slider SensSlider;
    public static bool IsPaused;
    public Slider Volume;
    public string PlayerPrefsTest;
    public PlayerStatus PlayerStatus;
    public AudioSource ClickSound;
    public PlayerStatus PS;
    public AudioSource[] AudiosAffected;
    public GameObject KeyBindMenu;
    public GameObject ResMenu;
    public GameObject EscMenu;
    public GameObject MenuData;
    public ObjectsManager OM;
    public TMP_Text Data_Diff;
    public TMP_Text Data_Granny;
    public TMP_Text Data_Grandpa;
    public TMP_Text Data_Extras;
    public TMP_Text Data_ExtraTraps;
    public TMP_Text Data_Preset;
    public TMP_Text Data_S;
    public TMP_Text Data_G;
    public GameObject SeedSysMain;
    public GameObject SeedSysExtra;
    public GameObject SeedSys17;
    public GameObject SeedSys16;
    public GameObject SeedSys15;
    public GameObject SeedSys14;
    public GameObject SeedSys13;
    public GameObject SeedSys12;
    public GameObject SeedSys11;
    public GameObject SeedSys10;

    public void GoToMainMenu()
    {
        Time.timeScale = 1.0f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.Confined;
        IsPaused = false;
        SceneManager.LoadScene("Menu");
    }

    public void PauseGame()
    {
        pauseMenu.SetActive(true);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.lockState = CursorLockMode.Confined;
        Time.timeScale = 0.0f;
        IsPaused = true;
        ClickSound.volume = 1.0f;
    }

    public void RestartP()
    {
        Time.timeScale = 1.0f;
        Cursor.visible = false;
        IsPaused = false;
        SceneManager.LoadScene("Scene");
    }

    public void SensitivitySlider()
    {
        PlayerPrefs.SetFloat("sensitivity", SensSlider.value);
        PlayerPrefs.Save();
    }

    private void SetVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat(PlayerPrefsTest, volume);
    }

    private void Start()
    {
        if (string.IsNullOrEmpty(PlayerPrefsTest))
        {
            PlayerPrefsTest = "Volume";
        }

        float vol = PlayerPrefs.GetFloat(PlayerPrefsTest, 1.0f);

        if (Volume != null)
        {
            Volume.value = vol;
            if (Volume.onValueChanged != null)
            {
                Volume.onValueChanged.AddListener(SetVolume);
            }
        }

        AudioListener.volume = vol;
        PlayerPrefs.SetFloat(PlayerPrefsTest, vol);

        if (pauseMenu != null)
        {
            pauseMenu.SetActive(false);
        }

        if (SensSlider != null)
        {
            SensSlider.value = PlayerPrefs.GetFloat("sensitivity", 2.0f);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (IsPaused && !KeyBindMenu.activeSelf && !EscMenu.activeSelf && !ResMenu.activeSelf)
            {
                pauseMenu.SetActive(false);
                Cursor.visible = false;
                Time.timeScale = 1.0f;
                IsPaused = false;
            }
            else if (!IsPaused && !EscMenu.activeSelf && !ResMenu.activeSelf)
            {
                pauseMenu.SetActive(true);
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
                Cursor.lockState = CursorLockMode.Confined;
                Time.timeScale = 0.0f;
                IsPaused = true;
                ClickSound.volume = 1.0f;
            }
        }

        if (IsPaused)
        {
            for (int i = 0; i < AudiosAffected.Length; i++)
            {
                AudiosAffected[i].Pause();
            }
        }
        else
        {
            for (int i = 0; i < AudiosAffected.Length; i++)
            {
                AudiosAffected[i].UnPause();
            }
        }

        if (Input.GetKeyDown(KeyCode.V) && IsPaused && !KeyBindMenu.activeSelf && !EscMenu.activeSelf && !ResMenu.activeSelf)
        {
            MenuData.SetActive(!MenuData.activeSelf);
        }

        if (!MenuData.activeSelf)
        {
            return;
        }

        switch (PlayerPrefs.GetInt("Diff"))
        {
            case 0:
                Data_Diff.text = "Difficulty : Easy";
                break;
            case 1:
                Data_Diff.text = "Difficulty : Normal";
                break;
            case 2:
                Data_Diff.text = "Difficulty : Hard";
                break;
            case 3:
                Data_Diff.text = "Difficulty : Extreme";
                break;
            case 4:
                Data_Diff.text = "Difficulty : Impossible";
                break;
            case 5:
                Data_Diff.text = "Difficulty : Hollow";
                break;
        }

        if (PlayerPrefs.GetInt("Granny") != 0)
        {
            int grannyWP = PlayerPrefs.GetInt("GrannyWP");
            if (grannyWP == 1)
            {
                Data_Granny.text = "Granny : Crossbow";
            }
            else if (grannyWP == 2)
            {
                Data_Granny.text = "Granny : Spray";
            }
            else
            {
                Data_Granny.text = "Granny : On";
            }
        }
        else
        {
            Data_Granny.text = "Granny : Off";
        }

        int grandpa = PlayerPrefs.GetInt("Grandpa");
        if (grandpa == 1)
        {
            Data_Grandpa.text = "Grandpa : On (Cane)";
        }
        else if (grandpa == 2)
        {
            Data_Grandpa.text = "Grandpa : On (Shotgun)";
        }
        else
        {
            Data_Grandpa.text = "Grandpa : Off";
        }

        Data_Extras.text = PlayerPrefs.GetInt("Extras") != 0 ? "Extras : On" : "Extras : Off";
        Data_S.text = PlayerPrefs.GetInt("SlendrinaEnemy") != 0 ? "Slendrina : On" : "Slendrina : Off";
        Data_ExtraTraps.text = PlayerPrefs.GetInt("MoreTraps") != 0 ? "Extra Traps : On" : "Extra Traps : Off";
        Data_G.text = PlayerPrefs.GetInt("GlitchesAndShit") != 0 ? "Glitches : On" : "Glitches : Off";

        if (PlayerPrefs.GetInt("FlashL") == 1)
        {
            int curVersion = PlayerPrefs.GetInt("CURVERSION");
            int extras = PlayerPrefs.GetInt("Extras");

            if ((extras == 1 || curVersion == 8) && extras == 1)
            {
                Data_Preset.text = "Seed : " + SeedSysExtra.GetComponent<SeedManager>().Seed.ToString();
            }
            else if (curVersion == 8)
            {
                Data_Preset.text = "Seed : " + SeedSysMain.GetComponent<SeedManager>().Seed.ToString();
            }
            else if (curVersion == 7)
            {
                Data_Preset.text = "Seed : " + SeedSys17.GetComponent<SeedManager>().Seed.ToString();
            }
            else if (curVersion == 6)
            {
                Data_Preset.text = "Seed : " + SeedSys16.GetComponent<SeedManager>().Seed.ToString();
            }
            else if (curVersion == 5)
            {
                Data_Preset.text = "Seed : " + SeedSys15.GetComponent<SeedManager>().Seed.ToString();
            }
            else if (curVersion == 4)
            {
                Data_Preset.text = "Seed : " + SeedSys14.GetComponent<SeedManager>().Seed.ToString();
            }
            else if (curVersion == 3)
            {
                Data_Preset.text = "Seed : " + SeedSys13.GetComponent<SeedManager>().Seed.ToString();
            }
            else if (curVersion == 2)
            {
                Data_Preset.text = "Seed : " + SeedSys12.GetComponent<SeedManager>().Seed.ToString();
            }
            else if (curVersion == 1)
            {
                Data_Preset.text = "Seed : " + SeedSys11.GetComponent<SeedManager>().Seed.ToString();
            }
            else if (curVersion == 0)
            {
                Data_Preset.text = "Seed : " + SeedSys10.GetComponent<SeedManager>().Seed.ToString();
            }
        }
        else
        {
            if (OM.PresetChoosenCurrent == 0.0f)
            {
                Data_Preset.text = "Preset : One";
            }
            else if (OM.PresetChoosenCurrent == 1.0f)
            {
                Data_Preset.text = "Preset : Two";
            }
            else if (OM.PresetChoosenCurrent == 2.0f)
            {
                Data_Preset.text = "Preset : Three";
            }
            else if (OM.PresetChoosenCurrent == 3.0f)
            {
                Data_Preset.text = "Preset : Four";
            }
            else if (OM.PresetChoosenCurrent == 4.0f)
            {
                Data_Preset.text = "Preset : Five";
            }
        }
    }
}