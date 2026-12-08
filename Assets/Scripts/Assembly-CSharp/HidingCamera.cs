// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class HidingCamera : MonoBehaviour
{
    public float cameraRotationSpeed = 2f;
    public Transform playerCamera;
    private float rotationY;
    public float XReser = 180f;
    public float YReser = 180f;
    public float ZReser = -180f;
    public PlayerStatus Status;
    public GameObject Granny;
    public GameObject Grandpa;

    private void GetTouchInput()
    {
        rotationY += Input.GetAxis("Mouse X") * cameraRotationSpeed;
        playerCamera.localRotation = Quaternion.Euler(0f, rotationY, 0f);
    }

    private void OnEnable()
    {
        ResetRotation();
    }

    private void ResetRotation()
    {
        rotationY = YReser;
        playerCamera.localRotation = Quaternion.Euler(XReser, YReser, ZReser);
    }

    private void Start()
    {
        ResetRotation();
    }

    private void Update()
    {
        if (!Paused.IsPaused)
        {
            cameraRotationSpeed = PlayerPrefs.GetFloat("sensitivity", 2f);

            if (!Status.IsJumpscared)
            {
                GetTouchInput();
            }
            else if (Status.LookAtGranny)
            {
                Vector3 targetDir = Granny.transform.position - playerCamera.position;
                Vector3 newDir = Vector3.RotateTowards(playerCamera.forward, targetDir, Time.deltaTime * 15f, 0f);
                playerCamera.rotation = Quaternion.LookRotation(newDir);
            }
            else if (Status.LookAtGrandpa)
            {
                Vector3 targetDir = Grandpa.transform.position - playerCamera.position;
                Vector3 newDir = Vector3.RotateTowards(playerCamera.forward, targetDir, Time.deltaTime * 15f, 0f);
                playerCamera.rotation = Quaternion.LookRotation(newDir);
            }
        }
    }
}