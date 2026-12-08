// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class ItemSetDrawer : MonoBehaviour
{
    public bool PlacedItemIn;
    public GameObject SlendrinaItemsStore;
    public GameObject Item;
    public Animation Anim;
    public AnimationClip CloseDoor;

    private void OnTriggerEnter(Collider other)
    {
        if (!PlacedItemIn)
        {
            if (other.gameObject.layer == LayerMask.NameToLayer("Item"))
            {
                if (PlayerPrefs.GetInt("SlendrinaEnemy") != 1 || PlayerPrefs.GetInt("FlashL") != 1)
                {
                    PlacedItemIn = true;
                    other.transform.SetParent(transform, true);
                    Anim.Play(CloseDoor.name);
                    return;
                }

                if (other.gameObject.GetComponent<ItemSeedData>().itemName == "MasterKey")
                {
                    GameObject gameObject = Instantiate(Item, SlendrinaItemsStore.transform.position, SlendrinaItemsStore.transform.rotation);
                    gameObject.GetComponent<ItemSpawn>().CountItem = 16f;
                    gameObject.GetComponent<ItemSpawn>().DropForceItem = 0f;
                    gameObject.transform.parent = SlendrinaItemsStore.transform;
                }
                else if (other.gameObject.GetComponent<ItemSeedData>().itemName == "CarKey")
                {
                    GameObject gameObject = Instantiate(Item, SlendrinaItemsStore.transform.position, SlendrinaItemsStore.transform.rotation);
                    gameObject.GetComponent<ItemSpawn>().CountItem = 9f;
                    gameObject.GetComponent<ItemSpawn>().DropForceItem = 0f;
                    gameObject.transform.parent = SlendrinaItemsStore.transform;
                }
                else if (other.gameObject.GetComponent<ItemSeedData>().itemName == "RedCog")
                {
                    GameObject gameObject = Instantiate(Item, SlendrinaItemsStore.transform.position, SlendrinaItemsStore.transform.rotation);
                    gameObject.GetComponent<ItemSpawn>().CountItem = 17f;
                    gameObject.GetComponent<ItemSpawn>().DropForceItem = 0f;
                    gameObject.transform.parent = SlendrinaItemsStore.transform;
                }
                else if (other.gameObject.GetComponent<ItemSeedData>().itemName == "OrangeCog")
                {
                    GameObject gameObject = Instantiate(Item, SlendrinaItemsStore.transform.position, SlendrinaItemsStore.transform.rotation);
                    gameObject.GetComponent<ItemSpawn>().CountItem = 18f;
                    gameObject.GetComponent<ItemSpawn>().DropForceItem = 0f;
                    gameObject.transform.parent = SlendrinaItemsStore.transform;
                }
                else if (other.gameObject.GetComponent<ItemSeedData>().itemName == "RoboData")
                {
                    GameObject gameObject = Instantiate(Item, SlendrinaItemsStore.transform.position, SlendrinaItemsStore.transform.rotation);
                    gameObject.GetComponent<ItemSpawn>().CountItem = 25f;
                    gameObject.GetComponent<ItemSpawn>().DropForceItem = 0f;
                    gameObject.transform.parent = SlendrinaItemsStore.transform;
                }
                else if (other.gameObject.GetComponent<ItemSeedData>().itemName == "PDKey")
                {
                    GameObject gameObject = Instantiate(Item, SlendrinaItemsStore.transform.position, SlendrinaItemsStore.transform.rotation);
                    gameObject.GetComponent<ItemSpawn>().CountItem = 15f;
                    gameObject.GetComponent<ItemSpawn>().DropForceItem = 0f;
                    gameObject.transform.parent = SlendrinaItemsStore.transform;
                }
                else if (other.gameObject.GetComponent<ItemSeedData>().itemName == "SafeKey")
                {
                    GameObject gameObject = Instantiate(Item, SlendrinaItemsStore.transform.position, SlendrinaItemsStore.transform.rotation);
                    gameObject.GetComponent<ItemSpawn>().CountItem = 27f;
                    gameObject.GetComponent<ItemSpawn>().DropForceItem = 0f;
                    gameObject.transform.parent = SlendrinaItemsStore.transform;
                }
                else if (other.gameObject.GetComponent<ItemSeedData>().itemName == "Pliers")
                {
                    GameObject gameObject = Instantiate(Item, SlendrinaItemsStore.transform.position, SlendrinaItemsStore.transform.rotation);
                    gameObject.GetComponent<ItemSpawn>().CountItem = 2f;
                    gameObject.GetComponent<ItemSpawn>().DropForceItem = 0f;
                    gameObject.transform.parent = SlendrinaItemsStore.transform;
                }
                else if (other.gameObject.GetComponent<ItemSeedData>().itemName == "WPKey")
                {
                    GameObject gameObject = Instantiate(Item, SlendrinaItemsStore.transform.position, SlendrinaItemsStore.transform.rotation);
                    gameObject.GetComponent<ItemSpawn>().CountItem = 45f;
                    gameObject.GetComponent<ItemSpawn>().DropForceItem = 0f;
                    gameObject.transform.parent = SlendrinaItemsStore.transform;
                }
                else if (other.gameObject.GetComponent<ItemSeedData>().itemName == "PlayKey")
                {
                    GameObject gameObject = Instantiate(Item, SlendrinaItemsStore.transform.position, SlendrinaItemsStore.transform.rotation);
                    gameObject.GetComponent<ItemSpawn>().CountItem = 23f;
                    gameObject.GetComponent<ItemSpawn>().DropForceItem = 0f;
                    gameObject.transform.parent = SlendrinaItemsStore.transform;
                }
                else if (other.gameObject.GetComponent<ItemSeedData>().itemName == "Shotgun_Trigger")
                {
                    GameObject gameObject = Instantiate(Item, SlendrinaItemsStore.transform.position, SlendrinaItemsStore.transform.rotation);
                    gameObject.GetComponent<ItemSpawn>().CountItem = 31f;
                    gameObject.GetComponent<ItemSpawn>().DropForceItem = 0f;
                    gameObject.transform.parent = SlendrinaItemsStore.transform;
                }
                else if (other.gameObject.GetComponent<ItemSeedData>().itemName == "SparkPlug")
                {
                    GameObject gameObject = Instantiate(Item, SlendrinaItemsStore.transform.position, SlendrinaItemsStore.transform.rotation);
                    gameObject.GetComponent<ItemSpawn>().CountItem = 34f;
                    gameObject.GetComponent<ItemSpawn>().DropForceItem = 0f;
                    gameObject.transform.parent = SlendrinaItemsStore.transform;
                }
                else if (other.gameObject.GetComponent<ItemSeedData>().itemName == "Meat")
                {
                    GameObject gameObject = Instantiate(Item, SlendrinaItemsStore.transform.position, SlendrinaItemsStore.transform.rotation);
                    gameObject.GetComponent<ItemSpawn>().CountItem = 19f;
                    gameObject.GetComponent<ItemSpawn>().DropForceItem = 0f;
                    gameObject.transform.parent = SlendrinaItemsStore.transform;
                }
                else if (other.gameObject.GetComponent<ItemSeedData>().itemName == "Wrench")
                {
                    GameObject gameObject = Instantiate(Item, SlendrinaItemsStore.transform.position, SlendrinaItemsStore.transform.rotation);
                    gameObject.GetComponent<ItemSpawn>().CountItem = 51f;
                    gameObject.GetComponent<ItemSpawn>().DropForceItem = 0f;
                    gameObject.transform.parent = SlendrinaItemsStore.transform;
                }
                else if (other.gameObject.GetComponent<ItemSeedData>().itemName == "Remote")
                {
                    GameObject gameObject = Instantiate(Item, SlendrinaItemsStore.transform.position, SlendrinaItemsStore.transform.rotation);
                    gameObject.GetComponent<ItemSpawn>().CountItem = 24f;
                    gameObject.GetComponent<ItemSpawn>().DropForceItem = 0f;
                    gameObject.transform.parent = SlendrinaItemsStore.transform;
                }
                else if (other.gameObject.GetComponent<ItemSeedData>().itemName == "RustyKey")
                {
                    GameObject gameObject = Instantiate(Item, SlendrinaItemsStore.transform.position, SlendrinaItemsStore.transform.rotation);
                    gameObject.GetComponent<ItemSpawn>().CountItem = 26f;
                    gameObject.GetComponent<ItemSpawn>().DropForceItem = 0f;
                    gameObject.transform.parent = SlendrinaItemsStore.transform;
                }
                else if (other.gameObject.GetComponent<ItemSeedData>().itemName == "WheelCrank")
                {
                    GameObject gameObject = Instantiate(Item, SlendrinaItemsStore.transform.position, SlendrinaItemsStore.transform.rotation);
                    gameObject.GetComponent<ItemSpawn>().CountItem = 49f;
                    gameObject.GetComponent<ItemSpawn>().DropForceItem = 0f;
                    gameObject.transform.parent = SlendrinaItemsStore.transform;
                }
                else if (other.gameObject.GetComponent<ItemSeedData>().itemName == "SPKey")
                {
                    GameObject gameObject = Instantiate(Item, SlendrinaItemsStore.transform.position, SlendrinaItemsStore.transform.rotation);
                    gameObject.GetComponent<ItemSpawn>().CountItem = 35f;
                    gameObject.GetComponent<ItemSpawn>().DropForceItem = 0f;
                    gameObject.transform.parent = SlendrinaItemsStore.transform;
                }

                PlacedItemIn = true;
                Destroy(other.gameObject);
                Anim.Play(CloseDoor.name);
            }
        }
    }

    private IEnumerator SetItOff()
    {
        yield return new WaitForSeconds(5f);
        PlacedItemIn = true;
        Anim.Play(CloseDoor.name);
    }

    private void Start()
    {
        StartCoroutine(SetItOff());
    }
}