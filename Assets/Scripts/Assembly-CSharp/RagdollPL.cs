// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class RagdollPL : MonoBehaviour
{
    public AudioClip[] Sounds;
    public AudioClip GrusFall;
    public AudioClip Water;
    public bool OnlyOnce;
    public float TimesDropped;
    public bool CanWater;
    public bool Stopped;
    public bool DestroyOnSound;
    public bool WaterDes;
    public bool LookCamVal = true;
    public GameObject CameraPlayer;
    public GameObject ManagerPL;
    public GameObject RagdollParent;
    public Vector3 ImpactDirection = Vector3.back;
    public Rigidbody NeckRigidbody;
    public Rigidbody MainBodyRigidbody;
    public float NeckDrag = 1.5f;
    public float DownDrag = 3f;
    public float GrannyForce = 2f;
    public float GrandpaForce = 5f;
    public float NormalForce = 2.5f;
    public float HowManyBumps;
    public float MaxBumps = 2f;
    public float NeckBounceForce = 3f;
    public float BodyBounceForce = 2.5f;
    public Transform InitialPositionCam;
    public float CamMoveDuration = 0.35f;
    public Transform RagdollTransform;
    public GameObject ElectricSparkles;

    private IEnumerator DestroyTimer()
    {
        yield return new WaitForSeconds(0.1f);
        LookCamVal = false;
        yield return new WaitForSeconds(7f);
        Destroy(RagdollParent);
    }

    public void ImpactBodyFloor()
    {
        if (HowManyBumps < MaxBumps)
        {
            NeckRigidbody.isKinematic = false;
            NeckRigidbody.velocity = Vector3.zero;
            NeckRigidbody.angularVelocity = Vector3.zero;

            Vector3 forward = (RagdollParent != null ? RagdollParent.transform : transform).forward;
            Vector3 forceDir = (forward * 0.2f + Vector3.up * 0.4f).normalized;
            NeckRigidbody.AddForce(forceDir * NeckBounceForce, ForceMode.Impulse);

            Vector3 randomTorque = new Vector3(
                Random.Range(-1.5f, 1.5f),
                Random.Range(-0.5f, 0.5f),
                Random.Range(-1.5f, 1.5f)
            ) * NeckBounceForce * 0.5f;
            NeckRigidbody.AddTorque(randomTorque, ForceMode.Impulse);

            NeckRigidbody.AddTorque(Vector3.Cross(forward, Vector3.up) * NeckBounceForce * 0.75f, ForceMode.Impulse);
            HowManyBumps += 1f;
        }
    }

    public void LookAt(Transform target)
    {
        Vector3 direction = target.position - RagdollParent.transform.position;
        direction.y = 0f;
        RagdollParent.transform.rotation = Quaternion.LookRotation(direction);
    }

    private IEnumerator MoveCamToInitial()
    {
        Vector3 startPos = CameraPlayer.transform.position;
        float t = 0f;

        while (t < CamMoveDuration)
        {
            t += Time.deltaTime;
            float lerp = Mathf.Clamp01(t / CamMoveDuration);
            CameraPlayer.transform.position = Vector3.Lerp(startPos, InitialPositionCam.position, lerp);
            yield return null;
        }

        CameraPlayer.transform.position = InitialPositionCam.position;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "water")
        {
            Stopped = true;
            if (WaterDes)
            {
                gameObject.AddComponent<DestroyTimer>();
                GetComponent<DestroyTimer>().TimeW = 15f;
            }
        }
        else if (other.gameObject.tag == "golv")
        {
            if (Stopped)
            {
                return;
            }

            if (OnlyOnce)
            {
                if (TimesDropped != 0f)
                {
                    return;
                }

                PlayRandomSound();
                if (DestroyOnSound)
                {
                    gameObject.AddComponent<DestroyTimer>();
                }

                gameObject.transform.parent.gameObject.layer = LayerMask.NameToLayer("Door");
                TimesDropped = 1f;
            }
            else
            {
                if (DestroyOnSound)
                {
                    gameObject.AddComponent<DestroyTimer>();
                }

                PlayRandomSound();
                ImpactBodyFloor();
            }
        }
        else if (other.gameObject.tag == "grus")
        {
            if (Stopped)
            {
                return;
            }

            if (OnlyOnce)
            {
                if (TimesDropped != 0f)
                {
                    return;
                }

                GetComponent<AudioSource>().PlayOneShot(GrusFall);
                if (DestroyOnSound)
                {
                    gameObject.AddComponent<DestroyTimer>();
                }

                gameObject.transform.parent.gameObject.layer = LayerMask.NameToLayer("Door");
                TimesDropped = 1f;
            }
            else
            {
                if (DestroyOnSound)
                {
                    gameObject.AddComponent<DestroyTimer>();
                }

                GetComponent<AudioSource>().PlayOneShot(GrusFall);
                ImpactBodyFloor();
            }
        }
        else if (other.gameObject.tag == "Noice")
        {
            if (Stopped)
            {
                return;
            }

            if (OnlyOnce)
            {
                if (TimesDropped != 0f)
                {
                    return;
                }

                PlayRandomSound();
                if (DestroyOnSound)
                {
                    gameObject.AddComponent<DestroyTimer>();
                    GetComponent<DestroyTimer>().TimeW = 15f;
                }

                gameObject.transform.parent.gameObject.layer = LayerMask.NameToLayer("Door");
                TimesDropped = 1f;
            }
            else
            {
                if (DestroyOnSound)
                {
                    gameObject.AddComponent<DestroyTimer>();
                }

                PlayRandomSound();
                ImpactBodyFloor();
            }
        }
        else if (other.gameObject.tag == "resetfloor")
        {
        }
    }

    public void PlayRandomSound()
    {
        if (Sounds.Length != 0)
        {
            int index = Random.Range(0, Sounds.Length);
            GetComponent<AudioSource>().PlayOneShot(Sounds[index]);
        }
    }

    private void Start()
    {
        ManagerPL = GameObject.Find("PlayerManage");
        StartCoroutine(DestroyTimer());

        PlayerStatus playerStatus = ManagerPL.GetComponent<PlayerStatus>();
        Transform camPivot = playerStatus.Player.GetComponent<MobileFPS>().CamPivot.transform;

        GameObject staffGrandpa = GameObject.Find("StaffGrandpa");
        if (staffGrandpa != null && staffGrandpa.activeSelf && playerStatus.LookAtGrandpa)
        {
            NeckBounceForce = 25f;
            NeckDrag = 15f;
            ElectricSparkles.SetActive(true);
            CameraPlayer.GetComponent<Animation>().Play("playerElectric");
        }

        if (CameraPlayer != null && camPivot != null)
        {
            CameraPlayer.transform.position = camPivot.position;
            CameraPlayer.transform.rotation = camPivot.rotation;
        }

        if (playerStatus.LookAtGranny)
        {
            if (GameObject.Find("GrannyHeadPos") != null)
            {
            }
        }
        else if (playerStatus.LookAtGrandpa)
        {
            if (GameObject.Find("GranpaHeadPos") != null)
            {
            }
        }

        if (InitialPositionCam != null && CameraPlayer != null)
        {
            StartCoroutine(MoveCamToInitial());
        }

        StartCoroutine(DestroyTimer());

        if (NeckRigidbody != null)
        {
            float force;
            if (playerStatus.LookAtGrandpa)
            {
                force = GrandpaForce;
            }
            else if (playerStatus.LookAtGranny)
            {
                force = GrannyForce;
            }
            else if (playerStatus.LookAtSpider)
            {
                force = GrannyForce;
            }
            else
            {
                force = NormalForce;
            }

            Vector3 forceVec = (-ImpactDirection.normalized * force * NeckDrag) + (Vector3.down * DownDrag);
            NeckRigidbody.AddForce(forceVec, ForceMode.Impulse);
        }
    }

    private void Update()
    {
        ManagerPL = GameObject.Find("PlayerManage");
    }
}