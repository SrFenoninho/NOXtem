using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Collider))]
public class Hitbox : MonoBehaviour
{





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private float currentDamage;
    private float currentKnockback;
    private float currentStunDuration;
    private string targetTag;
    private Collider myCollider;
    private HashSet<GameObject> enemiesHit = new HashSet<GameObject>();
    private PlayerComboSYS comboSystem;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Awake()
    {
        myCollider = GetComponent<Collider>();
        if (myCollider != null)
        {
            myCollider.enabled = false;
            myCollider.isTrigger = true;
        }
        comboSystem = FindFirstObjectByType<PlayerComboSYS>(FindObjectsInactive.Include);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.isTrigger || other.CompareTag("Player")) return;

        EnemyAI enemy = other.GetComponentInParent<EnemyAI>();
        if (enemy != null)
        {
            if (!enemiesHit.Add(enemy.gameObject)) return;
            enemy.TakeDamage(currentDamage, currentKnockback, currentStunDuration);
            if (comboSystem != null) comboSystem.RegisterHit();
            return;
        }

        BossHealth bossHealthNew = other.GetComponentInParent<BossHealth>();
        if (bossHealthNew != null)
        {
            if (!enemiesHit.Add(bossHealthNew.gameObject)) return;
            bossHealthNew.TakeDamage(currentDamage);
            if (comboSystem != null) comboSystem.RegisterHit();
            return;
        }

        FinalBossAI boss = other.GetComponentInParent<FinalBossAI>();
        if (boss != null)
        {
            if (!enemiesHit.Add(boss.gameObject)) return;
            boss.TakeDamage(currentDamage);
            if (comboSystem != null) comboSystem.RegisterHit();
            return;
        }

        if (!string.IsNullOrEmpty(targetTag) && other.CompareTag(targetTag))
            enemiesHit.Add(other.gameObject);
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void EnableHitbox(float damage, string tag, PlayerCombat player = null, float knockback = 0f, float stunDuration = 0f)
    {
        currentDamage = damage;
        currentKnockback = knockback;
        currentStunDuration = stunDuration;
        targetTag = tag;
        enemiesHit.Clear();
        if (myCollider != null) myCollider.enabled = true;
    }

    public void DisableHitbox()
    {
        if (myCollider != null) myCollider.enabled = false;
    }
}
