// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class Ornament_Bomb : MonoBehaviour
{
    public GameObject Explosion;
    public AudioClip TimerBombAnnounce;
    public bool Started;

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "golv" || other.gameObject.tag == "grus" || other.gameObject.tag == "Noice" || other.gameObject.name == "PalletsBackyard" || other.gameObject.name == "Main_HouseWalls" || other.gameObject.name == "OldCellar")
        {
            if (!Started)
            {
                Started = true;
                AudioSource.PlayClipAtPoint(TimerBombAnnounce, transform.position);
                StartCoroutine(TimerTick());
            }
        }
    }

    private IEnumerator TimerTick()
    {
        yield return new WaitForSeconds(3f);
        Instantiate(Explosion, transform.position, transform.rotation);
        Destroy(gameObject);
    }
}