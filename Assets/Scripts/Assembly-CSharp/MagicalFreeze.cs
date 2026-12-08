// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class MagicalFreeze : MonoBehaviour
{
    public GameObject EnemyStuff;
    public AudioSource FrozeEffect;

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "spiderMom")
        {
            if (!other.GetComponent<AI_MomSpider>().IsHit)
            {
                other.GetComponent<AI_MomSpider>().HitMom();
                if (!FrozeEffect.isPlaying)
                {
                    FrozeEffect.GetComponent<AudioSource>().Play();
                }
            }
        }

        if (other.gameObject.tag == "granny")
        {
            if (!EnemyStuff.GetComponent<EnemyController>().GrannyKilled && !EnemyStuff.GetComponent<EnemyController>().Granny.GetComponent<AI_Granny>().IsDying && !EnemyStuff.GetComponent<EnemyController>().Granny.GetComponent<AI_Granny>().CaughtPlayer)
            {
                EnemyStuff.GetComponent<EnemyController>().Granny.GetComponent<AI_Granny>().FrozenEnemy();
                if (!FrozeEffect.isPlaying)
                {
                    FrozeEffect.GetComponent<AudioSource>().Play();
                }
            }
        }

        if (other.gameObject.tag == "granpa")
        {
            if (!EnemyStuff.GetComponent<EnemyController>().GrandpaKilled && !EnemyStuff.GetComponent<EnemyController>().Grandpa.GetComponent<AI_Grandpa>().IsDying && !EnemyStuff.GetComponent<EnemyController>().Grandpa.GetComponent<AI_Grandpa>().CaughtPlayer)
            {
                EnemyStuff.GetComponent<EnemyController>().Grandpa.GetComponent<AI_Grandpa>().FrozenEnemy();
                if (!FrozeEffect.isPlaying)
                {
                    FrozeEffect.GetComponent<AudioSource>().Play();
                }
            }
        }

        if (other.gameObject.tag == "mom")
        {
            if (!EnemyStuff.GetComponent<EnemyController>().MomKilled)
            {
                if (!FrozeEffect.isPlaying)
                {
                    FrozeEffect.GetComponent<AudioSource>().Play();
                }
                EnemyStuff.GetComponent<EnemyController>().MomFroze();
            }
        }
    }

    private void Start()
    {
        EnemyStuff = GameObject.Find("EnemyController");
    }

    private void Update()
    {
        EnemyStuff = GameObject.Find("EnemyController");
    }
}