// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class FurnitureUnit : MonoBehaviour
{
    public Vector3 InitialPosition;
    public Quaternion InitialRotation;
    public bool WithRigidbody;

    public void CleanUpFurniture()
    {
        transform.position = InitialPosition;
        transform.rotation = InitialRotation;

        if (!WithRigidbody)
        {
            gameObject.layer = LayerMask.NameToLayer("Moves");
            return;
        }

        GetComponent<Rigidbody>().isKinematic = true;
        GetComponent<TriggerFall>().Fell = false;
    }

    private void Start()
    {
        InitialPosition = transform.position;
        InitialRotation = transform.rotation;
    }
}