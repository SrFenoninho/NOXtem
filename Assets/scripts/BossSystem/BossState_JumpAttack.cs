using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class BossState_JumpAttack : IBossState
{




    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private Coroutine routine;





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void EnterState(BossController boss)
    {
        routine = boss.StartCoroutine(JumpRoutine(boss));
    }

    public void UpdateState(BossController boss) { }

    public void ExitState(BossController boss)
    {
        if (routine != null)
        {
            boss.StopCoroutine(routine);
            routine = null;
        }

        RestoreNavMeshAgent(boss);
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    private void RestoreNavMeshAgent(BossController boss)
    {
        if (boss == null || boss.movement == null || boss.movement.agent == null) return;

        NavMeshAgent agent = boss.movement.agent;
        if (!agent.enabled || !agent.isOnNavMesh)
        {
            Vector3 landingPos = boss.transform.position;
            if (NavMesh.SamplePosition(landingPos, out NavMeshHit hit, 10f, NavMesh.AllAreas))
                landingPos = hit.position;

            boss.transform.position = landingPos;
            agent.enabled = true;
            if (!agent.isOnNavMesh)
                agent.Warp(landingPos);
        }

        boss.movement.StopMovement();
    }

    private IEnumerator JumpRoutine(BossController boss)
    {
        if (boss.playerTarget == null || boss.movement.agent == null)
        {
            boss.TriggerPhase(boss.currentPhase);
            yield break;
        }

        boss.movement.StopMovement();
        boss.movement.LookAt(boss.playerTarget.position);
        boss.combat.TriggerAnim("JumpAttack");

        yield return new WaitForSeconds(0.4f);

        if (boss.playerTarget == null || boss.movement.agent == null)
        {
            boss.TriggerPhase(boss.currentPhase);
            yield break;
        }

        Vector3 startPos = boss.transform.position;
        Vector3 targetPos = boss.playerTarget.position;
        if (NavMesh.SamplePosition(targetPos, out NavMeshHit navHit, 5f, NavMesh.AllAreas))
            targetPos = navHit.position;

        boss.movement.agent.enabled = false;
        float airTime = Mathf.Max(0.1f, boss.combat.jumpAirTime);
        float elapsed = 0f;

        while (elapsed < airTime)
        {
            float normalizedTime = elapsed / airTime;
            Vector3 currentPos = Vector3.Lerp(startPos, targetPos, normalizedTime);
            currentPos.y += Mathf.Sin(normalizedTime * Mathf.PI) * boss.combat.jumpHeight;
            boss.transform.position = currentPos;
            elapsed += Time.deltaTime;
            yield return null;
        }

        boss.transform.position = targetPos;
        RestoreNavMeshAgent(boss);

        boss.vfx.TriggerCameraShake(0.8f, 0.4f);
        boss.vfx.PlayAoeParticles();
        boss.combat.DealAreaDamage(boss.combat.jumpAttackDamage, 35f);

        boss.combat.nextJumpAttackTime = Time.time + boss.combat.jumpAttackCooldown;

        yield return new WaitForSeconds(1.5f);
        boss.TriggerPhase(boss.currentPhase);
    }
}
