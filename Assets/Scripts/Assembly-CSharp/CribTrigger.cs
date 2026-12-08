// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CribTrigger : MonoBehaviour
{
    public Material TeddyM;
    public Material SlendrinaBodyM;
    public Material SlendrinaHairM;
    public Color StartSlendrinaBody;
    public Color StartSlendrinaHair;
    public Color StartTeddy;
    public GameObject Slendrina;
    public GameObject GlowEffect;
    public bool TeddyFade;
    public float SpeedFadeSlendrina = 0.5f;
    public float SpeedFadeSlendrinaH = 0.2f;
    public bool SlendrinaFades;
    public ParticleSystem SlendrinaEvaporate;
    public ParticleSystem Smoke;
    public GameObject TeddyObj;
    public GameObject Granny;
    public GameObject Grandpa;
    public Transform Pos1;
    public Transform Pos2;
    public Transform PlayerP;
    public Image WhiteScreen;
    public float AlphaWhite;
    public bool FadeWhiteScreenIn;
    public Animation SlendrinaAnim;
    public GameObject ScreamAudio;
    public GameObject EnemyHouse;
    public GameObject ItemDropPoint;
    public Animation ShakeAnim;
    public Renderer[] RS;
    public bool FadeTheHats;
    public float FadeHatSpeed = 2f;
    private Material[] mats;
    private float alpha;
    public bool HatAvailable;

    public void ApplyAlpha()
    {
        for (int i = 0; i < mats.Length; i++)
        {
            if (mats[i] != null)
            {
                Color c = mats[i].color;
                c.a = alpha;
                mats[i].color = c;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "Teddy")
        {
            Destroy(other.gameObject.GetComponent<ItemSeedData>());
            GlowEffect.SetActive(true);

            if (Granny.activeSelf)
            {
                Granny.GetComponent<AI_Granny>().Agent.enabled = false;
                Granny.transform.position = Pos1.position;
                Granny.GetComponent<AI_Granny>().Agent.enabled = true;
                if (Granny.GetComponent<AI_Granny>().IsChasing)
                {
                    Granny.GetComponent<AI_Granny>().EnemyVision.TimerStopVision = 100f;
                }
            }

            if (Grandpa.activeSelf)
            {
                Grandpa.GetComponent<AI_Grandpa>().Agent.enabled = false;
                Grandpa.transform.position = Pos2.position;
                Grandpa.GetComponent<AI_Grandpa>().Agent.enabled = true;
                if (Grandpa.GetComponent<AI_Grandpa>().IsChasing)
                {
                    Grandpa.GetComponent<AI_Grandpa>().EnemyVision.TimerStopVision = 100f;
                }
            }

            TeddyM.shader = Shader.Find("Legacy Shaders/Transparent/Diffuse");
            TeddyFade = true;
            StartCoroutine(SlendrinaTimer());
            TeddyObj = other.gameObject;

            if (TeddyObj.GetComponent<Outline>() != null)
            {
                Destroy(TeddyObj.GetComponent<Outline>());
            }

            if (PlayerPrefs.GetInt("SlendrinaEnemy") == 1)
            {
                EnemyHouse.SetActive(false);
                if (ShakeAnim.IsPlaying("LookAtSlendrina"))
                {
                    ShakeAnim.Play("IdleShake");
                }
                StartCoroutine(SlendrinaBegoneEnemy());
            }

            if (PlayerPrefs.GetInt("FlashLightIsOn") == 1)
            {
                other.gameObject.GetComponent<FlashlightLogic>().enabled = false;
                other.gameObject.GetComponent<Renderer>().sharedMaterial = TeddyM;
            }
        }
    }

    public void SetMaterialToFadeMode(Material m)
    {
        m.SetFloat("_Mode", 2f);
        m.SetInt("_SrcBlend", 5);
        m.SetInt("_DstBlend", 10);
        m.SetInt("_ZWrite", 0);
        m.DisableKeyword("_ALPHATEST_ON");
        m.EnableKeyword("_ALPHABLEND_ON");
        m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        m.renderQueue = 3000;
    }

    private IEnumerator SlendrinaBegoneEnemy()
    {
        yield return new WaitForSeconds(7f);
        yield return new WaitForSeconds(1.5f);
        SlendrinaFades = false;
        FadeTheHats = false;

        yield return new WaitForSeconds(1f);
        Slendrina.GetComponent<Collider>().enabled = false;
    }

    private IEnumerator SlendrinaTimer()
    {
        yield return new WaitForSeconds(2f);
        Destroy(TeddyObj);
        Slendrina.SetActive(true);
        SlendrinaFades = true;
        HatAvailable = true;
        FadeTheHats = true;
        PlayerPrefs.SetInt("SlendrinaUnlock", 1);

        yield return new WaitForSeconds(10f);
        Smoke.Stop();
        SlendrinaFades = false;
        FadeTheHats = false;

        yield return new WaitForSeconds(2f);
        Slendrina.GetComponent<Collider>().enabled = false;
        if (PlayerPrefs.GetInt("SlendrinaEnemy") == 1 && PlayerPrefs.GetInt("FlashL") == 1)
        {
            ItemDropPoint.SetActive(true);
        }

        yield return new WaitForSeconds(4f);
        Slendrina.SetActive(false);
        PlayerPrefs.SetInt("Teddied", 1);
    }

    private void Start()
    {
        PlayerPrefs.SetInt("Teddied", 0);
        TeddyM.shader = Shader.Find("Particles/Standard Unlit");
        TeddyM.color = new Color(0.5943396f, 0.5943396f, 0.5943396f, 1f);
        StartTeddy = TeddyM.color;
        mats = new Material[RS.Length];

        for (int i = 0; i < RS.Length; i++)
        {
            if (RS[i] != null)
            {
                mats[i] = RS[i].material;
                SetMaterialToFadeMode(mats[i]);
            }
        }
    }

    private void Update()
    {
        TeddyM.color = StartTeddy;
        SlendrinaBodyM.color = StartSlendrinaBody;
        SlendrinaHairM.color = StartSlendrinaHair;

        if (SlendrinaFades)
        {
            StartSlendrinaBody.a += Time.deltaTime * SpeedFadeSlendrina;
            if (StartSlendrinaHair.a < 0.3882353f)
            {
                StartSlendrinaHair.a += Time.deltaTime * SpeedFadeSlendrinaH;
            }
        }
        else
        {
            StartSlendrinaBody.a -= Time.deltaTime * SpeedFadeSlendrina;
            StartSlendrinaHair.a -= Time.deltaTime * SpeedFadeSlendrinaH;
        }

        if (TeddyFade)
        {
            StartTeddy.a -= Time.deltaTime * 0.5f;
        }

        StartTeddy.a = Mathf.Clamp01(StartTeddy.a);
        StartSlendrinaBody.a = Mathf.Clamp01(StartSlendrinaBody.a);
        StartSlendrinaHair.a = Mathf.Clamp01(StartSlendrinaHair.a);

        if (Slendrina.activeSelf)
        {
            Slendrina.transform.LookAt(new Vector3(PlayerP.position.x, Slendrina.transform.position.y, PlayerP.position.z));
        }

        WhiteScreen.color = new Color(1f, 1f, 1f, AlphaWhite);

        if (FadeWhiteScreenIn)
        {
            if (AlphaWhite <= 1.1f)
            {
                AlphaWhite += Time.deltaTime * 1.5f;
            }
        }
        else if (AlphaWhite > 0f)
        {
            AlphaWhite -= Time.deltaTime * 0.2f;
        }

        if (!HatAvailable)
        {
            return;
        }

        float target = FadeTheHats ? 1f : 0f;
        alpha = Mathf.MoveTowards(alpha, target, Time.deltaTime * FadeHatSpeed);

        for (int i = 0; i < mats.Length; i++)
        {
            if (mats[i] != null)
            {
                Color c = mats[i].color;
                c.a = alpha;
                mats[i].color = c;
            }
        }
    }
}