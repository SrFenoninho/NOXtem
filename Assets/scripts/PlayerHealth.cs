using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Health Settings")]
    public float maxHealth = 100f;

    public float currentHealth;

    [Header("Damage Settings")]
    [HideInInspector] public bool isDefending = false;
    public float damageCooldown = 1f;

    [Header("Knockback Settings")]
    public float knockbackForce = 5f;
    public float knockbackDuration = 0.3f;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private float nextDamage = 0f;
    private bool isDead = false;

    private float currentKnockbackForce;
    private bool isKnockedBack = false;
    private float knockbackEndTime;
    private Vector3 knockbackDirection;
    private CharacterController characterController;
    private Animator anim;
    private PlayerCombat playerCombat;
    private FPCombat fpCombat;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        currentHealth = maxHealth;
        characterController = GetComponent<CharacterController>();
        anim = GetComponentInChildren<Animator>();
        playerCombat = GetComponent<PlayerCombat>();
        fpCombat = GetComponent<FPCombat>();

        if (PlayerPrefs.HasKey("PlayerKeys"))
        {
            PlayerKeys keys = GetComponent<PlayerKeys>();
            if (keys != null)
            {
                keys.ClearKeys();
                string joinedKeys = PlayerPrefs.GetString("PlayerKeys", "");
                if (!string.IsNullOrEmpty(joinedKeys))
                {
                    string[] keyArray = joinedKeys.Split(new[] { ',' }, System.StringSplitOptions.RemoveEmptyEntries);
                    foreach (string key in keyArray)
                    {
                        keys.AddKey(key);
                        if (InventoryManager.Instance != null && !InventoryManager.Instance.HasItem(key))
                            InventoryManager.Instance.AddItem(new InventoryItem(key, key, "key"));
                    }
                }
            }
        }

        if (SaveSystem.loadSaveOnStart)
        {
            SaveSystem.ApplySaveToPlayer(gameObject);
        }
    }

    void FixedUpdate()
    {
        if (!isKnockedBack) return;

        if (characterController != null && characterController.enabled)
            characterController.Move(knockbackDirection * currentKnockbackForce * Time.fixedDeltaTime);

        if (Time.time >= knockbackEndTime)
            isKnockedBack = false;
    }

    void OnGUI()
    {
        float boxWidth = 50f;
        float boxHeight = 25f;
        float margin = 20f;

        float xPos = Screen.width - boxWidth - margin;
        float yPos = Screen.height - boxHeight - margin;

        GUI.Box(new Rect(xPos, yPos, boxWidth, boxHeight),
            Mathf.Max(0f, currentHealth).ToString("F0"));
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void TakeDamage(float damageAmount, Vector3 damageSourcePosition)
    {
        if (isDead) return;

        if (isDefending)
        {
            Vector3 dirToSource = damageSourcePosition - transform.position;
            dirToSource.y = 0f;
            if (dirToSource.sqrMagnitude > 0.0001f)
            {
                dirToSource.Normalize();
                float angle = Vector3.Angle(transform.forward, dirToSource);
                if (angle <= 75f)
                    return;
            }
        }

        if (Time.time < nextDamage) return;

        currentHealth = Mathf.Max(0f, currentHealth - damageAmount);
        nextDamage = Time.time + damageCooldown;

        currentKnockbackForce = knockbackForce;

        knockbackDirection = transform.position - damageSourcePosition;
        knockbackDirection.y = 0f;
        if (knockbackDirection.sqrMagnitude > 0.0001f)
            knockbackDirection.Normalize();
        else
            knockbackDirection = -transform.forward;

        isKnockedBack = true;
        knockbackEndTime = Time.time + knockbackDuration;

        if (anim != null) anim.SetTrigger("takeDamage");
        if (playerCombat != null) playerCombat.CancelAttack();
        if (fpCombat != null) fpCombat.CancelAttack();

        if (currentHealth <= 0f)
            Die();
    }

    public void TakeAreaDamageWithKnockback(float damageAmount, Vector3 damageSourcePosition, float customForce, float customDuration)
    {
        if (isDead || Time.time < nextDamage) return;

        currentHealth = Mathf.Max(0f, currentHealth - damageAmount);
        nextDamage = Time.time + damageCooldown;

        currentKnockbackForce = customForce;

        knockbackDirection = transform.position - damageSourcePosition;
        knockbackDirection.y = 0f;
        if (knockbackDirection.sqrMagnitude > 0.0001f)
            knockbackDirection.Normalize();
        else
            knockbackDirection = -transform.forward;

        isKnockedBack = true;
        knockbackEndTime = Time.time + customDuration;

        if (anim != null) anim.SetTrigger("takeDamage");
        if (playerCombat != null) playerCombat.CancelAttack();
        if (fpCombat != null) fpCombat.CancelAttack();

        if (currentHealth <= 0f)
            Die();
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    void Die()
    {
        if (isDead) return;
        isDead = true;
        LoadingManager.Carregar(SceneManager.GetActiveScene().buildIndex);
    }
}
