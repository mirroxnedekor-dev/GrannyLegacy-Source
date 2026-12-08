// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class SnowManLogic : MonoBehaviour
{
    public bool WithinArea;
    public AudioSource StareSound;
    public Transform SnowManHead;
    public Transform Player;
    public float RotateSpeed = 10f;
    public Coroutine DC;

    private IEnumerator DeactivateSnowManStare()
    {
        yield return new WaitForSeconds(0.7f);
        WithinArea = false;
        DC = null;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player" && WithinArea)
        {
            if (DC != null)
            {
                StopCoroutine(DC);
            }

            DC = StartCoroutine(DeactivateSnowManStare());
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            if (!WithinArea)
            {
                WithinArea = true;
                StareSound.Play();
            }
            else
            {
                if (DC != null)
                {
                    StopCoroutine(DC);
                }

                DC = StartCoroutine(DeactivateSnowManStare());
            }
        }
    }

    private void Update()
    {
        if (WithinArea)
        {
            Vector3 direction = Player.position - SnowManHead.position;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion lookRot = Quaternion.LookRotation(direction, Vector3.up);
                Quaternion currentRot = SnowManHead.rotation;
                Quaternion targetRot = Quaternion.Euler(currentRot.eulerAngles.x, lookRot.eulerAngles.y, currentRot.eulerAngles.z);
                SnowManHead.rotation = Quaternion.Slerp(SnowManHead.rotation, targetRot, Time.deltaTime * RotateSpeed);
            }
        }
    }
}