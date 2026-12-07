using UnityEngine;
using UnityEngine.UI;

public class Keys : MonoBehaviour, IInteractable
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Key Settings")]
    public string keyName = "Door";
    public string displayName = "";
    public string keyDescription = "";

    [Header("UI")]

    public Text messageText;

    [Header("Update Objective (Optional)")]
    public bool updateObjectiveOnInteract = false;
    [TextArea] public string nextObjectiveText = "";

    [Header("Audio")]
    public AudioClip pickupSound;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private bool alreadyPickedUp = false;
    private string shownMessage;





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public bool IsPickedUp => alreadyPickedUp;

    public string GetInteractMessage()
    {
        return $"Press E to pick up {(string.IsNullOrEmpty(displayName) ? keyName : displayName)} key.";
    }

    public void Interact(GameObject player)
    {
        if (alreadyPickedUp) return;

        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);

        string name = string.IsNullOrEmpty(displayName) ? keyName : displayName;
        InventoryItem item = new InventoryItem(keyName, name, "key", keyDescription);
        InventoryManager.Instance?.AddItem(item);

        if (player != null)
        {
            PlayerKeys playerKeys = player.GetComponentInParent<PlayerKeys>();
            if (playerKeys != null)
                playerKeys.AddKey(keyName);
        }

        alreadyPickedUp = true;

        if (messageText != null)
        {
            shownMessage = $"You picked up: {name}.";
            messageText.text = shownMessage;
            Invoke(nameof(ClearMessage), 2f);
        }

        NotifyDoorsAboutKey(keyName);

        if (updateObjectiveOnInteract && !string.IsNullOrEmpty(nextObjectiveText))
            ObjectiveManager.Instance?.ShowObjective(nextObjectiveText);

        foreach (Collider col in GetComponentsInChildren<Collider>())
            col.enabled = false;

        foreach (Renderer r in GetComponentsInChildren<Renderer>())
            r.enabled = false;

        RotateObject rotator = GetComponent<RotateObject>();
        if (rotator != null)
            rotator.StopEffects();

        GlowEmitter.DisableEmersive(gameObject);

        if (messageText != null)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y - 1000f, transform.position.z);
            Destroy(gameObject, 2.1f);
        }
        else
        {
            Destroy(gameObject);
        }
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    void NotifyDoorsAboutKey(string pickedKeyName)
    {
        foreach (InteractiveDoor door in FindObjectsByType<InteractiveDoor>(FindObjectsSortMode.None))
            door.OnKeyPickedUp(pickedKeyName);

        foreach (LockedDoor door in FindObjectsByType<LockedDoor>(FindObjectsSortMode.None))
            door.OnKeyPickedUp(pickedKeyName);

        foreach (CardReaderInteraction reader in FindObjectsByType<CardReaderInteraction>(FindObjectsSortMode.None))
            reader.OnKeyPickedUp(pickedKeyName);

        foreach (ElevatorDoors elevator in FindObjectsByType<ElevatorDoors>(FindObjectsSortMode.None))
            elevator.OnKeyPickedUp(pickedKeyName);
    }

    void ClearMessage()
    {
        if (messageText != null && messageText.text == shownMessage)
            messageText.text = "";
    }
}
