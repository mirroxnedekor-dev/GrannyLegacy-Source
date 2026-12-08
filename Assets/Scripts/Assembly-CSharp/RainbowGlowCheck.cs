// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using UnityEngine.Animations;

public class RainbowGlowCheck : MonoBehaviour
{
    public GameObject RainbowGlow;
    public string ItemColoredPref;
    public bool OnlyParent;
    public bool IsActive;

    private void Update()
    {
        if (PlayerPrefs.GetInt(ItemColoredPref) == 10 && !IsActive)
        {
            if (OnlyParent)
            {
                IsActive = true;
                RainbowGlow.SetActive(true);
            }
            else
            {
                GameObject glow = Instantiate(RainbowGlow, transform.position, transform.rotation);
                ParentConstraint constraint = glow.GetComponent<ParentConstraint>();
                if (constraint != null && constraint.sourceCount > 0)
                {
                    ConstraintSource source = constraint.GetSource(0);
                    source.sourceTransform = transform;
                    source.weight = 1f;
                    constraint.SetSource(0, source);
                    constraint.constraintActive = true;
                    constraint.locked = true;
                }

                IsActive = true;
            }
        }
    }
}