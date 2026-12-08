// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class ItemSetAsChild : MonoBehaviour
{
    public bool PlacedItemIn;
    public bool CodeOnly;
    public Animation Anim;
    public AnimationClip CloseDoor;

    private void OnTriggerEnter(Collider other)
    {
        if (!PlacedItemIn)
        {
            if (other.gameObject.layer == LayerMask.NameToLayer("Item"))
            {
                if (!CodeOnly)
                {
                    PlacedItemIn = true;
                    other.transform.SetParent(transform);
                }
                else if (other.gameObject.GetComponent<ItemSeedData>().itemName == "Code")
                {
                    PlacedItemIn = true;
                    other.transform.SetParent(Anim.gameObject.transform);
                    Anim.Play(CloseDoor.name);
                }
            }
        }
    }

    private IEnumerator SetItOff()
    {
        yield return new WaitForSeconds(5f);
        PlacedItemIn = true;
        if (CodeOnly)
        {
            Anim.Play(CloseDoor.name);
        }
    }

    private void Start()
    {
        StartCoroutine(SetItOff());
    }
}