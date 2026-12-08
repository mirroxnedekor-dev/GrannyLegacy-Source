// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class FallZeroCheck : MonoBehaviour
{
    public float TimerBack;
    public float MaxTimerBack = 1f;
    public bool OnCloset;
    public bool InArea;
    public GameObject PlayerObj;

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            InArea = false;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            InArea = true;
        }
    }

    private void Update()
    {
        if (!PlayerObj.activeSelf)
        {
            InArea = false;
            TimerBack = 0f;
        }

        if (InArea && PlayerObj.activeSelf)
        {
            if (!PlayerObj.GetComponent<FallingHolder>().isFalling)
            {
                OnCloset = true;
            }
            return;
        }

        if (OnCloset)
        {
            TimerBack += Time.deltaTime;
            if (TimerBack > MaxTimerBack)
            {
                TimerBack = 0f;
                OnCloset = false;
            }
        }
    }
}