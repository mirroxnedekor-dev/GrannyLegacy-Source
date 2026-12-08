// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class MelonContainItem : MonoBehaviour
{
    public bool PlacedItemIn;
    public Transform MelonDropPoint;
    public Transform CarKey;
    public Transform ECKey;
    public Transform PDKey;
    public Transform MasKey;
    public Transform Cog;
    public Transform PlayHouse;
    public Transform Remote;
    public Transform RustyKey;
    public Transform SparkPlug;
    public Transform WPKey;

    private void OnTriggerEnter(Collider other)
    {
        if (!PlacedItemIn)
        {
            if (other.gameObject.layer == LayerMask.NameToLayer("Item"))
            {
                PlacedItemIn = true;
                other.gameObject.transform.parent = MelonDropPoint;
                other.gameObject.GetComponent<Rigidbody>().isKinematic = false;

                if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "CarKey")
                {
                    other.gameObject.transform.position = CarKey.position;
                    other.gameObject.transform.rotation = CarKey.rotation;
                }
                else if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "CabinetKey")
                {
                    other.gameObject.transform.position = ECKey.position;
                    other.gameObject.transform.rotation = ECKey.rotation;
                }
                else if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "PDKey")
                {
                    other.gameObject.transform.position = PDKey.position;
                    other.gameObject.transform.rotation = PDKey.rotation;
                }
                else if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "MasterKey")
                {
                    other.gameObject.transform.position = MasKey.position;
                    other.gameObject.transform.rotation = MasKey.rotation;
                }
                else if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "RedCog")
                {
                    other.gameObject.transform.position = Cog.position;
                    other.gameObject.transform.rotation = Cog.rotation;
                }
                else if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "OrangeCog")
                {
                    other.gameObject.transform.position = Cog.position;
                    other.gameObject.transform.rotation = Cog.rotation;
                }
                else if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "PlayKey")
                {
                    other.gameObject.transform.position = PlayHouse.position;
                    other.gameObject.transform.rotation = PlayHouse.rotation;
                }
                else if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "Remote")
                {
                    other.gameObject.transform.position = Remote.position;
                    other.gameObject.transform.rotation = Remote.rotation;
                }
                else if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "RustyKey")
                {
                    other.gameObject.transform.position = RustyKey.position;
                    other.gameObject.transform.rotation = RustyKey.rotation;
                }
                else if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "SparkPlug")
                {
                    other.gameObject.transform.position = SparkPlug.position;
                    other.gameObject.transform.rotation = SparkPlug.rotation;
                }
                else if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "WPKey")
                {
                    other.gameObject.transform.position = WPKey.position;
                    other.gameObject.transform.rotation = WPKey.rotation;
                }
            }
        }
    }

    private void Start()
    {
        StartCoroutine(StopPlacedItemLogic());
    }

    private IEnumerator StopPlacedItemLogic()
    {
        yield return new WaitForSeconds(6f);
        PlacedItemIn = true;
    }
}