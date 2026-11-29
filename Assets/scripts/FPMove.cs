using UnityEngine;

public class FPMove : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Movement Settings")]
    public float speed = 5f;
    public float sprintSpeed = 8f;
    public float gravity = -9.81f;
    public float stickToGroundForce = 10f;
    public float gravityMultiplier = 3f;

    [Header("Ground Check")]
    public float groundDistance = 0.3f;
    public LayerMask groundMask;

    [Header("Camera Settings")]
    public float mouseSensitivity = 100f;
    public float sprintDownwardOffset = 0.2f;

    [Header("Head Bob")]
    public bool useHeadBob = true;
    public float bobSpeed = 14f;
    public float bobAmount = 0.05f;

    [Header("Crouch Settings")]
    public float crouchHeight = 1f;
    public float crouchCameraOffset = 0.3f;
    public float crouchSpeed = 3f;
    public float crouchTransitionSpeed = 8f;

    [Header("Audio")]
    public AudioClip[] footstepSounds;
    public AudioClip landSound;
    public float footstepInterval = 0.5f;

    [Header("Stuck Detection")]
    public bool useStuckDetection = true;
    public float stuckThreshold = 0.01f;
    public float stuckTimeLimit = 2f;
    public float stuckRecoveryHeight = 1.2f;

    [Header("Animation")]
    public Animator anim;

    [Header("Visuals")]
    public GameObject bodyRoot;




    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private Renderer[] bodyRenderers;
    private bool bodyVisible = true;

    private CharacterController controller;
    private Transform playerCamera;
    private AudioSource audioSource;

    private Vector3 moveDir;
    private float xRotation = 0f;
    private bool isGrounded = true;
    private bool wasGrounded = true;

    private float defaultCameraY;
    private float bobTimer = 0f;
    private float currentBobOffset = 0f;
    private float defaultSpeed;

    private float nextFootstep = 0f;

    private Vector3 previousPosition;
    private float stuckTimer = 0f;

    private float standingHeight;
    [HideInInspector] public float standingCameraY;
    private float currentHeight;
    [HideInInspector] public bool isCrouching = false;

    [HideInInspector] public bool inputBlocked = false;
    [HideInInspector] public bool cameraBlocked = false;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (controller == null)
        {
            enabled = false;
            return;
        }
        controller.center = new Vector3(0f, controller.height / 2f, 0f);

        Camera childCam = GetComponentInChildren<Camera>();
        if (childCam != null)
            playerCamera = childCam.transform;

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        if (anim == null)
            anim = GetComponentInChildren<Animator>();

        if (bodyRoot != null)
            bodyRenderers = bodyRoot.GetComponentsInChildren<Renderer>();

        mouseSensitivity = PlayerPrefs.GetFloat("Sensitivity", 100f);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (groundMask == 0)
            groundMask = ~LayerMask.GetMask("Player");

        if (playerCamera != null)
            defaultCameraY = playerCamera.localPosition.y;

        previousPosition = transform.position;
        defaultSpeed = speed;

        standingHeight = controller.height;
        standingCameraY = defaultCameraY;
        currentHeight = standingHeight;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        wasGrounded = isGrounded;

        Vector3 spherePos = new Vector3(transform.position.x,
                                        transform.position.y + controller.radius,
                                        transform.position.z);
        bool rayGrounded = Physics.CheckSphere(spherePos, controller.radius + groundDistance, groundMask, QueryTriggerInteraction.Ignore);
        isGrounded = controller.isGrounded || rayGrounded;

        if (isGrounded && !wasGrounded)
        {
            if (landSound != null) audioSource.PlayOneShot(landSound);
        }

        bool currentIsSprinting = !inputBlocked && Input.GetKey(KeyCode.LeftShift) && !isCrouching && isGrounded && Input.GetAxisRaw("Vertical") > 0f;

        HandleCrouch(currentIsSprinting);

        if (!inputBlocked)
        {
            if (useHeadBob && isGrounded)
            {
                bool isMoving = Input.GetAxisRaw("Horizontal") != 0f || Input.GetAxisRaw("Vertical") != 0f;
                float bobMoveSpeed = isCrouching ? crouchSpeed : (currentIsSprinting ? sprintSpeed : speed);
                HandleHeadBob(isMoving ? bobMoveSpeed : 0f);
            }
            else
            {
                bobTimer = 0f;
                currentBobOffset = Mathf.Lerp(currentBobOffset, 0f, Time.deltaTime * 5f);
            }

            if (playerCamera != null)
            {
                Vector3 newPos = playerCamera.localPosition;
                newPos.y = defaultCameraY + (useHeadBob ? currentBobOffset : 0f);
                playerCamera.localPosition = newPos;
            }
        }

        if (useStuckDetection && !inputBlocked)
            HandleStuckDetection();
    }

    void LateUpdate()
    {
        if (Time.timeScale == 0f || inputBlocked || cameraBlocked || playerCamera == null) return;

        float mouseX = Input.GetAxis("Mouse X") * (mouseSensitivity * 0.05f);
        float mouseY = Input.GetAxis("Mouse Y") * (mouseSensitivity * 0.05f);

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -70f, 70f);

        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    void FixedUpdate()
    {
        if (controller == null || !controller.enabled) return;

        if (inputBlocked)
        {
            moveDir.x = 0f;
            moveDir.z = 0f;
            if (isGrounded)
                moveDir.y = -stickToGroundForce;
            else
                moveDir += Physics.gravity * gravityMultiplier * Time.fixedDeltaTime;

            controller.Move(moveDir * Time.fixedDeltaTime);

            if (anim != null)
            {
                anim.SetBool("isWalking", false);
                anim.SetBool("isRunning", false);
                anim.SetBool("isCrouching", isCrouching);
            }
            return;
        }

        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        bool isSprinting = Input.GetKey(KeyCode.LeftShift) && !isCrouching && isGrounded && z > 0f;
        float currentSpeed = isCrouching ? crouchSpeed : (isSprinting ? sprintSpeed : speed);

        Vector3 inputDir = transform.right * x + transform.forward * z;
        if (inputDir.magnitude > 1f) inputDir.Normalize();

        moveDir.x = inputDir.x * currentSpeed;
        moveDir.z = inputDir.z * currentSpeed;

        if (isGrounded)
        {
            moveDir.y = -stickToGroundForce;
        }
        else
        {
            moveDir += Physics.gravity * gravityMultiplier * Time.fixedDeltaTime;
        }

        controller.Move(moveDir * Time.fixedDeltaTime);

        if (isGrounded && inputDir.magnitude > 0f)
            HandleFootsteps(currentSpeed);

        if (anim != null)
        {
            bool isMoving = inputDir.magnitude > 0.1f;
            anim.SetBool("isWalking", isMoving && !isSprinting);
            anim.SetBool("isRunning", isMoving && isSprinting);
            anim.SetBool("isCrouching", isCrouching);
        }
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void ForceCrouch()
    {
        if (!isCrouching)
        {
            isCrouching = true;
            SetBodyVisibility(false);
        }
    }

    public void TryStandUp()
    {
        if (isCrouching && CanStandUp())
            isCrouching = false;
    }

    public void ResetCameraPitch()
    {
        xRotation = 0f;
        if (playerCamera != null)
            playerCamera.localRotation = Quaternion.identity;
    }

    public void ResetVelocity()
    {
        moveDir = Vector3.zero;
    }

    public void SyncCameraRotation()
    {
        if (playerCamera == null) return;
        xRotation = playerCamera.localEulerAngles.x;
        if (xRotation > 180f) xRotation -= 360f;
        xRotation = Mathf.Clamp(xRotation, -70f, 70f);
    }

    public float CurrentCameraY => defaultCameraY;





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    void HandleHeadBob(float currentSpeed)
    {
        if (currentSpeed > 0f)
        {
            float rawMultiplier = defaultSpeed > 0f ? (currentSpeed / defaultSpeed) : 1f;
            float speedMultiplier = rawMultiplier > 1f ? Mathf.Lerp(1f, rawMultiplier, 0.5f) : rawMultiplier;

            bobTimer += Time.deltaTime * (bobSpeed * speedMultiplier);
            currentBobOffset = Mathf.Sin(bobTimer) * (bobAmount * speedMultiplier);
        }
        else
        {
            bobTimer = 0f;
            currentBobOffset = Mathf.Lerp(currentBobOffset, 0f, Time.deltaTime * 5f);
        }
    }

    void HandleFootsteps(float currentSpeed)
    {
        if (Time.time >= nextFootstep && footstepSounds != null && footstepSounds.Length > 0)
        {
            int randomIndex = Random.Range(0, footstepSounds.Length);
            AudioClip clip = footstepSounds[randomIndex];
            if (clip != null) audioSource.PlayOneShot(clip);

            float rawMultiplier = defaultSpeed > 0f ? (currentSpeed / defaultSpeed) : 1f;
            float speedMultiplier = rawMultiplier > 1f ? Mathf.Lerp(1f, rawMultiplier, 0.5f) : rawMultiplier;
            float currentInterval = speedMultiplier > 0f ? (footstepInterval / speedMultiplier) : footstepInterval;

            nextFootstep = Time.time + currentInterval;
        }
    }

    void HandleCrouch(bool isSprinting)
    {
        if (!inputBlocked && Input.GetKeyDown(KeyCode.LeftControl))
        {
            if (isCrouching)
            {
                if (!CanStandUp()) return;
                isCrouching = false;
            }
            else
            {
                isCrouching = true;
                SetBodyVisibility(false);
            }
        }

        float targetHeight = isCrouching ? crouchHeight : standingHeight;

        float targetCamY = standingCameraY;
        if (isCrouching) targetCamY -= crouchCameraOffset;
        else if (isSprinting) targetCamY -= sprintDownwardOffset;

        currentHeight = Mathf.Lerp(currentHeight, targetHeight, Time.deltaTime * crouchTransitionSpeed);
        controller.height = currentHeight;
        controller.center = new Vector3(0f, currentHeight / 2f, 0f);

        defaultCameraY = Mathf.Lerp(defaultCameraY, targetCamY, Time.deltaTime * crouchTransitionSpeed);

        if (!isCrouching && defaultCameraY >= targetCamY - 0.01f)
            SetBodyVisibility(true);
    }

    bool CanStandUp()
    {
        float checkDistance = standingHeight - crouchHeight;
        if (checkDistance <= 0f) return true;
        Vector3 origin = transform.position + Vector3.up * crouchHeight;
        return !Physics.Raycast(origin, Vector3.up, checkDistance, groundMask, QueryTriggerInteraction.Ignore);
    }

    void HandleStuckDetection()
    {
        if (Vector3.Distance(previousPosition, transform.position) < stuckThreshold && !isGrounded)
        {
            stuckTimer += Time.deltaTime;
            if (stuckTimer >= stuckTimeLimit)
            {
                float g = Mathf.Abs(Physics.gravity.y);
                moveDir.y = Mathf.Sqrt(Mathf.Max(0f, stuckRecoveryHeight * 2f * g));
                stuckTimer = 0f;
            }
        }
        else
        {
            stuckTimer = 0f;
        }
        previousPosition = transform.position;
    }

    void SetBodyVisibility(bool visible)
    {
        if (bodyVisible == visible || bodyRenderers == null) return;
        bodyVisible = visible;
        foreach (Renderer r in bodyRenderers)
        {
            if (r != null) r.enabled = visible;
        }
    }
}
