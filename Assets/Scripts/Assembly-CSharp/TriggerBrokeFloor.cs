// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class TriggerBrokeFloor : MonoBehaviour
{
    public GameObject Fl1;
    public GameObject Fl2;
    public GameObject Fl3;
    public GameObject Fl4;
    public AudioClip Broke;
    public bool Broken;
    public GameObject CollD;

    public void BreakPlanks()
    {
        if (!Broken)
        {
            Broken = true;
            CollD.SetActive(false);
            AudioSource.PlayClipAtPoint(Broke, transform.position);
            Fl1.GetComponent<Rigidbody>().isKinematic = false;
            Fl2.GetComponent<Rigidbody>().isKinematic = false;
            Fl3.GetComponent<Rigidbody>().isKinematic = false;
            Fl4.GetComponent<Rigidbody>().isKinematic = false;
            Fl1.gameObject.layer = LayerMask.NameToLayer("Item");
            Fl2.gameObject.layer = LayerMask.NameToLayer("Item");
            Fl3.gameObject.layer = LayerMask.NameToLayer("Item");
            Fl4.gameObject.layer = LayerMask.NameToLayer("Item");
            StartCoroutine(NatureResponds());
        }
    }

    private IEnumerator NatureResponds()
    {
        yield return new WaitForSeconds(7f);
        Destroy(Fl1);
        Destroy(Fl2);
        Destroy(Fl3);
        Destroy(Fl4);
        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            BreakPlanks();
        }

        if (other.gameObject.layer == LayerMask.NameToLayer("Item") || other.gameObject.tag == "arrow")
        {
            BreakPlanks();
        }
    }
}