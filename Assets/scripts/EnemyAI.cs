using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class EnemyAI : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Animation")]
    public Animator animator;
    public string spawnTrigger = "Spawn";
    public string moveXFloat = "MoveX";
    public string moveZFloat = "MoveZ";
    public string attackTrigger = "Attack";
    public float spawnDuration = 1.5f;

    [Header("Health")]
    public float maxHealth = 100f;

    [Header("Movement")]
    public float speed = 3f;
    public float chaseSpeed = 5f;
    public float detectionRadius = 15f;

    [Header("Orbit")]
    public float farOrbitRadius = 8f;
    public float closeOrbitRadius = 4.5f;
    public float orbitSpeed = 60f;

    [Header("Approach")]
    public float approachChancePerSecond = 0.25f;
    public int maxCloseEnemies = 3;
    public float readyToAttackTimeout = 3f;

    [Header("Attack")]
    public float attackDamage = 10f;
    public float attackInterval = 1f;
    public float attackRange = 1.5f;
    public float attackLungeDuration = 0.35f;
    public float attackFinishPause = 0.4f;
    public float attackGiveUpTimeout = 5f;

    [Header("Reposition")]
    public float repositionDistance = 5f;
    public float repositionDuration = 2f;

    [Header("Knockback")]
    public float knockbackForce = 5f;
    public float knockbackDuration = 0.2f;

    [Header("Stun")]
    public float stunShakeIntensity = 0.05f;

    [Header("Stuck Detection")]
    public float stuckCountMax = 10f;

    [Header("Clone Spawn Range")]
    public float cloneSpawnMinRadius = 4f;
    public float cloneSpawnMaxRadius = 8f;
    public float cloneSpawnHeightOffset = 2f;

    [HideInInspector] public GameObject enemyPrefab;
    [HideInInspector] public GameObject cloneSpawnerPrefab;
    [HideInInspector] public int generation = 0;
    [HideInInspector] public int maxGeneration = 3;
    [HideInInspector] public float externalKnockbackForce;

    public System.Action OnDeath;
    public bool isOriginal = false;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private enum Phase
    {
        Spawning,
        OrbitFar,
        ApproachClose,
        ReadyToAttack,
        Attacking,
        Reposition,
    }

    private float orbitAngle;
    private Phase currentPhase = Phase.OrbitFar;

    private float currentHealth;
    private bool isDead = false;
    private Transform player;
    private PlayerHealth playerHealth;
    private float nextAttack = 0f;

    private bool isKnockedBack = false;
    private float knockbackEndTime;
    private Vector3 knockbackDirection;
    private float storedKnockbackForce;

    private bool isStunned = false;
    private float stunEndTime;

    private CharacterController controller;
    private Vector3 moveDir;
    private float currentSpeed;

    private Transform modelTransform;
    private Vector3 modelOriginalLocalPosition;

    private int normalLayer;
    private int knockbackLayer;

    private float phaseTimer = 0f;
    private float hitLandedTime = 0f;
    private float approachCheckTimer = 0f;
    private Vector3 repositionDir;
    private bool hitLanded = false;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        if (!isOriginal)
            EnemyCombatManager.Register(this);

        currentHealth = maxHealth;

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (animator != null)
            animator.applyRootMotion = false;

        PlayerHealth healthComponent = Object.FindAnyObjectByType<PlayerHealth>();
        if (healthComponent != null)
        {
            player = healthComponent.transform;
            playerHealth = healthComponent;
        }

        controller = GetComponent<CharacterController>();
        currentSpeed = Random.Range(speed * 0.8f, speed * 1.2f);

        normalLayer = gameObject.layer;
        knockbackLayer = LayerMask.NameToLayer("EnemyKnockback");

        modelTransform = transform.childCount > 0 ? transform.GetChild(0) : transform;
        modelOriginalLocalPosition = modelTransform.localPosition;

        orbitAngle = Random.Range(0f, 360f);

        SetPhase(Phase.Spawning);
        if (animator != null && !string.IsNullOrEmpty(spawnTrigger))
            animator.SetTrigger(spawnTrigger);
    }

    void OnDestroy()
    {
        EnemyCombatManager.Unregister(this);
    }

    void Update()
    {
        if (isOriginal || isDead || player == null) return;

        if (isStunned)
        {
            HandleStun();
            return;
        }

        UpdatePhase();
    }

    void FixedUpdate()
    {
        if (isOriginal || isDead || player == null) return;
        if (controller == null || !controller.enabled) return;
        if (isStunned) return;

        HandleMovement();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        if (player != null)
        {
            Gizmos.color = new Color(1f, 0.5f, 0f, 0.3f);
            Gizmos.DrawWireSphere(player.position, farOrbitRadius);
            Gizmos.color = new Color(1f, 0f, 0f, 0.3f);
            Gizmos.DrawWireSphere(player.position, closeOrbitRadius);
        }
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void TakeDamage(float damage, float knockback = 0f, float stunDuration = 0f)
    {
        if (isOriginal || isDead) return;

        currentHealth -= damage;

        if (player != null)
        {
            if (isStunned)
            {
                isStunned = false;
                if (modelTransform != null)
                    modelTransform.localPosition = modelOriginalLocalPosition;
            }

            if (knockbackLayer != -1)
                gameObject.layer = knockbackLayer;

            knockbackDirection = transform.position - player.position;
            knockbackDirection.y = 0f;
            if (knockbackDirection.sqrMagnitude > 0.0001f)
                knockbackDirection.Normalize();
            else
                knockbackDirection = -transform.forward;

            storedKnockbackForce = knockback > 0f ? knockback : knockbackForce;
            isKnockedBack = true;
            knockbackEndTime = Time.time + knockbackDuration;

            if (stunDuration > 0f)
                stunEndTime = Time.time + knockbackDuration + stunDuration;

            if (currentPhase == Phase.Attacking)
            {
                EnemyCombatManager.ReleaseToken(this);
                SetPhase(Phase.Reposition);
            }
        }

        if (currentHealth <= 0f)
            Die();
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    void UpdatePhase()
    {
        float distToPlayer = Vector3.Distance(transform.position, player.position);

        switch (currentPhase)
        {
            case Phase.Spawning:
                phaseTimer += Time.deltaTime;

                bool animationFinished = false;
                if (animator != null && !string.IsNullOrEmpty(spawnTrigger))
                {
                    AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
                    if (state.IsName(spawnTrigger) && state.normalizedTime >= 0.95f)
                        animationFinished = true;
                    else if (!state.IsName(spawnTrigger) && phaseTimer > 0.5f)
                        animationFinished = true;
                }
                else if (phaseTimer >= spawnDuration)
                {
                    animationFinished = true;
                }

                if (animationFinished)
                    SetPhase(Phase.OrbitFar);
                break;

            case Phase.OrbitFar:
                orbitAngle += orbitSpeed * 0.5f * Time.deltaTime;

                approachCheckTimer += Time.deltaTime;
                if (approachCheckTimer >= 1f)
                {
                    approachCheckTimer = 0f;
                    if (CountCommittedEnemies() < maxCloseEnemies
                        && Random.value < approachChancePerSecond)
                    {
                        SetPhase(Phase.ApproachClose);
                    }
                }
                break;

            case Phase.ApproachClose:
                orbitAngle += orbitSpeed * Time.deltaTime;
                phaseTimer += Time.deltaTime;

                if (distToPlayer <= closeOrbitRadius + 0.3f)
                {
                    SetPhase(Phase.ReadyToAttack);
                    break;
                }

                if (phaseTimer >= readyToAttackTimeout)
                {
                    orbitAngle += Random.Range(60f, 120f);
                    SetPhase(Phase.OrbitFar);
                }
                break;

            case Phase.ReadyToAttack:
                phaseTimer += Time.deltaTime;

                if (Time.time >= nextAttack && EnemyCombatManager.RequestAttackToken(this))
                {
                    SetPhase(Phase.Attacking);
                    break;
                }

                if (phaseTimer >= readyToAttackTimeout)
                {
                    orbitAngle += Random.Range(60f, 120f);
                    SetPhase(Phase.OrbitFar);
                }
                break;

            case Phase.Attacking:
                phaseTimer += Time.deltaTime;

                if (phaseTimer >= attackGiveUpTimeout)
                {
                    EnemyCombatManager.ReleaseToken(this);
                    nextAttack = Time.time + attackInterval;
                    orbitAngle += Random.Range(120f, 240f);
                    SetPhase(Phase.OrbitFar);
                    break;
                }

                if (distToPlayer <= attackRange && !hitLanded)
                {
                    if (animator != null) animator.SetTrigger(attackTrigger);
                    playerHealth?.TakeDamage(attackDamage, transform.position);
                    nextAttack = Time.time + attackInterval;
                    hitLanded = true;
                    hitLandedTime = phaseTimer;
                }

                if (hitLanded && phaseTimer >= hitLandedTime + attackFinishPause)
                {
                    EnemyCombatManager.ReleaseToken(this);
                    SetPhase(Phase.Reposition);
                }
                break;

            case Phase.Reposition:
                phaseTimer += Time.deltaTime;

                if (phaseTimer >= repositionDuration)
                {
                    orbitAngle += Random.Range(90f, 180f);
                    SetPhase(Phase.OrbitFar);
                }
                break;
        }
    }

    void SetPhase(Phase next)
    {
        phaseTimer = 0f;

        if (next == Phase.Attacking)
            hitLanded = false;

        if (next == Phase.Reposition && player != null)
        {
            repositionDir = transform.position - player.position;
            repositionDir.y = 0f;
            if (repositionDir.sqrMagnitude > 0.0001f)
                repositionDir.Normalize();
            else
                repositionDir = -transform.forward;
        }

        currentPhase = next;
    }

    void HandleMovement()
    {
        if (isKnockedBack)
        {
            ApplyKnockbackMove();
            return;
        }

        if (currentPhase == Phase.Spawning)
        {
            moveDir.x = 0f;
            moveDir.z = 0f;
            ApplyGravity();
            controller.Move(moveDir * Time.fixedDeltaTime);
            return;
        }

        Vector3 targetPos = GetTargetPosition();
        Vector3 toTarget = targetPos - transform.position;
        toTarget.y = 0f;

        float speedMult = currentPhase == Phase.Attacking ? 2.2f
                        : currentPhase == Phase.ApproachClose ? 1.2f
                        : currentPhase == Phase.Reposition ? 1.0f
                        : 0.7f;

        if (toTarget.magnitude > 0.15f)
        {
            moveDir.x = toTarget.normalized.x * currentSpeed * speedMult;
            moveDir.z = toTarget.normalized.z * currentSpeed * speedMult;
        }
        else
        {
            moveDir.x = 0f;
            moveDir.z = 0f;
        }

        Vector3 lookDir = player.position - transform.position;
        lookDir.y = 0f;
        if (lookDir.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(lookDir);

        if (animator != null)
        {
            Vector3 flatMoveDir = new Vector3(moveDir.x, 0f, moveDir.z);
            Vector3 localMove = transform.InverseTransformDirection(flatMoveDir);
            float safeSpeed = speed > 0.001f ? speed : 1f;

            animator.SetFloat(moveXFloat, localMove.x / safeSpeed);
            animator.SetFloat(moveZFloat, localMove.z / safeSpeed);
        }

        ApplyGravity();
        controller.Move(moveDir * Time.fixedDeltaTime);
    }

    Vector3 GetTargetPosition()
    {
        float rad;
        Vector3 toMe = transform.position - player.position;
        float currentAngle = Mathf.Atan2(toMe.z, toMe.x) * Mathf.Rad2Deg;
        float angleDiff = Mathf.DeltaAngle(currentAngle, orbitAngle);
        float clampedAngle = currentAngle + Mathf.Clamp(angleDiff, -15f, 15f);

        switch (currentPhase)
        {
            case Phase.OrbitFar:
                rad = clampedAngle * Mathf.Deg2Rad;
                return player.position + new Vector3(
                    Mathf.Cos(rad) * farOrbitRadius, 0f,
                    Mathf.Sin(rad) * farOrbitRadius);

            case Phase.ReadyToAttack:
                rad = clampedAngle * Mathf.Deg2Rad;
                return player.position + new Vector3(
                    Mathf.Cos(rad) * closeOrbitRadius, 0f,
                    Mathf.Sin(rad) * closeOrbitRadius);

            case Phase.ApproachClose:
                float t = readyToAttackTimeout > 0.001f ? Mathf.Clamp01(phaseTimer / readyToAttackTimeout) : 1f;
                float radius = Mathf.Lerp(farOrbitRadius, closeOrbitRadius, t);
                rad = clampedAngle * Mathf.Deg2Rad;
                return player.position + new Vector3(
                    Mathf.Cos(rad) * radius, 0f,
                    Mathf.Sin(rad) * radius);

            case Phase.Attacking:
                return player.position;

            case Phase.Reposition:
                return transform.position + repositionDir * repositionDistance;

            default:
                return transform.position;
        }
    }

    void ApplyKnockbackMove()
    {
        moveDir.x = knockbackDirection.x * storedKnockbackForce;
        moveDir.z = knockbackDirection.z * storedKnockbackForce;

        if (Time.time >= knockbackEndTime)
        {
            isKnockedBack = false;
            if (stunEndTime > Time.time)
                isStunned = true;
            else
                gameObject.layer = normalLayer;
        }

        ApplyGravity();
        controller.Move(moveDir * Time.fixedDeltaTime);
    }

    void ApplyGravity()
    {
        if (controller.isGrounded)
            moveDir.y = -2f;
        else
            moveDir.y += Physics.gravity.y * 2f * Time.fixedDeltaTime;
    }

    void HandleStun()
    {
        if (modelTransform != null)
        {
            modelTransform.localPosition = modelOriginalLocalPosition + new Vector3(
                Random.Range(-stunShakeIntensity, stunShakeIntensity),
                0f,
                Random.Range(-stunShakeIntensity, stunShakeIntensity)
            );
        }

        if (Time.time >= stunEndTime)
        {
            isStunned = false;
            if (modelTransform != null)
                modelTransform.localPosition = modelOriginalLocalPosition;
            gameObject.layer = normalLayer;
        }
    }

    Vector3 FindValidCloneSpawnPosition()
    {
        int groundMask = ~LayerMask.GetMask("Player", "Enemy", "EnemyKnockback", "Ignore Raycast");

        for (int attempt = 0; attempt < 12; attempt++)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float distance = Random.Range(cloneSpawnMinRadius, cloneSpawnMaxRadius);
            Vector3 candidate = transform.position + new Vector3(
                Mathf.Cos(angle) * distance,
                cloneSpawnHeightOffset,
                Mathf.Sin(angle) * distance
            );

            if (Physics.Raycast(candidate + Vector3.up * 2f, Vector3.down, out RaycastHit hit, 10f, groundMask, QueryTriggerInteraction.Ignore))
                return hit.point + Vector3.up * cloneSpawnHeightOffset;
        }

        return transform.position + Vector3.up * cloneSpawnHeightOffset;
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        System.Action deathCallback = OnDeath;

        if (generation < maxGeneration && cloneSpawnerPrefab != null && enemyPrefab != null)
        {
            Vector3 clonePos = FindValidCloneSpawnPosition();
            GameObject spawnerObj = Instantiate(cloneSpawnerPrefab, clonePos, Quaternion.identity);
            EnemyCloneSpawner spawner = spawnerObj.GetComponent<EnemyCloneSpawner>();
            if (spawner != null)
                spawner.Initialize(enemyPrefab, cloneSpawnerPrefab, generation + 1, maxGeneration, deathCallback);
        }

        deathCallback?.Invoke();
        Destroy(gameObject);
    }

    int CountCommittedEnemies()
    {
        int count = 0;
        Collider[] hits = Physics.OverlapSphere(player.position, farOrbitRadius + 1f);
        foreach (var h in hits)
        {
            if (h.gameObject == gameObject) continue;
            EnemyAI other = h.GetComponent<EnemyAI>();
            if (other != null &&
                (other.currentPhase == Phase.ApproachClose ||
                 other.currentPhase == Phase.ReadyToAttack ||
                 other.currentPhase == Phase.Attacking))
                count++;
        }
        return count;
    }
}
