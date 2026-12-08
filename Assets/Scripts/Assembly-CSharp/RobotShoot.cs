// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class RobotShoot : MonoBehaviour
{
    public GameObject Smoke;
    public GameObject SpawnImpact;
    public AudioClip ImpactS;
    public AudioClip ShootS;
    public Transform Player;
    public Transform Rotater;
    public Transform Spawner;
    public Transform Spawner2;
    public float waiting;
    public float MaxWait;
    public float Distance;
    public Transform Target;
    public bool Shooting;
    public float ShootSpeed;
    public AudioSource Shot;
    public EnemyController EC;
    public PlayerStatus Status;
    public GameObject Impactus;
    public GameObject BloodEffect;
    public WindowJumping WJ;
    public LayerMask Masks;
    public AI_RobotEnemy AI;

    public void Shoot()
    {
        Shooting = true;
        Shot.Play();
        Instantiate(Smoke, Spawner.position, Spawner.rotation);
        Instantiate(Smoke, Spawner2.position, Spawner2.rotation);
    }

    private void Update()
    {
        if (!Shooting)
        {
            Distance = 0f;
            return;
        }

        Distance += Time.deltaTime * ShootSpeed;
        Rotater.LookAt(Target);
        Debug.DrawRay(Rotater.position, Rotater.forward * Distance, new Color(0f, 1f, 0f, 1f));

        RaycastHit hit;
        if (Physics.Raycast(Rotater.position, Rotater.forward, out hit, Distance, Masks))
        {
            if (hit.collider.gameObject.tag == "Player"
                && !WJ.IsJumping
                && !Status.IsJumpscared
                && !Status.Player.GetComponent<FallingHolder>().isFalling
                && !Status.Player.GetComponent<FallingHolder>().isLanding)
            {
                Instantiate(SpawnImpact, hit.point, Quaternion.identity);
                Instantiate(Impactus, hit.point, Quaternion.identity);
                Instantiate(BloodEffect, hit.point, Quaternion.identity);
                AudioSource.PlayClipAtPoint(ImpactS, hit.point);
                Shooting = false;
                Status.NormalDeath();
                AI.Agent.enabled = false;
                AI.GetComponent<AudioSource>().mute = true;
                StartCoroutine(WaitTimer());

                if (PlayerPrefs.GetInt("Granny") == 1)
                {
                    EC.Granny.GetComponent<AI_Granny>().StopAI();
                }

                if (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2)
                {
                    EC.Grandpa.GetComponent<AI_Grandpa>().StopAI();
                }
            }
            else if (hit.collider.gameObject.tag == "granny" && !Status.IsJumpscared)
            {
                Instantiate(SpawnImpact, hit.point, Quaternion.identity);
                AudioSource.PlayClipAtPoint(ImpactS, hit.point);
                Shooting = false;
                Instantiate(BloodEffect, hit.point, Quaternion.identity);
                EC.GrannyDeathS();
            }
            else if (hit.collider.gameObject.tag == "granpa" && !Status.IsJumpscared)
            {
                Instantiate(SpawnImpact, hit.point, Quaternion.identity);
                AudioSource.PlayClipAtPoint(ImpactS, hit.point);
                Shooting = false;
                Instantiate(BloodEffect, hit.point, Quaternion.identity);
                EC.GrandpaDeathS();
            }
            else
            {
                Instantiate(SpawnImpact, hit.point, Quaternion.identity);
                Rigidbody rb = hit.collider.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.AddForce(Rotater.forward * 20f, ForceMode.Impulse);
                }

                AudioSource.PlayClipAtPoint(ImpactS, hit.point);
                Shooting = false;
            }
        }
    }

    private IEnumerator WaitTimer()
    {
        yield return new WaitForSeconds(23f);
        AI.transform.position = AI.Spawn.position;
        AI.Agent.enabled = true;
        AI.GetComponent<AudioSource>().mute = false;
    }
}