// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class TrapTrigger : MonoBehaviour
{
    public GameObject Trap;
    public GameObject TrapNM;
    public Transform SP1;
    public Transform SP2;
    public Transform SP3;
    public Transform SP4;
    public Transform SP5;
    public bool Enabled = true;

    private void OnTriggerEnter(Collider o)
    {
        if (o.gameObject.tag == "Player" && Enabled)
        {
            if (PlayerPrefs.GetInt("Textures") == 1)
            {
                Instantiate(TrapNM, SP1.position, SP1.rotation);
                Instantiate(TrapNM, SP2.position, SP2.rotation);
                Instantiate(TrapNM, SP3.position, SP3.rotation);
                Instantiate(TrapNM, SP4.position, SP4.rotation);
                Instantiate(TrapNM, SP5.position, SP5.rotation);
            }
            else
            {
                Instantiate(Trap, SP1.position, SP1.rotation);
                Instantiate(Trap, SP2.position, SP2.rotation);
                Instantiate(Trap, SP3.position, SP3.rotation);
                Instantiate(Trap, SP4.position, SP4.rotation);
                Instantiate(Trap, SP5.position, SP5.rotation);
            }

            Enabled = false;
            StartCoroutine(TimerEnable());
        }
    }

    private IEnumerator TimerEnable()
    {
        yield return new WaitForSeconds(100f);
        Enabled = true;
    }
}