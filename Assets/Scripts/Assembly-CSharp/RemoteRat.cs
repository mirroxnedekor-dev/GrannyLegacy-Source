// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class RemoteRat : MonoBehaviour
{
    public Rigidbody[] RigidBodies;
    public bool TheOne;
    public Animation Doors;
    public bool HasBeenImpacted;
    public GameObject DisableNoiseRepos;

    public void Impact()
    {
        if (!HasBeenImpacted)
        {
            HasBeenImpacted = true;
            foreach (Rigidbody rb in RigidBodies)
            {
                rb.isKinematic = false;
            }

            if (TheOne)
            {
                DisableNoiseRepos.SetActive(false);
                Doors.Play("DoorsOpenSubBasement");
            }
        }
    }
}