// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class CompartmentItemSetup : MonoBehaviour
{
    public bool PlacedItemIn;
    public Transform RedirectPosition;
    public string[] SpecificTags;

    private void OnTriggerEnter(Collider other)
    {
        if (!PlacedItemIn)
        {
            if (other.gameObject.layer != LayerMask.NameToLayer("Item"))
            {
                return;
            }

            bool matched = false;
            foreach (string specificTag in SpecificTags)
            {
                if (other.gameObject.GetComponent<ItemSeedData>().itemName == specificTag)
                {
                    matched = true;
                }
            }

            if (matched)
            {
                PlacedItemIn = true;
                other.transform.SetParent(transform);
            }
            else
            {
                other.transform.position = RedirectPosition.position;
                other.transform.GetComponent<Rigidbody>().isKinematic = false;
            }
        }
    }

    private IEnumerator SetItOff()
    {
        yield return new WaitForSeconds(5f);
        PlacedItemIn = true;
    }

    private void Start()
    {
        StartCoroutine(SetItOff());
    }
}