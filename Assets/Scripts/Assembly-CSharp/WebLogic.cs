// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class WebLogic : MonoBehaviour
{
    public Animation Anim;
    public float ValueWeb = 0.28356701f;
    public Transform WebT;
    public float RemoveSpeed = 0.029999999f;
    public AudioClip RemoveSound;
    public GameObject Player;

    public void RemoveAttempt()
    {
        ValueWeb -= Time.deltaTime * RemoveSpeed;
    }

    private void Update()
    {
        if (!Anim.isPlaying)
        {
            WebT.localScale = new Vector3(ValueWeb, 0.32825f, 0.28356701f);

            if (ValueWeb < 0f)
            {
                Player = GameObject.Find("Player");
                Player.GetComponent<MobileFPS>().InWeb = false;
                AudioSource.PlayClipAtPoint(RemoveSound, transform.position);
                Destroy(Anim.gameObject);
            }
        }
    }
}