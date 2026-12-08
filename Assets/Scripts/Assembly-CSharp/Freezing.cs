// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using System.Collections;

public class Freezing : MonoBehaviour
{
    public bool Prepared;
    public bool Triggerd;
    public Renderer FreezeTrap;
    public Texture2D ReadyToFreeze;
    public Texture2D OldText;
    public ParticleSystem FrozeEffect;
    public GameObject ScEFF;
    public GameObject EnemyStuff;

    private IEnumerator WaitRetagged()
    {
        Destroy(gameObject.GetComponent<ItemSeedData>());
        yield return new WaitForSeconds(5f);
        gameObject.AddComponent<ItemSeedData>();
        gameObject.GetComponent<ItemSeedData>().itemName = "FreezeTrap";
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "golv"
            || other.gameObject.tag == "grus"
            || other.gameObject.tag == "Noice")
        {
            if (!Prepared)
            {
                Prepared = true;
                FreezeTrap.material.mainTexture = ReadyToFreeze;
                gameObject.layer = LayerMask.NameToLayer("Default");
            }
        }

        if (!Prepared || Triggerd)
        {
            return;
        }

        if (other.gameObject.tag == "Player")
        {
            if (!ScEFF.GetComponent<ScreenEffects>().Frozen)
            {
                Triggerd = true;
                FrozeEffect.Play();
                FrozeEffect.GetComponent<AudioSource>().Play();
                FreezeTrap.material.mainTexture = OldText;
                gameObject.layer = LayerMask.NameToLayer("Item");
                ScEFF.GetComponent<ScreenEffects>().FrozePlayer();
                StartCoroutine(WaitRetagged());
                return;
            }
        }

        if (other.gameObject.tag == "spiderMom")
        {
            Triggerd = true;
            FrozeEffect.Play();
            FrozeEffect.GetComponent<AudioSource>().Play();
            FreezeTrap.material.mainTexture = OldText;

            if (!other.GetComponent<AI_MomSpider>().IsHit)
            {
                other.GetComponent<AI_MomSpider>().HitMom();
            }

            gameObject.layer = LayerMask.NameToLayer("Item");
            StartCoroutine(WaitRetagged());
            return;
        }

        if (other.gameObject.tag == "granny")
        {
            Triggerd = true;
            FrozeEffect.Play();
            FrozeEffect.GetComponent<AudioSource>().Play();
            FreezeTrap.material.mainTexture = OldText;

            if (!EnemyStuff.GetComponent<EnemyController>().GrannyKilled
                && !EnemyStuff.GetComponent<EnemyController>().Granny.GetComponent<AI_Granny>().IsDying
                && !EnemyStuff.GetComponent<EnemyController>().Granny.GetComponent<AI_Granny>().CaughtPlayer)
            {
                EnemyStuff.GetComponent<EnemyController>().Granny.GetComponent<AI_Granny>().FrozenEnemy();
            }

            gameObject.layer = LayerMask.NameToLayer("Item");
            StartCoroutine(WaitRetagged());
            return;
        }

        if (other.gameObject.tag == "granpa" || other.gameObject.name == "GranpaParent")
        {
            Triggerd = true;
            FrozeEffect.Play();
            FrozeEffect.GetComponent<AudioSource>().Play();
            FreezeTrap.material.mainTexture = OldText;

            if (!EnemyStuff.GetComponent<EnemyController>().GrandpaKilled
                && !EnemyStuff.GetComponent<EnemyController>().Grandpa.GetComponent<AI_Grandpa>().IsDying
                && !EnemyStuff.GetComponent<EnemyController>().Grandpa.GetComponent<AI_Grandpa>().CaughtPlayer)
            {
                EnemyStuff.GetComponent<EnemyController>().Grandpa.GetComponent<AI_Grandpa>().FrozenEnemy();
            }

            gameObject.layer = LayerMask.NameToLayer("Item");
            StartCoroutine(WaitRetagged());
            return;
        }

        if (other.gameObject.tag == "mom")
        {
            if (!EnemyStuff.GetComponent<EnemyController>().MomKilled)
            {
                Triggerd = true;
                FrozeEffect.Play();
                FrozeEffect.GetComponent<AudioSource>().Play();
                FreezeTrap.material.mainTexture = OldText;
                EnemyStuff.GetComponent<EnemyController>().MomFroze();
                gameObject.layer = LayerMask.NameToLayer("Item");
                StartCoroutine(WaitRetagged());
            }
        }
    }

    private void Start()
    {
        ScEFF = GameObject.Find("ScreenEffects");
        EnemyStuff = GameObject.Find("EnemyController");
    }

    private void Update()
    {
        ScEFF = GameObject.Find("ScreenEffects");
        EnemyStuff = GameObject.Find("EnemyController");
    }
}