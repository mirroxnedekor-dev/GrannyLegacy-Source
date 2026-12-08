// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class GrannyRobot : MonoBehaviour
{
    public GameObject Design;
    public GameObject OldDesign;
    public GameObject CamGranny;
    public Transform NewPos1;
    public AI_Granny Granny;
    public Animation NewAnim1;
    public AnimationClip NewIdle1;
    public AnimationClip NewWalk1;
    public AnimationClip NewBed1;
    public AnimationClip NewHit1;
    public GameObject NavGrandpaRename;
    public AudioSource Jump1;
    public AudioSource ISee1;

    private void Start()
    {
        if (PlayerPrefs.GetInt("RoboDesigns") == 1)
        {
            Design.SetActive(true);
            CamGranny.transform.parent = NewPos1;
            OldDesign.SetActive(false);

            Granny.Idle = NewIdle1;
            Granny.WalkAnim = NewWalk1;
            Granny.JumpscarePlayer = NewHit1;
            Granny.Search = NewIdle1;
            Granny.Anim = NewAnim1;

            Jump1.pitch = 2.0f;
            ISee1.pitch = 1.8f;
            NavGrandpaRename.name = "NavNoMoreSleep";
        }
    }
}