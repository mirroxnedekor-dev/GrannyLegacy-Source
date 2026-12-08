// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class Elevator : MonoBehaviour
{
    public Animation ElevatorAnim;
    public Animation ElevatorDoor;
    public AudioSource Audio;
    public AudioSource HissSound;
    public AudioClip DoorsOpen;
    public AudioClip DoorsClose;
    public bool ClosedLift;
    public bool IsUp;
    public bool CanLift;
    public bool HalloweenThemed;
    public AudioClip[] HalloweenThemesElevator;

    public void AttemptUseElevator()
    {
        if (!ElevatorDoor.isPlaying && ClosedLift)
        {
            if (IsUp)
            {
                StartCoroutine(ElevatorDown());
            }
            else
            {
                StartCoroutine(ElevatorUp());
            }
        }
    }

    public void CloseElevator()
    {
        ElevatorDoor.Play("ElevatorDoorsClose");
        Audio.PlayOneShot(DoorsClose);
        ClosedLift = true;
    }

    public void DownNow()
    {
        StartCoroutine(ElevatorDown());
    }

    private IEnumerator ElevatorDown()
    {
        ElevatorAnim.Play("HissNer");
        if (HalloweenThemed)
        {
            HissSound.clip = HalloweenThemesElevator[Random.Range(0, HalloweenThemesElevator.Length)];
        }
        HissSound.Play();
        yield return new WaitForSeconds(ElevatorAnim["HissNer"].length);
        IsUp = false;
    }

    private IEnumerator ElevatorUp()
    {
        ElevatorAnim.Play("HissUpp");
        if (HalloweenThemed)
        {
            HissSound.clip = HalloweenThemesElevator[Random.Range(0, HalloweenThemesElevator.Length)];
        }
        HissSound.Play();
        yield return new WaitForSeconds(ElevatorAnim["HissUpp"].length);
        IsUp = true;
    }

    public void OpenElevator()
    {
        ElevatorDoor.Play("ElevatorDoorsOpen");
        Audio.PlayOneShot(DoorsOpen);
        ClosedLift = false;
    }
}