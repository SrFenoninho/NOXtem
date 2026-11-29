using UnityEngine;

public class FPCombat : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Light Attack")]
    public float lightDamage = 25f;
    public float lightAttackDuration = 0.3f;
    public float attackCooldown = 0.2f;

    [Header("Knockback and Stun")]
    public float lightKnockback = 5f;
    public float lightStunDuration = 0.5f;

    [Header("Impulse")]
    public float lightImpulseForce = 3f;

    [Header("Hitbox")]
    public Hitbox attackHitbox;
    public string enemyTag = "Enemy";

    [Header("Defense")]
    public HitboxDefense defenseHitbox;
    public Camera fpCamera;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private bool canAttack = true;
    private bool isDefending = false;
    private PlayerComboSYS comboSystem;
    private FPMove fpMove;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        comboSystem = GetComponent<PlayerComboSYS>();
        fpMove = GetComponent<FPMove>();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;
        if (GameStateManager.Instance != null && !GameStateManager.Instance.Is(GameState.Gameplay))
        {
            EndDefenseIfActive();
            return;
        }

        HandleDefense();

        if (isDefending) return;
        if (!canAttack) return;

        if (Input.GetMouseButtonDown(0))
            LightAttack();
    }

    void OnDisable()
    {
        CancelAttack();
        EndDefenseIfActive();
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void CancelAttack()
    {
        CancelInvoke(nameof(EndHitWindow));
        CancelInvoke(nameof(EndAttack));
        EndHitWindow();
        canAttack = true;
    }

    public void OnHitLanded()
    {
        if (comboSystem != null)
            comboSystem.RegisterHit();
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    void EndDefenseIfActive()
    {
        if (!isDefending) return;
        isDefending = false;
        if (fpMove != null) fpMove.inputBlocked = false;
        if (defenseHitbox != null) defenseHitbox.DeactivateDefense();
    }

    void HandleDefense()
    {
        bool wasDefending = isDefending;
        isDefending = Input.GetMouseButton(1);

        if (isDefending && !wasDefending)
        {
            CancelAttack();
            if (fpMove != null) fpMove.inputBlocked = true;
            if (defenseHitbox != null)
            {
                if (fpCamera != null && defenseHitbox.spawnPoint != null)
                {
                    defenseHitbox.spawnPoint.rotation = Quaternion.Euler(
                        0f, fpCamera.transform.eulerAngles.y, 0f);
                }
                defenseHitbox.ActivateDefense();
            }
        }

        if (!isDefending && wasDefending)
        {
            if (fpMove != null) fpMove.inputBlocked = false;
            if (defenseHitbox != null)
                defenseHitbox.DeactivateDefense();
        }
    }

    void LightAttack()
    {
        canAttack = false;

        if (attackHitbox != null)
            attackHitbox.EnableHitbox(lightDamage, enemyTag, null, lightKnockback, lightStunDuration);

        Invoke(nameof(EndHitWindow), lightAttackDuration);
        Invoke(nameof(EndAttack), lightAttackDuration + attackCooldown);
    }

    void EndHitWindow()
    {
        if (attackHitbox != null) attackHitbox.DisableHitbox();
    }

    void EndAttack() => canAttack = true;
}
