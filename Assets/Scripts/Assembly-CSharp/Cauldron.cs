// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class Cauldron : MonoBehaviour
{
    public GameObject MagicSpawn;
    public GameObject SpectralGranny;
    public GameObject Explosion;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "Rat")
        {
            if (!SpectralGranny.activeSelf)
            {
                MagicSpawn.SetActive(true);
                SpectralGranny.SetActive(true);
                Destroy(other.gameObject);
            }
        }

        if (other.gameObject.GetComponent<ItemSeedData>() && other.gameObject.GetComponent<ItemSeedData>().itemName == "Gas")
        {
            Instantiate(Explosion, other.transform.position, other.transform.rotation);
            Destroy(other.gameObject);
        }
    }
}