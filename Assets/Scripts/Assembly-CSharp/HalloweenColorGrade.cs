// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class HalloweenColorGrade : MonoBehaviour
{
    public PostProcessProfile Profile;
    public ColorGrading CG;
    public PostProcessProfile Profile2;
    public ColorGrading CG2;
    public PostProcessProfile Profile3;
    public ColorGrading CG3;
    public float PostExposureEV_Normal;
    public float HueShift_Normal;
    public float Saturation_Normal;
    public float Contrast_Normal;
    public Color colorNormal;
    public float PostExposureEV_HA;
    public float HueShift_HA;
    public float Saturation_HA;
    public float Contrast_HA;
    public Color colorHA;
    public float PostExposureEV_CH;
    public float HueShift_CH;
    public float Saturation_CH;
    public float Contrast_CH;
    public Texture2D SlendrinaHalloween;
    public Texture2D SlendrinaNormal;
    public Texture_Changing TSlendrina;
    public Material SlendrinaM;
    public Texture2D NM;
    public GameObject MusicNormal;
    public GameObject MusicHalloween;
    public GameObject MusicChristmas;
    public Material TeddyM;
    public Material TeddyM2;
    public Texture2D TeddyNormal;
    public Texture2D TeddyHalloween;
    public Texture2D TeddyNM;
    public GameObject Teddy_Elf;
    public GameObject Teddy_Summer;
    public GameObject Teddy_Lepre;
    public GameObject Teddy_Valentine;
    public GameObject Teddy_Ears;
    public Renderer CandyCane;
    public GameObject LilSanta;
    public Texture_Changing TCWalls;
    public Texture2D NormalWalls;
    public Texture2D JollyWalls;
    public GameObject JollyDecoUI;
    public Texture2D BatNormal;
    public Texture2D BatNM;
    public Texture2D BatGay;
    public Renderer BatBloody;
    public GameObject[] grandpaPrideAccessories;

    private void Start()
    {
        Profile.TryGetSettings(out CG);
        Profile2.TryGetSettings(out CG2);
        Profile3.TryGetSettings(out CG3);
    }

    private void Update()
    {
        if (PlayerPrefs.GetInt("Holiday") == 7)
        {
            CG.postExposure.value = PostExposureEV_Normal;
            CG.hueShift.value = HueShift_Normal;
            CG.saturation.value = Saturation_Normal;
            CG.contrast.value = Contrast_Normal;
            CG2.postExposure.value = PostExposureEV_Normal;
            CG2.hueShift.value = HueShift_Normal;
            CG2.saturation.value = Saturation_Normal;
            CG2.contrast.value = Contrast_Normal;
            CG3.postExposure.value = PostExposureEV_Normal;
            CG3.hueShift.value = HueShift_Normal;
            CG3.saturation.value = Saturation_Normal;
            CG3.contrast.value = Contrast_Normal;
            CG.colorFilter.value = colorNormal;
            CG2.colorFilter.value = colorNormal;
            CG3.colorFilter.value = colorNormal;

            if (PlayerPrefs.GetInt("Textures") == 1)
            {
                TSlendrina.Default = NM;
                TSlendrina.Material.mainTexture = NM;
                SlendrinaM.mainTexture = NM;
                TeddyM.mainTexture = TeddyNM;
                TeddyM2.mainTexture = TeddyNM;
                BatBloody.materials[1].mainTexture = BatNM;
            }
            else
            {
                TSlendrina.Default = SlendrinaNormal;
                TSlendrina.Material.mainTexture = SlendrinaNormal;
                SlendrinaM.mainTexture = SlendrinaNormal;
                TeddyM.mainTexture = TeddyNormal;
                TeddyM2.mainTexture = TeddyNormal;
                BatBloody.materials[1].mainTexture = BatNormal;
            }

            MusicChristmas.SetActive(false);
            MusicNormal.SetActive(true);
            MusicHalloween.SetActive(false);
            Teddy_Ears.SetActive(false);
            Teddy_Lepre.SetActive(false);
            Teddy_Summer.SetActive(true);
            Teddy_Elf.SetActive(false);
            Teddy_Valentine.SetActive(false);
            LilSanta.SetActive(false);
            TCWalls.Default = NormalWalls;
            JollyDecoUI.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 6)
        {
            CG.postExposure.value = PostExposureEV_Normal;
            CG.hueShift.value = HueShift_Normal;
            CG.saturation.value = Saturation_Normal;
            CG.contrast.value = Contrast_Normal;
            CG2.postExposure.value = PostExposureEV_Normal;
            CG2.hueShift.value = HueShift_Normal;
            CG2.saturation.value = Saturation_Normal;
            CG2.contrast.value = Contrast_Normal;
            CG3.postExposure.value = PostExposureEV_Normal;
            CG3.hueShift.value = HueShift_Normal;
            CG3.saturation.value = Saturation_Normal;
            CG3.contrast.value = Contrast_Normal;
            CG.colorFilter.value = colorNormal;
            CG2.colorFilter.value = colorNormal;
            CG3.colorFilter.value = colorNormal;

            if (PlayerPrefs.GetInt("Textures") == 1)
            {
                TSlendrina.Default = NM;
                TSlendrina.Material.mainTexture = NM;
                SlendrinaM.mainTexture = NM;
                TeddyM.mainTexture = TeddyNM;
                TeddyM2.mainTexture = TeddyNM;
            }
            else
            {
                TSlendrina.Default = SlendrinaNormal;
                TSlendrina.Material.mainTexture = SlendrinaNormal;
                SlendrinaM.mainTexture = SlendrinaNormal;
                TeddyM.mainTexture = TeddyNormal;
                TeddyM2.mainTexture = TeddyNormal;
            }

            BatBloody.materials[1].mainTexture = BatGay;
            MusicChristmas.SetActive(false);
            MusicNormal.SetActive(true);
            MusicHalloween.SetActive(false);
            Teddy_Ears.SetActive(false);
            Teddy_Lepre.SetActive(false);
            Teddy_Summer.SetActive(false);
            Teddy_Elf.SetActive(false);
            Teddy_Valentine.SetActive(false);
            LilSanta.SetActive(false);
            TCWalls.Default = NormalWalls;
            JollyDecoUI.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 5)
        {
            CG.postExposure.value = PostExposureEV_Normal;
            CG.hueShift.value = HueShift_Normal;
            CG.saturation.value = Saturation_Normal;
            CG.contrast.value = Contrast_Normal;
            CG2.postExposure.value = PostExposureEV_Normal;
            CG2.hueShift.value = HueShift_Normal;
            CG2.saturation.value = Saturation_Normal;
            CG2.contrast.value = Contrast_Normal;
            CG3.postExposure.value = PostExposureEV_Normal;
            CG3.hueShift.value = HueShift_Normal;
            CG3.saturation.value = Saturation_Normal;
            CG3.contrast.value = Contrast_Normal;
            CG.colorFilter.value = colorNormal;
            CG2.colorFilter.value = colorNormal;
            CG3.colorFilter.value = colorNormal;

            if (PlayerPrefs.GetInt("Textures") == 1)
            {
                TSlendrina.Default = NM;
                TSlendrina.Material.mainTexture = NM;
                SlendrinaM.mainTexture = NM;
                TeddyM.mainTexture = TeddyNM;
                TeddyM2.mainTexture = TeddyNM;
                BatBloody.materials[1].mainTexture = BatNM;
            }
            else
            {
                TSlendrina.Default = SlendrinaNormal;
                TSlendrina.Material.mainTexture = SlendrinaNormal;
                SlendrinaM.mainTexture = SlendrinaNormal;
                TeddyM.mainTexture = TeddyNormal;
                TeddyM2.mainTexture = TeddyNormal;
                BatBloody.materials[1].mainTexture = BatNormal;
            }

            MusicChristmas.SetActive(false);
            MusicNormal.SetActive(true);
            MusicHalloween.SetActive(false);
            Teddy_Ears.SetActive(true);
            Teddy_Lepre.SetActive(false);
            Teddy_Summer.SetActive(false);
            Teddy_Elf.SetActive(false);
            Teddy_Valentine.SetActive(false);
            LilSanta.SetActive(false);
            TCWalls.Default = NormalWalls;
            JollyDecoUI.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 4)
        {
            CG.postExposure.value = PostExposureEV_Normal;
            CG.hueShift.value = HueShift_Normal;
            CG.saturation.value = Saturation_Normal;
            CG.contrast.value = Contrast_Normal;
            CG2.postExposure.value = PostExposureEV_Normal;
            CG2.hueShift.value = HueShift_Normal;
            CG2.saturation.value = Saturation_Normal;
            CG2.contrast.value = Contrast_Normal;
            CG3.postExposure.value = PostExposureEV_Normal;
            CG3.hueShift.value = HueShift_Normal;
            CG3.saturation.value = Saturation_Normal;
            CG3.contrast.value = Contrast_Normal;
            CG.colorFilter.value = colorNormal;
            CG2.colorFilter.value = colorNormal;
            CG3.colorFilter.value = colorNormal;

            if (PlayerPrefs.GetInt("Textures") == 1)
            {
                TSlendrina.Default = NM;
                TSlendrina.Material.mainTexture = NM;
                SlendrinaM.mainTexture = NM;
                TeddyM.mainTexture = TeddyNM;
                TeddyM2.mainTexture = TeddyNM;
                BatBloody.materials[1].mainTexture = BatNM;
            }
            else
            {
                TSlendrina.Default = SlendrinaNormal;
                TSlendrina.Material.mainTexture = SlendrinaNormal;
                SlendrinaM.mainTexture = SlendrinaNormal;
                TeddyM.mainTexture = TeddyNormal;
                TeddyM2.mainTexture = TeddyNormal;
                BatBloody.materials[1].mainTexture = BatNormal;
            }

            MusicChristmas.SetActive(false);
            MusicNormal.SetActive(true);
            MusicHalloween.SetActive(false);
            Teddy_Ears.SetActive(false);
            Teddy_Lepre.SetActive(true);
            Teddy_Summer.SetActive(false);
            Teddy_Elf.SetActive(false);
            Teddy_Valentine.SetActive(false);
            LilSanta.SetActive(false);
            TCWalls.Default = NormalWalls;
            JollyDecoUI.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 3)
        {
            CG.postExposure.value = PostExposureEV_Normal;
            CG.hueShift.value = HueShift_Normal;
            CG.saturation.value = Saturation_Normal;
            CG.contrast.value = Contrast_Normal;
            CG2.postExposure.value = PostExposureEV_Normal;
            CG2.hueShift.value = HueShift_Normal;
            CG2.saturation.value = Saturation_Normal;
            CG2.contrast.value = Contrast_Normal;
            CG3.postExposure.value = PostExposureEV_Normal;
            CG3.hueShift.value = HueShift_Normal;
            CG3.saturation.value = Saturation_Normal;
            CG3.contrast.value = Contrast_Normal;
            CG.colorFilter.value = colorNormal;
            CG2.colorFilter.value = colorNormal;
            CG3.colorFilter.value = colorNormal;

            if (PlayerPrefs.GetInt("Textures") == 1)
            {
                TSlendrina.Default = NM;
                TSlendrina.Material.mainTexture = NM;
                SlendrinaM.mainTexture = NM;
                TeddyM.mainTexture = TeddyNM;
                TeddyM2.mainTexture = TeddyNM;
                BatBloody.materials[1].mainTexture = BatNM;
            }
            else
            {
                TSlendrina.Default = SlendrinaNormal;
                TSlendrina.Material.mainTexture = SlendrinaNormal;
                SlendrinaM.mainTexture = SlendrinaNormal;
                TeddyM.mainTexture = TeddyNormal;
                TeddyM2.mainTexture = TeddyNormal;
                BatBloody.materials[1].mainTexture = BatNormal;
            }

            MusicChristmas.SetActive(false);
            MusicNormal.SetActive(true);
            MusicHalloween.SetActive(false);
            Teddy_Ears.SetActive(false);
            Teddy_Lepre.SetActive(false);
            Teddy_Summer.SetActive(false);
            Teddy_Elf.SetActive(false);
            Teddy_Valentine.SetActive(true);
            LilSanta.SetActive(false);
            TCWalls.Default = NormalWalls;
            JollyDecoUI.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 2)
        {
            CG.postExposure.value = PostExposureEV_CH;
            CG.hueShift.value = HueShift_CH;
            CG.saturation.value = Saturation_CH;
            CG.contrast.value = Contrast_CH;
            CG2.postExposure.value = PostExposureEV_CH;
            CG2.hueShift.value = HueShift_CH;
            CG2.saturation.value = Saturation_CH;
            CG2.contrast.value = Contrast_CH;
            CG3.postExposure.value = PostExposureEV_CH;
            CG3.hueShift.value = HueShift_CH;
            CG3.saturation.value = Saturation_CH;
            CG3.contrast.value = Contrast_CH;
            CG.colorFilter.value = colorNormal;
            CG2.colorFilter.value = colorNormal;
            CG3.colorFilter.value = colorNormal;

            if (PlayerPrefs.GetInt("Textures") == 1)
            {
                TSlendrina.Default = NM;
                TSlendrina.Material.mainTexture = NM;
                SlendrinaM.mainTexture = NM;
                TeddyM.mainTexture = TeddyNM;
                TeddyM2.mainTexture = TeddyNM;
            }
            else
            {
                TSlendrina.Default = SlendrinaNormal;
                TSlendrina.Material.mainTexture = SlendrinaNormal;
                SlendrinaM.mainTexture = SlendrinaNormal;
                TeddyM.mainTexture = TeddyNormal;
                TeddyM2.mainTexture = TeddyNormal;
            }

            MusicChristmas.SetActive(true);
            MusicNormal.SetActive(false);
            MusicHalloween.SetActive(false);
            Teddy_Ears.SetActive(false);
            Teddy_Lepre.SetActive(false);
            Teddy_Summer.SetActive(false);
            Teddy_Elf.SetActive(false);
            Teddy_Valentine.SetActive(false);
            CandyCane.material.color = new Color(0.5188679f, 0.5188679f, 0.5188679f, 1f);
            LilSanta.SetActive(true);
            TCWalls.Default = JollyWalls;
            JollyDecoUI.SetActive(true);
            Teddy_Elf.SetActive(true);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 1)
        {
            CG.postExposure.value = PostExposureEV_HA;
            CG.hueShift.value = HueShift_HA;
            CG.saturation.value = Saturation_HA;
            CG.contrast.value = Contrast_HA;
            CG2.postExposure.value = PostExposureEV_HA;
            CG2.hueShift.value = HueShift_HA;
            CG2.saturation.value = Saturation_HA;
            CG2.contrast.value = Contrast_HA;
            CG3.postExposure.value = PostExposureEV_HA;
            CG3.hueShift.value = HueShift_HA;
            CG3.saturation.value = Saturation_HA;
            CG3.contrast.value = Contrast_HA;
            CG.colorFilter.value = colorHA;
            CG2.colorFilter.value = colorHA;
            CG3.colorFilter.value = colorHA;
            TSlendrina.Default = SlendrinaHalloween;
            TSlendrina.Material.mainTexture = SlendrinaHalloween;

            if (PlayerPrefs.GetInt("Textures") == 1)
            {
                TSlendrina.Default = NM;
                TSlendrina.Material.mainTexture = NM;
                SlendrinaM.mainTexture = NM;
                TeddyM.mainTexture = TeddyNM;
                TeddyM2.mainTexture = TeddyNM;
                BatBloody.materials[1].mainTexture = BatNM;
            }
            else
            {
                TSlendrina.Default = SlendrinaHalloween;
                TSlendrina.Material.mainTexture = SlendrinaHalloween;
                SlendrinaM.mainTexture = SlendrinaHalloween;
                TeddyM.mainTexture = TeddyHalloween;
                TeddyM2.mainTexture = TeddyHalloween;
                BatBloody.materials[1].mainTexture = BatNormal;
            }

            MusicChristmas.SetActive(false);
            MusicNormal.SetActive(false);
            MusicHalloween.SetActive(true);
            Teddy_Ears.SetActive(false);
            Teddy_Lepre.SetActive(false);
            Teddy_Summer.SetActive(false);
            Teddy_Elf.SetActive(false);
            Teddy_Valentine.SetActive(false);
            LilSanta.SetActive(false);
            TCWalls.Default = NormalWalls;
            JollyDecoUI.SetActive(false);
        }
        else
        {
            if (CG != null)
            {
                CG.postExposure.value = PostExposureEV_Normal;
                CG.hueShift.value = HueShift_Normal;
                CG.saturation.value = Saturation_Normal;
                CG.contrast.value = Contrast_Normal;
                CG.colorFilter.value = colorNormal;
            }

            if (CG2 != null)
            {
                CG2.postExposure.value = PostExposureEV_Normal;
                CG2.hueShift.value = HueShift_Normal;
                CG2.saturation.value = Saturation_Normal;
                CG2.contrast.value = Contrast_Normal;
                CG2.colorFilter.value = colorNormal;
            }

            if (CG3 != null)
            {
                CG3.postExposure.value = PostExposureEV_Normal;
                CG3.hueShift.value = HueShift_Normal;
                CG3.saturation.value = Saturation_Normal;
                CG3.contrast.value = Contrast_Normal;
                CG3.colorFilter.value = colorNormal;
            }

            if (PlayerPrefs.GetInt("Textures") == 1)
            {
                TSlendrina.Default = NM;
                TSlendrina.Material.mainTexture = NM;
                SlendrinaM.mainTexture = NM;
                TeddyM.mainTexture = TeddyNM;
                TeddyM2.mainTexture = TeddyNM;
                BatBloody.materials[1].mainTexture = BatNM;
            }
            else
            {
                TSlendrina.Default = SlendrinaNormal;
                TSlendrina.Material.mainTexture = SlendrinaNormal;
                SlendrinaM.mainTexture = SlendrinaNormal;
                TeddyM.mainTexture = TeddyNormal;
                TeddyM2.mainTexture = TeddyNormal;
                BatBloody.materials[1].mainTexture = BatNormal;
            }

            MusicChristmas.SetActive(false);
            MusicNormal.SetActive(true);
            MusicHalloween.SetActive(false);
            Teddy_Ears.SetActive(false);
            Teddy_Lepre.SetActive(false);
            Teddy_Summer.SetActive(false);
            Teddy_Elf.SetActive(false);
            Teddy_Valentine.SetActive(false);
            LilSanta.SetActive(false);
            TCWalls.Default = NormalWalls;
            JollyDecoUI.SetActive(false);
        }

        if (PlayerPrefs.GetInt("Holiday") == 6)
        {
            foreach (GameObject obj in grandpaPrideAccessories)
            {
                obj.SetActive(true);
            }
        }
        else
        {
            foreach (GameObject obj in grandpaPrideAccessories)
            {
                obj.SetActive(false);
            }
        }
    }
}