// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using UnityEngine.AI;

public class Sauna : MonoBehaviour
{
    public GameObject Door;
    public Collider Player;
    public Collider PlayerH;
    public bool Closed = true;
    public bool PutHandle;
    public GameObject Handle;
    public AudioClip DoorOpen;
    public AudioClip DoorClose;
    public AudioClip DoorLocked;
    public AudioClip SmashSound;
    public AudioClip Handle1;
    public GameObject Switch;
    public bool SwitchOn;
    public ParticleSystem SteamSauna;
    public float CurrentValSauna;
    public AudioSource SaunaSteamSound;
    public float SpeedSteamSound = 1.5f;
    public SaunaDeath Sdeath;

    public void HandleModify()
    {
        if (PutHandle)
        {
            Handle.GetComponent<Animation>().Play("BastuBomUpp");
            PutHandle = false;
            Door.GetComponent<NavMeshObstacle>().carving = false;
        }
        else
        {
            Handle.GetComponent<Animation>().Play("BastuBomNer");
            Door.GetComponent<AudioSource>().PlayOneShot(Handle1);
            PutHandle = true;
            if (Sdeath.GrannyIn || Sdeath.GrandpaIn)
            {
                Door.GetComponent<NavMeshObstacle>().carving = true;
            }
        }
    }

    public void ModifySwitch()
    {
        if (SwitchOn)
        {
            Switch.GetComponent<Animation>().Play("BastuSpakOff");
            Switch.GetComponent<AudioSource>().Play();
            SteamSauna.Stop();
            SwitchOn = false;
        }
        else
        {
            Switch.GetComponent<Animation>().Play("BastuSpakOn");
            Switch.GetComponent<AudioSource>().Play();
            CurrentValSauna = 0f;
            SteamSauna.Play();
            SwitchOn = true;
        }
    }

    public void OpenDoor()
    {
        if (!Closed)
        {
            Door.GetComponent<Animation>().Play("InnerdoorClose_0");
            Closed = true;
            Door.GetComponent<AudioSource>().PlayOneShot(DoorClose);
        }
        else if (PutHandle)
        {
            Door.GetComponent<Animation>().Play("InnerdoorLocked_0");
            Door.GetComponent<AudioSource>().PlayOneShot(DoorLocked);
        }
        else
        {
            Door.GetComponent<Animation>().Play("InnerdoorOpen_0");
            Closed = false;
            Door.GetComponent<AudioSource>().PlayOneShot(DoorOpen);
        }
    }

    public void RemoveHandle()
    {
        PutHandle = false;
        Door.GetComponent<NavMeshObstacle>().carving = false;
        Handle.GetComponent<Animation>().enabled = false;
        Handle.GetComponent<Rigidbody>().isKinematic = false;
        Handle.gameObject.name = "HandleRemoved";
        Handle.GetComponent<Rigidbody>().AddForce(Vector3.forward * 4f);
        AudioSource.PlayClipAtPoint(SmashSound, Handle.transform.position);
        Door.GetComponent<Animation>().Play("InnerdoorOpen 0");
        Closed = false;
        Door.GetComponent<AudioSource>().PlayOneShot(DoorOpen);
    }

    private void Update()
    {
        SaunaSteamSound.volume = CurrentValSauna;

        if (SwitchOn)
        {
            if (CurrentValSauna < 0.4f)
            {
                CurrentValSauna += Time.deltaTime * SpeedSteamSound;
            }
        }
        else if (CurrentValSauna == 0f)
        {
            if (CurrentValSauna < 0f)
            {
                CurrentValSauna = 0f;
            }
        }
        else
        {
            CurrentValSauna -= Time.deltaTime * SpeedSteamSound;
        }

        if (Door.GetComponent<Animation>().IsPlaying("InnerdoorOpen 0") || Door.GetComponent<Animation>().IsPlaying("InnerdoorClose 0"))
        {
            Physics.IgnoreCollision(Door.GetComponent<MeshCollider>(), Player, true);
            Physics.IgnoreCollision(Door.GetComponent<MeshCollider>(), PlayerH, true);
            Physics.IgnoreCollision(Door.GetComponent<BoxCollider>(), Player, true);
            Physics.IgnoreCollision(Door.GetComponent<BoxCollider>(), PlayerH, true);
        }
        else
        {
            Physics.IgnoreCollision(Door.GetComponent<MeshCollider>(), Player, false);
            Physics.IgnoreCollision(Door.GetComponent<MeshCollider>(), PlayerH, false);
            Physics.IgnoreCollision(Door.GetComponent<BoxCollider>(), Player, false);
            Physics.IgnoreCollision(Door.GetComponent<BoxCollider>(), PlayerH, false);
        }
    }
}