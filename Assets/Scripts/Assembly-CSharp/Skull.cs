// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class Skull : MonoBehaviour
{
    public float RayDis = 15f;
    public bool Attentive;
    public Transform Player;
    public float LookSpeed = 5f;
    public LayerMask LayerMasks;
    public Transform RayCast;
    public Animation Laugh;
    public bool AbleTo = true;

    private IEnumerator TimerAfterSkull()
    {
        yield return new WaitForSeconds(7f);
        AbleTo = true;
    }

    private void Update()
    {
        RayCast.LookAt(Player);

        RaycastHit hit;
        if (Physics.Raycast(RayCast.position, RayCast.forward, out hit, RayDis, LayerMasks))
        {
            if (hit.collider.gameObject.tag == "Player")
            {
                if (!Attentive && AbleTo)
                {
                    Attentive = true;
                    Laugh.Play("SkullLaugh");
                    GetComponent<AudioSource>().Play();
                    AbleTo = false;
                    StartCoroutine(TimerAfterSkull());
                }
            }
            else
            {
                Attentive = false;
            }
        }
        else
        {
            Attentive = false;
        }

        if (!Attentive)
        {
            return;
        }

        Vector3 direction = Player.position - transform.position;
        direction.y = 0f;
        if (direction != Vector3.zero)
        {
            Quaternion lookRot = Quaternion.LookRotation(direction);
            Quaternion localRot = transform.localRotation;
            Quaternion targetRot = Quaternion.Euler(localRot.eulerAngles.x, lookRot.eulerAngles.y, localRot.eulerAngles.z);
            transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRot, Time.deltaTime * LookSpeed);
        }
    }
}