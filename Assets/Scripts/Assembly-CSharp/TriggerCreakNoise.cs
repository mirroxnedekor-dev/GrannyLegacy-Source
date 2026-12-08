// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class TriggerCreakNoise : MonoBehaviour
{
    public bool CanCreak = true;
    public GameObject NoiseObj;
    public float Number = 3f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player" && CanCreak)
        {
            CanCreak = false;
            StartCoroutine(WaitForNextCreak());
            Instantiate(NoiseObj, transform.position, transform.rotation);

            switch (Random.Range(0, 3))
            {
                case 0:
                    GetComponent<AudioSource>().pitch = 0.95f;
                    break;
                case 1:
                    GetComponent<AudioSource>().pitch = 1f;
                    break;
                case 2:
                    GetComponent<AudioSource>().pitch = 1.05f;
                    break;
                case 3:
                    GetComponent<AudioSource>().pitch = 1.02f;
                    break;
            }

            GetComponent<AudioSource>().Play();
        }
    }

    private IEnumerator WaitForNextCreak()
    {
        yield return new WaitForSeconds(Number);
        CanCreak = true;
    }
}