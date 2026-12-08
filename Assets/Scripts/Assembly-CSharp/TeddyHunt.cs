// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class TeddyHunt : MonoBehaviour
{
    public AudioSource audioSource;
    public bool fading;
    public float fadeSpeed = 0.5f;
    public bool SupposedToFade;
    public bool NeedPlay = true;
    public float TimerGone;
    public bool AlreadyHunted;
    public GameObject TeddyH;
    public bool AlwaysAngry1;
    public bool AlwaysAngry2;
    public AI_MomSpider AI_Mom;
    public Renderer GrannyEyeM;
    public Renderer GrandpaEyeM;
    public AI_Granny Granny;
    public AI_Grandpa Grandpa;
    public Color GrannyEyesNormal;
    public Color GrannyEyesAngry;
    public Color GrandpaEyesNormal;
    public Color GrandpaEyesAngry;
    public Color GrannyEyesSetDark;
    public Color GrandpaEyesSetDark;

    private void Start()
    {
        audioSource.loop = true;
        audioSource.volume = 0f;

        if (PlayerPrefs.GetInt("Diff") == 3 || PlayerPrefs.GetInt("Diff") == 4 || PlayerPrefs.GetInt("Diff") == 5)
        {
            GrannyEyesNormal = GrannyEyesSetDark;
            GrandpaEyesNormal = GrandpaEyesSetDark;
        }

        GrannyEyeM.material.color = GrannyEyesNormal;
        GrandpaEyeM.material.color = GrandpaEyesNormal;
    }

    public void StopAll()
    {
        SupposedToFade = false;
    }

    public void StopEnding()
    {
        SupposedToFade = false;
        AlreadyHunted = false;
        TimerGone = 5f;
        gameObject.SetActive(false);
    }

    private void Update()
    {
        if (SupposedToFade)
        {
            if (audioSource.volume < 0.7f)
            {
                audioSource.volume += fadeSpeed * Time.deltaTime;
            }

            if (NeedPlay && !audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }
        else
        {
            audioSource.volume -= fadeSpeed * Time.deltaTime;

            if (NeedPlay && audioSource.isPlaying && audioSource.volume == 0f)
            {
                audioSource.Stop();
            }
        }

        if (AlwaysAngry1 || AlwaysAngry2)
        {
            SupposedToFade = true;
            AlreadyHunted = true;

            if (AlwaysAngry1)
            {
                Granny.IsAngry = true;
                GrannyEyeM.material.color = GrannyEyesAngry;
            }

            if (AlwaysAngry2)
            {
                GrandpaEyeM.material.color = GrandpaEyesAngry;
                Grandpa.IsAngry = true;
            }

            TimerGone = 0f;
            return;
        }

        if (TeddyH.activeSelf)
        {
            if (TeddyH.activeSelf)
            {
                SupposedToFade = true;
                AlreadyHunted = true;
                GrannyEyeM.material.color = GrannyEyesAngry;
                GrandpaEyeM.material.color = GrandpaEyesAngry;
                Granny.IsAngry = true;
                Grandpa.IsAngry = true;

                if (AI_Mom.gameObject.activeSelf)
                {
                    AI_Mom.IsAngry = true;
                }

                TimerGone = 0f;
            }
        }
        else
        {
            if (AlreadyHunted)
            {
                TimerGone += Time.deltaTime;
            }

            if (TimerGone >= 5f)
            {
                TimerGone = 0f;

                if (AI_Mom.gameObject.activeSelf)
                {
                    AI_Mom.IsAngry = false;
                    if (!AI_Mom.Eyes.Seeing)
                    {
                        AI_Mom.StopChase();
                    }
                }

                Granny.IsAngry = false;
                if (!Granny.EnemyVision.Seeing)
                {
                    Granny.StopChase();
                }

                Grandpa.IsAngry = false;
                if (!Grandpa.EnemyVision.Seeing)
                {
                    Grandpa.StopChase();
                }

                GrannyEyeM.material.color = GrannyEyesNormal;
                GrandpaEyeM.material.color = GrandpaEyesNormal;
                SupposedToFade = false;
                AlreadyHunted = false;
            }
        }
    }
}