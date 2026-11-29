using UnityEngine;

[RequireComponent(typeof(Collider))]
public class DarknessPromptTrigger : MonoBehaviour
{



    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Prompt Settings")]
    [TextArea] public string promptMessage = "Press [F] to turn on Lighter";
    public float promptDuration = 4f;
    public bool triggerOnlyOnce = false;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private bool hasTriggered = false;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Awake()
    {
        Collider col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (hasTriggered && triggerOnlyOnce) return;

        if (DarknessManager.Instance != null &&
            !DarknessManager.Instance.IsDark() &&
            !DarknessManager.Instance.IsInDarkZone())
            return;

        if (other.CompareTag("Player") || other.GetComponentInParent<FPMove>() != null)
        {
            Lighter lighter = other.GetComponentInChildren<Lighter>();
            if (lighter == null) lighter = other.transform.root.GetComponentInChildren<Lighter>();

            if (lighter != null && !lighter.IsLit())
            {
                ObjectiveManager.Instance?.ShowHint(promptMessage, promptDuration);
                if (triggerOnlyOnce) hasTriggered = true;
            }
        }
    }
}
