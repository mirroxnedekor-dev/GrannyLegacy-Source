// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class PushSecretDoorTrigger : MonoBehaviour
{
    public bool IsClose;
    public Animation PushDoor;
    public bool CanPush;

    public void ClickButton()
    {
        StartCoroutine(OpenLittle());
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            IsClose = false;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            IsClose = true;
        }
    }

    public IEnumerator OpenLittle()
    {
        PushDoor.Play("SecretDoorOpenLittle");
        yield return new WaitForSeconds(0.2f);
        CanPush = true;
    }

    private void Update()
    {
        if (IsClose && CanPush)
        {
            PushDoor.Play("SecretDoorOpen");
            Destroy(gameObject);
        }
    }
}