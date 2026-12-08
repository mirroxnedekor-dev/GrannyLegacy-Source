// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class GrannyPlankKill : MonoBehaviour
{
    public PlankFall P1;
    public PlankFall P2;
    public PlankFall P3;

    private void OnTriggerEnter(Collider other)
    {
        if (PlayerPrefs.GetInt("GlitchesAndShit") == 1)
        {
            if (other.gameObject.tag != "granny" && other.gameObject.tag != "granpa")
            {
                return;
            }
        }
        else
        {
            if (PlayerPrefs.GetInt("GlitchesAndShit") != 0)
            {
                return;
            }

            if (other.gameObject.tag != "granny" && other.gameObject.tag != "granpa")
            {
                return;
            }

            if (P1 != null && (P1 == null || P1.GetComponent<Rigidbody>().isKinematic)
                && P2 != null && (P2 == null || P2.GetComponent<Rigidbody>().isKinematic)
                && P3 != null && (P3 == null || P3.GetComponent<Rigidbody>().isKinematic))
            {
                return;
            }
        }

        if (P1 != null && P1.GetComponent<Rigidbody>().isKinematic)
        {
            P1.BreakPlank();
        }

        if (P2 != null && P2.GetComponent<Rigidbody>().isKinematic)
        {
            P2.BreakPlank();
        }

        if (P3 != null && P3.GetComponent<Rigidbody>().isKinematic)
        {
            P3.BreakPlank();
        }
    }
}