// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class LeprechaunAI : MonoBehaviour
{
    public NavMeshAgent agent;
    public Animation animLepre;
    public AudioClip huh;
    public AudioClip fuckYou;
    public AudioClip barfCoin;
    public float pointDistanceSelect;
    public bool triggered;
    public bool capableOfAngry;
    public float angryTimer = 25f;
    public GameObject coin;
    public float forceSpitOut = 3f;
    public Transform player;

    private IEnumerator AlertedEvent()
    {
        yield return new WaitForSeconds(1f);
        animLepre.GetComponent<AudioSource>().PlayOneShot(fuckYou);
        yield return new WaitForSeconds(1f);
        animLepre.CrossFade("Lepre_BarfCoins");
        yield return new WaitForSeconds(0.25f);
        GameObject gameObject = Instantiate(coin, coin.transform.position, coin.transform.rotation);
        gameObject.SetActive(true);
        gameObject.GetComponent<Rigidbody>().AddForce(gameObject.transform.forward * forceSpitOut, ForceMode.Impulse);
        animLepre.GetComponent<AudioSource>().PlayOneShot(barfCoin);
        yield return new WaitForSeconds(1.5f);
        triggered = false;
        yield return new WaitForSeconds(angryTimer);
        capableOfAngry = true;
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player" && !triggered && capableOfAngry)
        {
            triggered = true;
            capableOfAngry = false;
            animLepre.GetComponent<AudioSource>().PlayOneShot(huh);
            animLepre.CrossFade("Lepre_Alerted");
            StartCoroutine(AlertedEvent());
        }
    }

    public void SelectRandomPointTravel()
    {
        Vector3 sourcePosition = Random.insideUnitSphere * pointDistanceSelect + transform.position;
        if (NavMesh.SamplePosition(sourcePosition, out NavMeshHit hit, pointDistanceSelect, -1))
        {
            agent.SetDestination(hit.position);
        }
    }

    private void Start()
    {
        SelectRandomPointTravel();
    }

    private void Update()
    {
        if (!triggered)
        {
            if (!agent.pathPending && agent.remainingDistance <= 1.6f)
            {
                SelectRandomPointTravel();
            }
            animLepre.CrossFade("Lepre_TravelAnim");
            agent.isStopped = false;
        }
        else
        {
            Vector3 position = player.transform.position;
            Vector3 position2 = transform.position;
            Quaternion b = Quaternion.LookRotation(new Vector3(position.x - position2.x, 0f, position.z - position2.z));
            transform.rotation = Quaternion.Slerp(transform.rotation, b, Time.deltaTime * 15f);
            agent.isStopped = true;
        }
    }
}