// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class NoisyDrop : MonoBehaviour
{
    public GameObject[] OtherNoises;
    public string AppliedTagName;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "golv" || other.gameObject.tag == "grus" || other.gameObject.tag == "water" || other.gameObject.tag == "Noice")
        {
            GetComponent<Rigidbody>().isKinematic = true;
        }
    }

    private void Start()
    {
        OtherNoises = GameObject.FindGameObjectsWithTag(AppliedTagName);
        foreach (GameObject gameObject in OtherNoises)
        {
            if (gameObject != base.gameObject)
            {
                Destroy(gameObject);
            }
        }
    }
}