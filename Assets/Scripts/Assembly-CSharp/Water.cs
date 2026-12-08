// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class Water : MonoBehaviour
{
    public float XSpeed = 0.5f;
    public float YSpeed = 0.5f;
    public float OffsetX = 1f;
    public float OffsetY = 1f;
    public AudioClip WaterSplash;
    public Renderer WaterM;

    private void Update()
    {
        OffsetY += Time.deltaTime * YSpeed;
        OffsetX += Time.deltaTime * XSpeed;

        if (WaterM != null)
        {
            Material mat = WaterM.material;
            if (mat != null)
            {
                Vector2 offset = new Vector2(OffsetX, OffsetY);
                if (mat.HasProperty("_MainTex"))
                {
                    mat.SetTextureOffset("_MainTex", offset);
                }
                if (mat.HasProperty("_BumpMap"))
                {
                    mat.SetTextureOffset("_BumpMap", offset);
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Item") || other.gameObject.tag == "arrow")
        {
            AudioSource.PlayClipAtPoint(WaterSplash, other.transform.position);
        }

        if (other.gameObject.name == "HatchSpiderCellar")
        {
            AudioSource.PlayClipAtPoint(WaterSplash, other.transform.position);
        }
    }
}