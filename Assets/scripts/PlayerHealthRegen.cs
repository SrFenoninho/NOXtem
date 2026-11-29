using UnityEngine;

public class PlayerHealthRegen : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Regeneration Settings")]
    public float regenAmount = 2f;
    public float regenInterval = 5f;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private PlayerHealth playerHealth;
    private float nextRegen = 0f;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        playerHealth = GetComponent<PlayerHealth>();
        nextRegen = Time.time + regenInterval;
    }

    void Update()
    {
        if (Time.time >= nextRegen)
        {
            Regenerate();
            nextRegen = Time.time + regenInterval;
        }
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    void Regenerate()
    {
        if (playerHealth == null || !playerHealth.enabled || playerHealth.currentHealth <= 0f) return;

        if (playerHealth.currentHealth < playerHealth.maxHealth)
        {
            playerHealth.currentHealth = Mathf.Min(playerHealth.maxHealth, playerHealth.currentHealth + regenAmount);
        }
    }
}
