// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using UnityEngine.Animations;

public class SelfDestructGlow : MonoBehaviour
{
    public ParentConstraint PC;

    private void Update()
    {
        if (PC == null)
        {
            Destroy(gameObject);
            return;
        }

        if (PC.sourceCount > 0)
        {
            ConstraintSource source = PC.GetSource(0);
            if (source.sourceTransform != null && source.sourceTransform.gameObject.activeInHierarchy)
            {
                return;
            }

            if (source.sourceTransform != null)
            {
                source.sourceTransform.gameObject.GetComponent<RainbowGlowCheck>().IsActive = false;
            }
        }

        Destroy(gameObject);
    }
}