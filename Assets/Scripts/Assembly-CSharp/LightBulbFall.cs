// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class LightBulbFall : MonoBehaviour
{
    public bool Fell;
    public AudioClip LightOver;
    public Renderer Renderer;
    public Color ShutdownColor;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "GarageDoorDel3" && !Fell)
        {
            Fell = true;
            AudioSource.PlayClipAtPoint(LightOver, transform.position);
            Renderer.materials[1].color = ShutdownColor;
            GetComponent<Rigidbody>().isKinematic = false;
        }
    }
}