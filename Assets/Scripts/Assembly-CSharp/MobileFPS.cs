// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class MobileFPS : MonoBehaviour
{
    public Transform playerCamera;
    public CharacterController characterController;
    public Camera playerCamera2;
    public Transform CamPivot;
    public float moveSpeed = 5.0f;
    public float SpeedMove = 6.0f;
    public float SpeedMoveCrouch = 6.0f;
    public float FallSpeed = 9.8100004f;
    public bool isMoving;
    private Vector3 moveDirection;
    public float cameraRotationSpeed = 2.0f;
    public float maxXRotation = 80.0f;
    public float minXRotation = -80.0f;
    public Animation CameraAnim;
    public bool RotateXReser;
    public float rotationX;
    public float SpeedFade;
    public bool IsCrouched;
    public bool isAllowedToMove = true;
    public bool AbleToMove = true;
    public bool CanFade;
    public bool CamK = true;
    public bool InWeb;
    public Transform groundCheck;
    public float groundCheckRadius = 0.1f;
    public LayerMask groundLayerMask;
    public FallingHolder FallingHolder;
    public PlayerStatus PS;
    public Days SystemDay;
    public AtticSpider AtticSpider;
    public GameObject PlayerStuff;
    public bool InElev;
    public float ElevatorYAxis;
    public Vector3 LastElevPos;
    public GameObject ElevatorObj;
    public bool WasOnPlatform;

    private int _groundMask;
    private bool _smoothMove;
    private bool _limping;
    private int _lastCrouchState = -1;
    private AnimationState _bob1;
    private AnimationState _bob2;
    private AnimationState _bob3;

    public void AdjustSpeed(float newSpeed)
    {
        moveSpeed = newSpeed;
    }

    public void ApplyFinalMovements()
    {
        if (!isMoving)
        {
            moveDirection.x = 0.0f;
            moveDirection.z = 0.0f;
        }

        characterController.Move(new Vector3(moveDirection.x * Time.deltaTime, 0f, moveDirection.z * Time.deltaTime));
    }

    private void Awake()
    {
        cameraRotationSpeed = PlayerPrefs.GetFloat("sensitivity", 2.0f);
        _smoothMove = PlayerPrefs.GetInt("SmoothM") == 1;
        _limping = PlayerPrefs.GetInt("Limping") == 1;

        int defaultLayer = LayerMask.NameToLayer("Default");
        int noisyLayer = LayerMask.NameToLayer("Noisy");
        _groundMask = (defaultLayer >= 0 ? (1 << defaultLayer) : 0)
                    | (noisyLayer >= 0 ? (1 << noisyLayer) : 0);

        if (CameraAnim != null)
        {
            _bob1 = CameraAnim["HeadBobAnimation"];
            _bob2 = CameraAnim["HeadBobAnimation2"];
            _bob3 = CameraAnim["HeadBobAnimation3"];
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void DragHead()
    {
        StartCoroutine(DragHeadTimer());
    }

    private IEnumerator DragHeadTimer()
    {
        CamK = false;
        yield return new WaitForSeconds(0.35f);
        float x = playerCamera.localEulerAngles.x;
        rotationX = x > 180.0f ? x - 360.0f : x;
        playerCamera.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
        CamK = true;
    }

    private void GetTouchInput()
    {
        float mouseX = Input.GetAxis("Mouse X") * cameraRotationSpeed;
        rotationX -= Input.GetAxis("Mouse Y") * cameraRotationSpeed;
        rotationX = Mathf.Clamp(rotationX, minXRotation, maxXRotation);

        playerCamera.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
        transform.rotation = transform.rotation * Quaternion.Euler(0f, mouseX, 0f);
    }

    private void HandlePlayerMovement(bool isGrounded)
    {
        float axisX = Input.GetAxisRaw("Horizontal");
        float axisZ = Input.GetAxisRaw("Vertical");
        Vector3 moveInput = new Vector3(axisX, 0f, axisZ);

        if (moveInput.magnitude > 1.0f)
        {
            moveInput.Normalize();
        }

        Vector3 move = transform.TransformDirection(moveInput * moveSpeed);
        moveDirection.x = move.x;
        moveDirection.z = move.z;
        isMoving = move.magnitude > 0.0f;
    }

    private void HandlePlayerMovementS(bool isGrounded)
    {
        float axisX = Input.GetAxis("Horizontal");
        float axisZ = Input.GetAxis("Vertical");
        Vector3 moveInput = new Vector3(axisX, 0f, axisZ);

        if (moveInput.magnitude > 1.0f)
        {
            moveInput.Normalize();
        }

        Vector3 move = transform.TransformDirection(moveInput * moveSpeed);
        moveDirection.x = move.x;
        moveDirection.z = move.z;
        isMoving = move.magnitude > 0.0f;
    }

    public void HandleVerticalMovement()
    {
        if (!characterController.isGrounded)
        {
            characterController.Move(Vector3.down * FallSpeed * Time.deltaTime);
        }
    }

    public void OnControllerColliderHit(ControllerColliderHit OBJ)
    {
        if (OBJ.collider != null && OBJ.moveDirection.y >= -0.2f)
        {
            Rigidbody rb = OBJ.collider.attachedRigidbody;
            if (rb != null && !rb.isKinematic)
            {
                rb.velocity = new Vector3(OBJ.moveDirection.x * 3.6f, 0f, OBJ.moveDirection.z * 3.6f);
            }
        }
    }

    public void ReserRotation()
    {
        CanFade = true;
    }

    public void ResetRotation()
    {
        if (CameraAnim != null) CameraAnim.enabled = false;
        rotationX = 0.0f;
        playerCamera.localRotation = Quaternion.Euler(0f, 0f, 0f);
        if (CameraAnim != null) CameraAnim.enabled = true;
    }

    public void ResetRotationSlendrina()
    {
        if (CameraAnim != null) CameraAnim.enabled = false;
        float x = playerCamera.localEulerAngles.x;
        rotationX = x > 180.0f ? x - 360.0f : x;
        playerCamera.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
        if (CameraAnim != null) CameraAnim.enabled = true;
    }

    private void Start()
    {
        Cursor.visible = false;
    }

    private void Update()
    {
        if (InWeb)
        {
            SpeedMove = 1.0f;
            SpeedMoveCrouch = 0.3f;
        }
        else
        {
            SpeedMove = 6.0f;
            SpeedMoveCrouch = 2.8f;
        }

        if (Paused.IsPaused) return;

        bool isGrounded = groundCheck != null && Physics.CheckSphere(groundCheck.position, groundCheckRadius, _groundMask);

        if (CanFade && playerCamera != null)
        {
            float localX = playerCamera.localEulerAngles.x;
            if (localX > 180.0f) localX -= 360.0f;

            float t = Mathf.Clamp01(Time.deltaTime * SpeedFade);
            Vector3 camAngles = playerCamera.localEulerAngles;
            camAngles.x = Mathf.Lerp(localX, 0.0f, t);
            playerCamera.localEulerAngles = camAngles;
        }

        int crouchState = IsCrouched ? 1 : 0;
        if (_lastCrouchState != crouchState)
        {
            _lastCrouchState = crouchState;
            float bobSpeed = IsCrouched ? 0.7f : 1.0f;
            if (_bob1 != null) _bob1.speed = bobSpeed;
            if (_bob2 != null) _bob2.speed = bobSpeed;
            if (_bob3 != null) _bob3.speed = bobSpeed;
        }

        bool isFalling = FallingHolder != null && FallingHolder.isFalling;
        moveSpeed = isFalling ? 0.0f : (IsCrouched ? SpeedMoveCrouch : SpeedMove);

        if (!isAllowedToMove || !AbleToMove)
        {
            if (CameraAnim != null) CameraAnim.CrossFade("idle");
        }
        else
        {
            if (_smoothMove) HandlePlayerMovementS(isGrounded);
            else HandlePlayerMovement(isGrounded);

            characterController.Move(new Vector3(moveDirection.x * Time.deltaTime, 0f, moveDirection.z * Time.deltaTime));

            float h = Input.GetAxis("Horizontal");
            float v = Input.GetAxis("Vertical");

            if (h != 0.0f || v != 0.0f)
            {
                if (_limping && SystemDay != null)
                {
                    switch ((int)SystemDay.CurrentDay)
                    {
                        case 3:
                            if (CameraAnim != null) CameraAnim.CrossFade("HeadBobAnimation2");
                            break;
                        case 4:
                        case 5:
                            if (CameraAnim != null) CameraAnim.CrossFade("HeadBobAnimation3");
                            break;
                        default:
                            if (CameraAnim != null) CameraAnim.CrossFade("HeadBobAnimation");
                            break;
                    }
                }
                else
                {
                    if (CameraAnim != null) CameraAnim.CrossFade("HeadBobAnimation");
                }
            }
            else
            {
                if (CameraAnim != null) CameraAnim.CrossFade("idle");
            }

            if (CamK)
            {
                GetTouchInput();
            }
        }

        if (InElev && ElevatorObj != null)
        {
            if (!WasOnPlatform)
            {
                LastElevPos = ElevatorObj.transform.position;
                WasOnPlatform = true;
            }

            Vector3 delta = ElevatorObj.transform.position - LastElevPos;
            characterController.Move(delta);
            moveDirection.y = 0.0f;
            LastElevPos = ElevatorObj.transform.position;
        }
        else if (!isGrounded && !characterController.isGrounded)
        {
            characterController.Move(Vector3.down * FallSpeed * Time.deltaTime);
        }
    }
}