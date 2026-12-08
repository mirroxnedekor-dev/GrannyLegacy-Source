// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class ExplodingCoffinItemManagement : MonoBehaviour
{
    public bool PlacedItemInItsSpot;
    public Transform WinchHandle_P1;
    public Transform RoboData_P1;
    public Transform Pliers_P1;
    public Transform SPKey_P1;
    public Transform SafeKey_P1;
    public Transform Melon_P1;
    public Transform PDKey_P1;
    public Transform CarKey_P1;
    public Transform Meat_P1;
    public Transform Wrench_P1;
    public Transform Remote_P1;
    public Transform WheelCrank_P1;
    public Transform RustyKey_P1;
    public Transform MasterKey_P1;
    public Transform Hammer_P1;
    public Transform CogRed_P1;
    public Transform CogOrange_P1;
    public Transform BirdSeed_P1;
    public Transform WinchHandle_P2;
    public Transform RoboData_P2;
    public Transform Pliers_P2;
    public Transform SPKey_P2;
    public Transform SafeKey_P2;
    public Transform Melon_P2;
    public Transform PDKey_P2;
    public Transform CarKey_P2;
    public Transform Meat_P2;
    public Transform Wrench_P2;
    public Transform Remote_P2;
    public Transform WheelCrank_P2;
    public Transform RustyKey_P2;
    public Transform MasterKey_P2;
    public Transform Hammer_P2;
    public Transform CogRed_P2;
    public Transform CogOrange_P2;
    public Transform BirdSeed_P2;
    public GameObject NumberPad1;
    public GameObject NumberPad2;
    public ObjectsManager OM;

    private void OnTriggerEnter(Collider other)
    {
        if (!PlacedItemInItsSpot)
        {
            if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "Winch")
            {
                int num = Random.Range(1, 3);
                if (num == 1)
                {
                    OM.NumberChoosen = 1f;
                    NumberPad1.SetActive(true);
                    other.gameObject.transform.position = WinchHandle_P1.position;
                    other.gameObject.transform.rotation = WinchHandle_P1.rotation;
                }
                else if (num == 2)
                {
                    OM.NumberChoosen = 2f;
                    NumberPad2.SetActive(true);
                    other.gameObject.transform.position = WinchHandle_P2.position;
                    other.gameObject.transform.rotation = WinchHandle_P2.rotation;
                }
                PlacedItemInItsSpot = true;
            }
            else if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "RoboData")
            {
                int num = Random.Range(1, 3);
                if (num == 1)
                {
                    OM.NumberChoosen = 1f;
                    NumberPad1.SetActive(true);
                    other.gameObject.transform.position = RoboData_P1.position;
                    other.gameObject.transform.rotation = RoboData_P1.rotation;
                }
                else if (num == 2)
                {
                    OM.NumberChoosen = 2f;
                    NumberPad2.SetActive(true);
                    other.gameObject.transform.position = RoboData_P2.position;
                    other.gameObject.transform.rotation = RoboData_P2.rotation;
                }
                PlacedItemInItsSpot = true;
            }
            else if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "Pliers")
            {
                int num = Random.Range(1, 3);
                if (num == 1)
                {
                    OM.NumberChoosen = 1f;
                    NumberPad1.SetActive(true);
                    other.gameObject.transform.position = Pliers_P1.position;
                    other.gameObject.transform.rotation = Pliers_P1.rotation;
                }
                else if (num == 2)
                {
                    OM.NumberChoosen = 2f;
                    NumberPad2.SetActive(true);
                    other.gameObject.transform.position = Pliers_P2.position;
                    other.gameObject.transform.rotation = Pliers_P2.rotation;
                }
                PlacedItemInItsSpot = true;
            }
            else if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "SPKey")
            {
                int num = Random.Range(1, 3);
                if (num == 1)
                {
                    OM.NumberChoosen = 1f;
                    NumberPad1.SetActive(true);
                    other.gameObject.transform.position = SPKey_P1.position;
                    other.gameObject.transform.rotation = SPKey_P1.rotation;
                }
                else if (num == 2)
                {
                    OM.NumberChoosen = 2f;
                    NumberPad2.SetActive(true);
                    other.gameObject.transform.position = SPKey_P2.position;
                    other.gameObject.transform.rotation = SPKey_P2.rotation;
                }
                PlacedItemInItsSpot = true;
            }
            else if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "SafeKey")
            {
                int num = Random.Range(1, 3);
                if (num == 1)
                {
                    OM.NumberChoosen = 1f;
                    NumberPad1.SetActive(true);
                    other.gameObject.transform.position = SafeKey_P1.position;
                    other.gameObject.transform.rotation = SafeKey_P1.rotation;
                }
                else if (num == 2)
                {
                    OM.NumberChoosen = 2f;
                    NumberPad2.SetActive(true);
                    other.gameObject.transform.position = SafeKey_P2.position;
                    other.gameObject.transform.rotation = SafeKey_P2.rotation;
                }
                PlacedItemInItsSpot = true;
            }
            else if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "Melon")
            {
                int num = Random.Range(1, 3);
                if (num == 1)
                {
                    OM.NumberChoosen = 1f;
                    NumberPad1.SetActive(true);
                    other.gameObject.transform.position = Melon_P1.position;
                    other.gameObject.transform.rotation = Melon_P1.rotation;
                }
                else if (num == 2)
                {
                    OM.NumberChoosen = 2f;
                    NumberPad2.SetActive(true);
                    other.gameObject.transform.position = Melon_P2.position;
                    other.gameObject.transform.rotation = Melon_P2.rotation;
                }
                PlacedItemInItsSpot = true;
            }
            else if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "PDKey")
            {
                int num = Random.Range(1, 3);
                if (num == 1)
                {
                    OM.NumberChoosen = 1f;
                    NumberPad1.SetActive(true);
                    other.gameObject.transform.position = PDKey_P1.position;
                    other.gameObject.transform.rotation = PDKey_P1.rotation;
                }
                else if (num == 2)
                {
                    OM.NumberChoosen = 2f;
                    NumberPad2.SetActive(true);
                    other.gameObject.transform.position = PDKey_P2.position;
                    other.gameObject.transform.rotation = PDKey_P2.rotation;
                }
                PlacedItemInItsSpot = true;
            }
            else if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "CarKey")
            {
                int num = Random.Range(1, 3);
                if (num == 1)
                {
                    OM.NumberChoosen = 1f;
                    NumberPad1.SetActive(true);
                    other.gameObject.transform.position = CarKey_P1.position;
                    other.gameObject.transform.rotation = CarKey_P1.rotation;
                }
                else if (num == 2)
                {
                    OM.NumberChoosen = 2f;
                    NumberPad2.SetActive(true);
                    other.gameObject.transform.position = CarKey_P2.position;
                    other.gameObject.transform.rotation = CarKey_P2.rotation;
                }
                PlacedItemInItsSpot = true;
            }
            else if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "Meat")
            {
                int num = Random.Range(1, 3);
                if (num == 1)
                {
                    OM.NumberChoosen = 1f;
                    NumberPad1.SetActive(true);
                    other.gameObject.transform.position = Meat_P1.position;
                    other.gameObject.transform.rotation = Meat_P1.rotation;
                }
                else if (num == 2)
                {
                    OM.NumberChoosen = 2f;
                    NumberPad2.SetActive(true);
                    other.gameObject.transform.position = Meat_P2.position;
                    other.gameObject.transform.rotation = Meat_P2.rotation;
                }
                PlacedItemInItsSpot = true;
            }
            else if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "Wrench")
            {
                int num = Random.Range(1, 3);
                if (num == 1)
                {
                    OM.NumberChoosen = 1f;
                    NumberPad1.SetActive(true);
                    other.gameObject.transform.position = Wrench_P1.position;
                    other.gameObject.transform.rotation = Wrench_P1.rotation;
                }
                else if (num == 2)
                {
                    OM.NumberChoosen = 2f;
                    NumberPad2.SetActive(true);
                    other.gameObject.transform.position = Wrench_P2.position;
                    other.gameObject.transform.rotation = Wrench_P2.rotation;
                }
                PlacedItemInItsSpot = true;
            }
            else if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "Remote")
            {
                int num = Random.Range(1, 3);
                if (num == 1)
                {
                    OM.NumberChoosen = 1f;
                    NumberPad1.SetActive(true);
                    other.gameObject.transform.position = Remote_P1.position;
                    other.gameObject.transform.rotation = Remote_P1.rotation;
                }
                else if (num == 2)
                {
                    OM.NumberChoosen = 2f;
                    NumberPad2.SetActive(true);
                    other.gameObject.transform.position = Remote_P2.position;
                    other.gameObject.transform.rotation = Remote_P2.rotation;
                }
                PlacedItemInItsSpot = true;
            }
            else if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "WheelCrank")
            {
                int num = Random.Range(1, 3);
                if (num == 1)
                {
                    OM.NumberChoosen = 1f;
                    NumberPad1.SetActive(true);
                    other.gameObject.transform.position = WheelCrank_P1.position;
                    other.gameObject.transform.rotation = WheelCrank_P1.rotation;
                }
                else if (num == 2)
                {
                    OM.NumberChoosen = 2f;
                    NumberPad2.SetActive(true);
                    other.gameObject.transform.position = WheelCrank_P2.position;
                    other.gameObject.transform.rotation = WheelCrank_P2.rotation;
                }
                PlacedItemInItsSpot = true;
            }
            else if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "RustyKey")
            {
                int num = Random.Range(1, 3);
                if (num == 1)
                {
                    OM.NumberChoosen = 1f;
                    NumberPad1.SetActive(true);
                    other.gameObject.transform.position = RustyKey_P1.position;
                    other.gameObject.transform.rotation = RustyKey_P1.rotation;
                }
                else if (num == 2)
                {
                    OM.NumberChoosen = 2f;
                    NumberPad2.SetActive(true);
                    other.gameObject.transform.position = RustyKey_P2.position;
                    other.gameObject.transform.rotation = RustyKey_P2.rotation;
                }
                PlacedItemInItsSpot = true;
            }
            else if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "MasterKey")
            {
                int num = Random.Range(1, 3);
                if (num == 1)
                {
                    OM.NumberChoosen = 1f;
                    NumberPad1.SetActive(true);
                    other.gameObject.transform.position = MasterKey_P1.position;
                    other.gameObject.transform.rotation = MasterKey_P1.rotation;
                }
                else if (num == 2)
                {
                    OM.NumberChoosen = 2f;
                    NumberPad2.SetActive(true);
                    other.gameObject.transform.position = MasterKey_P2.position;
                    other.gameObject.transform.rotation = MasterKey_P2.rotation;
                }
                PlacedItemInItsSpot = true;
            }
            else if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "Hammer")
            {
                int num = Random.Range(1, 3);
                if (num == 1)
                {
                    OM.NumberChoosen = 1f;
                    NumberPad1.SetActive(true);
                    other.gameObject.transform.position = Hammer_P1.position;
                    other.gameObject.transform.rotation = Hammer_P1.rotation;
                }
                else if (num == 2)
                {
                    OM.NumberChoosen = 2f;
                    NumberPad2.SetActive(true);
                    other.gameObject.transform.position = Hammer_P2.position;
                    other.gameObject.transform.rotation = Hammer_P2.rotation;
                }
                PlacedItemInItsSpot = true;
            }
            else if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "RedCog")
            {
                int num = Random.Range(1, 3);
                if (num == 1)
                {
                    OM.NumberChoosen = 1f;
                    NumberPad1.SetActive(true);
                    other.gameObject.transform.position = CogRed_P1.position;
                    other.gameObject.transform.rotation = CogRed_P1.rotation;
                }
                else if (num == 2)
                {
                    OM.NumberChoosen = 2f;
                    NumberPad2.SetActive(true);
                    other.gameObject.transform.position = CogRed_P2.position;
                    other.gameObject.transform.rotation = CogRed_P2.rotation;
                }
                PlacedItemInItsSpot = true;
            }
            else if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "OrangeCog")
            {
                int num = Random.Range(1, 3);
                if (num == 1)
                {
                    OM.NumberChoosen = 1f;
                    NumberPad1.SetActive(true);
                    other.gameObject.transform.position = CogOrange_P1.position;
                    other.gameObject.transform.rotation = CogOrange_P1.rotation;
                }
                else if (num == 2)
                {
                    OM.NumberChoosen = 2f;
                    NumberPad2.SetActive(true);
                    other.gameObject.transform.position = CogOrange_P2.position;
                    other.gameObject.transform.rotation = CogOrange_P2.rotation;
                }
                PlacedItemInItsSpot = true;
            }
            else if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "BirdSeed")
            {
                int num = Random.Range(1, 3);
                if (num == 1)
                {
                    OM.NumberChoosen = 1f;
                    NumberPad1.SetActive(true);
                    other.gameObject.transform.position = BirdSeed_P1.position;
                    other.gameObject.transform.rotation = BirdSeed_P1.rotation;
                }
                else if (num == 2)
                {
                    OM.NumberChoosen = 2f;
                    NumberPad2.SetActive(true);
                    other.gameObject.transform.position = BirdSeed_P2.position;
                    other.gameObject.transform.rotation = BirdSeed_P2.rotation;
                }
                PlacedItemInItsSpot = true;
            }
        }
    }
}