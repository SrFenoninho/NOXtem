using UnityEngine;

public class EnemySpawn : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Spawn Settings")]

    public GameObject enemyPrefab;
    public GameObject cloneSpawnerPrefab;
    public int enemyCount = 20;
    public float spawnRadius = 10f;
    public float spawnHeightOffset = 2f;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private int currentEnemies = 0;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        SpawnAllEnemies();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, spawnRadius * 0.3f);
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    void SpawnAllEnemies()
    {
        for (int i = 0; i < enemyCount; i++)
            SpawnEnemy();
    }

    Vector3 FindValidSpawnPosition()
    {
        int groundMask = ~LayerMask.GetMask("Player", "Enemy", "EnemyKnockback", "Ignore Raycast");

        for (int attempt = 0; attempt < 12; attempt++)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float distance = Random.Range(spawnRadius * 0.3f, spawnRadius);

            Vector3 candidate = transform.position + new Vector3(
                Mathf.Cos(angle) * distance,
                spawnHeightOffset,
                Mathf.Sin(angle) * distance
            );

            if (Physics.Raycast(candidate + Vector3.up * 2f, Vector3.down, out RaycastHit hit, 12f, groundMask, QueryTriggerInteraction.Ignore))
                return hit.point + Vector3.up * spawnHeightOffset;
        }

        float fallbackAngle = Random.Range(0f, Mathf.PI * 2f);
        float fallbackDist = Random.Range(spawnRadius * 0.3f, spawnRadius);
        return transform.position + new Vector3(
            Mathf.Cos(fallbackAngle) * fallbackDist,
            spawnHeightOffset,
            Mathf.Sin(fallbackAngle) * fallbackDist
        );
    }

    void SpawnEnemy()
    {
        Vector3 spawnPos = FindValidSpawnPosition();

        if (cloneSpawnerPrefab != null && enemyPrefab != null)
        {
            GameObject spawnerObj = Instantiate(cloneSpawnerPrefab, spawnPos, Quaternion.identity);
            EnemyCloneSpawner spawner = spawnerObj.GetComponent<EnemyCloneSpawner>();
            if (spawner != null)
            {
                EnemyAI aiPrefab = enemyPrefab.GetComponent<EnemyAI>();
                int maxGen = aiPrefab != null ? aiPrefab.maxGeneration : 3;
                spawner.Initialize(enemyPrefab, cloneSpawnerPrefab, 0, maxGen, HandleEnemyDeath);
            }
        }
        else if (enemyPrefab != null)
        {
            GameObject enemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
            EnemyAI ai = enemy.GetComponent<EnemyAI>();
            if (ai != null)
            {
                ai.isOriginal = false;
                ai.generation = 0;
                ai.enemyPrefab = enemyPrefab;
                ai.cloneSpawnerPrefab = cloneSpawnerPrefab;
                ai.OnDeath += HandleEnemyDeath;
                EnemyCombatManager.Register(ai);
            }
        }
    }

    void HandleEnemyDeath()
    {
        currentEnemies = EnemyCombatManager.EnemyCount;
    }
}
