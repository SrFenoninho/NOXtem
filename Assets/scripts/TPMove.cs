using UnityEngine;

public class TPMove : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Movement Settings")]
    public float speed = 5f;
    public float sprintSpeed = 8f;
    public float gravity = -9.81f;
    public float jumpHeight = 1.2f;
    public float gravityMultiplier = 2.5f;
    public float stickToGroundForce = 10f;
    public float rotationSpeed = 10f;
    public float attackSpeedMultiplier = 1.0f;

    [Header("Ground Check")]
    public float groundDistance = 0.3f;

    public LayerMask groundMask;

    [Header("Animation")]
    public Animator anim;

    [Header("Audio")]
    public AudioClip[] footstepSounds;
    public AudioClip jumpSound;
    public AudioClip landSound;
    public float footstepInterval = 0.4f;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private float gravitySuspensionEndTime = 0f;

    private CharacterController controller;
    private Vector3 moveDir;
    private bool isGrounded = true;
    private bool wasGrounded = true;
    private bool jumpInput;
    private bool isJumping;
    private AudioSource audioSource;
    private float currentSpeed;
    private float nextFootstep = 0f;

    private Vector3 attackImpulseDir;
    private float attackImpulseForce;
    private float attackImpulseEndTime;

    private PlayerCombat playerCombat;
    public bool IsGrounded => isGrounded;

    [HideInInspector] public bool inputBlocked = false;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        playerCombat = GetComponent<PlayerCombat>();
        controller = GetComponent<CharacterController>();
        if (anim == null) anim = GetComponentInChildren<Animator>();

        if (groundMask == 0)
            groundMask = ~LayerMask.GetMask("Player");

        currentSpeed = speed;

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        if (Time.timeScale == 0f || controller == null || !controller.enabled) return;

        wasGrounded = isGrounded;
        Vector3 spherePos = new Vector3(transform.position.x,
                                        transform.position.y + controller.radius,
                                        transform.position.z);
        bool sphereGrounded = Physics.CheckSphere(spherePos, controller.radius + groundDistance, groundMask, QueryTriggerInteraction.Ignore);
        isGrounded = controller.isGrounded || (sphereGrounded && moveDir.y <= 0f);

        if (isGrounded && moveDir.y <= 0f)
            isJumping = false;

        if (isGrounded && !wasGrounded)
        {
            if (landSound != null)
                audioSource.PlayOneShot(landSound);
        }

        bool movementDisabled = inputBlocked || (playerCombat != null && (playerCombat.IsDefending || playerCombat.IsHeavyCharging));
        if (movementDisabled)
        {
            jumpInput = false;
            return;
        }

        if (Input.GetButtonDown("Jump") && isGrounded && !isJumping)
        {
            jumpInput = true;
            if (jumpSound != null)
                audioSource.PlayOneShot(jumpSound);
        }
    }

    void FixedUpdate()
    {
        if (controller == null || !controller.enabled) return;

        bool movementDisabled = inputBlocked || (playerCombat != null && (playerCombat.IsDefending || playerCombat.IsHeavyCharging));

        Vector3 impulseVel = Time.time < attackImpulseEndTime
            ? attackImpulseDir * attackImpulseForce
            : Vector3.zero;

        if (movementDisabled)
        {
            jumpInput = false;
            moveDir.x = 0f;
            moveDir.z = 0f;
            ApplyGravity();

            if (anim != null)
            {
                anim.SetBool("isGrounded", isGrounded);
                anim.SetFloat("Speed", 0f);
            }

            controller.Move((moveDir + impulseVel) * Time.fixedDeltaTime);
            return;
        }

        Camera mainCam = Camera.main;
        if (mainCam == null) return;

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        bool isSprinting = Input.GetKey(KeyCode.LeftShift);

        Transform cam = mainCam.transform;
        Vector3 forward = cam.forward;
        Vector3 right = cam.right;
        forward.y = 0f;
        right.y = 0f;
        if (forward.sqrMagnitude > 0.0001f) forward.Normalize();
        if (right.sqrMagnitude > 0.0001f) right.Normalize();

        Vector3 inputDir = (forward * v) + (right * h);
        if (inputDir.magnitude > 1f)
            inputDir.Normalize();

        bool movementLocked = playerCombat != null && playerCombat.IsMovementLocked;

        if (!movementLocked && inputDir.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(inputDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
        }

        if (isGrounded)
        {
            currentSpeed = isSprinting ? sprintSpeed : speed;
            moveDir.y = -stickToGroundForce;

            if (jumpInput)
            {
                float g = Mathf.Abs(gravity) > 0.01f ? Mathf.Abs(gravity) : Mathf.Abs(Physics.gravity.y);
                moveDir.y = Mathf.Sqrt(Mathf.Max(0f, jumpHeight * 2f * g));
                jumpInput = false;
                isJumping = true;
                if (anim != null) anim.SetTrigger("doJump");
            }
        }
        else
        {
            jumpInput = false;
            ApplyGravity();
        }

        float activeSpeed = currentSpeed;
        if (playerCombat != null && playerCombat.IsAttacking && isGrounded)
            activeSpeed *= attackSpeedMultiplier;

        if (movementLocked)
            activeSpeed = 0f;

        moveDir.x = inputDir.x * activeSpeed;
        moveDir.z = inputDir.z * activeSpeed;

        if (anim != null)
        {
            anim.SetBool("isGrounded", isGrounded);
            anim.SetFloat("Speed", inputDir.magnitude * activeSpeed);
        }

        controller.Move((moveDir + impulseVel) * Time.fixedDeltaTime);

        if (isGrounded && activeSpeed > 0.1f && inputDir.magnitude > 0.1f)
            HandleFootsteps(isSprinting);
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void SuspendGravity(float duration)
    {
        gravitySuspensionEndTime = Time.time + duration;
        moveDir.y = 0f;
    }

    public void AddImpulse(Vector3 direction, float force)
    {
        attackImpulseDir = direction;
        attackImpulseForce = force;
        attackImpulseEndTime = Time.time + 0.15f;
    }

    public void ResetVelocity()
    {
        moveDir = Vector3.zero;
        attackImpulseEndTime = 0f;
        jumpInput = false;
        isJumping = false;
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    void ApplyGravity()
    {
        if (isGrounded)
        {
            moveDir.y = -stickToGroundForce;
        }
        else if (Time.time < gravitySuspensionEndTime)
        {
            moveDir += Physics.gravity * (gravityMultiplier * 0.1f) * Time.fixedDeltaTime;
            if (moveDir.y < 0f) moveDir.y = Mathf.Max(moveDir.y, -1f);
        }
        else
        {
            moveDir += Physics.gravity * gravityMultiplier * Time.fixedDeltaTime;
        }
    }

    void HandleFootsteps(bool isSprinting)
    {
        if (Time.time >= nextFootstep && footstepSounds != null && footstepSounds.Length > 0)
        {
            int randomIndex = Random.Range(0, footstepSounds.Length);
            AudioClip clip = footstepSounds[randomIndex];
            if (clip != null) audioSource.PlayOneShot(clip);
            nextFootstep = Time.time + (isSprinting ? footstepInterval * 0.6f : footstepInterval);
        }
    }
}
