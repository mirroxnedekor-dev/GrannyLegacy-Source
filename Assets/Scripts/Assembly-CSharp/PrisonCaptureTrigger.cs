// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class PrisonCaptureTrigger : MonoBehaviour
{
    public GameObject PrisonDoor;
    public AudioClip DoorClose;
    public AudioClip LockedSound;
    public float Sprints;
    public bool Locked;
    public bool StoppedStuff;
    public GameObject CollFall;
    public GameObject NoiseOBJ;
    public GameObject NoiseOBJ2;
    public Renderer CamLamp;
    public AudioClip Beep;
    public float TimerBeep;

    public void AttemptOpen()
    {
        PrisonDoor.GetComponent<Animation>().Play("prisondoorLocked");
        PrisonDoor.GetComponent<AudioSource>().PlayOneShot(LockedSound);
    }

    private IEnumerator ColorLamp()
    {
        yield return new WaitForSeconds(0.5f);
        CamLamp.material.color = new Color(1f, 0f, 0f, 1f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player" && !Locked && !StoppedStuff)
        {
            Locked = true;
            Instantiate(NoiseOBJ, transform.position, transform.rotation);
            Instantiate(NoiseOBJ2, transform.position, transform.rotation);
            PrisonDoor.GetComponent<MeshCollider>().convex = true;
            PrisonDoor.GetComponent<Animation>().Play("prisondoorClose");
            PrisonDoor.GetComponent<AudioSource>().PlayOneShot(DoorClose);
        }
    }

    private void Update()
    {
        if (Locked && !StoppedStuff)
        {
            if (TimerBeep > 1f)
            {
                TimerBeep = 0f;
                AudioSource.PlayClipAtPoint(Beep, CamLamp.gameObject.transform.position);
                CamLamp.material.color = new Color(0f, 1f, 0f, 1f);
                StartCoroutine(ColorLamp());
            }
            else
            {
                TimerBeep += Time.deltaTime;
            }
        }

        if (Sprints >= 2f && !StoppedStuff)
        {
            StoppedStuff = true;
            PrisonDoor.GetComponent<MeshCollider>().enabled = false;
            PrisonDoor.GetComponent<Rigidbody>().isKinematic = false;
            PrisonDoor.GetComponent<Animation>().enabled = false;
            CollFall.SetActive(true);
        }
    }
}