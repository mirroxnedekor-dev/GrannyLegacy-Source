// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class Freeze_Granny : MonoBehaviour
{
    public GameObject[] Parts;
    public GameObject ParentOfIt;
    public AudioClip FrostBreak;
    public bool Broke;
    public float TimerGone;
    public GameObject ImpactB;
    public MeshCollider CollTop;
    public GameObject Bat;
    public GameObject Candy;
    public GameObject Broom;
    public GameObject Arrow;
    public GameObject Spray;
    public GameObject Crossbow;
    public GameObject EC;
    public Renderer[] BatsOff;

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
                    CollTop.enabled = true;
                    Parts[i].GetComponent<Rigidbody>().isKinematic = false;
                    Parts[i].transform.parent = null;
                    Parts[i].layer = LayerMask.NameToLayer("Item");
                    ImpactB.SetActive(true);
                }
            }
        }
    }

    private void Start()
    {
        EC = GameObject.Find("EnemyController");
        StartCoroutine(KillAll());

        int grannyWP = PlayerPrefs.GetInt("GrannyWP");
        if (grannyWP == 0)
        {
            int holiday = PlayerPrefs.GetInt("Holiday");
            if (holiday == 3)
            {
                Bat.SetActive(false);
                Broom.SetActive(false);
                Candy.SetActive(false);
                Arrow.SetActive(true);
            }
            else if (holiday == 2)
            {
                Bat.SetActive(false);
                Broom.SetActive(false);
                Candy.SetActive(true);
                Arrow.SetActive(false);
            }
            else if (holiday == 1)
            {
                Broom.SetActive(true);
                Candy.SetActive(false);
                Bat.SetActive(false);
                Arrow.SetActive(false);
            }
        }

        if (grannyWP == 1)
        {
            if (EC.GetComponent<EnemyController>().Granny.GetComponent<AI_Granny>().Crossbow.activeSelf)
            {
                Crossbow.SetActive(true);
            }

            for (int i = 0; i < BatsOff.Length; i++)
            {
                BatsOff[i].enabled = false;
            }
        }
        else if (grannyWP == 2)
        {
            if (EC.GetComponent<EnemyController>().Granny.GetComponent<AI_Granny>().Spray.activeSelf)
            {
                Spray.SetActive(true);
            }

            for (int i = 0; i < BatsOff.Length; i++)
            {
                BatsOff[i].enabled = false;
            }
        }
    }
}