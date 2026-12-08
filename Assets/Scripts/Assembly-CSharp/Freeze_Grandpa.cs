// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class Freeze_Grandpa : MonoBehaviour
{
    public GameObject[] Parts;
    public GameObject BodyOriginal;
    public GameObject ParentOfIt;
    public AudioClip FrostBreak;
    public bool Broke;
    public float TimerGone;
    public GameObject EC;
    public GameObject Cane;
    public GameObject Shotgun;
    public GameObject ImpactB;
    public GameObject Hat;
    public GameObject Head;
    public GameObject armItem;
    public GameObject Bone1;
    public GameObject Bone2;
    public MeshRenderer CaneM;
    public GameObject Wings;
    public GameObject Staff;

    public void DestructionRagdolls()
    {
        for (int i = 0; i < Parts.Length; i++)
        {
            Destroy(Parts[i]);
        }

        Destroy(ParentOfIt);
    }

    private IEnumerator KillAll()
    {
        yield return new WaitForSeconds(TimerGone);

        for (int i = 0; i < Parts.Length; i++)
        {
            Destroy(Parts[i]);
        }

        Destroy(ParentOfIt);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "golv"
            || other.gameObject.tag == "Noice"
            || other.gameObject.tag == "grus"
            || other.gameObject.tag == "water")
        {
            if (!Broke)
            {
                Broke = true;
                GetComponent<AudioSource>().PlayOneShot(FrostBreak);

                for (int i = 0; i < Parts.Length; i++)
                {
                    BodyOriginal.SetActive(false);
                    Parts[i].SetActive(true);
                    Parts[i].transform.parent = null;
                    Parts[i].layer = LayerMask.NameToLayer("Item");

                    if (Shotgun != null)
                    {
                        Shotgun.transform.parent = armItem.transform;
                    }

                    Cane.transform.parent = armItem.transform;
                    Hat.transform.parent = Head.transform;
                    ImpactB.SetActive(true);
                }
            }
        }
    }

    private void Start()
    {
        StartCoroutine(KillAll());
        EC = GameObject.Find("EnemyController");

        int holiday = PlayerPrefs.GetInt("Holiday");
        if (holiday == 2)
        {
            CaneM.enabled = false;
            Wings.SetActive(true);
            Staff.SetActive(true);
        }
        else if (holiday == 1)
        {
            CaneM.enabled = false;
            Bone1.SetActive(true);
            Bone2.SetActive(true);
        }

        int grandpa = PlayerPrefs.GetInt("Grandpa");
        if (grandpa == 1)
        {
            Cane.SetActive(true);
        }
        else if (grandpa == 2)
        {
            if (EC.GetComponent<EnemyController>().ShotgunGrandpa.activeSelf)
            {
                Shotgun.SetActive(true);
            }
        }
    }
}