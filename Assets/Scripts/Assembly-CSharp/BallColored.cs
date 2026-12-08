// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class BallColored : MonoBehaviour
{
    public Color[] RandomColor;

    private void Start()
    {
        GetComponent<Renderer>().material.color = RandomColor[Random.Range(0, RandomColor.Length)];
    }
}