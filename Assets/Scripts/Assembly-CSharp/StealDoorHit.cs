// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class StealDoorHit : MonoBehaviour
{
    public AudioClip Unlocked;
    public GameObject Target;
    public GameObject Handle;
    public bool Hit;
    public GameObject StealDoor;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "arrow")
        {
            OpenIt();
        }
    }

    public void OpenIt()
    {
        if (!Hit)
        {
            Hit = true;
            GetComponent<AudioSource>().PlayOneShot(Unlocked);
            Target.GetComponent<Animation>().Play("skjutPlatta");
            Handle.GetComponent<Animation>().Play("skjutPlattaDel1");
            StealDoor.name = "StealDoor";
            GetComponentInParent<SlidePlateFog>().SwitchBack();
        }
    }
}