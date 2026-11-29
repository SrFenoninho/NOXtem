using UnityEngine;

public class BossState_ReadyForCutscene : IBossState
{




    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void EnterState(BossController boss)
    {
        boss.health.isInvulnerable = true;
    }

    public void UpdateState(BossController boss)
    {
        if (boss.lastPillarOnMap != null)
        {
            if (Vector3.Distance(boss.transform.position, boss.lastPillarOnMap.transform.position) > 3.5f)
            {
                boss.movement.MoveTo(boss.lastPillarOnMap.transform.position, boss.movement.walkSpeed * 0.4f);
            }
            else
            {
                boss.movement.StopMovement();
            }
        }
        else
        {
            boss.movement.StopMovement();
        }
    }

    public void ExitState(BossController boss)
    {
        if (boss != null && boss.health != null)
            boss.health.isInvulnerable = false;
    }
}
