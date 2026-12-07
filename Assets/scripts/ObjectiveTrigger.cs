using UnityEngine;

public class ObjectiveTrigger : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [TextArea]
    public string objectiveText = "Objective: ";
    public bool needsInteraction = false;

    [Header("Glow Settings")]
    public bool enableGlow = true;
    [Tooltip("Optional EmersiveTextures reference. If empty, uses the one on this GameObject (or adds one at runtime).")]
    public EmersiveTextures emersiveTextures;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private bool playerInside = false;
    private bool triggered = false;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        if (enableGlow)
            emersiveTextures = GlowEmitter.EnableEmersive(gameObject, emersiveTextures);
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;
        if (GameStateManager.Instance != null && !GameStateManager.Instance.Is(GameState.Gameplay)) return;

        if (playerInside && !triggered && needsInteraction && Input.GetKeyDown(KeyCode.E))
            Trigger();
    }

    void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        playerInside = true;
        if (!needsInteraction)
            Trigger();
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInside = false;
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    void Trigger()
    {
        triggered = true;

        if (!string.IsNullOrEmpty(objectiveText))
            ObjectiveManager.Instance?.ShowObjective(objectiveText);

        emersiveTextures = GlowEmitter.DisableEmersive(gameObject, emersiveTextures);

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        MeshRenderer mesh = GetComponent<MeshRenderer>();
        if (mesh != null) mesh.enabled = false;
    }
}
