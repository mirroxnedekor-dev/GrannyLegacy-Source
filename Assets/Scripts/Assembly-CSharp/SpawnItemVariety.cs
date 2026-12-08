// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class SpawnItemVariety : MonoBehaviour
{
    public Transform[] RepositionSpots;

    private void Start()
    {
        if (PlayerPrefs.GetInt("VARIETYOFF") == 1)
        {
            int index = Random.Range(0, RepositionSpots.Length);
            transform.position = RepositionSpots[index].position;
            transform.rotation = RepositionSpots[index].rotation;
            Destroy(GetComponent<SpawnItemVariety>());

            if (RepositionSpots.Length != 0)
            {
                transform.position = RepositionSpots[0].position;
                transform.rotation = RepositionSpots[0].rotation;
            }

            Destroy(GetComponent<SpawnItemVariety>());
        }
    }
}