// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class TriggerClockNoise : MonoBehaviour
{
    public GameObject Clock;
    public GameObject NoiseObj;
    public GameObject NoiseObjGrandpa;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player" && !Clock.GetComponent<AudioSource>().isPlaying)
        {
            Instantiate(NoiseObj, transform.position, transform.rotation);
            Clock.GetComponent<AudioSource>().Play();
            Clock.GetComponent<Animation>().Play("Klocka");

            if (PlayerPrefs.GetInt("Diff") == 5)
            {
                Instantiate(NoiseObjGrandpa, transform.position, transform.rotation);
            }
        }
    }
}