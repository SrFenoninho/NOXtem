using UnityEngine;

public class BossState_Flee : IBossState
{




    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private Vector3 targetFleePoint;
    private float fleeTimeout = 3.5f;
    private float timer = 0f;





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void EnterState(BossController boss)
    {
        timer = 0f;
        boss.health.isInvulnerable = false;
        boss.fleeCooldownTimer = 4.0f;

        if (boss.playerTarget == null)
        {
            boss.TriggerPhase(boss.currentPhase);
            return;
        }

        Vector3 bestPoint = boss.transform.position;
        float maxDistance = 0f;
        bool foundPoint = false;

        foreach (Vector3 point in boss.movement.tacticalPoints)
        {
            float distFromPlayer = Vector3.Distance(point, boss.playerTarget.position);

            if (distFromPlayer > maxDistance)
            {
                maxDistance = distFromPlayer;
                bestPoint = point;
                foundPoint = true;
            }
        }

        if (foundPoint)
        {
            targetFleePoint = bestPoint;
        }
        else
        {
            Vector3 dirAway = boss.transform.position - boss.playerTarget.position;
            dirAway.y = 0f;
            dirAway = dirAway.sqrMagnitude > 0.0001f ? dirAway.normalized : -boss.transform.forward;
            targetFleePoint = boss.transform.position + dirAway * 6f;
            if (UnityEngine.AI.NavMesh.SamplePosition(targetFleePoint, out UnityEngine.AI.NavMeshHit hit, 5f, UnityEngine.AI.NavMesh.AllAreas))
                targetFleePoint = hit.position;
        }

        boss.movement.MoveTo(targetFleePoint, boss.movement.runSpeed * 1.35f);
        if (boss.movement.agent != null)
        {
            boss.movement.agent.acceleration = 120f;
            boss.movement.agent.autoBraking = true;
        }
    }

    public void UpdateState(BossController boss)
    {
        timer += Time.deltaTime;

        UnityEngine.AI.NavMeshAgent agent = boss.movement.agent;
        bool arrivedAtDestination = agent != null && agent.enabled && agent.isOnNavMesh &&
                               agent.hasPath && !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.8f;

        if (arrivedAtDestination || timer >= fleeTimeout)
        {
            boss.TriggerPhase(boss.currentPhase);
        }
    }

    public void ExitState(BossController boss)
    {
        if (boss.movement.agent != null)
        {
            boss.movement.agent.acceleration = 30f;
        }
    }
}
