// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class AnimatedStuff : MonoBehaviour
{
    public float OpeningTimer = 0.5f;
    public float ClosingTimer = 0.5f;
    public AudioSource Audio;
    public AudioClip CloseSound;
    public AudioClip OpenSound;
    public string ClosedName;
    public string OpenName;
    public Animation AnimatedObject;
    public AnimationClip OpenAnimation;
    public AnimationClip CloseAnimation;
    public bool CanBeLayer = true;
    public bool IfLockKyl;
    public bool EnabledAnim = true;

    public void AttemptClose()
    {
        if (gameObject.name == OpenName)
        {
            AnimatedObject.Play(CloseAnimation.name);
            if (CanBeLayer)
            {
                gameObject.layer = LayerMask.NameToLayer("Door");
            }
            gameObject.name = "ProcessState";
            Audio.PlayOneShot(CloseSound);
            StartCoroutine(ClosingAction());
        }
    }

    public void CloseAction()
    {
        AnimatedObject.Play(CloseAnimation.name);
        if (CanBeLayer)
        {
            gameObject.layer = LayerMask.NameToLayer("Door");
        }
        gameObject.name = "ProcessState";
        Audio.PlayOneShot(CloseSound);
        StartCoroutine(ClosingAction());
    }

    private IEnumerator ClosingAction()
    {
        yield return new WaitForSeconds(ClosingTimer);
        if (CanBeLayer)
        {
            gameObject.layer = LayerMask.NameToLayer("Non-Ground");
        }
        gameObject.name = ClosedName;
    }

    public void OpenAction()
    {
        AnimatedObject.Play(OpenAnimation.name);
        if (CanBeLayer)
        {
            gameObject.layer = LayerMask.NameToLayer("Door");
        }
        gameObject.name = "ProcessState";
        Audio.PlayOneShot(OpenSound);
        StartCoroutine(OpeningAction());
    }

    private IEnumerator OpeningAction()
    {
        yield return new WaitForSeconds(OpeningTimer);
        if (CanBeLayer && !IfLockKyl)
        {
            gameObject.layer = LayerMask.NameToLayer("Non-Ground");
        }
        gameObject.name = OpenName;
    }
}