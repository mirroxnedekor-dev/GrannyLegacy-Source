// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class SoundTrigger : MonoBehaviour
{
    public AudioClip[] Sounds;
    public AudioClip Water;
    public GameObject NoiseOBJ_Granny;
    public GameObject NoiseOBJ_Grandpa;
    public GameObject SpawnBack;
    public bool OnlyOnce;
    public float TimesDropped;
    public bool CanWater;
    public bool Stopped;
    public bool AlertsGrandpa;
    public bool DestroyOnSound;
    public bool WaterDes;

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
            if (!Stopped)
            {
                Instantiate(NoiseOBJ_Granny, transform.position, transform.rotation);
                if (OnlyOnce)
                {
                    if (TimesDropped == 0f)
                    {
                        PlayRandomSound();
                        if (DestroyOnSound)
                        {
                            gameObject.AddComponent<DestroyTimer>();
                        }

                        gameObject.transform.parent.gameObject.layer = LayerMask.NameToLayer("Door");
                        TimesDropped = 1f;
                    }
                }
                else
                {
                    if (DestroyOnSound)
                    {
                        gameObject.AddComponent<DestroyTimer>();
                    }

                    PlayRandomSound();
                }

                if (AlertsGrandpa)
                {
                    Instantiate(NoiseOBJ_Grandpa, transform.position, transform.rotation);
                }
            }
        }
        else if (other.gameObject.tag == "Noice")
        {
            if (!Stopped)
            {
                if (OnlyOnce)
                {
                    if (TimesDropped == 0f)
                    {
                        PlayRandomSound();
                        if (DestroyOnSound)
                        {
                            gameObject.AddComponent<DestroyTimer>();
                            GetComponent<DestroyTimer>().TimeW = 15f;
                        }

                        gameObject.transform.parent.gameObject.layer = LayerMask.NameToLayer("Door");
                        TimesDropped = 1f;
                    }
                }
                else
                {
                    if (DestroyOnSound)
                    {
                        gameObject.AddComponent<DestroyTimer>();
                    }

                    PlayRandomSound();
                }
            }
        }
        else if (other.gameObject.name == "ResetFloor")
        {
            transform.parent.GetComponent<Rigidbody>().isKinematic = true;
            transform.parent.GetComponent<Rigidbody>().velocity = Vector3.zero;
            transform.parent.position = SpawnBack.transform.position;
            transform.parent.GetComponent<Rigidbody>().isKinematic = false;
            GameObject pickRay = GameObject.Find("PickRay");
            if (pickRay != null)
            {
                pickRay.GetComponent<PickRay>().FellObjectBackyard();
            }
        }
    }

    public void PlayRandomSound()
    {
        if (Sounds.Length != 0)
        {
            int index = Random.Range(0, Sounds.Length);
            GameObject soundObj = new GameObject("SoundDrop" + gameObject.transform.parent.ToString());
            soundObj.transform.position = transform.position;
            AudioSource source = soundObj.AddComponent<AudioSource>();
            source.clip = Sounds[index];
            source.volume = GetComponent<AudioSource>().volume;
            source.pitch = GetComponent<AudioSource>().pitch;
            source.spatialBlend = GetComponent<AudioSource>().spatialBlend;
            source.minDistance = GetComponent<AudioSource>().minDistance;
            source.maxDistance = GetComponent<AudioSource>().maxDistance;
            SoundSelfDestruct ssd = soundObj.AddComponent<SoundSelfDestruct>();
            ssd.Audio = source;
            source.Play();
            ssd.AbleToDestruct = true;
        }
    }

    private void Start()
    {
        SpawnBack = GameObject.Find("ObjectResetPoint");
    }
}