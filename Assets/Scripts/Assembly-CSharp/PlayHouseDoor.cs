// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class PlayHouseDoor : MonoBehaviour
{
    public bool OpenedHouse;
    public bool AttemptOpen = true;
    public Animation DoorAnim;
    public AudioClip LekhusLocked;

    public void AttemptLock()
    {
        AttemptOpen = false;
        GetComponent<Animation>().Play("InnerdoorLocked_2");
        GetComponent<AudioSource>().PlayOneShot(LekhusLocked);
        StartCoroutine(LockedAnim());
    }

    public IEnumerator LockedAnim()
    {
        yield return new WaitForSeconds(0.5f);
        AttemptOpen = true;
    }
}