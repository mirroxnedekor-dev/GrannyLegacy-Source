// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class SprintRemovesItself : MonoBehaviour
{
    public GameObject Sprint;
    public PrisonCaptureTrigger PCT;

    public void DropSprint()
    {
        if (Sprint.GetComponent<Rigidbody>().isKinematic)
        {
            Sprint.GetComponent<Rigidbody>().isKinematic = false;
        }

        PCT.Sprints += 1f;
    }
}