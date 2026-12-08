// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using GameJolt.API;
using TMPro;

public class MainMenu : MonoBehaviour
{
    public Toggle ExtraLocks;
    public Toggle Vsync;
    public Toggle NM;
    public Toggle Music;
    public Toggle Dark;
    public Toggle Granny;
    public Toggle Spider;
    public Toggle Extras;
    public Toggle ImageEff;
    public Toggle Trap;
    public Toggle ExTraps;
    public Toggle Flash;
    public Toggle Robot;
    public Toggle SP;
    public Toggle Smooth;
    public Toggle Lights;
    public Toggle Slendrina;
    public Toggle Limping;
    public Toggle FlashLight;
    public Toggle Glitches;
    public Toggle MotionBlur;
    public Toggle DepthOfField;
    public Toggle ChaseEffect;
    public Toggle AmbientOcclusion;
    public Toggle Bloom;
    public Toggle Occlus;
    public Slider GrannyWP;
    public Slider VersionControl;
    public Slider Grandpa;
    public Slider Quality;
    public Slider Difficulty;
    public Slider CustomChase;
    public Slider Volume;
    public Slider FOV;
    public Slider PresetS;
    public Slider Outlines;
    public Slider Holiday;
    public TMP_Text GrannyWP_Text;
    public TMP_Text Ver_Text;
    public TMP_Text Outine_Text;
    public TMP_Text Grandpa_Text;
    public TMP_Text Ghase_Text;
    public TMP_Text Diff_Text;
    public TMP_Text Quality_Text;
    public TMP_Text Preset_Text;
    public TMP_Text FOV_Text;
    public TMP_Text Holiday_Text;
    public GameObject MusicG;
    public AudioSource Sounds;
    public AudioClip SwitchToggle;
    public GameObject CamHallway;
    public GameObject CamBasement;
    public GameObject CamBackyard;
    public GameObject FirstP;
    public GameObject SecondP;
    public GameObject TipMenu;
    public bool SettingsSet;
    public PostProcessProfile Profile;
    public AmbientOcclusion AO;
    public MotionBlur MB;
    public ChromaticAberration CA;
    public Vignette V;
    public DepthOfField DOF;
    public Grain G;
    public Bloom B;
    public GameObject ExtremeLock;
    public GameObject Box_Diff1;
    public GameObject Box_Diff2;
    public GameObject Box_Diff3;
    public GameObject Box_Diff4;
    public GameObject Box_Diff5;
    public GameObject Box_Diff6;
    public GameObject GrannyP;
    public GameObject GrandpaP;
    public GameObject Came;
    public GameObject Shooty;
    public GameObject Bats;
    public GameObject Crossbow;
    public GameObject Spray;
    public GameObject B1;
    public GameObject B2;
    public Transform PosGrannySpawn;
    public GameObject SlendrinaMenu;
    public Transform[] SlendrinaTeleportPos;
    public float TimerSlendrina;
    public float TimerSlendrinaMax;
    public GameObject HatGranny;
    public GameObject HatGranpa;
    public GameObject HatSlendrina;
    public GameObject NMBought;
    public GameObject GrandpaBought;
    public GameObject ExtrasBought;
    public GameObject CustomCBought;
    public GameObject CHBought;
    public GameObject TrapBought;
    public GameObject VerCBought;
    public GameObject FlashBought;
    public GameObject ExtrapsBought;
    public GameObject PURCHASEDNM;
    public GameObject PURCHASEDCC;
    public GameObject PURCHASEDGR;
    public GameObject PURCHASEDSH;
    public GameObject PURCHASEDEX;
    public GameObject PURCHASEDIM;
    public GameObject PURCHASEDCH;
    public GameObject PURCHASEDTRAP;
    public GameObject PURCHASEDEXTRAPS;
    public GameObject PURCHASEDVER;
    public GameObject PURCHASEDFLASH;
    public GameObject PURCHASEDHOL;
    public GameObject HolCoverButton;
    public GameObject ShootyCoverButton;
    public Material NormalSky;
    public Material NMSky;
    public AudioSource BuySound;
    public AudioSource BackyardBG;
    public AudioClip BNormal;
    public AudioClip BNM;
    public TMP_Text CoinAmount;
    public GameObject TextNotEnough;
    public GameObject Cam;
    public string PlayerPrefsTest;
    public Image BlackFade;
    public Image EX_Door;
    public Image EX_Car;
    public Image EX_Pipe;
    public Image EX_Robo;
    public Image EX_Both;
    public Image IM_Both;
    public Image NoSee;
    public Image NoWP;
    public Image NoDie;
    public Image HARD_Both;
    public Image HOL_Esc;
    public Image EASY_Escape;
    public Image EASY_Car;
    public Image NOR_Escape;
    public Image NOR_Grandpa;
    public Image NOR_Both;
    public Image TeddyCrib;
    public Image HARD_Pipe;
    public Image HARD_Car;
    public Image NOR_Robo;
    public Image HARD_BothRobo;
    public Image HARD_NoDyingBoth;
    public Image EX_RoboBoth;
    public Image EX_AllRouteNo;
    public Image EX_AllRouteYes;
    public Image IM_Door;
    public Image IM_Car;
    public Image IM_Pipe;
    public Image IM_Robo;
    public Image IM_NoSee;
    public Image IM_NoWP;
    public Image HOL_Robo;
    public Image HOL_Both;
    public Image HOL_AllRoutesExtrasBoth;
    public GameObject ArachnoTDis;
    public GameInputManager GINPUT;
    public GameObject FlashO;
    public GameObject LightBulbs;
    public Sprite[] OutlineExampleCount;
    public Image OutlineImageUI;
    public GameObject[] AllOptions;
    public GameObject TextDidntUnlockAnything;
    public bool AbleToTest;
    public GameObject Trophy;
    public AudioSource MusicMenu;
    public AudioSource BGSound;
    public GameObject SliderPreset;
    public GameObject SeedButton;
    public Menu_Seed MS;
    public GameObject FlashLightObject;
    public GameObject textNoticeVERControl;

    public void AttemptBuy_CC()
    {
        float @float = PlayerPrefs.GetFloat("Coins", 0f);
        if (@float < 4f)
        {
            TextNotEnough.GetComponent<TextManager>().Add();
            TextNotEnough.SetActive(true);
            return;
        }
        PlayerPrefs.SetFloat("Coins", @float - 4f);
        PlayerPrefs.SetInt("CC_BOUGHT", 1);
        BuySound.Play();
    }

    public void AttemptBuy_CH()
    {
        float @float = PlayerPrefs.GetFloat("Coins", 0f);
        if (@float < 3f)
        {
            TextNotEnough.GetComponent<TextManager>().Add();
            TextNotEnough.SetActive(true);
            return;
        }
        PlayerPrefs.SetFloat("Coins", @float - 3f);
        PlayerPrefs.SetInt("CH_BOUGHT", 1);
        BuySound.Play();
    }

    public void AttemptBuy_EX()
    {
        float @float = PlayerPrefs.GetFloat("Coins", 0f);
        if (@float < 5f)
        {
            TextNotEnough.GetComponent<TextManager>().Add();
            TextNotEnough.SetActive(true);
            return;
        }
        PlayerPrefs.SetFloat("Coins", @float - 5f);
        PlayerPrefs.SetInt("EXTRAS_BOUGHT", 1);
        BuySound.Play();
    }

    public void AttemptBuy_EXTRAPS()
    {
        float @float = PlayerPrefs.GetFloat("Coins", 0f);
        if (@float < 7f)
        {
            TextNotEnough.GetComponent<TextManager>().Add();
            TextNotEnough.SetActive(true);
            return;
        }
        PlayerPrefs.SetFloat("Coins", @float - 7f);
        PlayerPrefs.SetInt("EXTRAPS_BOUGHT", 1);
        BuySound.Play();
    }

    public void AttemptBuy_FLASH()
    {
        float @float = PlayerPrefs.GetFloat("Coins", 0f);
        if (@float < 15f)
        {
            TextNotEnough.GetComponent<TextManager>().Add();
            TextNotEnough.SetActive(true);
            return;
        }
        PlayerPrefs.SetFloat("Coins", @float - 15f);
        PlayerPrefs.SetInt("FLASH_BOUGHT", 1);
        BuySound.Play();
    }

    public void AttemptBuy_GR()
    {
        float @float = PlayerPrefs.GetFloat("Coins", 0f);
        if (@float < 5f)
        {
            TextNotEnough.GetComponent<TextManager>().Add();
            TextNotEnough.SetActive(true);
            return;
        }
        PlayerPrefs.SetFloat("Coins", @float - 5f);
        PlayerPrefs.SetInt("GRANDPA_BOUGHT", 1);
        BuySound.Play();
    }

