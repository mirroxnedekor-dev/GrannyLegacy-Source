// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class ItemSpawn : MonoBehaviour
{
    public bool Spawned;
    public float CountItem;
    public GameObject crossbow;
    public GameObject plier;
    public GameObject battery;
    public GameObject gas;
    public GameObject seed;
    public GameObject book;
    public GameObject winch;
    public GameObject carbattery;
    public GameObject carkey;
    public GameObject cutter;
    public GameObject code;
    public GameObject baton;
    public GameObject eckey;
    public GameObject hammer;
    public GameObject padlock;
    public GameObject mas;
    public GameObject kugg1;
    public GameObject kugg2;
    public GameObject meat;
    public GameObject melon;
    public GameObject spray;
    public GameObject plank;
    public GameObject playh;
    public GameObject remote;
    public GameObject data;
    public GameObject rusty;
    public GameObject safe;
    public GameObject screw;
    public GameObject shotgun;
    public GameObject sp1;
    public GameObject sp2;
    public GameObject sp3;
    public GameObject shotgun2;
    public GameObject spark;
    public GameObject special;
    public GameObject spider;
    public GameObject syringe;
    public GameObject t1;
    public GameObject t2;
    public GameObject t3;
    public GameObject t4;
    public GameObject teddy;
    public GameObject text;
    public GameObject topp;
    public GameObject wp;
    public GameObject vas;
    public GameObject vas2;
    public GameObject vas3;
    public GameObject wheel;
    public GameObject stick;
    public GameObject wrench;
    public GameObject rat;
    public GameObject ornamentbomb;
    public GameObject ornamentfreeze;
    public GameObject fuse;
    public float DropForceItem = 5f;

    private void Update()
    {
        if (!Spawned)
        {
            GameObject obj = null;
            if (CountItem == 1f)
            {
                obj = crossbow;
            }
            else if (CountItem == 2f)
            {
                obj = plier;
            }
            else if (CountItem == 3f)
            {
                obj = battery;
            }
            else if (CountItem == 4f)
            {
                obj = gas;
            }
            else if (CountItem == 5f)
            {
                obj = seed;
            }
            else if (CountItem == 6f)
            {
                obj = book;
            }
            else if (CountItem == 7f)
            {
                obj = winch;
            }
            else if (CountItem == 8f)
            {
                obj = carbattery;
            }
            else if (CountItem == 9f)
            {
                obj = carkey;
            }
            else if (CountItem == 10f)
            {
                obj = cutter;
            }
            else if (CountItem == 11f)
            {
                obj = code;
            }
            else if (CountItem == 12f)
            {
                obj = baton;
            }
            else if (CountItem == 13f)
            {
                obj = eckey;
            }
            else if (CountItem == 14f)
            {
                obj = hammer;
            }
            else if (CountItem == 15f)
            {
                obj = padlock;
            }
            else if (CountItem == 16f)
            {
                obj = mas;
            }
            else if (CountItem == 17f)
            {
                obj = kugg1;
            }
            else if (CountItem == 18f)
            {
                obj = kugg2;
            }
            else if (CountItem == 19f)
            {
                obj = meat;
            }
            else if (CountItem == 20f)
            {
                obj = melon;
            }
            else if (CountItem == 21f)
            {
                obj = spray;
            }
            else if (CountItem == 22f)
            {
                obj = plank;
            }
            else if (CountItem == 23f)
            {
                obj = playh;
            }
            else if (CountItem == 24f)
            {
                obj = remote;
            }
            else if (CountItem == 25f)
            {
                obj = data;
            }
            else if (CountItem == 26f)
            {
                obj = rusty;
            }
            else if (CountItem == 27f)
            {
                obj = safe;
            }
            else if (CountItem == 28f)
            {
                obj = screw;
            }
            else if (CountItem == 29f)
            {
                obj = shotgun;
            }
            else if (CountItem == 30f)
            {
                obj = shotgun2;
            }
            else if (CountItem == 31f)
            {
                obj = sp1;
            }
            else if (CountItem == 32f)
            {
                obj = sp2;
            }
            else if (CountItem == 33f)
            {
                obj = sp3;
            }
            else if (CountItem == 34f)
            {
                obj = spark;
            }
            else if (CountItem == 35f)
            {
                obj = special;
            }
            else if (CountItem == 36f)
            {
                obj = spider;
            }
            else if (CountItem == 37f)
            {
                obj = syringe;
            }
            else if (CountItem == 38f)
            {
                obj = t1;
            }
            else if (CountItem == 39f)
            {
                obj = t2;
            }
            else if (CountItem == 40f)
            {
                obj = t3;
            }
            else if (CountItem == 41f)
            {
                obj = t4;
            }
            else if (CountItem == 42f)
            {
                obj = teddy;
            }
            else if (CountItem == 43f)
            {
                obj = text;
            }
            else if (CountItem == 44f)
            {
                obj = topp;
            }
            else if (CountItem == 45f)
            {
                obj = wp;
            }
            else if (CountItem == 46f)
            {
                obj = vas;
            }
            else if (CountItem == 47f)
            {
                obj = vas2;
            }
            else if (CountItem == 48f)
            {
                obj = vas3;
            }
            else if (CountItem == 49f)
            {
                obj = wheel;
            }
            else if (CountItem == 50f)
            {
                obj = stick;
            }
            else if (CountItem == 51f)
            {
                obj = wrench;
            }
            else if (CountItem == 52f)
            {
                obj = rat;
            }
            else if (CountItem == 53f)
            {
                obj = ornamentfreeze;
            }
            else if (CountItem == 54f)
            {
                obj = ornamentbomb;
            }
            else if (CountItem == 55f)
            {
                obj = fuse;
            }

            obj.SetActive(true);
            obj.GetComponent<Rigidbody>().AddForce(obj.transform.forward * DropForceItem, ForceMode.Impulse);
            obj.transform.parent = null;
            Spawned = true;
            Destroy(gameObject);
        }
    }
}