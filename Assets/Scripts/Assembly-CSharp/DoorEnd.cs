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

public class DoorEnd : MonoBehaviour
{
    public Image Black;
    public GameObject Granny;
    public GameObject Grandpa;
    public GameObject Slendrina;
    public Animation GrannyAnim;
    public Animation GrandpaAnim;
    public GameObject TeddyGrandpa;
    public GameObject TeddyHeld;
    public GameObject Shotgun;
    public GameObject Cane;
    public GameObject Bats;
    public GameObject Crossbow;
    public GameObject Spray;
    public GameObject NM;
    public GameObject Cam1;
    public GameObject Cam2;
    public Animation Move;
    public Material MSlendrina;
    public Material MHair;
    public Transform GrannyHomeSpawn;
    public Transform GrannyHomeCameBackSpawn;
    public Transform GrannyHomeGoodEndingSpawn;
    public Transform GrandpaSpawnEnding;
    public Transform TeddyGroundSpawn;
    public Renderer[] EyesTransition;
    public PostProcessProfile P;
    public ChromaticAberration CA;
    public DepthOfField DOF;
    public Grain G;
    public Vignette V;
    public Color KrampusEyesGrandpa;
    public Renderer GrandpaEyes;
    public GameObject HatGrandpa;
    public Renderer GrandpaHorns;

    private void Start()
    {
        P.TryGetSettings(out CA);
        P.TryGetSettings(out DOF);
        P.TryGetSettings(out V);
        P.TryGetSettings(out G);

        CA.intensity.value = 0f;
        DOF.focalLength.value = 1f;
        V.intensity.value = 0f;
        G.intensity.value = 0f;

        MHair.color = new Color(0f, 0f, 0f, 0.3882353f);
        MSlendrina.color = new Color(0.6226415f, 0.6226415f, 0.6226415f, 1f);

        for (int i = 0; i < EyesTransition.Length; i++)
        {
            EyesTransition[i].material.shader = Shader.Find("Particles/Standard Unlit");
            EyesTransition[i].material.color = new Color(1f, 1f, 1f, 1f);
        }

        Black.CrossFadeAlpha(0f, 1f, false);

        Grandpa.transform.position = GrandpaSpawnEnding.position;
        Grandpa.transform.rotation = GrandpaSpawnEnding.rotation;

        if (PlayerPrefs.GetInt("Grandpa") == 1)
        {
            Cane.SetActive(true);
            Grandpa.SetActive(true);
        }
        else if (PlayerPrefs.GetInt("Grandpa") == 2)
        {
            Shotgun.SetActive(true);
            Grandpa.SetActive(true);
        }

        if (PlayerPrefs.GetInt("Granny") != 1)
        {
            if (PlayerPrefs.GetInt("Teddied") == 1)
            {
                TeddyHeld.SetActive(true);
                TeddyHeld.transform.position = TeddyGroundSpawn.position;
                TeddyHeld.transform.rotation = TeddyGroundSpawn.rotation;
                Slendrina.SetActive(true);

                if (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2)
                {
                    TeddyHeld.SetActive(false);
                    Shotgun.SetActive(false);
                    Cane.SetActive(false);
                    TeddyGrandpa.SetActive(true);
                    GrandpaAnim.Play("dancing");
                }
            }

            Granny.SetActive(true);
            GrannyAnim.Play("Granny_Suspicious");
            Granny.transform.position = GrannyHomeCameBackSpawn.position;
            Granny.transform.rotation = GrannyHomeCameBackSpawn.rotation;
        }
        else if (PlayerPrefs.GetInt("Teddied") != 1)
        {
            Granny.SetActive(true);
            GrannyAnim.Play("Granny_Suspicious");
            Granny.transform.position = GrannyHomeSpawn.position;
            Granny.transform.rotation = GrannyHomeSpawn.rotation;
        }
        else
        {
            Granny.SetActive(true);
            Granny.transform.position = GrannyHomeGoodEndingSpawn.position;
            Granny.transform.rotation = GrannyHomeGoodEndingSpawn.rotation;
            TeddyHeld.SetActive(true);
            Cam2.SetActive(true);
            Cam1.SetActive(false);
            Shotgun.SetActive(false);
            Cane.SetActive(false);
            Slendrina.SetActive(true);

            if (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2)
            {
                GrandpaAnim.Play("dancing");
                TeddyHeld.SetActive(false);
                TeddyGrandpa.SetActive(true);
                GrannyAnim.Play("GrannyGoodEnding_NoTeddy");
                Shotgun.SetActive(false);
                Cane.SetActive(false);
            }
            else
            {
                GrannyAnim.Play("GrannyGoodEnding_Teddy");
            }
        }

        StartCoroutine(TimerCam1());

        if (PlayerPrefs.GetInt("GrannyWP") != 0)
        {
            if (PlayerPrefs.GetInt("GrannyWP") == 1)
            {
                Bats.SetActive(false);
                Crossbow.SetActive(true);
            }
            else if (PlayerPrefs.GetInt("GrannyWP") == 2)
            {
                Bats.SetActive(false);
                Spray.SetActive(true);
            }
        }
    }

    private IEnumerator TimerCam1()
    {
        yield return new WaitForSeconds(10f);

        if (PlayerPrefs.GetInt("Teddied") == 0 && PlayerPrefs.GetInt("Granny") == 1)
        {
            Move.Play("GrannyMoveCamera");
            GrannyAnim.Play("idle_3");
        }

        yield return new WaitForSeconds(2f);
        Black.CrossFadeAlpha(1f, 0.4f, false);
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene("Menu");
    }

    private void Update()
    {
        if (HatGrandpa.activeSelf && GrandpaHorns.enabled)
        {
            GrandpaEyes.material.color = KrampusEyesGrandpa;
        }
    }
}