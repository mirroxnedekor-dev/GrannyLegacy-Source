// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections.Generic;
using UnityEngine;

public class TranquilizerDropAll : MonoBehaviour
{
    public string tag = "arrow";
    public float MaxCount = 3f;
    public List<GameObject> inside = new List<GameObject>();
    public float TimerDart;
    public float TimerMaxDart = 7f;
    public Transform ReposDart;

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == tag)
        {
            if (!inside.Contains(other.gameObject))
            {
                inside.Add(other.gameObject);
            }
        }

        if (other.gameObject.GetComponent<ItemSeedData>())
        {
            if (other.gameObject.GetComponent<ItemSeedData>().itemName == "Gas" ||
                other.gameObject.GetComponent<ItemSeedData>().itemName == "CarBattery" ||
                other.gameObject.GetComponent<ItemSeedData>().itemName == "BirdSeed" ||
                other.gameObject.GetComponent<ItemSeedData>().itemName == "Melon")
            {
                other.GetComponent<Rigidbody>().isKinematic = false;
            }
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == tag)
        {
            if (inside.Contains(other.gameObject))
            {
                inside.Remove(other.gameObject);
            }
        }
    }

    private void Start()
    {
        if (PlayerPrefs.GetInt("Diff") == 5)
        {
            MaxCount = 1f;
        }
    }

    private void Update()
    {
        if (inside.Count < MaxCount)
        {
            TimerDart = 0f;
            return;
        }

        TimerDart += Time.deltaTime;
        if (TimerDart < TimerMaxDart)
        {
            return;
        }

        TimerDart = 0f;
        foreach (GameObject item in inside)
        {
            item.gameObject.transform.position = ReposDart.position;
        }
    }
}