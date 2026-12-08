// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class SpiderJumpscare : MonoBehaviour
{
    public GameObject Spider;
    public float TimerBackSpider = 60f;
    public bool AbleToSpider = true;
    public AudioSource Source;

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player" && AbleToSpider)
        {
            AbleToSpider = false;
            Spider.SetActive(true);
            Spider.GetComponent<Animation>().Play("jump");
            Spider.GetComponent<Animation>()["jump"].speed = 2f;
            StartCoroutine(SpiderAction());
            Source.Play();
        }
    }

    private IEnumerator Restart()
    {
        yield return new WaitForSeconds(TimerBackSpider);
        AbleToSpider = true;
    }

    private IEnumerator SpiderAction()
    {
        yield return new WaitForSeconds(0.3f);
        Spider.GetComponent<Animation>()["jump"].speed = 0.3f;
        yield return new WaitForSeconds(1.1f);
        Spider.GetComponent<Animation>()["jump"].speed = 1.4f;
        yield return new WaitForSeconds(1f);
        Spider.SetActive(false);
        yield return new WaitForSeconds(TimerBackSpider);
        AbleToSpider = true;
    }

    public void SpiderTimerOff()
    {
        StartCoroutine(Restart());
        AbleToSpider = false;
    }
}