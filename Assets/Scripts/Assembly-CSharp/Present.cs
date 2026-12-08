// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class Present : MonoBehaviour
{
    public bool Fading;
    public float SpeedFadeDown = 0.05f;
    public Renderer RendererPresent;
    public ParticleSystem UnwrapEffects;
    public AudioSource OpenPackageSound;
    public float AlphaColorValue = 1f;

    public void UnwrapGift()
    {
        gameObject.name = "GiftUnwrapping";
        Fading = true;
        UnwrapEffects.Play();
        OpenPackageSound.Play();
    }

    private void Update()
    {
        Color color = RendererPresent.material.color;
        color.a = AlphaColorValue;
        RendererPresent.material.color = color;

        if (Fading)
        {
            AlphaColorValue -= Time.deltaTime * SpeedFadeDown;
        }

        if (AlphaColorValue < 0.1f)
        {
            GetComponent<Collider>().enabled = false;
        }

        if (AlphaColorValue < -1f)
        {
            Destroy(gameObject);
        }
    }
}