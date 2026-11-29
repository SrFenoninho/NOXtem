using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class BossState_PillarCharge : IBossState
{




    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private Coroutine routine;
    private bool hitPillar = false;
    private bool retreatAborted = false;





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void EnterState(BossController boss)
    {
        if (!HasIntactPillar())
        {
            AdvancePhase(boss);
            return;
        }

        boss.health.isInvulnerable = true;
        routine = boss.StartCoroutine(ChargeRoutine(boss));
    }

    public void UpdateState(BossController boss) { }

    public void ExitState(BossController boss)
    {
        boss.health.isInvulnerable = false;
        boss.movement.SetRotationUpdate(true);
        if (boss.movement.agent != null)
            boss.movement.agent.acceleration = 30f;

        if (routine != null)
        {
            boss.StopCoroutine(routine);
            routine = null;
        }
    }

    public void SkipRetreat()
    {
        retreatAborted = true;
    }

    public void OnPillarHit(BossController boss)
    {
        hitPillar = true;
        boss.movement.StopMovement();
        AdvancePhase(boss);
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    private bool HasIntactPillar()
    {
        foreach (BossPillar p in Object.FindObjectsByType<BossPillar>(FindObjectsSortMode.None))
        {
            if (p != null && !p.isDestroyed && !p.isLastPillar)
                return true;
        }
        return false;
    }

    private void AdvancePhase(BossController boss)
    {
        if (boss.currentPhase == BossController.BossPhase.PillarEvent1)
            boss.TriggerPhase(BossController.BossPhase.Phase2);
        else if (boss.currentPhase == BossController.BossPhase.PillarEvent2)
            boss.TriggerPhase(BossController.BossPhase.Phase3);
    }

    private IEnumerator ChargeRoutine(BossController boss)
    {
        while (!hitPillar)
        {
            if (!HasIntactPillar())
            {
                AdvancePhase(boss);
                yield break;
            }

            if (boss.playerTarget == null) yield break;

            boss.movement.SetRotationUpdate(true);
            if (boss.movement.agent != null)
                boss.movement.agent.acceleration = 30f;

            retreatAborted = false;

            if (Vector3.Distance(boss.transform.position, boss.playerTarget.position) < 12f)
            {
                Vector3 targetPoint = boss.transform.position;
                float maxDist = 0f;
                bool foundPoint = false;

                foreach (Vector3 point in boss.movement.tacticalPoints)
                {
                    float d = Vector3.Distance(point, boss.playerTarget.position);
                    if (d > maxDist)
                    {
                        maxDist = d;
                        targetPoint = point;
                        foundPoint = true;
                    }
                }

                if (!foundPoint)
                {
                    Vector3 dirAway = boss.transform.position - boss.playerTarget.position;
                    dirAway.y = 0f;
                    dirAway = dirAway.sqrMagnitude > 0.0001f ? dirAway.normalized : -boss.transform.forward;
                    targetPoint = boss.transform.position + dirAway * 8f;
                }

                boss.movement.MoveTo(targetPoint, boss.movement.runSpeed * 1.3f);

                float safetyTimer = 0f;
                NavMeshAgent agent = boss.movement.agent;
                while (boss.playerTarget != null && !retreatAborted &&
                       Vector3.Distance(boss.transform.position, boss.playerTarget.position) < 12f &&
                       safetyTimer < 2.5f)
                {
                    safetyTimer += Time.deltaTime;
                    bool arrived = agent != null && agent.enabled && agent.isOnNavMesh &&
                                   agent.hasPath && !agent.pathPending &&
                                   agent.remainingDistance <= agent.stoppingDistance + 0.8f;
                    if (arrived) break;
                    yield return null;
                }
            }

            if (boss.playerTarget == null) yield break;

            boss.movement.StopMovement();
            boss.movement.LookAt(boss.playerTarget.position);
            boss.combat.TriggerAnim("Roar");
            yield return new WaitForSeconds(1.0f);

            if (boss.playerTarget == null) yield break;

            Vector3 chargeDirection = boss.playerTarget.position - boss.transform.position;
            chargeDirection.y = 0f;
            chargeDirection = chargeDirection.sqrMagnitude > 0.0001f ? chargeDirection.normalized : boss.transform.forward;

            Vector3 desiredChargeEnd = boss.transform.position + chargeDirection * 30f;
            if (NavMesh.Raycast(boss.transform.position, desiredChargeEnd, out NavMeshHit navHit, NavMesh.AllAreas))
                desiredChargeEnd = navHit.position;
            else if (NavMesh.SamplePosition(desiredChargeEnd, out NavMeshHit sampleHit, 5f, NavMesh.AllAreas))
                desiredChargeEnd = sampleHit.position;

            boss.movement.SetRotationUpdate(false);
            if (boss.movement.agent != null) boss.movement.agent.acceleration = 200f;
            boss.movement.MoveTo(desiredChargeEnd, boss.movement.chargeSpeed * 1.2f);

            float elapsedCharge = 0f;

            while (elapsedCharge < 5f && !hitPillar)
            {
                if (boss.playerTarget != null &&
                    Vector3.Distance(boss.transform.position, boss.playerTarget.position) <= 2.2f)
                {
                    boss.combat.DealAreaDamage(30f, 35f);
                }
                elapsedCharge += Time.deltaTime;
                yield return null;
            }

            if (boss.movement.agent != null) boss.movement.agent.acceleration = 30f;

            if (!hitPillar)
            {
                boss.movement.StopMovement();
                yield return new WaitForSeconds(1.5f);
            }
        }
    }
}
