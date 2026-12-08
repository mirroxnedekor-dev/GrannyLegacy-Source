// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class SlidePlateFog : MonoBehaviour
{
    public Shader ShaderSwitch;
    public Shader ShaderReturn;
    public Color SwitchColor1;
    public Color SwitchColor2;

    private void Start()
    {
        if (PlayerPrefs.GetInt("Diff") == 4)
        {
            GetComponent<Renderer>().material.shader = ShaderSwitch;
            GetComponent<Renderer>().material.color = SwitchColor1;
        }
        else if (PlayerPrefs.GetInt("Diff") == 5)
        {
            GetComponent<Renderer>().material.shader = ShaderSwitch;
            GetComponent<Renderer>().material.color = SwitchColor2;
        }
    }

    public void SwitchBack()
    {
        GetComponent<Renderer>().material.shader = ShaderReturn;
        GetComponent<Renderer>().material.color = new Color(1f, 1f, 1f, 1f);
    }
}