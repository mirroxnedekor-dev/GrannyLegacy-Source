// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;

public class ScreenEffects : MonoBehaviour
{
    public Image BloodScreen1;
    public Image BloodBitenScreen;
    public Image BloodScreenHit;
    public Image BloodScreenGameover;
    public Image BloodScreenDay4;
    public Image FrostScreen;
    public bool Hurt;
    public bool Frozen;
    public AudioClip Unfrozen;
    public float Blood;
    public float FreezeVolume;
    public float SpeedFadeUp = 1.5f;
    public float SpeedFadeDown = 0.5f;
    public PostProcessProfile Profile;
    public ChromaticAberration CA;
    public Vignette V;
    public DepthOfField DOF;
    public Grain G;
    public bool Blinded;
    public float SpeedBlindnessTransition = 0.05f;
    public Image BlindScreen;
    public float BlindnessValue;
    public Vector2[] VignetteBlindnessPresets;
    public float TimerBlindness;
    public float TimerMaxBlindnessRecover;
    public bool NormalSee;
    public float SpeedGo = 0.1f;
    public float SpeedAppear = 1.5f;
    public float Scare1;
    public float Scare2;
    public float Max1 = 0.8f;
    public float Max2 = 0.4f;
    public Animation Camera;
    public GameObject Player;

    public void BlindedAction()
    {
        if (!Blinded)
        {
            Blinded = true;
            if (V != null && VignetteBlindnessPresets != null && VignetteBlindnessPresets.Length > 0)
            {
                int index = Random.Range(0, VignetteBlindnessPresets.Length);
                V.center.value = VignetteBlindnessPresets[index];
            }
        }
    }

    private IEnumerator FanFinger()
    {
        yield return new WaitForSeconds(4.5f);
        Hurt = false;
    }

    public void FanHurt()
    {
        StopCoroutine(FanFinger());
        StartCoroutine(FanFinger());
        Hurt = true;
        Camera.Play("playerHurt");
    }

    public void FrozePlayer()
    {
        Frozen = true;
        Player.GetComponent<MobileFPS>().AbleToMove = false;
        StopCoroutine(TimerUnfroze());
        StartCoroutine(TimerUnfroze());
    }

    private void Start()
    {
        if (Profile != null)
        {
            Profile.TryGetSettings(out CA);
            Profile.TryGetSettings(out V);
            Profile.TryGetSettings(out DOF);
            Profile.TryGetSettings(out G);
        }

        if (V != null) V.intensity.value = 0f;
        if (G != null) G.intensity.value = 0f;
        if (DOF != null) DOF.focalLength.value = 1f;

        switch (PlayerPrefs.GetInt("Diff"))
        {
            case 0:
                TimerMaxBlindnessRecover = 15f;
                break;
            case 1:
                TimerMaxBlindnessRecover = 35f;
                break;
            case 2:
                TimerMaxBlindnessRecover = 55f;
                break;
            case 3:
                TimerMaxBlindnessRecover = 70f;
                break;
            case 4:
                TimerMaxBlindnessRecover = 95f;
                break;
            case 5:
                TimerMaxBlindnessRecover = 110f;
                break;
        }
    }

    private IEnumerator TimerUnfroze()
    {
        yield return new WaitForSeconds(7f);
        Frozen = false;
        AudioSource.PlayClipAtPoint(Unfrozen, Camera.gameObject.transform.position);
        Player.GetComponent<MobileFPS>().AbleToMove = true;
    }

    private void Update()
    {
        if (CA != null)
        {
            CA.intensity.value = Scare1;
        }

        if (NormalSee)
        {
            if (Scare1 <= Max1)
            {
                Scare1 += Time.deltaTime * SpeedAppear;
            }
        }
        else if (Scare1 >= 0f)
        {
            Scare1 -= Time.deltaTime * SpeedGo;
        }

        if (!Blinded)
        {
            if (DOF != null && DOF.focalLength.value >= 1f)
            {
                DOF.focalLength.value -= Time.deltaTime * 1.4f;
            }

            if (BlindnessValue > 0f)
            {
                BlindnessValue -= Time.deltaTime * SpeedBlindnessTransition;
            }

            if (V != null && V.intensity.value > 0f)
            {
                V.intensity.value -= Time.deltaTime * 0.35f;
            }

            if (G != null && G.intensity.value > 0f)
            {
                G.intensity.value -= Time.deltaTime * 0.35f;
            }

            if (TimerBlindness != 0f)
            {
                TimerBlindness = 0f;
            }
        }
        else
        {
            if (DOF != null && DOF.focalLength.value <= 4f)
            {
                DOF.focalLength.value += Time.deltaTime * 1.2f;
            }

            if (BlindnessValue < 0.3f)
            {
                BlindnessValue += Time.deltaTime * SpeedBlindnessTransition;
            }

            if (V != null && V.intensity.value <= 0.7f)
            {
                V.intensity.value += Time.deltaTime * 0.3f;
            }

            if (G != null && G.intensity.value <= 1.1f)
            {
                G.intensity.value += Time.deltaTime * 0.2f;
            }

            TimerBlindness += Time.deltaTime;
            if (TimerBlindness >= TimerMaxBlindnessRecover)
            {
                Blinded = false;
            }
        }

        if (BloodScreen1 != null)
        {
            BloodScreen1.color = new Color(1f, 1f, 1f, Blood);
        }

        if (FrostScreen != null)
        {
            FrostScreen.color = new Color(1f, 1f, 1f, FreezeVolume);
        }

        if (BlindScreen != null)
        {
            BlindScreen.color = new Color(BlindScreen.color.r, BlindScreen.color.g, BlindScreen.color.b, BlindnessValue);
        }

        if (Frozen)
        {
            if (FreezeVolume < 1f)
            {
                FreezeVolume += Time.deltaTime * SpeedFadeUp;
            }
        }
        else if (FreezeVolume > 0f)
        {
            FreezeVolume -= Time.deltaTime * SpeedFadeDown;
        }

        if (Hurt)
        {
            if (Blood < 1f)
            {
                Blood += Time.deltaTime * SpeedFadeUp;
            }
        }
        else if (Blood > 0f)
        {
            Blood -= Time.deltaTime * SpeedFadeDown;
        }
    }
}