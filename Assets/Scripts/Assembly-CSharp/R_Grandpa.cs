// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class R_Grandpa : MonoBehaviour
{
    public GameObject[] ObjectsDisable;
    public Renderer Skin;
    public Color SkinC;
    public Color SkinPoisoned;
    public float TimerFade = 0.2f;
    public float TimerGone;
    public bool Fadin;
    public Texture_Changing TC;
    public GameObject EC;
    public GameObject Cane;
    public GameObject Shotgun;
    public bool Poisoned;

    private void Start()
    {
        EC = GameObject.Find("EnemyController");
        if (PlayerPrefs.GetInt("Grandpa") == 1)
        {
            Cane.SetActive(true);
        }
        else if (PlayerPrefs.GetInt("Grandpa") == 2)
        {
            if (EC.GetComponent<EnemyController>().ShotgunGrandpa.activeSelf)
            {
                Shotgun.SetActive(true);
            }
        }

        StartCoroutine(TimerGo());
    }

    private IEnumerator TimerGo()
    {
        yield return new WaitForSeconds(TimerGone);

        TC.enabled = false;
        Fadin = true;
        Skin.material.shader = Shader.Find("Legacy Shaders/Transparent/Diffuse");
        Skin.material.mainTexture = null;

        foreach (GameObject obj in ObjectsDisable)
        {
            obj.SetActive(false);
            if (Shotgun != null)
            {
                Destroy(Shotgun.gameObject);
            }
        }

        yield return new WaitForSeconds(3f);
        Destroy(gameObject);
    }

    private void Update()
    {
        if (Fadin)
        {
            Skin.material.shader = Shader.Find("Legacy Shaders/Transparent/Diffuse");
            Skin.material.color = SkinC;
            SkinC.a -= Time.deltaTime * TimerFade;
        }
        else if (Poisoned)
        {
            Skin.material.color = Color.Lerp(Skin.material.color, SkinPoisoned, Time.deltaTime * 0.8f);
        }

        SkinC.a = Mathf.Clamp01(SkinC.a);
    }
}