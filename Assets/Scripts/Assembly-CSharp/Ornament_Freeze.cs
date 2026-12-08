// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class Ornament_Freeze : MonoBehaviour
{
    public GameObject FreezePower;
    public GameObject BrokenOrnament;

    private void OnCollisionEnter(Collision other)
    {
        string tag = other.gameObject.tag;
        string name = other.gameObject.name;

        if (tag == "golv" || tag == "grus" || tag == "Noice"
            || name == "PalletsBackyard" || name == "Main_HouseWalls" || name == "OldCellar")
        {
            Instantiate(FreezePower, transform.position, FreezePower.transform.rotation);
            Instantiate(BrokenOrnament, transform.position, transform.rotation);
            Destroy(gameObject);
        }
    }
}