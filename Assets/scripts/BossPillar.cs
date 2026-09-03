using UnityEngine;

public class BossPillar : MonoBehaviour, IInteractable
{



    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Models")]

    public GameObject pillarIntact;
    [UnityEngine.Serialization.FormerlySerializedAs("pilarDestruido")]
    public GameObject pillarDestroyed;

    [HideInInspector] public bool isLastPillar = false;
    [HideInInspector] public FinalBossAI bossAssociado;
    [HideInInspector] public BossController novoBossAssociado;
    [HideInInspector]
    [UnityEngine.Serialization.FormerlySerializedAs("jaDestruido")]
    public bool isDestroyed = false;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    private void Start()
    {
        if (pillarIntact != null) pillarIntact.SetActive(true);
        if (pillarDestroyed != null) pillarDestroyed.SetActive(false);

        if (bossAssociado == null) bossAssociado = FindFirstObjectByType<FinalBossAI>();
        if (novoBossAssociado == null) novoBossAssociado = FindFirstObjectByType<BossController>();
    }


    private void OnTriggerEnter(Collider other)
    {
        if (isLastPillar && other.CompareTag("Player"))
        {
            TriggerFinalCutscene(other.gameObject);
            return;
        }

        CheckBossCollision(other.gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isLastPillar && collision.gameObject.CompareTag("Player"))
        {
            TriggerFinalCutscene(collision.gameObject);
            return;
        }

        CheckBossCollision(collision.gameObject);
    }




    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    private void TriggerFinalCutscene(GameObject player)
    {
        if (novoBossAssociado != null && novoBossAssociado.currentPhase == BossController.BossPhase.ReadyToDie)
            novoBossAssociado.ExecuteFinalCutscene();
        else if (bossAssociado != null && bossAssociado.IsReadyForExecution())
            bossAssociado.ExecuteFinalCutscene(player.transform);
    }

    private void CheckBossCollision(GameObject obj)
    {
        if (isDestroyed || isLastPillar) return;

        BossController boss = obj.GetComponentInParent<BossController>();
        if (boss == null) boss = obj.GetComponent<BossController>();

        if (boss != null)
        {
            if (boss.currentState is BossState_PillarCharge chargeState)
            {
                HandleBossImpact();
                chargeState.OnPillarHit(boss);

                if (boss.health != null)
                {
                    bool wasInvul = boss.health.isInvulnerable;
                    boss.health.isInvulnerable = false;
                    boss.health.TakeDamage(10f);
                    boss.health.isInvulnerable = wasInvul;
                }
            }
        }
    }




    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void HandleBossImpact()
    {
        if (isDestroyed || isLastPillar) return;

        isDestroyed = true;

        if (pillarDestroyed != null)
        {
            GameObject debris = Instantiate(pillarDestroyed);
            debris.transform.position = pillarIntact != null ? pillarIntact.transform.position : transform.position;
            debris.transform.rotation = pillarIntact != null ? pillarIntact.transform.rotation : transform.rotation;
            debris.SetActive(true);
        }

        if (pillarIntact != null) pillarIntact.SetActive(false);
    }

    public void Interact(GameObject interactor)
    {
        if (isLastPillar) TriggerFinalCutscene(interactor);
    }

    public string GetInteractMessage()
    {
        if (isLastPillar)
        {
            if (novoBossAssociado != null && novoBossAssociado.currentPhase == BossController.BossPhase.ReadyToDie) return "Finalizar!";
            if (bossAssociado != null && bossAssociado.IsReadyForExecution()) return "Finalizar!";
        }
        return "";
    }
}
