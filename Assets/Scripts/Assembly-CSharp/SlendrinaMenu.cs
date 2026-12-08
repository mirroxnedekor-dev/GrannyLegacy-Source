// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class SlendrinaMenu : MonoBehaviour
{
    public Transform[] TeleportPositions;
    public float TimerTeleport;
    public float TimerMaxTeleport = 5f;

    private void Update()
    {
        TimerTeleport += Time.deltaTime;
        if (TimerTeleport >= TimerMaxTeleport)
        {
            int index = Random.Range(0, TeleportPositions.Length);
            transform.position = TeleportPositions[index].position;
            transform.rotation = TeleportPositions[index].rotation;
            TimerTeleport = 0f;
            TimerMaxTeleport = Random.Range(4f, 8.5f);
        }
    }
}