    public void AttemptBuy_HO()
    {
        float @float = PlayerPrefs.GetFloat("Coins", 0f);
        if (@float < 20f)
        {
            TextNotEnough.GetComponent<TextManager>().Add();
            TextNotEnough.SetActive(true);
            return;
        }
        PlayerPrefs.SetFloat("Coins", @float - 20f);
        PlayerPrefs.SetInt("HO_BOUGHT", 1);
        BuySound.Play();
    }

    public void AttemptBuy_IM()
    {
        float @float = PlayerPrefs.GetFloat("Coins", 0f);
        if (@float < 10f)
        {
            TextNotEnough.GetComponent<TextManager>().Add();
            TextNotEnough.SetActive(true);
            return;
        }
        PlayerPrefs.SetFloat("Coins", @float - 10f);
        PlayerPrefs.SetInt("IM_BOUGHT", 1);
        BuySound.Play();
    }

    public void AttemptBuy_NM()
    {
        float @float = PlayerPrefs.GetFloat("Coins", 0f);
        if (@float < 3f)
        {
            TextNotEnough.GetComponent<TextManager>().Add();
            TextNotEnough.SetActive(true);
            return;
        }
        PlayerPrefs.SetFloat("Coins", @float - 3f);
        PlayerPrefs.SetInt("NM_BOUGHT", 1);
        BuySound.Play();
    }

    public void AttemptBuy_ROBO()
    {
        float @float = PlayerPrefs.GetFloat("Coins", 0f);
        if (@float < 6f)
        {
            TextNotEnough.GetComponent<TextManager>().Add();
            TextNotEnough.SetActive(true);
            return;
        }
        PlayerPrefs.SetFloat("Coins", @float - 6f);
        PlayerPrefs.SetInt("ROBO_BOUGHT", 1);
        BuySound.Play();
    }

    public void AttemptBuy_SH()
    {
        float @float = PlayerPrefs.GetFloat("Coins", 0f);
        if (@float < 5f)
        {
            TextNotEnough.GetComponent<TextManager>().Add();
            TextNotEnough.SetActive(true);
            return;
        }
        PlayerPrefs.SetFloat("Coins", @float - 5f);
        PlayerPrefs.SetInt("SH_BOUGHT", 1);
        BuySound.Play();
    }

    public void AttemptBuy_TRAP()
    {
        float @float = PlayerPrefs.GetFloat("Coins", 0f);
        if (@float < 3f)
        {
            TextNotEnough.GetComponent<TextManager>().Add();
            TextNotEnough.SetActive(true);
            return;
        }
        PlayerPrefs.SetFloat("Coins", @float - 3f);
        PlayerPrefs.SetInt("TRAP_BOUGHT", 1);
        BuySound.Play();
    }

    public void AttemptBuy_VERC()
    {
        float @float = PlayerPrefs.GetFloat("Coins", 0f);
        if (@float < 8f)
        {
            TextNotEnough.GetComponent<TextManager>().Add();
            TextNotEnough.SetActive(true);
            return;
        }
        PlayerPrefs.SetFloat("Coins", @float - 8f);
        PlayerPrefs.SetInt("VERC_BOUGHT", 1);
        BuySound.Play();
    }

    public void LoadGame()
    {
        if (!GINPUT.gameObject.activeSelf)
        {
            Application.Quit();
        }
        if (!GINPUT.enabled)
        {
            Application.Quit();
        }
    }

    public void OnApplicationQuit()
    {
        Application.Quit();
    }

    public void OnClickPlay()
    {
        SettingsSet = true;
    }

    public void OnClickSound()
    {
        Sounds.PlayOneShot(SwitchToggle);
    }

    public void PlayLoad()
    {
        Cursor.visible = false;
        SettingsSet = false;
        StartCoroutine(Timerloading());
    }

