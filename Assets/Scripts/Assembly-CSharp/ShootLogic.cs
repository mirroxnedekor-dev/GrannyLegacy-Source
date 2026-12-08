// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class ShootLogic : MonoBehaviour
{
    public GameObject Smoke;
    public GameObject SpawnImpact;
    public AudioClip ImpactS;
    public AudioClip ShootS;
    public Transform Player;
    public Transform Rotater;
    public Transform Spawner;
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
    public Transform SpineGrandpa;
    public GameObject BloodEffect;
    public WindowJumping WJ;
    public LayerMask LayersShoot;
    public GameObject ExplosionGas;
    public GameObject MelonBlown;
    public bool CanPlayerGetShoot = true;

    public void Shoot()
    {
        Shooting = true;
        Shot.Play();
        Instantiate(Smoke, Spawner.position, Spawner.rotation);
    }

    private void Update()
    {
        if (EC.Grandpa.GetComponent<AI_Grandpa>().IsShooting)
        {
            Vector3 direction = Player.transform.position - SpineGrandpa.position;
            if (direction.magnitude > 1e-05f)
            {
                direction /= direction.magnitude;
            }
            else
            {
                direction = Vector3.zero;
            }

            SpineGrandpa.TransformDirection(Vector3.forward);
            Quaternion targetRot = Quaternion.LookRotation(direction, Vector3.up);
            SpineGrandpa.rotation = Quaternion.Slerp(SpineGrandpa.rotation, targetRot, Time.deltaTime * 5f);
        }

        if (!Shooting)
        {
            Distance = 0f;
            return;
        }

        Distance += Time.deltaTime * ShootSpeed;
        Rotater.LookAt(Target);
        Debug.DrawRay(Rotater.position, Rotater.forward * Distance, new Color(0f, 1f, 0f, 1f));

        RaycastHit hit;
        if (Physics.Raycast(Rotater.position, Rotater.forward, out hit, Distance, LayersShoot))
        {
            if (EC.Grandpa.GetComponent<AI_Grandpa>().IsDying)
            {
                return;
            }

            if (hit.collider.gameObject.tag == "Player"
                && !WJ.IsJumping
                && !Status.Player.GetComponent<FallingHolder>().isFalling
                && !Status.Player.GetComponent<FallingHolder>().isLanding
                && !EC.Grandpa.GetComponent<AI_Grandpa>().IsDying
                && CanPlayerGetShoot)
            {
                Instantiate(Impactus, hit.point, Quaternion.identity);
                Instantiate(BloodEffect, hit.point, Quaternion.identity);
                AudioSource.PlayClipAtPoint(ImpactS, hit.point);
                Shooting = false;
                Status.NormalDeath();

                if (PlayerPrefs.GetInt("Granny") == 1)
                {
                    EC.Granny.GetComponent<AI_Granny>().StopAI();
                }
            }
            else if (hit.collider.gameObject.tag == "granny" && !Status.IsJumpscared)
            {
                Instantiate(BloodEffect, hit.point, Quaternion.identity);
                AudioSource.PlayClipAtPoint(ImpactS, hit.point);
                Shooting = false;
                EC.GrannyDeathS();
            }
            else if (hit.collider.gameObject.name == "RobotProtect")
            {
                hit.collider.GetComponent<AI_RobotEnemy>().KillRobot();
                Instantiate(SpawnImpact, hit.point, Quaternion.identity);
                AudioSource.PlayClipAtPoint(ImpactS, hit.point);
                Shooting = false;
            }
            else if (hit.collider.gameObject.name == "Cowleg")
            {
                hit.collider.GetComponent<CowlegRuin>().RuinMeat();
                Instantiate(SpawnImpact, hit.point, Quaternion.identity);
                AudioSource.PlayClipAtPoint(ImpactS, hit.point);
            }
            else if (hit.collider.gameObject.GetComponent<ItemSeedData>() && hit.collider.gameObject.GetComponent<ItemSeedData>().itemName == "Gas")
            {
                Instantiate(ExplosionGas, hit.collider.transform.position, hit.collider.transform.rotation);
                Destroy(hit.collider.gameObject);
            }
            else if (hit.collider.gameObject.GetComponent<ItemSeedData>() && hit.collider.gameObject.GetComponent<ItemSeedData>().itemName == "Melon")
            {
                MelonBlown.transform.position = hit.collider.gameObject.transform.position;
                MelonBlown.transform.rotation = hit.collider.gameObject.transform.rotation;
                MelonBlown.SetActive(true);
                Destroy(hit.collider.gameObject);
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

            Debug.Log(hit.collider.gameObject.name);
        }
    }
}