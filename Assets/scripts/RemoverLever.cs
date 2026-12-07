using UnityEngine;

public class RemoverLever : MonoBehaviour, IInteractable
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Main Action")]
    [Tooltip("Drag the scene object to destroy when the lever is pulled")]
    public GameObject objectToRemove;

    [Header("Lever Animation")]
    public Transform leverArm;
    public Vector3 activatedRotation = new Vector3(-60f, 0f, 0f);
    public float animationSpeed = 5f;

    [Header("Audio")]
    public AudioClip leverSound;

    [Header("UI & Objective")]
    public string interactMessage = "Press E to pull lever";
    public bool updateObjectiveOnInteract = false;
    [TextArea] public string nextObjectiveText = "";

    [Header("Glow Settings")]
    [Tooltip("Optional EmersiveTextures reference. If empty, uses the one on this GameObject if present.")]
    public EmersiveTextures emersiveTextures;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private bool isActivated = false;
    private bool isAnimating = false;
    private Quaternion targetRotation;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        if (leverArm != null)
            targetRotation = leverArm.localRotation;
    }

    void Update()
    {
        if (!isAnimating || leverArm == null) return;

        leverArm.localRotation = Quaternion.Lerp(
            leverArm.localRotation, targetRotation, Time.deltaTime * animationSpeed);

        if (Quaternion.Angle(leverArm.localRotation, targetRotation) < 0.05f)
        {
            leverArm.localRotation = targetRotation;
            isAnimating = false;
        }
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public string GetInteractMessage()
    {
        if (isActivated) return "";
        return interactMessage;
    }

    public void Interact(GameObject player)
    {
        if (isActivated) return;
        Activate();
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    void Activate()
    {
        isActivated = true;

        emersiveTextures = GlowEmitter.DisableEmersive(gameObject, emersiveTextures);

        if (leverArm != null)
        {
            targetRotation = Quaternion.Euler(activatedRotation);
            isAnimating = true;
        }

        if (leverSound != null)
            AudioSource.PlayClipAtPoint(leverSound, transform.position);

        if (objectToRemove != null)
            Destroy(objectToRemove);

        if (updateObjectiveOnInteract && !string.IsNullOrEmpty(nextObjectiveText))
            ObjectiveManager.Instance?.ShowObjective(nextObjectiveText);
    }
}
