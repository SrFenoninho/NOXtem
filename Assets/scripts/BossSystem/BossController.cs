using UnityEngine;

[RequireComponent(typeof(BossHealth))]
[RequireComponent(typeof(BossMovement))]
[RequireComponent(typeof(BossCombat))]
[RequireComponent(typeof(BossVFX))]
public class BossController : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    public enum BossPhase { Phase1, PillarEvent1, Phase2, PillarEvent2, Phase3, ReadyToDie, Cutscene }

    [Header("Current State")]
    public BossPhase currentPhase = BossPhase.Phase1;
    public IBossState currentState;

    [Header("References")]
    public Transform playerTarget;
    public PlayerHealth playerHealthRef;
    public Animator anim;

    public BossHealth health { get; private set; }
    public BossMovement movement { get; private set; }
    public BossCombat combat { get; private set; }
    public BossVFX vfx { get; private set; }

    public string nextSceneName = "cutscene 3";
    [HideInInspector]
    [UnityEngine.Serialization.FormerlySerializedAs("ultimoPilarNoMapa")]
    public BossPillar lastPillarOnMap;
    [HideInInspector] public float fleeCooldownTimer = 0f;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private bool cutsceneStarted = false;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Awake()
    {
        health = GetComponent<BossHealth>();
        movement = GetComponent<BossMovement>();
        combat = GetComponent<BossCombat>();
        vfx = GetComponent<BossVFX>();

        if (playerTarget == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) playerTarget = p.transform;
        }

        if (playerHealthRef == null && playerTarget != null)
        {
            playerHealthRef = playerTarget.GetComponent<PlayerHealth>();
        }
    }

    void Start()
    {
        health.Initialize(this);
        movement.Initialize(this);
        combat.Initialize(this);
        vfx.Initialize(this);

        TriggerPhase(BossPhase.Phase1);
    }

    void Update()
    {
        if (playerTarget == null) return;

        if (fleeCooldownTimer > 0f)
            fleeCooldownTimer -= Time.deltaTime;

        if (currentState != null)
            currentState.UpdateState(this);

        if (movement != null)
        {
            movement.UpdateAnimatorSpeed();

            if (movement.IsStuck())
            {
                if (currentState is BossState_Flee)
                {
                    movement.StopMovement();
                    TriggerPhase(currentPhase);
                }
                else if (currentState is BossState_Phase1_Cautious || currentState is BossState_Phase3_Exhausted)
                {
                    movement.StopMovement();
                    TriggerPhase(currentPhase);
                }
                else if (currentState is BossState_PillarCharge chargeState)
                {
                    movement.StopMovement();
                    chargeState.SkipRetreat();
                }
            }
        }
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void ChangeState(IBossState newState)
    {
        if (currentState != null)
            currentState.ExitState(this);

        currentState = newState;

        if (currentState != null)
            currentState.EnterState(this);
    }

    public void TriggerPhase(BossPhase newPhase)
    {
        currentPhase = newPhase;

        switch (currentPhase)
        {
            case BossPhase.Phase1:
                ChangeState(new BossState_Phase1_Cautious());
                break;
            case BossPhase.PillarEvent1:
            case BossPhase.PillarEvent2:
                ChangeState(new BossState_PillarCharge());
                break;
            case BossPhase.Phase2:
                ChangeState(new BossState_Phase2_Aggro());
                break;
            case BossPhase.Phase3:
                ChangeState(new BossState_Phase3_Exhausted());
                break;
            case BossPhase.ReadyToDie:
                FindLastPillar();
                ChangeState(new BossState_ReadyForCutscene());
                break;
        }
    }

    public void OnTookDamage(int consecutiveHits)
    {
        if (currentPhase == BossPhase.Cutscene) return;
        if (currentState is BossState_MeleeAttack || currentState is BossState_JumpAttack || currentState is BossState_PillarCharge || currentState is BossState_ReadyForCutscene)
            return;

        if (consecutiveHits >= 3)
        {
            health.ResetConsecutiveHits();
            ChangeState(new BossState_MeleeAttack());
            return;
        }

        ChangeState(new BossState_Stunned());
    }

    public void ExecuteFinalCutscene()
    {
        if (cutsceneStarted) return;
        cutsceneStarted = true;

        currentPhase = BossPhase.Cutscene;
        if (health != null) health.isInvulnerable = true;
        ChangeState(null);
        if (movement != null) movement.StopMovement();

        if (anim != null)
        {
            int stateId = Animator.StringToHash("FinalHit");
            if (anim.HasState(0, stateId))
                anim.Play("FinalHit");
        }

        Invoke(nameof(LoadNextScene), 4f);
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    private void FindLastPillar()
    {
        BossPillar[] allPillars = FindObjectsByType<BossPillar>(FindObjectsSortMode.None);
        var validPillars = new System.Collections.Generic.List<BossPillar>();

        foreach (BossPillar p in allPillars)
        {
            if (!p.isDestroyed)
                validPillars.Add(p);
        }

        if (validPillars.Count > 0)
        {
            int randomIndex = Random.Range(0, validPillars.Count);
            lastPillarOnMap = validPillars[randomIndex];
            lastPillarOnMap.isLastPillar = true;
            lastPillarOnMap.bossAssociado = GetComponent<FinalBossAI>();
            lastPillarOnMap.novoBossAssociado = this;
        }
    }

    private void LoadNextScene()
    {
        LoadingManager.Carregar(nextSceneName);
    }
}
