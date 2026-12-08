// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class SaunaDeath : MonoBehaviour
{
    public AI_Granny Granny;
    public AI_Grandpa Grandpa;
    public bool GrannyIn;
    public bool GrandpaIn;
    public bool GrannyPresence;
    public bool GrandpaPresence;
    public Sauna Sauna;

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "granny")
        {
            GrannyIn = false;
            Granny.IsInSauna = false;
        }

        if (other.gameObject.tag == "granpa")
        {
            GrandpaIn = false;
            Grandpa.IsInSauna = false;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "granny")
        {
            GrannyIn = true;
            Granny.IsInSauna = true;
        }

        if (other.gameObject.tag == "granpa")
        {
            GrandpaIn = true;
            Grandpa.IsInSauna = true;
        }
    }

    private void Update()
    {
        GrannyPresence = Sauna.PutHandle && Sauna.SwitchOn && GrannyIn;
        GrandpaPresence = Sauna.PutHandle && Sauna.SwitchOn && GrandpaIn;
    }
}