// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class CarSensor : MonoBehaviour
{
    public CarManager Car;
    public bool Front;
    public GameObject NoiseObj1;
    public GameObject NoiseObj2;

    private void OnTriggerEnter(Collider Obj)
    {
        if (Obj.gameObject.name == "RustyCar")
        {
            if (Front)
            {
                Instantiate(NoiseObj1, transform.position, transform.rotation);
                Instantiate(NoiseObj2, transform.position, transform.rotation);
                Car.HitWall();
            }
            else
            {
                Instantiate(NoiseObj1, transform.position, transform.rotation);
                Car.HitBack();
            }
        }
    }
}