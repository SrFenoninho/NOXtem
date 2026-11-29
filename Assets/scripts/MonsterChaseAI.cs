using UnityEngine;

public class MonsterChaseAI : MonoBehaviour
{





    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    public Transform player;
    public float speed = 3f;
    public float attackDamage = 10f;
    public float attackInterval = 1f;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private bool chasing = false;
    private float nextAttack = 0f;
    private bool playerInZone = false;
    private PlayerHealth playerHealth;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Update()
    {
        if (!chasing || player == null) return;

        Vector3 direction = player.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.0001f)
        {
            direction.Normalize();
            transform.position += direction * speed * Time.deltaTime;
            transform.LookAt(transform.position - direction);
        }

        if (playerInZone && Time.time >= nextAttack && playerHealth != null)
        {
            playerHealth.TakeDamage(attackDamage, transform.position);
            nextAttack = Time.time + attackInterval;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerHealth = other.GetComponentInParent<PlayerHealth>();
            if (playerHealth != null)
                playerInZone = true;
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && playerHealth == null)
        {
            playerHealth = other.GetComponentInParent<PlayerHealth>();
            if (playerHealth != null)
                playerInZone = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInZone = false;
            playerHealth = null;
        }
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void StartChasing()
    {
        chasing = true;
    }
}
