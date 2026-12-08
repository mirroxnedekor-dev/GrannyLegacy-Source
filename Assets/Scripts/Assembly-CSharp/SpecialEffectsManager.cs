// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class SpecialEffectsManager : MonoBehaviour
{
    public GameObject Coffin1;
    public GameObject Coffin2;
    public GameObject MomEff;
    public GameObject ToiletEff;
    public GameObject[] Bats;
    public GameObject[] Brooms;
    public GameObject[] Canes;
    public GameObject[] Arrows;
    public Material[] GrannySkins;
    public Texture2D GrannyWitch;
    public Texture2D GrannyLepre;
    public Texture2D GrannySanta;
    public Texture2D GrannyBunny;
    public Texture2D GrannyLGBT;
    public Renderer RendererBat;
    public AnimationClip AttackHalloween;
    public AI_Granny AIGranny;
    public AudioSource HuntMusic;
    public AudioSource BGMusic;
    public AudioSource BackyardAtmosphere;
    public AudioClip HalloweenBY;
    public AudioClip BeachBY;
    public AudioClip FloweryBY;
    public AudioClip HalloBG;
    public AudioClip HalloChase;
    public AudioClip ChaseChristmas;
    public AudioClip ChristmasBG;
    public Elevator Elevator;
    public AudioSource GrannyFeetSource;
    public AudioSource GrandpaFeetSource;
    public TeddyHunt TeddyHunt;
    public Eyes_Grandpa GrandpaEyes;
    public Material MomMain;
    public Texture2D MomChristmas;
    public Color GrandpaKrampusEyes;
    public Material SkySnow;
    public Material SkyHalloween;
    public Material SkySummer;
    public Image TheEndT;
    public Sprite MerryChristmasText;
    public GameObject SummerWater;
    public Material BatQueer;
    public GameObject InMouthGrannyPride;
    public GameObject GrannyPride;
    public GameObject[] GrandpaPrideAcessories;
    public GameObject extraTraps;
    public bool lavaAtmosphereOn;
    public AudioClip[] grannyLinesLava;
    public AudioClip[] grandpaLinesLava;
    public EnemyController EC;
    public GameObject lavaRise;
    public Texture2D GrannyLava;
    public Texture2D MomLava;
    public AudioClip LavaChase;
    public AudioClip LavaBG;
    public AudioSource toiletFlush;
    public Renderer rendererWaterSewer;
    public Renderer rendererWaterSewer2;
    public Material gayWater;

    private void Start()
    {
        if (PlayerPrefs.GetInt("SPE") == 1)
        {
            Coffin1.SetActive(true);
            Coffin2.SetActive(true);
            MomEff.SetActive(true);
            ToiletEff.SetActive(true);
        }

        StartCoroutine(TimerDestroyThis());

        if (File.Exists(Path.Combine(Application.streamingAssetsPath, "lavaMode.txt")))
        {
            lavaAtmosphereOn = true;
        }

        if (File.Exists(Path.Combine(Application.streamingAssetsPath, "enemySpawn1.txt")))
        {
            EC.spawnSelected = 0f;
            EC.speedrunAdditionSpawnOn = true;
        }

        if (File.Exists(Path.Combine(Application.streamingAssetsPath, "enemySpawn2.txt")))
        {
            EC.spawnSelected = 1f;
            EC.speedrunAdditionSpawnOn = true;
        }

        if (File.Exists(Path.Combine(Application.streamingAssetsPath, "enemySpawn3.txt")))
        {
            EC.spawnSelected = 2f;
            EC.speedrunAdditionSpawnOn = true;
        }

        if (File.Exists(Path.Combine(Application.streamingAssetsPath, "enemySpawn4.txt")))
        {
            EC.spawnSelected = 3f;
            EC.speedrunAdditionSpawnOn = true;
        }

        if (File.Exists(Path.Combine(Application.streamingAssetsPath, "extraTraps.txt")))
        {
            extraTraps.SetActive(true);
        }

        if (lavaAtmosphereOn)
        {
            lavaRise.SetActive(true);
            AIGranny.VoiceLinesEnemy = grannyLinesLava;
            GrandpaEyes.YappingClips = grandpaLinesLava;
            toiletFlush.pitch = 0.4f;
            PlayerPrefs.SetInt("LavaFrance", 1);
        }
        else
        {
            PlayerPrefs.SetInt("LavaFrance", 0);
        }
    }

    private IEnumerator TimerDestroyThis()
    {
        yield return new WaitForSeconds(9f);
        Destroy(gameObject);
    }

    private void Update()
    {
        int holiday = PlayerPrefs.GetInt("Holiday");
        if (holiday == 7)
        {
            RenderSettings.skybox = SkySummer;
            SummerWater.SetActive(true);
            if (BackyardAtmosphere.clip != BeachBY)
            {
                BackyardAtmosphere.clip = BeachBY;
                BackyardAtmosphere.Play();
            }
        }
        else if (holiday == 6)
        {
            foreach (GameObject bat in Bats)
            {
                Material[] materials = bat.GetComponent<Renderer>().materials;
                for (int i = 0; i < materials.Length; i++)
                {
                    if (materials[i].name.Contains("ASHSEN_3"))
                    {
                        materials[i] = BatQueer;
                    }
                }

                bat.GetComponent<Renderer>().sharedMaterials = materials;
            }

            GrannyPride.SetActive(true);
            InMouthGrannyPride.SetActive(true);
            foreach (GameObject acc in GrandpaPrideAcessories)
            {
                acc.SetActive(true);
            }

            GrandpaEyes.OriginalGrandpaPitch = 1.35f;
            if (PlayerPrefs.GetInt("Textures") == 0 && !lavaAtmosphereOn)
            {
                foreach (Material mat in GrannySkins)
                {
                    mat.mainTexture = GrannyLGBT;
                }
            }

            rendererWaterSewer.sharedMaterial = gayWater;
            rendererWaterSewer2.sharedMaterial = gayWater;
        }
        else if (holiday == 5)
        {
            if (PlayerPrefs.GetInt("Textures") == 0 && !lavaAtmosphereOn)
            {
                foreach (Material mat in GrannySkins)
                {
                    mat.mainTexture = GrannyBunny;
                }
            }
        }
        else if (holiday == 4)
        {
            if (PlayerPrefs.GetInt("Textures") == 0 && !lavaAtmosphereOn)
            {
                foreach (Material mat in GrannySkins)
                {
                    mat.mainTexture = GrannyLepre;
                }
            }
        }
        else if (holiday == 3)
        {
            foreach (GameObject bat in Bats)
            {
                bat.SetActive(false);
            }

            foreach (GameObject arrow in Arrows)
            {
                arrow.SetActive(true);
            }

            foreach (GameObject cane in Canes)
            {
                cane.SetActive(false);
            }

            foreach (GameObject broom in Brooms)
            {
                broom.SetActive(false);
            }

            RendererBat.enabled = false;
        }
        else if (holiday == 2)
        {
            foreach (GameObject bat in Bats)
            {
                bat.SetActive(false);
            }

            foreach (GameObject arrow in Arrows)
            {
                arrow.SetActive(false);
            }

            foreach (GameObject cane in Canes)
            {
                cane.SetActive(true);
            }

            foreach (GameObject broom in Brooms)
            {
                broom.SetActive(false);
            }

            RendererBat.enabled = false;

            if (PlayerPrefs.GetInt("Textures") == 0 && !lavaAtmosphereOn)
            {
                foreach (Material mat in GrannySkins)
                {
                    mat.mainTexture = GrannySanta;
                }
            }

            if (PlayerPrefs.GetInt("Textures") == 0 && !lavaAtmosphereOn)
            {
                if (BGMusic.clip != ChristmasBG)
                {
                    BGMusic.clip = ChristmasBG;
                    BGMusic.Play();
                }

                HuntMusic.clip = ChaseChristmas;
                HuntMusic.pitch = 1.1f;
                BGMusic.pitch = 1f;
                MomMain.mainTexture = MomChristmas;
            }

            TeddyHunt.GrandpaEyesNormal = GrandpaKrampusEyes;
            TeddyHunt.GrandpaEyeM.material.color = GrandpaKrampusEyes;
            TeddyHunt.GrandpaEyesSetDark = GrandpaKrampusEyes;
            GrandpaEyes.OriginalGrandpaPitch = 0.9f;
            GrandpaFeetSource.pitch = 0.7f;
            TheEndT.sprite = MerryChristmasText;
        }
        else if (holiday == 1)
        {
            if (PlayerPrefs.GetInt("Textures") == 0 && !lavaAtmosphereOn)
            {
                foreach (Material mat in GrannySkins)
                {
                    mat.mainTexture = GrannyWitch;
                }

                if (BGMusic.clip != HalloBG)
                {
                    BGMusic.clip = HalloBG;
                    BGMusic.Play();
                }

                GrannyFeetSource.pitch = 1.3f;
                GrandpaEyes.OriginalGrandpaPitch = 0.8f;
                Elevator.HalloweenThemed = true;
                Elevator.HissSound.pitch = 1.25f;
                HuntMusic.clip = HalloChase;
                HuntMusic.pitch = 1.1f;
                BGMusic.pitch = 1.2f;
                if (BackyardAtmosphere.clip != HalloweenBY)
                {
                    BackyardAtmosphere.clip = HalloweenBY;
                    BackyardAtmosphere.Play();
                }
            }

            AIGranny.JumpscarePlayer = AttackHalloween;

            foreach (GameObject bat in Bats)
            {
                bat.SetActive(false);
            }

            foreach (GameObject arrow in Arrows)
            {
                arrow.SetActive(false);
            }

            foreach (GameObject cane in Canes)
            {
                cane.SetActive(false);
            }

            foreach (GameObject broom in Brooms)
            {
                broom.SetActive(true);
            }

            RendererBat.enabled = false;
            RenderSettings.skybox = SkyHalloween;
        }

        if (PlayerPrefs.GetInt("Diff") == 3
            || PlayerPrefs.GetInt("Diff") == 4
            || PlayerPrefs.GetInt("Diff") == 5
            || PlayerPrefs.GetInt("Dark") == 1
            || PlayerPrefs.GetInt("FlashLightIsOn") == 1)
        {
            RenderSettings.skybox = null;
        }

        if (lavaAtmosphereOn)
        {
            foreach (Material mat in GrannySkins)
            {
                mat.mainTexture = GrannyLava;
            }

            MomMain.mainTexture = MomLava;
            if (BGMusic.clip != LavaBG)
            {
                BGMusic.clip = LavaBG;
                BGMusic.Play();
            }

            Elevator.HalloweenThemed = true;
            Elevator.HissSound.pitch = 1.25f;
            HuntMusic.clip = LavaChase;
            HuntMusic.pitch = 1.1f;
        }
    }
}