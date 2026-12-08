// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class R_Granny : MonoBehaviour
{
    public GameObject[] ObjectsDisable;
    public Renderer Skin;
    public Renderer F1;
    public Renderer F2;
    public Color SkinC;
    public Color FC;
    public Color SkinPoisoned;
    public float TimerFade = 0.2f;
    public float TimerGone;
    public bool Fadin;
    public Texture_Changing TC;
    public bool Poisoned;
    public GameObject BatBloodyLight;
    public GameObject GrannyStuff;
    public GameObject RepositionBatPos;
    public Transform Hand;
    public Transform PositionBatBloody;
    public bool PositionBat;
    public GameObject PS;
    public GameObject EC;
    public GameObject Crossbow;
    public GameObject PepperSpray;

    private void Start()
    {
        EC = GameObject.Find("EnemyController");
        StartCoroutine(TimerGo());

        if (PlayerPrefs.GetInt("GrannyWP") == 1)
        {
            if (EC.GetComponent<EnemyController>().Granny.GetComponent<AI_Granny>().Crossbow.activeSelf)
            {
                Crossbow.SetActive(true);
            }
        }
        else if (PlayerPrefs.GetInt("GrannyWP") == 2)
        {
            if (EC.GetComponent<EnemyController>().Granny.GetComponent<AI_Granny>().Spray.activeSelf)
            {
                PepperSpray.SetActive(true);
            }
        }
    }

    private IEnumerator TimerGo()
    {
        yield return new WaitForSeconds(TimerGone);

        TC.enabled = false;
        Fadin = true;
        Skin.material.shader = Shader.Find("Legacy Shaders/Transparent/Diffuse");
        F1.material.shader = Shader.Find("Legacy Shaders/Transparent/Diffuse");
        F2.material.shader = Shader.Find("Legacy Shaders/Transparent/Diffuse");
        Skin.material.mainTexture = null;
        F1.material.mainTexture = null;
        F2.material.mainTexture = null;

        foreach (GameObject obj in ObjectsDisable)
        {
            obj.SetActive(false);
        }

        BatBloodyLight.transform.parent = GrannyStuff.transform;
        BatBloodyLight.transform.position = RepositionBatPos.transform.position;
        BatBloodyLight.transform.rotation = RepositionBatPos.transform.rotation;

        yield return new WaitForSeconds(3f);
        Destroy(gameObject);
    }

    private void Update()
    {
        if (Fadin)
        {
            Skin.material.shader = Shader.Find("Legacy Shaders/Transparent/Diffuse");
            Skin.material.color = SkinC;
            F1.material.color = FC;
            F2.material.color = FC;
            SkinC.a -= Time.deltaTime * TimerFade;
            FC.a -= Time.deltaTime * TimerFade;
        }
        else if (Poisoned)
        {
            Skin.material.color = Color.Lerp(Skin.material.color, SkinPoisoned, Time.deltaTime * 0.8f);
        }

        SkinC.a = Mathf.Clamp01(SkinC.a);
        FC.a = Mathf.Clamp01(FC.a);

        if (BatBloodyLight == null)
        {
            BatBloodyLight = GameObject.Find("BatBloodyRagdoll");
        }
        else if (!PositionBat && PlayerPrefs.GetInt("GrannyWP") == 0)
        {
            PositionBat = true;
            BatBloodyLight.transform.parent = Hand;
            BatBloodyLight.transform.position = PositionBatBloody.position;
            BatBloodyLight.transform.rotation = PositionBatBloody.rotation;
        }

        if (GrannyStuff == null)
        {
            GrannyStuff = GameObject.Find("Granny-Stuff");
        }

        if (PS == null)
        {
            PS = GameObject.Find("PlayerManage");
        }

        if (RepositionBatPos == null)
        {
            RepositionBatPos = GameObject.Find("BatBloodyReposition");
        }

        if (PS.GetComponent<PlayerStatus>().Killed)
        {
            BatBloodyLight.transform.parent = GrannyStuff.transform;
            BatBloodyLight.transform.position = RepositionBatPos.transform.position;
            BatBloodyLight.transform.rotation = RepositionBatPos.transform.rotation;
        }
    }
}