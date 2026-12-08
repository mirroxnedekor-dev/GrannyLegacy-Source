// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class AtticSpiderButton : MonoBehaviour
{
    public Animation WoodPiece;
    public GameObject Spider;
    public SpiderAggro SpiderAggro;
    public AtticSpider AtticSpider;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "arrow")
        {
            if (!SpiderAggro.StopAggro && !AtticSpider.IsTargetingPlayer && !AtticSpider.IsKilling)
            {
                SpiderAggro.StopAggro = true;
                StartCoroutine(TimerStop());
                WoodPiece.GetComponent<AudioSource>().Play();
                WoodPiece.Play("SpiderLuckaClose");
            }
        }
    }

    public void StopSpider()
    {
        if (!SpiderAggro.StopAggro && !AtticSpider.IsTargetingPlayer && !AtticSpider.IsKilling)
        {
            SpiderAggro.StopAggro = true;
            StartCoroutine(TimerStop());
            WoodPiece.GetComponent<AudioSource>().Play();
            WoodPiece.Play("SpiderLuckaClose");
        }
    }

    private IEnumerator TimerStop()
    {
        yield return new WaitForSeconds(1.0f);
        Spider.SetActive(false);
    }
}