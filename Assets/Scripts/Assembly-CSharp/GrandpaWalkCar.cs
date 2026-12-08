// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class GrandpaWalkCar : MonoBehaviour
{
    public float CurrentWalkV = 31.81f;
    public float MaxWalkReach = 123.42f;
    public float SpeedWalkThere = 15.0f;
    public Animation Anim;

    private void Start()
    {
        Anim.Play("Grandpa_Wander");
    }

    private void Update()
    {
        Anim["Grandpa_Wander"].speed = 1.7f;
        transform.localPosition = new Vector3(CurrentWalkV, -52.24f, -9.84f);
        CurrentWalkV += Time.deltaTime * SpeedWalkThere;
    }
}