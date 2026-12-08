// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using UnityEngine.Video;

public class TVHandler : MonoBehaviour
{
    public VideoPlayer videop;
    public VideoClip[] videos;
    public bool canEndProcess;
    public Transform TV;

    private void Start()
    {
        if (!canEndProcess)
        {
            videop.clip = videos[Random.Range(0, videos.Length)];
            videop.enabled = true;
            videop.Play();

            GameObject obj = GameObject.Find("TVWatch(Clone)");
            if (obj != null && obj != TV.gameObject)
            {
                Destroy(obj);
            }

            canEndProcess = true;
        }
    }

    private void Update()
    {
        if (canEndProcess)
        {
            if (TV.gameObject.GetComponent<AudioSource>().isPlaying)
            {
            }
        }
    }
}