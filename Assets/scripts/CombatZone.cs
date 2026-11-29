using System.Collections.Generic;
using UnityEngine;

public class CombatZone : MonoBehaviour
{





    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("References")]
    public FPCombat fpCombat;
    public Lighter lighter;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    public static bool InCombatZone => activeZones.Count > 0;

    private static readonly HashSet<CombatZone> activeZones = new HashSet<CombatZone>();
    private readonly HashSet<Collider> playerColliders = new HashSet<Collider>();





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Awake()
    {
        activeZones.Remove(this);
        Apply(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        bool wasEmpty = playerColliders.Count == 0;
        playerColliders.Add(other);

        if (wasEmpty)
        {
            activeZones.Add(this);
            Apply(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (!playerColliders.Remove(other)) return;

        if (playerColliders.Count == 0)
        {
            activeZones.Remove(this);
            Apply(false);
        }
    }

    void OnDisable()
    {
        if (activeZones.Remove(this))
            Apply(false);
        playerColliders.Clear();
    }

    void OnDestroy()
    {
        activeZones.Remove(this);
        playerColliders.Clear();
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStaticState()
    {
        activeZones.Clear();
    }

    void Apply(bool active)
    {
        if (fpCombat != null) fpCombat.enabled = active;
        if (lighter != null) lighter.inputBlocked = active;
        if (active && lighter != null) lighter.ForceLight(false);
    }
}
