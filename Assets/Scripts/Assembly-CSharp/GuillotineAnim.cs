// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class GuillotineAnim : MonoBehaviour
{
    public Animation anim;
    public GameObject Gj;
    public AudioClip SoundGuillotine;
    public GameObject CutArea;
    public GameObject NoiseOBJ;

    public void Start1()
    {
        Instantiate(NoiseOBJ, CutArea.transform.position, CutArea.transform.rotation);
        AudioSource.PlayClipAtPoint(SoundGuillotine, Gj.transform.position);
        anim.Play("giljotinOn");
        StartCoroutine(WaitForAnimationEnd1());
    }

    public IEnumerator WaitForAnimationEnd1()
    {
        yield return new WaitForSeconds(anim.GetClip("giljotinOn").length);
        CutArea.SetActive(true);
    }
}