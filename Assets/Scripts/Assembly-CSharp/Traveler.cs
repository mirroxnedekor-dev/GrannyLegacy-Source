// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Traveler : MonoBehaviour
{
    public ForestCutscene FC;
    public GameObject Scream;
    public Animation GrannyBat;
    public Animation GrandpaAnim;
    public GameObject BloodScreen;
    public Image Black;
    public Renderer Slendrina;
    public Renderer SlendrinaHair;
    public float Alpha_Slendrina;
    public float Alpha_Hair;
    public bool SlendrinaFade;

    public void BloodScreenHappens()
    {
        BloodScreen.SetActive(true);
    }

    public void FadeAway()
    {
        Black.CrossFadeAlpha(1f, 0.5f, false);
    }

    public void GrannyActivates()
    {
        GrannyBat.gameObject.transform.parent.gameObject.SetActive(true);
    }

    public void GrannyAttacks()
    {
        Scream.SetActive(true);
        GrannyBat.CrossFade("Granny_Attack");
    }

    public void SceneMoveOut()
    {
        SceneManager.LoadScene("Menu");
    }

    public void SlendrinaExpose()
    {
        GrandpaAnim.Play("GrandpaEntersHouse");
        SlendrinaFade = true;
    }

    private void Start()
    {
        Cursor.visible = false;
        StartCoroutine(TimerBlackFade());
    }

    private IEnumerator TimerBlackFade()
    {
        yield return new WaitForSeconds(1f);
        Black.CrossFadeAlpha(0f, 2.5f, false);
    }

    private void Update()
    {
        Slendrina.material.color = new Color(0.6226415f, 0.6226415f, 0.6226415f, Alpha_Slendrina);
        SlendrinaHair.material.color = new Color(0f, 0f, 0f, Alpha_Hair);

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene("Menu");
        }

        if (SlendrinaFade)
        {
            Alpha_Slendrina += Time.deltaTime * 1.2f;
            if (Alpha_Hair < 0.4f)
            {
                Alpha_Hair += Time.deltaTime * 0.4f;
            }
        }
    }
}