// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class SunnyGrannyEnemy : MonoBehaviour
{
    public GameObject player;
    public AudioSource sunAudio;
    public Light light;
    public int spotNumb;
    public Transform[] spotsToTeleport;
    public int currentSpot;
    public GameObject explosion;
    public Transform sunHead;
    public Transform sunHeadParent;
    public float timerInPlayer;
    public float boostUpLightSpeed = 1.5f;
    public bool inSpot;
    public float timerMoveOn;

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            inSpot = false;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            inSpot = true;
        }
    }

    private void Start()
    {
        TeleportToSpot();
    }

    public void TeleportToSpot()
    {
        do
        {
            spotNumb = Random.Range(0, spotsToTeleport.Length);
        }
        while (spotNumb == currentSpot);

        currentSpot = spotNumb;
        sunHeadParent.transform.position = spotsToTeleport[currentSpot].position;
        inSpot = false;
    }

    private void Update()
    {
        if (!player.activeSelf)
        {
            inSpot = false;
        }

        Vector3 targetPos = new Vector3(player.transform.position.x, sunHead.transform.position.y, player.transform.position.z);
        sunHead.transform.LookAt(targetPos);

        if (inSpot)
        {
            timerInPlayer += Time.deltaTime;
            if (light.intensity < 6f)
            {
                light.intensity += boostUpLightSpeed * Time.deltaTime;
            }

            if (sunAudio.pitch < 1.55f)
            {
                sunAudio.pitch += Time.deltaTime * 0.13f;
            }

            if (timerInPlayer >= 11f)
            {
                timerInPlayer = 0f;
                TeleportToSpot();
                Instantiate(explosion, player.transform.position, Quaternion.identity);
            }

            timerMoveOn = 0f;
        }
        else
        {
            if (timerInPlayer > 0f)
            {
                timerInPlayer -= Time.deltaTime * 5f;
            }

            if (timerInPlayer < 0f)
            {
                timerInPlayer = 0f;
            }

            if (light.intensity > 0.5f)
            {
                light.intensity -= Time.deltaTime * 2f;
            }

            if (light.intensity < 0.495f)
            {
                light.intensity = 0.5f;
            }

            if (sunAudio.pitch > 0.45f)
            {
                sunAudio.pitch -= Time.deltaTime * 1.1f;
            }

            if (sunAudio.pitch < 0.45f)
            {
                sunAudio.pitch = 0.45f;
            }

            timerMoveOn += Time.deltaTime;
            if (timerMoveOn >= 25f)
            {
                timerMoveOn = 0f;
                TeleportToSpot();
            }
        }
    }
}