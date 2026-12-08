// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class ExploTrapTrigger : MonoBehaviour
{
    public GameObject ExplosionObj;
    public AudioClip BeepWarning;
    public bool TriggeredBoom;
    public Transform PointExpl;

    private void OnTriggerEnter(Collider o)
    {
        if (o.gameObject.tag == "Player" && !TriggeredBoom)
        {
            TriggeredBoom = true;
            StartCoroutine(TimerExplosion());
        }
    }

    private IEnumerator TimerExplosion()
    {
        AudioSource.PlayClipAtPoint(BeepWarning, transform.position);
        yield return new WaitForSeconds(0.5f);
        AudioSource.PlayClipAtPoint(BeepWarning, transform.position);
        yield return new WaitForSeconds(0.3f);
        AudioSource.PlayClipAtPoint(BeepWarning, transform.position);
        yield return new WaitForSeconds(0.2f);
        AudioSource.PlayClipAtPoint(BeepWarning, transform.position);
        yield return new WaitForSeconds(0.1f);
        AudioSource.PlayClipAtPoint(BeepWarning, transform.position);
        yield return new WaitForSeconds(0.1f);
        AudioSource.PlayClipAtPoint(BeepWarning, transform.position);
        yield return new WaitForSeconds(0.1f);
        AudioSource.PlayClipAtPoint(BeepWarning, transform.position);
        yield return new WaitForSeconds(0.1f);
        AudioSource.PlayClipAtPoint(BeepWarning, transform.position);
        yield return new WaitForSeconds(0.1f);
        AudioSource.PlayClipAtPoint(BeepWarning, transform.position);
        yield return new WaitForSeconds(0.1f);
        AudioSource.PlayClipAtPoint(BeepWarning, transform.position);
        yield return new WaitForSeconds(0.1f);
        AudioSource.PlayClipAtPoint(BeepWarning, transform.position);
        yield return new WaitForSeconds(0.1f);
        AudioSource.PlayClipAtPoint(BeepWarning, transform.position);
        yield return new WaitForSeconds(0.1f);
        AudioSource.PlayClipAtPoint(BeepWarning, transform.position);
        yield return new WaitForSeconds(0.1f);
        AudioSource.PlayClipAtPoint(BeepWarning, transform.position);
        yield return new WaitForSeconds(0.1f);
        AudioSource.PlayClipAtPoint(BeepWarning, transform.position);
        yield return new WaitForSeconds(0.1f);
        AudioSource.PlayClipAtPoint(BeepWarning, transform.position);
        yield return new WaitForSeconds(0.1f);
        AudioSource.PlayClipAtPoint(BeepWarning, transform.position);
        yield return new WaitForSeconds(0.1f);
        Instantiate(ExplosionObj, PointExpl.position, PointExpl.rotation);
        StartCoroutine(WaiterBoom());
    }

    private IEnumerator WaiterBoom()
    {
        yield return new WaitForSeconds(45f);
        TriggeredBoom = false;
    }
}