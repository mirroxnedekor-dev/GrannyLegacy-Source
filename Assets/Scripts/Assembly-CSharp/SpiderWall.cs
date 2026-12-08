// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class SpiderWall : MonoBehaviour
{
    public Animation Anim;
    public GameObject FootStepAudio;
    public Transform[] TravelingPoints;
    public Transform CurrentPoint;
    public float WalkSpeed = 2f;
    public float RotationSpeed = 8f;
    public float IdleTimeMin = 1f;
    public float IdleTimeMax = 3f;
    public bool isWalking;
    public float idleTimer;
    public float idleTargetTime;
    public GameObject DeadBodySpider;

    public void DeathInitiates()
    {
        DeadBodySpider.SetActive(true);
        DeadBodySpider.transform.parent = null;
        gameObject.SetActive(false);
    }

    public void DecideOnrandomPoint()
    {
        CurrentPoint = TravelingPoints[Random.Range(0, TravelingPoints.Length)];
        isWalking = true;
    }

    public void IdleStatus()
    {
        Anim.CrossFade("spiderIdle");
        FootStepAudio.SetActive(false);
        idleTimer += Time.deltaTime;
        if (idleTimer >= idleTargetTime)
        {
            DecideOnrandomPoint();
        }
    }

    private void Start()
    {
        DecideOnrandomPoint();
    }

    private void Update()
    {
        if (!isWalking)
        {
            IdleStatus();
            return;
        }

        Anim.CrossFade("spiderRun");
        FootStepAudio.SetActive(true);
        transform.position = Vector3.MoveTowards(transform.position, CurrentPoint.position, WalkSpeed * Time.deltaTime);

        Vector3 direction = CurrentPoint.position - transform.position;
        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(direction, transform.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * RotationSpeed);
        }

        if (Vector3.Distance(transform.position, CurrentPoint.position) < 0.01f)
        {
            isWalking = false;
            idleTimer = 0f;
            idleTargetTime = Random.Range(IdleTimeMin, IdleTimeMax);
        }
    }
}