    private void SetVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat(PlayerPrefsTest, volume);
    }

    private void Start()
    {
        if (!GINPUT.gameObject.activeSelf)
        {
            Application.Quit();
        }
        if (!GINPUT.enabled)
        {
            Application.Quit();
        }

        BlackFade.CrossFadeAlpha(0f, 0.4f, false);
        MusicMenu.volume = 0.5f;
        BGSound.volume = 0.7f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        Cam.SetActive(true);

        Profile.TryGetSettings(out AO);
        Profile.TryGetSettings(out MB);
        Profile.TryGetSettings(out CA);
        Profile.TryGetSettings(out DOF);
        Profile.TryGetSettings(out V);
        Profile.TryGetSettings(out B);
        Profile.TryGetSettings(out G);

        V.intensity.value = 0f;
        G.intensity.value = 0f;
        CA.intensity.value = 0f;
        DOF.enabled.value = true;
        DOF.focalLength.value = 1f;

        float @float = PlayerPrefs.GetFloat(PlayerPrefsTest, 1f);
        Volume.value = @float;
        AudioListener.volume = @float;
        PlayerPrefs.SetFloat(PlayerPrefsTest, @float);
        Volume.onValueChanged.AddListener(SetVolume);

        GrannyP.transform.position = PosGrannySpawn.position;

        if (PlayerPrefs.GetInt("IM_BOUGHT") == 1 && Difficulty.maxValue == 3f)
        {
            PURCHASEDIM.SetActive(true);
            Difficulty.maxValue = 4f;
            HolCoverButton.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("IM_BOUGHT") == 0)
        {
            HolCoverButton.SetActive(true);
        }

        if (PlayerPrefs.GetInt("HO_BOUGHT") == 1 && Difficulty.maxValue == 4f)
        {
            PURCHASEDHOL.SetActive(true);
            Difficulty.maxValue = 5f;
        }

        if (PlayerPrefs.GetInt("SH_BOUGHT") == 1 && Grandpa.maxValue == 1f)
        {
            PURCHASEDSH.SetActive(true);
            Grandpa.maxValue = 2f;
        }

        if (PlayerPrefs.GetInt("NewPlayerJoin") == 0)
        {
            PlayerPrefs.SetInt("NewPlayerJoin", 1);
            PlayerPrefs.SetInt("Diff", 1);
            PlayerPrefs.SetInt("FlashL", 0);
            PlayerPrefs.SetInt("GrannyWP", 0);
            PlayerPrefs.SetInt("Granny", 1);
            PlayerPrefs.SetInt("Music", 1);
            PlayerPrefs.SetInt("FOV", 1);
            PlayerPrefs.SetInt("MoreTraps", 0);
            PlayerPrefs.SetInt("Limping", 1);
            PlayerPrefs.SetInt("CURVERSION", 8);
            PlayerPrefs.SetInt("Quality", 3);
            PlayerPrefs.SetInt("OcclusionCullingOP", 1);
            PlayerPrefs.SetInt("RandomSeed", 1);
            PlayerPrefs.SetInt("SlendrinaEnemy", 0);
            PlayerPrefs.SetString("PrimaryInt_KEY", "E");
            PlayerPrefs.SetString("SecondaryInt_KEY", "F");
            PlayerPrefs.SetString("Dropping_KEY", "Space");
            PlayerPrefs.SetString("Crouch_KEY", "C");
            PlayerPrefs.SetString("WP_KEY", "Mouse0");
            PlayerPrefs.Save();
        }

        PlayerPrefs.SetInt("RoboDesigns", 0);
        PlayerPrefs.SetInt("SPE", 0);
        PlayerPrefs.Save();

        if (PlayerPrefs.GetInt("Diff") == 3)
        {
            Difficulty.value = 3f;
            Granny.interactable = false;
            Granny.isOn = true;
            ExtraLocks.interactable = false;
            ExtraLocks.isOn = true;
            ExtremeLock.SetActive(true);
            Dark.interactable = false;
            Dark.isOn = true;
            RenderSettings.fog = true;
            GrannyP.SetActive(true);
            PlayerPrefs.Save();
        }
        else if (PlayerPrefs.GetInt("Diff") == 4)
        {
            Difficulty.value = 4f;
            Granny.interactable = false;
            Granny.isOn = true;
            ExtraLocks.interactable = false;
            ExtraLocks.isOn = true;
            ExtremeLock.SetActive(true);
            Dark.interactable = false;
            Dark.isOn = true;
            RenderSettings.fog = true;
            GrannyP.SetActive(true);
            PlayerPrefs.Save();
        }
        else if (PlayerPrefs.GetInt("Diff") == 5)
        {
            Difficulty.value = 5f;
            Granny.interactable = false;
            Granny.isOn = true;
            ExtraLocks.interactable = false;
            ExtraLocks.isOn = true;
            ExtremeLock.SetActive(true);
            Dark.interactable = false;
            Dark.isOn = true;
            RenderSettings.fog = true;
            GrannyP.SetActive(true);
            PlayerPrefs.Save();
        }
        else
        {
            Granny.interactable = true;
            ExtraLocks.interactable = true;
            Dark.interactable = true;

            if (PlayerPrefs.GetInt("Granny") == 1)
            {
                GrannyP.SetActive(true);
                Granny.isOn = true;
            }
            else
            {
                GrannyP.SetActive(false);
                Granny.isOn = false;
            }

            if (PlayerPrefs.GetInt("Dark") == 1)
            {
                RenderSettings.fog = true;
                Dark.isOn = true;
            }
            else
            {
                RenderSettings.fog = false;
                Dark.isOn = false;
            }

            if (PlayerPrefs.GetInt("EL") == 1)
            {
                ExtremeLock.SetActive(true);
                ExtraLocks.isOn = true;
            }
            else
            {
                ExtremeLock.SetActive(false);
                ExtraLocks.isOn = false;
            }
        }

        if (PlayerPrefs.GetInt("Diff") == 0)
        {
            Difficulty.value = 0f;
            Diff_Text.text = "Difficulty - Easy";
            Box_Diff1.SetActive(true);
            Box_Diff2.SetActive(false);
            Box_Diff3.SetActive(false);
            Box_Diff4.SetActive(false);
            Box_Diff5.SetActive(false);
            Box_Diff6.SetActive(false);
            PlayerPrefs.Save();
        }
        else if (PlayerPrefs.GetInt("Diff") == 1)
        {
            Difficulty.value = 1f;
            Diff_Text.text = "Difficulty - Normal";
            Box_Diff2.SetActive(true);
            Box_Diff1.SetActive(false);
            Box_Diff3.SetActive(false);
            Box_Diff4.SetActive(false);
            Box_Diff5.SetActive(false);
            Box_Diff6.SetActive(false);
            PlayerPrefs.Save();
        }
        else if (PlayerPrefs.GetInt("Diff") == 2)
        {
            Difficulty.value = 2f;
            Diff_Text.text = "Difficulty - Hard";
            Box_Diff3.SetActive(true);
            Box_Diff2.SetActive(false);
            Box_Diff1.SetActive(false);
            Box_Diff4.SetActive(false);
            Box_Diff5.SetActive(false);
            Box_Diff6.SetActive(false);
            PlayerPrefs.Save();
        }
        else if (PlayerPrefs.GetInt("Diff") == 3)
        {
            Difficulty.value = 3f;
            Diff_Text.text = "Difficulty - Extreme";
            Box_Diff4.SetActive(true);
            Box_Diff2.SetActive(false);
            Box_Diff3.SetActive(false);
            Box_Diff1.SetActive(false);
            Box_Diff5.SetActive(false);
            Box_Diff6.SetActive(false);
            PlayerPrefs.SetInt("Granny", 1);
            PlayerPrefs.Save();
            PlayerPrefs.Save();
        }
        else if (PlayerPrefs.GetInt("Diff") == 4)
        {
            Difficulty.value = 4f;
            Diff_Text.text = "Difficulty - Impossible";
            Box_Diff5.SetActive(true);
            Box_Diff2.SetActive(false);
            Box_Diff3.SetActive(false);
            Box_Diff4.SetActive(false);
            Box_Diff1.SetActive(false);
            Box_Diff6.SetActive(false);
            PlayerPrefs.SetInt("Granny", 1);
            PlayerPrefs.Save();
            PlayerPrefs.Save();
        }
        else if (PlayerPrefs.GetInt("Diff") == 5)
        {
            Difficulty.value = 5f;
            Diff_Text.text = "Difficulty - Hollow";
            Box_Diff5.SetActive(false);
            Box_Diff2.SetActive(false);
            Box_Diff3.SetActive(false);
            Box_Diff4.SetActive(false);
            Box_Diff1.SetActive(false);
            Box_Diff6.SetActive(true);
            PlayerPrefs.SetInt("Granny", 1);
            PlayerPrefs.Save();
            PlayerPrefs.Save();
        }

        if (PlayerPrefs.GetInt("PresetChoosin") == 0)
        {
            PresetS.value = 0f;
            Preset_Text.text = "Item Preset Chooser (in order)";
        }
        else if (PlayerPrefs.GetInt("PresetChoosin") == 1)
        {
            PresetS.value = 1f;
            Preset_Text.text = "Item Preset Chooser (random)";
        }
        else if (PlayerPrefs.GetInt("PresetChoosin") == 2)
        {
            PresetS.value = 2f;
            Preset_Text.text = "Item Preset Chooser (1)";
        }
        else if (PlayerPrefs.GetInt("PresetChoosin") == 3)
        {
            PresetS.value = 3f;
            Preset_Text.text = "Item Preset Chooser (2)";
        }
        else if (PlayerPrefs.GetInt("PresetChoosin") == 4)
        {
            PresetS.value = 4f;
            Preset_Text.text = "Item Preset Chooser (3)";
        }
        else if (PlayerPrefs.GetInt("PresetChoosin") == 5)
        {
            PresetS.value = 5f;
            Preset_Text.text = "Item Preset Chooser (4)";
        }
        else if (PlayerPrefs.GetInt("PresetChoosin") == 6)
        {
            PresetS.value = 6f;
            Preset_Text.text = "Item Preset Chooser (5)";
        }

        if (PlayerPrefs.GetInt("FOV") == 0)
        {
            FOV.value = 0f;
            FOV_Text.text = "Field of view (60f)";
        }
        else if (PlayerPrefs.GetInt("FOV") == 1)
        {
            FOV.value = 1f;
            FOV_Text.text = "Field of view (65f - Default)";
        }
        else if (PlayerPrefs.GetInt("FOV") == 2)
        {
            FOV.value = 2f;
            FOV_Text.text = "Field of view (70f)";
        }
        else if (PlayerPrefs.GetInt("FOV") == 3)
        {
            FOV.value = 3f;
            FOV_Text.text = "Field of view (75f)";
        }
        else if (PlayerPrefs.GetInt("FOV") == 4)
        {
            FOV.value = 4f;
            FOV_Text.text = "Field of view (80f)";
        }
        else if (PlayerPrefs.GetInt("FOV") == 5)
        {
            FOV.value = 5f;
            FOV_Text.text = "Field of view (85f)";
        }
        else if (PlayerPrefs.GetInt("FOV") == 6)
        {
            FOV.value = 6f;
            FOV_Text.text = "Field of view (90f)";
        }
        else if (PlayerPrefs.GetInt("FOV") == 7)
        {
            FOV.value = 7f;
            FOV_Text.text = "Field of view (95f)";
        }

        if (PlayerPrefs.GetInt("Textures") == 1)
        {
            NM.isOn = true;
        }
        else if (PlayerPrefs.GetInt("Textures") == 0)
        {
            NM.isOn = false;
        }

        if (PlayerPrefs.GetInt("SmoothM") == 1)
        {
            Smooth.isOn = true;
        }
        else if (PlayerPrefs.GetInt("SmoothM") == 0)
        {
            Smooth.isOn = false;
        }

        if (PlayerPrefs.GetInt("SPE") == 1)
        {
            SP.isOn = true;
        }
        else if (PlayerPrefs.GetInt("SPE") == 0)
        {
            SP.isOn = false;
        }

        if (PlayerPrefs.GetInt("Limping") == 1)
        {
            Limping.isOn = true;
        }
        else if (PlayerPrefs.GetInt("Limping") == 0)
        {
            Limping.isOn = false;
        }

        if (PlayerPrefs.GetInt("Extras") == 1)
        {
            Extras.isOn = true;
        }
        else if (PlayerPrefs.GetInt("Extras") == 0)
        {
            Extras.isOn = false;
        }

        if (PlayerPrefs.GetInt("SlendrinaUnlock") == 1)
        {
            Slendrina.gameObject.SetActive(true);
        }

        if (PlayerPrefs.GetInt("SlendrinaEnemy") == 1)
        {
            Slendrina.isOn = true;
        }
        else if (PlayerPrefs.GetInt("SlendrinaEnemy") == 0)
        {
            Slendrina.isOn = false;
        }

        if (PlayerPrefs.GetInt("Arachno") == 1)
        {
            Spider.isOn = true;
        }
        else if (PlayerPrefs.GetInt("Arachno") == 0)
        {
            Spider.isOn = false;
        }

        if (PlayerPrefs.GetInt("GlitchesAndShit") == 1)
        {
            Glitches.isOn = true;
        }
        else if (PlayerPrefs.GetInt("GlitchesAndShit") == 0)
        {
            Glitches.isOn = false;
        }

        if (PlayerPrefs.GetInt("PoisonTrap") == 1)
        {
            Trap.isOn = true;
        }
        else if (PlayerPrefs.GetInt("PoisonTrap") == 0)
        {
            Trap.isOn = false;
        }

        if (PlayerPrefs.GetInt("V") == 1)
        {
            Vsync.isOn = true;
            QualitySettings.vSyncCount = 1;
        }
        else if (PlayerPrefs.GetInt("V") == 0)
        {
            Vsync.isOn = false;
            QualitySettings.vSyncCount = 0;
        }

        if (PlayerPrefs.GetInt("LightsHouse") == 1)
        {
            LightBulbs.SetActive(true);
            Lights.isOn = true;
        }
        else if (PlayerPrefs.GetInt("LightsHouse") == 0)
        {
            LightBulbs.SetActive(false);
            Lights.isOn = false;
        }

        if (PlayerPrefs.GetInt("Music") == 1)
        {
            Music.isOn = true;
            MusicG.SetActive(true);
        }
        else if (PlayerPrefs.GetInt("Music") == 0)
        {
            Music.isOn = false;
            MusicG.SetActive(false);
        }

        if (PlayerPrefs.GetInt("OcclusionCullingOP") == 1)
        {
            Occlus.isOn = true;
        }
        else if (PlayerPrefs.GetInt("OcclusionCullingOP") == 0)
        {
            Occlus.isOn = false;
        }

        if (PlayerPrefs.GetInt("FlashLightIsOn") == 1)
        {
            FlashLight.isOn = true;
        }
        else if (PlayerPrefs.GetInt("FlashLightIsOn") == 0)
        {
            FlashLight.isOn = false;
        }

        if (PlayerPrefs.GetInt("RoboDesigns") == 1)
        {
            Robot.isOn = true;
        }
        else if (PlayerPrefs.GetInt("RoboDesigns") == 0)
        {
            Robot.isOn = false;
        }

        if (PlayerPrefs.GetInt("FlashL") == 1)
        {
            Flash.isOn = true;
            SeedButton.SetActive(true);
            SliderPreset.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("FlashL") == 0)
        {
            Flash.isOn = false;
            SeedButton.SetActive(false);
            SliderPreset.SetActive(true);
        }

        if (PlayerPrefs.GetInt("CURVERSION") == 0)
        {
            VersionControl.value = 0f;
            Ver_Text.text = "Game Version (1.0)";
        }
        else if (PlayerPrefs.GetInt("CURVERSION") == 1)
        {
            VersionControl.value = 1f;
            Ver_Text.text = "Game Version (1.1)";
        }
        else if (PlayerPrefs.GetInt("CURVERSION") == 2)
        {
            VersionControl.value = 2f;
            Ver_Text.text = "Game Version (1.2)";
        }
        else if (PlayerPrefs.GetInt("CURVERSION") == 3)
        {
            VersionControl.value = 3f;
            Ver_Text.text = "Game Version (1.3)";
        }
        else if (PlayerPrefs.GetInt("CURVERSION") == 4)
        {
            VersionControl.value = 4f;
            Ver_Text.text = "Game Version (1.4)";
        }
        else if (PlayerPrefs.GetInt("CURVERSION") == 5)
        {
            VersionControl.value = 5f;
            Ver_Text.text = "Game Version (1.5)";
        }
        else if (PlayerPrefs.GetInt("CURVERSION") == 6)
        {
            VersionControl.value = 6f;
            Ver_Text.text = "Game Version (1.6)";
        }
        else if (PlayerPrefs.GetInt("CURVERSION") == 7)
        {
            VersionControl.value = 7f;
            Ver_Text.text = "Game Version (1.7)";
        }
        else if (PlayerPrefs.GetInt("CURVERSION") == 8)
        {
            VersionControl.value = 8f;
            Ver_Text.text = "Game Version (1.8)";
        }

        if (PlayerPrefs.GetInt("Outlines") == 0)
        {
            Outlines.value = 0f;
        }
        else if (PlayerPrefs.GetInt("Outlines") == 1)
        {
            Outlines.value = 1f;
        }
        else if (PlayerPrefs.GetInt("Outlines") == 2)
        {
            Outlines.value = 2f;
        }
        else if (PlayerPrefs.GetInt("Outlines") == 3)
        {
            Outlines.value = 3f;
        }
        else if (PlayerPrefs.GetInt("Outlines") == 4)
        {
            Outlines.value = 4f;
        }
        else if (PlayerPrefs.GetInt("Outlines") == 5)
        {
            Outlines.value = 5f;
        }
        else if (PlayerPrefs.GetInt("Outlines") == 6)
        {
            Outlines.value = 6f;
        }
        else if (PlayerPrefs.GetInt("Outlines") == 7)
        {
            Outlines.value = 7f;
        }
        else if (PlayerPrefs.GetInt("Outlines") == 8)
        {
            Outlines.value = 8f;
        }
        else if (PlayerPrefs.GetInt("Outlines") == 9)
        {
            Outlines.value = 9f;
        }
        else if (PlayerPrefs.GetInt("Outlines") == 10)
        {
            Outlines.value = 10f;
        }

        if (PlayerPrefs.GetInt("Chase") == 0)
        {
            CustomChase.value = 0f;
            Ghase_Text.text = "Chase Music (default)";
        }
        else if (PlayerPrefs.GetInt("Chase") == 1)
        {
            CustomChase.value = 1f;
            Ghase_Text.text = "Chase Music (1.7.9.3)";
        }
        else if (PlayerPrefs.GetInt("Chase") == 2)
        {
            CustomChase.value = 2f;
            Ghase_Text.text = "Chase Music (Granny 2)";
        }
        else if (PlayerPrefs.GetInt("Chase") == 3)
        {
            CustomChase.value = 3f;
            Ghase_Text.text = "Chase Music (Granny 3)";
        }

        if (PlayerPrefs.GetInt("Quality") == 0)
        {
            Quality.value = 0f;
            Quality_Text.text = "Texture quality (very low)";
            QualitySettings.SetQualityLevel(0);
            if (PlayerPrefs.GetInt("V") == 1)
            {
                QualitySettings.vSyncCount = 1;
            }
            PlayerPrefs.Save();
        }
        else if (PlayerPrefs.GetInt("Quality") == 1)
        {
            Quality.value = 1f;
            Quality_Text.text = "Texture quality (low)";
            QualitySettings.SetQualityLevel(1);
            if (PlayerPrefs.GetInt("V") == 1)
            {
                QualitySettings.vSyncCount = 1;
            }
            PlayerPrefs.Save();
        }
        else if (PlayerPrefs.GetInt("Quality") == 2)
        {
            Quality.value = 2f;
            Quality_Text.text = "Texture quality (medium)";
            QualitySettings.SetQualityLevel(2);
            if (PlayerPrefs.GetInt("V") == 1)
            {
                QualitySettings.vSyncCount = 1;
            }
            PlayerPrefs.Save();
        }
        else if (PlayerPrefs.GetInt("Quality") == 3)
        {
            Quality.value = 3f;
            Quality_Text.text = "Texture quality (high)";
            QualitySettings.SetQualityLevel(3);
            if (PlayerPrefs.GetInt("V") == 1)
            {
                QualitySettings.vSyncCount = 1;
            }
            PlayerPrefs.Save();
        }

        if (PlayerPrefs.GetInt("EFFECT_MB") == 1)
        {
            MotionBlur.isOn = true;
        }
        else if (PlayerPrefs.GetInt("EFFECT_MB") == 0)
        {
            MotionBlur.isOn = false;
        }

        if (PlayerPrefs.GetInt("EFFECT_CC") == 1)
        {
            ChaseEffect.isOn = true;
        }
        else if (PlayerPrefs.GetInt("EFFECT_CC") == 0)
        {
            ChaseEffect.isOn = false;
        }

        if (PlayerPrefs.GetInt("EFFECT_AMB") == 1)
        {
            AmbientOcclusion.isOn = true;
        }
        else if (PlayerPrefs.GetInt("EFFECT_AMB") == 0)
        {
            AmbientOcclusion.isOn = false;
        }

        Bloom.enabled = false;

        if (PlayerPrefs.GetInt("Holiday") == 0)
        {
            HatGranny.SetActive(false);
            HatGranpa.SetActive(false);
            HatSlendrina.SetActive(false);
            Holiday.value = 0f;
            Holiday_Text.text = "H.D : Off";
        }
        else if (PlayerPrefs.GetInt("Holiday") == 1)
        {
            HatGranny.SetActive(true);
            HatGranpa.SetActive(true);
            HatSlendrina.SetActive(true);
            Holiday.value = 1f;
            Holiday_Text.text = "H.D : Halloween";
        }
        else if (PlayerPrefs.GetInt("Holiday") == 2)
        {
            HatGranny.SetActive(true);
            HatGranpa.SetActive(true);
            HatSlendrina.SetActive(true);
            Holiday.value = 2f;
            Holiday_Text.text = "H.D : Christmas";
        }
        else if (PlayerPrefs.GetInt("Holiday") == 3)
        {
            HatGranny.SetActive(true);
            HatGranpa.SetActive(true);
            HatSlendrina.SetActive(true);
            Holiday.value = 3f;
            Holiday_Text.text = "H.D : Valentines";
        }
        else if (PlayerPrefs.GetInt("Holiday") == 4)
        {
            HatGranny.SetActive(true);
            HatGranpa.SetActive(true);
            HatSlendrina.SetActive(true);
            Holiday.value = 4f;
            Holiday_Text.text = "H.D : St. Patrick";
        }
        else if (PlayerPrefs.GetInt("Holiday") == 5)
        {
            HatGranny.SetActive(true);
            HatGranpa.SetActive(true);
            HatSlendrina.SetActive(true);
            Holiday.value = 5f;
            Holiday_Text.text = "H.D : Easter";
        }
        else if (PlayerPrefs.GetInt("Holiday") == 6)
        {
            HatGranny.SetActive(true);
            HatGranpa.SetActive(true);
            HatSlendrina.SetActive(true);
            Holiday.value = 6f;
            Holiday_Text.text = "H.D : Pride";
        }
        else if (PlayerPrefs.GetInt("Holiday") == 7)
        {
            HatGranny.SetActive(true);
            HatGranpa.SetActive(true);
            HatSlendrina.SetActive(true);
            Holiday.value = 7f;
            Holiday_Text.text = "H.D : Summer";
        }

        if (PlayerPrefs.GetInt("Grandpa") == 0)
        {
            Grandpa.value = 0f;
            Grandpa_Text.text = "Grandpa (off)";
        }
        else if (PlayerPrefs.GetInt("Grandpa") == 1)
        {
            GrandpaP.SetActive(true);
            Came.SetActive(true);
            Shooty.SetActive(false);
            Grandpa_Text.text = "Grandpa (on with cane)";
            Grandpa.value = 1f;
        }
        else if (PlayerPrefs.GetInt("Grandpa") == 2)
        {
            GrandpaP.SetActive(true);
            Came.SetActive(false);
            Shooty.SetActive(true);
            Grandpa_Text.text = "Grandpa (on with shotgun)";
            Grandpa.value = 2f;
        }

        if (PlayerPrefs.GetInt("GrannyWP") == 0)
        {
            GrannyWP.value = 0f;
        }
        else if (PlayerPrefs.GetInt("GrannyWP") == 1)
        {
            GrannyWP.value = 1f;
        }
        else if (PlayerPrefs.GetInt("GrannyWP") == 2)
        {
            GrannyWP.value = 2f;
        }

        if (PlayerPrefs.GetInt("EX_Door") == 1)
        {
            EX_Door.color = Color.green;
        }
        if (PlayerPrefs.GetInt("EX_Car") == 1)
        {
            EX_Car.color = Color.green;
        }
        if (PlayerPrefs.GetInt("EX_Pipe") == 1)
        {
            EX_Pipe.color = Color.green;
        }
        if (PlayerPrefs.GetInt("Unseen") == 1)
        {
            NoSee.color = Color.green;
        }
        if (PlayerPrefs.GetInt("NoWP") == 1)
        {
            NoWP.color = Color.green;
        }
        if (PlayerPrefs.GetInt("NoDie") == 1)
        {
            NoDie.color = Color.green;
        }
        if (PlayerPrefs.GetInt("EX_Robo") == 1)
        {
            EX_Robo.color = Color.green;
        }
        if (PlayerPrefs.GetInt("EX_Both") == 1)
        {
            EX_Both.color = Color.green;
        }
        if (PlayerPrefs.GetInt("IM_Both") == 1)
        {
            IM_Both.color = Color.green;
        }
        if (PlayerPrefs.GetInt("HARD_Both") == 1)
        {
            HARD_Both.color = Color.green;
        }
        if (PlayerPrefs.GetInt("HOL_Esc") == 1)
        {
            HOL_Esc.color = Color.green;
        }
        if (PlayerPrefs.GetInt("EASY_Escape") == 1)
        {
            EASY_Escape.color = Color.green;
        }
        if (PlayerPrefs.GetInt("EASY_Car") == 1)
        {
            EASY_Car.color = Color.green;
        }
        if (PlayerPrefs.GetInt("NOR_Escape") == 1)
        {
            NOR_Escape.color = Color.green;
        }
        if (PlayerPrefs.GetInt("NOR_Grandpa") == 1)
        {
            NOR_Grandpa.color = Color.green;
        }
        if (PlayerPrefs.GetInt("NOR_Both") == 1)
        {
            NOR_Both.color = Color.green;
        }
        if (PlayerPrefs.GetInt("NOR_Escape") == 1)
        {
            NOR_Escape.color = Color.green;
        }
        if (PlayerPrefs.GetInt("SlendrinaUnlock") == 1)
        {
            TeddyCrib.color = Color.green;
        }
        if (PlayerPrefs.GetInt("HARD_Pipe") == 1)
        {
            HARD_Pipe.color = Color.green;
        }
        if (PlayerPrefs.GetInt("HARD_Car") == 1)
        {
            HARD_Car.color = Color.green;
        }
        if (PlayerPrefs.GetInt("HARD_BothRobo") == 1)
        {
            HARD_BothRobo.color = Color.green;
        }
        if (PlayerPrefs.GetInt("NOR_Robo") == 1)
        {
            NOR_Robo.color = Color.green;
        }
        if (PlayerPrefs.GetInt("HARD_NoDyingBoth") == 1)
        {
            HARD_NoDyingBoth.color = Color.green;
        }
        if (PlayerPrefs.GetInt("EX_BothRobo") == 1)
        {
            EX_RoboBoth.color = Color.green;
        }
        if (PlayerPrefs.GetInt("EX_AllRouteNo") == 1)
        {
            EX_AllRouteNo.color = Color.green;
        }
        if (PlayerPrefs.GetInt("EX_AllRouteYes") == 1)
        {
            EX_AllRouteYes.color = Color.green;
        }
        if (PlayerPrefs.GetInt("IM_Door") == 1)
        {
            IM_Door.color = Color.green;
        }
        if (PlayerPrefs.GetInt("IM_Car") == 1)
        {
            IM_Car.color = Color.green;
        }
        if (PlayerPrefs.GetInt("IM_Pipe") == 1)
        {
            IM_Pipe.color = Color.green;
        }
        if (PlayerPrefs.GetInt("IM_Robo") == 1)
        {
            IM_Robo.color = Color.green;
        }
        if (PlayerPrefs.GetInt("IM_NoSee") == 1)
        {
            IM_NoSee.color = Color.green;
        }
        if (PlayerPrefs.GetInt("IM_NoWP") == 1)
        {
            IM_NoWP.color = Color.green;
            if (GameJoltAPI.Instance.HasUser)
            {
                Trophies.Unlock(283419);
            }
        }
        if (PlayerPrefs.GetInt("HOL_Robo") == 1)
        {
            HOL_Robo.color = Color.green;
        }
        if (PlayerPrefs.GetInt("HOL_Both") == 1)
        {
            HOL_Both.color = Color.green;
        }
        if (PlayerPrefs.GetInt("HOL_AllRoutesExtrasBoth") == 1)
        {
            HOL_AllRoutesExtrasBoth.color = Color.green;
            Trophy.SetActive(true);
            if (GameJoltAPI.Instance.HasUser)
            {
                Trophies.Unlock(283421);
            }
        }
    }

    private IEnumerator Timerloading()
    {
        yield return new WaitForSeconds(3.5f);
        SceneManager.LoadScene("Scene");
    }

    public void UnlockTrophy(int t)
    {
        Trophies.Unlock(t);
    }

    private void Update()
    {
        if (PlayerPrefs.GetInt("IM_BOUGHT") == 1 && Difficulty.maxValue == 3f)
        {
            PURCHASEDIM.SetActive(true);
            Difficulty.maxValue = 4f;
            HolCoverButton.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("IM_BOUGHT") == 0)
        {
            HolCoverButton.SetActive(true);
        }

        if (PlayerPrefs.GetInt("HO_BOUGHT") == 1 && Difficulty.maxValue == 4f)
        {
            PURCHASEDHOL.SetActive(true);
            Difficulty.maxValue = 5f;
        }

        if (PlayerPrefs.GetInt("SH_BOUGHT") == 1 && Grandpa.maxValue == 1f)
        {
            PURCHASEDSH.SetActive(true);
            Grandpa.maxValue = 2f;
        }

        if (PlayerPrefs.GetInt("CH_BOUGHT") == 1)
        {
            CHBought.SetActive(true);
            PURCHASEDCH.SetActive(true);
        }

        if (PlayerPrefs.GetInt("EXTRAPS_BOUGHT") == 1)
        {
            ExtrapsBought.SetActive(true);
            PURCHASEDEXTRAPS.SetActive(true);
        }

        PlayerPrefs.GetInt("ROBO_BOUGHT");

        if (PlayerPrefs.GetInt("FLASH_BOUGHT") == 1)
        {
            FlashBought.SetActive(true);
            PURCHASEDFLASH.SetActive(true);
        }

        if (PlayerPrefs.GetInt("VERC_BOUGHT") == 1)
        {
            VerCBought.SetActive(true);
            PURCHASEDVER.SetActive(true);
            textNoticeVERControl.SetActive(true);
        }

        if (PlayerPrefs.GetInt("NM_BOUGHT") == 1)
        {
            NMBought.SetActive(true);
            PURCHASEDNM.SetActive(true);
        }

        if (PlayerPrefs.GetInt("TRAP_BOUGHT") == 1)
        {
            TrapBought.SetActive(true);
            PURCHASEDTRAP.SetActive(true);
        }

        if (PlayerPrefs.GetInt("EXTRAS_BOUGHT") == 1)
        {
            ExtrasBought.SetActive(true);
            PURCHASEDEX.SetActive(true);
        }

        if (PlayerPrefs.GetInt("GRANDPA_BOUGHT") == 1)
        {
            GrandpaBought.SetActive(true);
            PURCHASEDGR.SetActive(true);
            ShootyCoverButton.SetActive(false);
        }

        if (PlayerPrefs.GetInt("CC_BOUGHT") == 1)
        {
            CustomCBought.SetActive(true);
            PURCHASEDCC.SetActive(true);
        }

        if (Grandpa.value == 0f)
        {
            GrandpaP.SetActive(false);
            Grandpa_Text.text = "Grandpa (off)";
            PlayerPrefs.SetInt("Grandpa", 0);
        }
        else if (Grandpa.value == 1f)
        {
            GrandpaP.SetActive(true);
            Came.SetActive(true);
            PlayerPrefs.SetInt("Grandpa", 1);
            Grandpa_Text.text = "Grandpa (on with cane)";
            Shooty.SetActive(false);
        }
        else if (Grandpa.value == 2f)
        {
            GrandpaP.SetActive(true);
            Came.SetActive(false);
            Shooty.SetActive(true);
            PlayerPrefs.SetInt("Grandpa", 2);
            Grandpa_Text.text = "Grandpa (on with shotgun)";
        }

        CoinAmount.text = PlayerPrefs.GetFloat("Coins").ToString();

        if (Outlines.value == 0f)
        {
            Outine_Text.text = "Outlines (off)";
            PlayerPrefs.SetInt("Outlines", 0);
            PlayerPrefs.Save();
            OutlineImageUI.sprite = OutlineExampleCount[0];
        }
        else if (Outlines.value == 1f)
        {
            Outine_Text.text = "Outlines (yellow)";
            PlayerPrefs.SetInt("Outlines", 1);
            PlayerPrefs.Save();
            OutlineImageUI.sprite = OutlineExampleCount[1];
        }
        else if (Outlines.value == 2f)
        {
            Outine_Text.text = "Outlines (orange)";
            PlayerPrefs.SetInt("Outlines", 2);
            PlayerPrefs.Save();
            OutlineImageUI.sprite = OutlineExampleCount[2];
        }
        else if (Outlines.value == 3f)
        {
            Outine_Text.text = "Outlines (red)";
            PlayerPrefs.SetInt("Outlines", 3);
            PlayerPrefs.Save();
            OutlineImageUI.sprite = OutlineExampleCount[3];
        }
        else if (Outlines.value == 4f)
        {
            Outine_Text.text = "Outlines (magenta)";
            PlayerPrefs.SetInt("Outlines", 4);
            PlayerPrefs.Save();
            OutlineImageUI.sprite = OutlineExampleCount[4];
        }
        else if (Outlines.value == 5f)
        {
            Outine_Text.text = "Outlines (purple)";
            PlayerPrefs.SetInt("Outlines", 5);
            PlayerPrefs.Save();
            OutlineImageUI.sprite = OutlineExampleCount[5];
        }
        else if (Outlines.value == 6f)
        {
            Outine_Text.text = "Outlines (blue)";
            PlayerPrefs.SetInt("Outlines", 6);
            PlayerPrefs.Save();
            OutlineImageUI.sprite = OutlineExampleCount[6];
        }
        else if (Outlines.value == 7f)
        {
            Outine_Text.text = "Outlines (cyan)";
            PlayerPrefs.SetInt("Outlines", 7);
            PlayerPrefs.Save();
            OutlineImageUI.sprite = OutlineExampleCount[7];
        }
        else if (Outlines.value == 8f)
        {
            Outine_Text.text = "Outlines (green)";
            PlayerPrefs.SetInt("Outlines", 8);
            PlayerPrefs.Save();
            OutlineImageUI.sprite = OutlineExampleCount[8];
        }
        else if (Outlines.value == 9f)
        {
            Outine_Text.text = "Outlines (lime)";
            PlayerPrefs.SetInt("Outlines", 9);
            PlayerPrefs.Save();
            OutlineImageUI.sprite = OutlineExampleCount[9];
        }
        else if (Outlines.value == 10f)
        {
            Outine_Text.text = "Outlines (black)";
            PlayerPrefs.SetInt("Outlines", 10);
            PlayerPrefs.Save();
            OutlineImageUI.sprite = OutlineExampleCount[10];
        }

        if (PresetS.value == 0f)
        {
            Preset_Text.text = "Item Preset Chooser (in order)";
            PlayerPrefs.SetInt("PresetChoosin", 0);
            PlayerPrefs.Save();
        }
        else if (PresetS.value == 1f)
        {
            Preset_Text.text = "Item Preset Chooser (random)";
            PlayerPrefs.SetInt("PresetChoosin", 1);
            PlayerPrefs.Save();
        }
        else if (PresetS.value == 2f)
        {
            Preset_Text.text = "Item Preset Chooser (1)";
            PlayerPrefs.SetInt("PresetChoosin", 2);
            PlayerPrefs.Save();
        }
        else if (PresetS.value == 3f)
        {
            Preset_Text.text = "Item Preset Chooser (2)";
            PlayerPrefs.SetInt("PresetChoosin", 3);
            PlayerPrefs.Save();
        }
        else if (PresetS.value == 4f)
        {
            Preset_Text.text = "Item Preset Chooser (3)";
            PlayerPrefs.SetInt("PresetChoosin", 4);
            PlayerPrefs.Save();
        }
        else if (PresetS.value == 5f)
        {
            Preset_Text.text = "Item Preset Chooser (4)";
            PlayerPrefs.SetInt("PresetChoosin", 5);
            PlayerPrefs.Save();
        }
        else if (PresetS.value == 6f)
        {
            Preset_Text.text = "Item Preset Chooser (5)";
            PlayerPrefs.SetInt("PresetChoosin", 6);
            PlayerPrefs.Save();
        }

        if (FOV.value == 0f)
        {
            FOV_Text.text = "Field of view (60f)";
            PlayerPrefs.SetInt("FOV", 0);
            PlayerPrefs.Save();
        }
        else if (FOV.value == 1f)
        {
            FOV_Text.text = "Field of view (65f - Default)";
            PlayerPrefs.SetInt("FOV", 1);
            PlayerPrefs.Save();
        }
        else if (FOV.value == 2f)
        {
            FOV_Text.text = "Field of view (70f)";
            PlayerPrefs.SetInt("FOV", 2);
            PlayerPrefs.Save();
        }
        else if (FOV.value == 3f)
        {
            FOV_Text.text = "Field of view (75f)";
            PlayerPrefs.SetInt("FOV", 3);
            PlayerPrefs.Save();
        }
        else if (FOV.value == 4f)
        {
            FOV_Text.text = "Field of view (80f)";
            PlayerPrefs.SetInt("FOV", 4);
            PlayerPrefs.Save();
        }
        else if (FOV.value == 5f)
        {
            FOV_Text.text = "Field of view (85f)";
            PlayerPrefs.SetInt("FOV", 5);
            PlayerPrefs.Save();
        }
        else if (FOV.value == 6f)
        {
            FOV_Text.text = "Field of view (90f)";
            PlayerPrefs.SetInt("FOV", 6);
            PlayerPrefs.Save();
        }
        else if (FOV.value == 7f)
        {
            FOV_Text.text = "Field of view (95f)";
            PlayerPrefs.SetInt("FOV", 7);
            PlayerPrefs.Save();
        }

        if (VersionControl.value == 0f)
        {
            Extras.isOn = false;
            Extras.interactable = false;
            Ver_Text.text = "Game Version (1.0)";
            PlayerPrefs.SetInt("CURVERSION", 0);
            PlayerPrefs.Save();
        }
        else if (VersionControl.value == 1f)
        {
            Extras.isOn = false;
            Extras.interactable = false;
            Ver_Text.text = "Game Version (1.1)";
            PlayerPrefs.SetInt("CURVERSION", 1);
            PlayerPrefs.Save();
        }
        else if (VersionControl.value == 2f)
        {
            Extras.isOn = false;
            Extras.interactable = false;
            Ver_Text.text = "Game Version (1.2)";
            PlayerPrefs.SetInt("CURVERSION", 2);
            PlayerPrefs.Save();
        }
        else if (VersionControl.value == 3f)
        {
            Extras.isOn = false;
            Extras.interactable = false;
            Ver_Text.text = "Game Version (1.3)";
            PlayerPrefs.SetInt("CURVERSION", 3);
            PlayerPrefs.Save();
        }
        else if (VersionControl.value == 4f)
        {
            Extras.isOn = false;
            Extras.interactable = false;
            Ver_Text.text = "Game Version (1.4)";
            PlayerPrefs.SetInt("CURVERSION", 4);
            PlayerPrefs.Save();
        }
        else if (VersionControl.value == 5f)
        {
            Extras.isOn = false;
            Extras.interactable = false;
            Ver_Text.text = "Game Version (1.5)";
            PlayerPrefs.SetInt("CURVERSION", 5);
            PlayerPrefs.Save();
        }
        else if (VersionControl.value == 6f)
        {
            Extras.isOn = false;
            Extras.interactable = false;
            Ver_Text.text = "Game Version (1.6)";
            PlayerPrefs.SetInt("CURVERSION", 6);
            PlayerPrefs.Save();
        }
        else if (VersionControl.value == 7f)
        {
            Extras.isOn = false;
            Extras.interactable = false;
            Ver_Text.text = "Game Version (1.7)";
            PlayerPrefs.SetInt("CURVERSION", 7);
            PlayerPrefs.Save();
        }
        else if (VersionControl.value == 8f)
        {
            Extras.interactable = true;
            Ver_Text.text = "Game Version (1.8)";
            PlayerPrefs.SetInt("CURVERSION", 8);
            PlayerPrefs.Save();
        }

        if (Flash.isOn)
        {
            PlayerPrefs.SetInt("FlashL", 1);
            PlayerPrefs.Save();
            SeedButton.SetActive(true);
            SliderPreset.SetActive(false);
        }
        else
        {
            PlayerPrefs.SetInt("FlashL", 0);
            PlayerPrefs.Save();
            SliderPreset.SetActive(true);
            SeedButton.SetActive(false);
        }

        PlayerPrefs.SetInt("MoreTraps", ExTraps.isOn ? 1 : 0);
        PlayerPrefs.Save();
        PlayerPrefs.SetInt("Limping", Limping.isOn ? 1 : 0);
        PlayerPrefs.Save();
        PlayerPrefs.SetInt("GlitchesAndShit", Glitches.isOn ? 1 : 0);
        PlayerPrefs.Save();

        if (Slendrina.isOn)
        {
            PlayerPrefs.SetInt("SlendrinaEnemy", 1);
            PlayerPrefs.Save();
            SlendrinaMenu.SetActive(true);
        }
        else
        {
            PlayerPrefs.SetInt("SlendrinaEnemy", 0);
            PlayerPrefs.Save();
            SlendrinaMenu.SetActive(false);
        }

        if (NM.isOn)
        {
            RenderSettings.skybox = NMSky;
            BackyardBG.clip = BNM;
            PlayerPrefs.SetInt("Textures", 1);
            B1.SetActive(false);
            B2.SetActive(true);
        }
        else
        {
            RenderSettings.skybox = NormalSky;
            BackyardBG.clip = BNormal;
            PlayerPrefs.SetInt("Textures", 0);
            B1.SetActive(true);
            B2.SetActive(false);
        }
        PlayerPrefs.Save();

        if (Difficulty.value == 0f)
        {
            Difficulty.value = 0f;
            Diff_Text.text = "Difficulty - Easy";
            Box_Diff1.SetActive(true);
            Box_Diff2.SetActive(false);
            Box_Diff3.SetActive(false);
            Box_Diff4.SetActive(false);
            Box_Diff5.SetActive(false);
            Box_Diff6.SetActive(false);
            PlayerPrefs.SetInt("Diff", 0);
            PlayerPrefs.Save();
        }
        else if (Difficulty.value == 1f)
        {
            Difficulty.value = 1f;
            Diff_Text.text = "Difficulty - Normal";
            Box_Diff2.SetActive(true);
            Box_Diff1.SetActive(false);
            Box_Diff3.SetActive(false);
            Box_Diff4.SetActive(false);
            Box_Diff5.SetActive(false);
            Box_Diff6.SetActive(false);
            PlayerPrefs.SetInt("Diff", 1);
            PlayerPrefs.Save();
        }
        else if (Difficulty.value == 2f)
        {
            Difficulty.value = 2f;
            Diff_Text.text = "Difficulty - Hard";
            Box_Diff3.SetActive(true);
            Box_Diff2.SetActive(false);
            Box_Diff1.SetActive(false);
            Box_Diff4.SetActive(false);
            Box_Diff5.SetActive(false);
            Box_Diff6.SetActive(false);
            PlayerPrefs.SetInt("Diff", 2);
            PlayerPrefs.Save();
        }
        else if (Difficulty.value == 3f)
        {
            Difficulty.value = 3f;
            Diff_Text.text = "Difficulty - Extreme";
            Box_Diff4.SetActive(true);
            Box_Diff2.SetActive(false);
            Box_Diff3.SetActive(false);
            Box_Diff1.SetActive(false);
            Box_Diff5.SetActive(false);
            Box_Diff6.SetActive(false);
            PlayerPrefs.SetInt("Diff", 3);
            PlayerPrefs.Save();
            PlayerPrefs.SetInt("Granny", 1);
            PlayerPrefs.Save();
        }
        else if (Difficulty.value == 4f)
        {
            Difficulty.value = 4f;
            Diff_Text.text = "Difficulty - Impossible";
            Box_Diff5.SetActive(true);
            Box_Diff2.SetActive(false);
            Box_Diff3.SetActive(false);
            Box_Diff4.SetActive(false);
            Box_Diff1.SetActive(false);
            Box_Diff6.SetActive(false);
            PlayerPrefs.SetInt("Diff", 4);
            PlayerPrefs.Save();
            PlayerPrefs.SetInt("Granny", 1);
            PlayerPrefs.Save();
        }
        else if (Difficulty.value == 5f)
        {
            Difficulty.value = 5f;
            Diff_Text.text = "Difficulty - Hollow";
            Box_Diff5.SetActive(false);
            Box_Diff2.SetActive(false);
            Box_Diff3.SetActive(false);
            Box_Diff4.SetActive(false);
            Box_Diff1.SetActive(false);
            Box_Diff6.SetActive(true);
            PlayerPrefs.SetInt("Diff", 5);
            PlayerPrefs.Save();
            PlayerPrefs.SetInt("Granny", 1);
            PlayerPrefs.Save();
        }

        if (Difficulty.value == 3f || Difficulty.value == 4f || Difficulty.value == 5f)
        {
            Granny.interactable = false;
            Granny.isOn = true;
            ExtraLocks.interactable = false;
            ExtraLocks.isOn = true;
            ExtremeLock.SetActive(true);
            Dark.interactable = false;
            Dark.isOn = true;
            PlayerPrefs.SetInt("Granny", 1);
            PlayerPrefs.Save();
            RenderSettings.fog = true;
            GrannyP.SetActive(true);
        }
        else
        {
            Granny.interactable = true;
            ExtraLocks.interactable = true;
            Dark.interactable = true;

            if (Granny.isOn)
            {
                GrannyP.SetActive(true);
                PlayerPrefs.SetInt("Granny", 1);
            }
            else
            {
                GrannyP.SetActive(false);
                PlayerPrefs.SetInt("Granny", 0);
            }
            PlayerPrefs.Save();

            if (Dark.isOn)
            {
                RenderSettings.fog = true;
                PlayerPrefs.SetInt("Dark", 1);
            }
            else
            {
                RenderSettings.fog = false;
                PlayerPrefs.SetInt("Dark", 0);
            }
            PlayerPrefs.Save();

            if (ExtraLocks.isOn)
            {
                ExtremeLock.SetActive(true);
                PlayerPrefs.SetInt("EL", 1);
            }
            else
            {
                ExtremeLock.SetActive(false);
                PlayerPrefs.SetInt("EL", 0);
            }
            PlayerPrefs.Save();
        }

        if (CustomChase.value == 0f)
        {
            PlayerPrefs.SetInt("Chase", 0);
            PlayerPrefs.Save();
            Ghase_Text.text = "Chase Music (default)";
        }
        else if (CustomChase.value == 1f)
        {
            PlayerPrefs.SetInt("Chase", 1);
            PlayerPrefs.Save();
            Ghase_Text.text = "Chase Music (1.7.9.3)";
        }
        else if (CustomChase.value == 2f)
        {
            PlayerPrefs.SetInt("Chase", 2);
            PlayerPrefs.Save();
            Ghase_Text.text = "Chase Music (Granny 2)";
        }
        else if (CustomChase.value == 3f)
        {
            PlayerPrefs.SetInt("Chase", 3);
            PlayerPrefs.Save();
            Ghase_Text.text = "Chase Music (Granny 3)";
        }

        if (GrannyWP.value == 0f)
        {
            GrannyWP_Text.text = "Granny's weapon (Bat)";
            Bats.SetActive(true);
            Crossbow.SetActive(false);
            Spray.SetActive(false);
            PlayerPrefs.SetInt("GrannyWP", 0);
            PlayerPrefs.Save();
        }
        else if (GrannyWP.value == 1f)
        {
            GrannyWP_Text.text = "Granny's weapon (Crossbow)";
            Bats.SetActive(false);
            Crossbow.SetActive(true);
            Spray.SetActive(false);
            PlayerPrefs.SetInt("GrannyWP", 1);
            PlayerPrefs.Save();
        }
        else if (GrannyWP.value == 2f)
        {
            GrannyWP_Text.text = "Granny's weapon (Pepper spray)";
            Bats.SetActive(false);
            Crossbow.SetActive(false);
            Spray.SetActive(true);
            PlayerPrefs.SetInt("GrannyWP", 2);
            PlayerPrefs.Save();
        }

        if (Quality.value == 0f)
        {
            Quality_Text.text = "Texture quality (very low)";
            PlayerPrefs.SetInt("Quality", 0);
            QualitySettings.SetQualityLevel(0);
            if (PlayerPrefs.GetInt("V") == 1)
            {
                QualitySettings.vSyncCount = 1;
            }
            PlayerPrefs.Save();
        }
        else if (Quality.value == 1f)
        {
            Quality_Text.text = "Texture quality (low)";
            PlayerPrefs.SetInt("Quality", 1);
            QualitySettings.SetQualityLevel(1);
            if (PlayerPrefs.GetInt("V") == 1)
            {
                QualitySettings.vSyncCount = 1;
            }
            PlayerPrefs.Save();
        }
        else if (Quality.value == 2f)
        {
            Quality_Text.text = "Texture quality (medium)";
            PlayerPrefs.SetInt("Quality", 2);
            QualitySettings.SetQualityLevel(2);
            if (PlayerPrefs.GetInt("V") == 1)
            {
                QualitySettings.vSyncCount = 1;
            }
            PlayerPrefs.Save();
        }
        else if (Quality.value == 3f)
        {
            Quality_Text.text = "Texture quality (high)";
            PlayerPrefs.SetInt("Quality", 3);
            QualitySettings.SetQualityLevel(3);
            if (PlayerPrefs.GetInt("V") == 1)
            {
                QualitySettings.vSyncCount = 1;
            }
            PlayerPrefs.Save();
        }

        PlayerPrefs.SetInt("PoisonTrap", Trap.isOn ? 1 : 0);
        PlayerPrefs.Save();

        if (FlashLight.isOn)
        {
            PlayerPrefs.SetInt("FlashLightIsOn", 1);
            FlashLightObject.SetActive(true);
        }
        else
        {
            PlayerPrefs.SetInt("FlashLightIsOn", 0);
            FlashLightObject.SetActive(false);
        }
        PlayerPrefs.Save();

        PlayerPrefs.SetInt("Arachno", Spider.isOn ? 1 : 0);
        PlayerPrefs.Save();
        PlayerPrefs.SetInt("OcclusionCullingOP", Occlus.isOn ? 1 : 0);
        PlayerPrefs.Save();
        PlayerPrefs.SetInt("Extras", Extras.isOn ? 1 : 0);
        PlayerPrefs.Save();

        if (Lights.isOn)
        {
            PlayerPrefs.SetInt("LightsHouse", 1);
            LightBulbs.SetActive(true);
        }
        else
        {
            PlayerPrefs.SetInt("LightsHouse", 0);
            LightBulbs.SetActive(false);
        }
        PlayerPrefs.Save();

        PlayerPrefs.SetInt("SmoothM", Smooth.isOn ? 1 : 0);
        PlayerPrefs.Save();

        if (Music.isOn)
        {
            MusicG.SetActive(true);
            PlayerPrefs.SetInt("Music", 1);
            PlayerPrefs.Save();
        }
        else
        {
            PlayerPrefs.SetInt("Music", 0);
            PlayerPrefs.Save();
            MusicG.SetActive(false);
        }

        int num;
        if (Holiday.value == 7f)
        {
            HatGranny.SetActive(true);
            HatGranpa.SetActive(true);
            HatSlendrina.SetActive(true);
            Holiday_Text.text = "H.D : Summer";
            num = 7;
        }
        else if (Holiday.value == 6f)
        {
            HatGranny.SetActive(true);
            HatGranpa.SetActive(true);
            HatSlendrina.SetActive(true);
            Holiday_Text.text = "H.D : Pride";
            num = 6;
        }
        else if (Holiday.value == 5f)
        {
            HatGranny.SetActive(true);
            HatGranpa.SetActive(true);
            HatSlendrina.SetActive(true);
            Holiday_Text.text = "H.D : Easter";
            num = 5;
        }
        else if (Holiday.value == 4f)
        {
            HatGranny.SetActive(true);
            HatGranpa.SetActive(true);
            HatSlendrina.SetActive(true);
            Holiday_Text.text = "H.D : St. Patrick";
            num = 4;
        }
        else if (Holiday.value == 3f)
        {
            HatGranny.SetActive(true);
            HatGranpa.SetActive(true);
            HatSlendrina.SetActive(true);
            Holiday_Text.text = "H.D : Valentines";
            num = 3;
        }
        else if (Holiday.value == 2f)
        {
            HatGranny.SetActive(true);
            HatGranpa.SetActive(true);
            HatSlendrina.SetActive(true);
            Holiday_Text.text = "H.D : Christmas";
            num = 2;
        }
        else if (Holiday.value == 1f)
        {
            HatGranny.SetActive(true);
            HatGranpa.SetActive(true);
            HatSlendrina.SetActive(true);
            Holiday_Text.text = "H.D : Halloween";
            num = 1;
        }
        else
        {
            HatGranny.SetActive(false);
            HatGranpa.SetActive(false);
            HatSlendrina.SetActive(false);
            Holiday_Text.text = "H.D : Off";
            num = 0;
        }
        PlayerPrefs.SetInt("Holiday", num);
        PlayerPrefs.Save();

        if (Vsync.isOn)
        {
            PlayerPrefs.SetInt("V", 1);
            QualitySettings.vSyncCount = 1;
        }
        else
        {
            PlayerPrefs.SetInt("V", 0);
            QualitySettings.vSyncCount = 0;
        }
        PlayerPrefs.Save();

        if (ChaseEffect != null && ChaseEffect.isOn)
        {
            PlayerPrefs.SetInt("EFFECT_CC", 1);
            if (CA != null) CA.enabled.value = true;
        }
        else
        {
            PlayerPrefs.SetInt("EFFECT_CC", 0);
            if (CA != null) CA.enabled.value = false;
        }
        PlayerPrefs.Save();

        if (AmbientOcclusion != null && AmbientOcclusion.isOn)
        {
            PlayerPrefs.SetInt("EFFECT_AMB", 1);
            if (AO != null) AO.enabled.value = true;
        }
        else
        {
            PlayerPrefs.SetInt("EFFECT_AMB", 0);
            if (AO != null) AO.enabled.value = false;
        }
        PlayerPrefs.Save();

        if (MotionBlur != null && MotionBlur.isOn)
        {
            PlayerPrefs.SetInt("EFFECT_MB", 1);
            if (MB != null) MB.enabled.value = true;
        }
        else
        {
            PlayerPrefs.SetInt("EFFECT_MB", 0);
            if (MB != null) MB.enabled.value = false;
        }
        PlayerPrefs.Save();

        if (Input.GetKeyDown(KeyCode.Escape) && SettingsSet && SecondP.activeSelf)
        {
            Sounds.PlayOneShot(SwitchToggle);
            SecondP.SetActive(false);
            TipMenu.SetActive(false);
            FirstP.SetActive(true);
            CamHallway.SetActive(true);
            CamBackyard.SetActive(false);
            CamBasement.SetActive(false);
            SettingsSet = false;
            ArachnoTDis.SetActive(false);
        }

        if (AbleToTest && Input.GetKey(KeyCode.G) && Input.GetKeyDown(KeyCode.J) && Input.GetKey(KeyCode.F9) && Input.GetKey(KeyCode.RightShift))
        {
            float @float = PlayerPrefs.GetFloat("Coins", 0f);
            PlayerPrefs.SetFloat("Coins", @float + 15f);
        }
    }
}