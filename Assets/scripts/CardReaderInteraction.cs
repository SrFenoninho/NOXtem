using UnityEngine;
using UnityEngine.UI;

public class CardReaderInteraction : MonoBehaviour, IInteractable
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Door Settings")]

    public SimpleLockedDoor doorToUnlock;
    public string keyName = "Keycard";

    [Header("UI")]
    public Text messageText;

    [Header("Update Objective (Optional)")]
    public bool updateObjectiveOnInteract = false;
    [TextArea] public string nextObjectiveText = "";

    [Header("Glow Settings")]
    public bool enableGlow = true;
    [Tooltip("Optional EmersiveTextures reference. If empty, uses the one on this GameObject (or adds one at runtime).")]
    public EmersiveTextures emersiveTextures;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private bool isUnlocked = false;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        InitializeGlow();
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void OnKeyPickedUp(string pickedKeyName)
    {
        if (isUnlocked) return;

        if (pickedKeyName == this.keyName && enableGlow)
            emersiveTextures = GlowEmitter.EnableEmersive(gameObject, emersiveTextures);
    }

    public string GetInteractMessage()
    {
        return isUnlocked ? "Already unlocked" : "Press E to use card reader";
    }

    public void Interact(GameObject player)
    {
        if (isUnlocked || player == null) return;

        PlayerKeys playerKeys = player.GetComponentInParent<PlayerKeys>();
        if (playerKeys == null) return;

        if (playerKeys.HasKey(keyName))
        {
            UnlockDoor();
            isUnlocked = true;

            emersiveTextures = GlowEmitter.DisableEmersive(gameObject, emersiveTextures);

            if (messageText != null)
            {
                CancelInvoke(nameof(ClearMessage));
                messageText.text = "Access Granted!";
                Invoke(nameof(ClearMessage), 2f);
            }
            if (updateObjectiveOnInteract && !string.IsNullOrEmpty(nextObjectiveText))
            {
                ObjectiveManager.Instance?.ShowObjective(nextObjectiveText);
            }
        }
        else
        {
            if (messageText != null)
            {
                CancelInvoke(nameof(ClearMessage));
                messageText.text = $"You need a {keyName}";
                Invoke(nameof(ClearMessage), 2f);
            }
        }
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    void InitializeGlow()
    {
        if (!enableGlow) return;

        emersiveTextures = GlowEmitter.DisableEmersive(gameObject, emersiveTextures);
    }

    void UnlockDoor()
    {
        if (doorToUnlock != null)
            doorToUnlock.Unlock();
    }

    void ClearMessage()
    {
        if (messageText != null)
            messageText.text = "";
    }
}
