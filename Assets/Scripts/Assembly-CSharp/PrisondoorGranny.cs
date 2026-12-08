// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class PrisondoorGranny : MonoBehaviour
{
    public SprintRemovesItself Sprint1;
    public SprintRemovesItself Sprint2;
    public PrisonCaptureTrigger PCT;

    public void GrannyAttempts()
    {
        PCT.PrisonDoor.GetComponent<Animation>().Stop();
        PCT.PrisonDoor.GetComponent<Animation>().Play("prisondoorLocked");
        PCT.PrisonDoor.GetComponent<AudioSource>().PlayOneShot(PCT.LockedSound);
    }

    public void GrannySmackDoor()
    {
        Sprint1.DropSprint();
        Sprint2.DropSprint();
        Sprint1.name = "No";
        Sprint2.name = "No";
    }
}