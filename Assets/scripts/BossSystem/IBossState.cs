using UnityEngine;

public interface IBossState
{



    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    void EnterState(BossController boss);
    void UpdateState(BossController boss);
    void ExitState(BossController boss);
}
