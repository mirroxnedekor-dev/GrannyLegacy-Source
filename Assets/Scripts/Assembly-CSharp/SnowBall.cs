// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class SnowBall : MonoBehaviour
{
    public GameObject SnowMan;
    public GameObject SnowBallDestructEffect;
    public AudioClip[] Clips;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            SnowMan.GetComponent<SnowManAI>().HitSnowBall();
        }

        int index = Random.Range(0, Clips.Length);
        SnowBallDestructEffect.GetComponent<AudioSource>().clip = Clips[index];
        SnowBallDestructEffect.SetActive(true);
        SnowBallDestructEffect.GetComponent<AudioSource>().Play();
        SnowBallDestructEffect.transform.parent = null;
        Destroy(gameObject);
    }

    private void Start()
    {
        SnowMan = GameObject.Find("SnowManAI");
    }
}