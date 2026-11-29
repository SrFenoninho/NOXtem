using UnityEngine;
using UnityEngine.UI;

public class Lever : MonoBehaviour, IInteractable
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Lever Settings")]
    public string leverID = "Lever_A";

    [Header("Animation")]
    [Tooltip("Transform of the visual part that rotates on activation (e.g. lever arm)")]
    public Transform leverArm;
    public Vector3 activatedRotation = new Vector3(-60f, 0f, 0f);
    public float animationSpeed = 5f;

    [Header("Audio")]
    public AudioClip leverSound;

    [Header("UI")]
    public Text messageText;

    [Header("Update Objective (Optional)")]
    public bool updateObjectiveOnInteract = false;
    [TextArea] public string nextObjectiveText = "";

    [Header("Glow Settings")]
    public bool enableGlow = true;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private AudioSource audioSource;
    private bool isActivated = false;
    private bool isAnimating = false;
    private Quaternion targetRotation;
    private GlowEmitter leverGlow;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        if (leverArm != null)
            targetRotation = leverArm.localRotation;

        if (enableGlow)
        {
            leverGlow = GetComponent<GlowEmitter>();
            if (leverGlow == null)
            {
                leverGlow = gameObject.AddComponent<GlowEmitter>();
                leverGlow.glowColor = Color.white;
            }
            leverGlow.EnableGlow();
        }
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
        return isActivated
            ? "Generator already active"
            : "Press E to activate generator";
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

        if (leverArm != null)
        {
            targetRotation = Quaternion.Euler(activatedRotation);
            isAnimating = true;
        }

        if (leverSound != null && audioSource != null)
            audioSource.PlayOneShot(leverSound);

        if (leverGlow != null)
            leverGlow.DisableGlow();

        if (LeverSystem.Instance != null)
            LeverSystem.Instance.OnLeverActivated();

        if (updateObjectiveOnInteract && !string.IsNullOrEmpty(nextObjectiveText))
            ObjectiveManager.Instance?.ShowObjective(nextObjectiveText);
    }
}
