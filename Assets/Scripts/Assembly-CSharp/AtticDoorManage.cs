// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class AtticDoorManage : MonoBehaviour
{
    public Animation Door;
    public AudioClip Locked;
    public AudioClip UnlockedOpen;
    public AudioClip CloseDoor;
    public bool LockedD;

    private IEnumerator DoorOpenLockProcess()
    {
        yield return new WaitForSeconds(3.0f);
        Door.Play("InnerdoorClose_1");
        GetComponent<AudioSource>().PlayOneShot(CloseDoor);
        yield return new WaitForSeconds(Door["InnerdoorClose_1"].length);
        name = "InnerdoorVind";
    }

    public void LockedAttempt()
    {
        Door.Play("InnerdoorLocked_1");
        GetComponent<AudioSource>().PlayOneShot(Locked);
    }

    public void OpenDoor()
    {
        Door.Play("InnerdoorOpen_1");
        name = "YastkIsChased";
        GetComponent<AudioSource>().PlayOneShot(UnlockedOpen);
        StartCoroutine(DoorOpenLockProcess());
    }
}