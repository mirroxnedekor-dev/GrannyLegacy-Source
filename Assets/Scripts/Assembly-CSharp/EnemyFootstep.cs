// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class EnemyFootstep : MonoBehaviour
{
    public AudioSource FeetSource;
    public AudioClip[] House;
    public AudioClip[] Grass;
    public AudioClip[] Water;
    public float CurrentGround = 1f;
    public float RayDistance = 1.5f;
    public bool InWater;

    public void SoundEffectStep()
    {
        if (CurrentGround == 1f)
        {
            FeetSource.PlayOneShot(House[Random.Range(0, House.Length)]);
        }
        else if (CurrentGround == 2f)
        {
            FeetSource.PlayOneShot(Grass[Random.Range(0, Grass.Length)]);
        }
        else if (CurrentGround == 3f)
        {
            FeetSource.PlayOneShot(Water[Random.Range(0, Water.Length)]);
        }
    }

    private void Start()
    {
        InWater = false;
    }

    private void Update()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.down, out hit, RayDistance))
        {
            if (hit.collider.CompareTag("grus"))
            {
                CurrentGround = 2f;
                return;
            }
            if (hit.collider.CompareTag("water"))
            {
                CurrentGround = 3f;
                return;
            }
            if (hit.collider.CompareTag("golv"))
            {
                if (!InWater)
                {
                    CurrentGround = 1f;
                    return;
                }
                CurrentGround = 3f;
                return;
            }
            if (hit.collider.gameObject.CompareTag("Noice"))
            {
                if (!InWater)
                {
                    CurrentGround = 1f;
                    return;
                }
                CurrentGround = 3f;
                return;
            }
        }
    }
}