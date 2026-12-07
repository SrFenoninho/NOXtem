using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class InteractiveDoor : MonoBehaviour, IInteractable
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Door Settings")]
    public string requiredKeyName = "MainDoor";
    public bool isLocked = true;

    [Header("Teleport")]

    public Transform destination;

    [Header("Camera Angle After Teleport")]
    [Range(0f, 360f)]
    public float cameraHorizontalAngle = 0f;

    [Header("UI")]
    public Text messageText;

    [Header("Audio")]
    public AudioClip doorLockedSound;
    public AudioClip doorOpenSound;

    [Header("Crouch & Delay")]
    public bool forcePlayerToCrouch = false;
    public float crouchDelayBeforeTeleport = 0.5f;

    [Header("Update Objective (Optional)")]
    public bool updateObjectiveOnInteract = false;
    [TextArea] public string nextObjectiveText = "";

    [Header("Glow Settings")]
    public bool enableGlowWhenKeyAvailable = true;
    [Tooltip("Optional EmersiveTextures reference. If empty, uses the one on this GameObject (or adds one at runtime).")]
    public EmersiveTextures emersiveTextures;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private AudioSource audioSource;
    private bool hasGlowedThisRun = false;
    private bool isTeleporting = false;
    private bool hasUpdatedObjective = false;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null && (doorOpenSound != null || doorLockedSound != null))
            audioSource = gameObject.AddComponent<AudioSource>();

        InitializeGlow();
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void OnKeyPickedUp(string keyName)
    {
        if (!isLocked) return;

        if (keyName == requiredKeyName && !hasGlowedThisRun && enableGlowWhenKeyAvailable)
        {
            emersiveTextures = GlowEmitter.EnableEmersive(gameObject, emersiveTextures);
            hasGlowedThisRun = true;
        }
    }

    public string GetInteractMessage()
    {
        return isLocked
            ? $"Press E to open door (Requires {requiredKeyName} key)"
            : "Press E to open door";
    }

    public void Interact(GameObject player)
    {
        if (isTeleporting || player == null) return;

        if (isLocked)
        {
            PlayerKeys playerKeys = player.GetComponentInParent<PlayerKeys>();
            if (playerKeys != null && playerKeys.HasKey(requiredKeyName))
            {
                isLocked = false;

                emersiveTextures = GlowEmitter.DisableEmersive(gameObject, emersiveTextures);

                OpenDoor(player);
            }
            else
            {
                if (messageText != null)
                {
                    CancelInvoke(nameof(ClearMessage));
                    messageText.text = $"You need a {requiredKeyName} key.";
                    Invoke(nameof(ClearMessage), 2f);
                }

                if (doorLockedSound != null && audioSource != null)
                    audioSource.PlayOneShot(doorLockedSound);
            }
        }
        else
        {
            OpenDoor(player);
        }
    }

    public void OpenDoor(GameObject player)
    {
        if (isTeleporting || player == null || destination == null) return;

        if (doorOpenSound != null && audioSource != null)
            audioSource.PlayOneShot(doorOpenSound);

        CharacterController controller = player.GetComponent<CharacterController>();
        FPMove fpMove = player.GetComponent<FPMove>();

        if (forcePlayerToCrouch && fpMove != null)
        {
            isTeleporting = true;
            fpMove.ForceCrouch();
            StartCoroutine(TeleportAfterDelay(player, controller, fpMove));
        }
        else
        {
            PerformTeleport(player, controller, fpMove);
        }
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    void InitializeGlow()
    {
        if (!enableGlowWhenKeyAvailable || !isLocked) return;

        emersiveTextures = GlowEmitter.DisableEmersive(gameObject, emersiveTextures);
    }

    IEnumerator TeleportAfterDelay(GameObject player, CharacterController controller, FPMove fpMove)
    {
        yield return new WaitForSeconds(crouchDelayBeforeTeleport);

        if (player == null || destination == null)
        {
            isTeleporting = false;
            yield break;
        }

        PerformTeleport(player, controller, fpMove);
        isTeleporting = false;
    }

    void PerformTeleport(GameObject player, CharacterController controller, FPMove fpMove)
    {
        float currentYRotation = player.transform.eulerAngles.y;

        if (controller != null)
        {
            controller.enabled = false;
            player.transform.position = destination.position;
            player.transform.rotation = Quaternion.Euler(0f, currentYRotation + cameraHorizontalAngle, 0f);
            controller.enabled = true;
        }
        else
        {
            player.transform.position = destination.position;
            player.transform.rotation = Quaternion.Euler(0f, currentYRotation + cameraHorizontalAngle, 0f);
        }

        if (fpMove != null)
            fpMove.ResetCameraPitch();

        if (messageText != null)
        {
            CancelInvoke(nameof(ClearMessage));
            messageText.text = "Door opened";
            Invoke(nameof(ClearMessage), 2f);
        }

        if (updateObjectiveOnInteract && !hasUpdatedObjective && !string.IsNullOrEmpty(nextObjectiveText))
        {
            hasUpdatedObjective = true;
            ObjectiveManager.Instance?.ShowObjective(nextObjectiveText);
        }
    }

    void ClearMessage()
    {
        if (messageText != null) messageText.text = "";
    }
}
