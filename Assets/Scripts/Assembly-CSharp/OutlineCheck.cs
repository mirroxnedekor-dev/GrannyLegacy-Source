// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class OutlineCheck : MonoBehaviour
{
    public string StringSparkName = "ParticleFX_Sparkle";
    public bool CaseLet = true;

    private void Start()
    {
        int outlines = PlayerPrefs.GetInt("Outlines", 0);

        if (RenderSettings.fog
            || PlayerPrefs.GetInt("Diff", 0) == 3
            || PlayerPrefs.GetInt("Diff", 0) == 4
            || PlayerPrefs.GetInt("Diff", 0) == 5
            || PlayerPrefs.GetInt("Dark", 0) == 1
            || outlines == 0
            || PlayerPrefs.GetInt("FlashLightIsOn", 0) == 1)
        {
            return;
        }

        Outline outline = gameObject.AddComponent<Outline>();
        outline.OutlineMode = Outline.Mode.OutlineVisible;

        if (outlines == 1)
        {
            outline.OutlineColor = new Color(1f, 0.8973287f, 0.5424528f, 1f);
        }
        else if (outlines == 2)
        {
            outline.OutlineColor = new Color(1f, 0.3328298f, 0.08962262f, 1f);
        }
        else if (outlines == 3)
        {
            outline.OutlineColor = new Color(1f, 0f, 0f, 1f);
        }
        else if (outlines == 4)
        {
            outline.OutlineColor = new Color(1f, 0f, 0.6072798f, 1f);
        }
        else if (outlines == 5)
        {
            outline.OutlineColor = new Color(0.3638368f, 0f, 1f, 1f);
        }
        else if (outlines == 6)
        {
            outline.OutlineColor = new Color(0.008893013f, 0f, 1f, 1f);
        }
        else if (outlines == 7)
        {
            outline.OutlineColor = new Color(0f, 0.9360785f, 1f, 1f);
        }
        else if (outlines == 8)
        {
            outline.OutlineColor = new Color(0.1550374f, 0.490566f, 0.1708269f, 1f);
        }
        else if (outlines == 9)
        {
            outline.OutlineColor = new Color(0.7721193f, 1f, 0.2971698f, 1f);
        }
        else if (outlines == 10)
        {
            outline.OutlineColor = new Color(0f, 0f, 0f, 1f);
        }

        outline.OutlineWidth = 2.0f;

        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            string childName = child.name;
            string targetName = StringSparkName;

            bool matches = CaseLet
                ? childName.ToLower().StartsWith(targetName.ToLower())
                : childName.StartsWith(targetName);

            if (matches && child != null)
            {
                Destroy(child.gameObject);
            }
        }
    }
}