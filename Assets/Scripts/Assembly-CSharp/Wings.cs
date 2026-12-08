// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class Wings : MonoBehaviour
{
    public ParticleSystem[] Electricity;
    public Animation Anim;
    public AI_Grandpa AI;
    public bool FlapOnce;
    public Renderer Wing1;
    public Renderer Wing2;
    public float SpeedWingEnergy = 0.5f;
    public Vector2 OffSetWing;

    public void OffWings()
    {
        foreach (ParticleSystem ps in Electricity)
        {
            ps.Stop();
            FlapOnce = false;
        }
    }

    public void OnWings()
    {
        foreach (ParticleSystem ps in Electricity)
        {
            ps.Play();
            FlapOnce = true;
        }
    }

    private void Update()
    {
        if (!AI.enabled)
        {
            Anim.CrossFade("Wing_Idle");

            if (FlapOnce)
            {
                FlapOnce = false;
                Anim.CrossFade("Wing_Close");
            }

            if (!Anim.IsPlaying("Wing_Close"))
            {
                Anim.CrossFade("Wing_Idle");
            }

            foreach (ParticleSystem ps in Electricity)
            {
                ps.Stop();
            }

            return;
        }

        if (AI.IsChasing)
        {
            if (!FlapOnce)
            {
                FlapOnce = true;
                Anim.CrossFade("Wing_Open");

                foreach (ParticleSystem ps in Electricity)
                {
                    ps.Play();
                }
            }

            OffSetWing.x += Time.deltaTime * SpeedWingEnergy;
            OffSetWing.y += Time.deltaTime * SpeedWingEnergy;
            Wing1.materials[1].mainTextureOffset = new Vector2(OffSetWing.x, OffSetWing.y);
            Wing2.materials[1].mainTextureOffset = new Vector2(OffSetWing.x, OffSetWing.y);
        }
        else
        {
            if (FlapOnce)
            {
                FlapOnce = false;
                Anim.CrossFade("Wing_Close");
            }

            if (!Anim.IsPlaying("Wing_Close"))
            {
                Anim.CrossFade("Wing_Idle");
            }

            foreach (ParticleSystem ps in Electricity)
            {
                ps.Stop();
            }
        }
    }
}