using UnityEngine;
using UnityEngine.UI;

public class PlayerInteraction : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Raycast Settings")]

    public Camera playerCamera;
    public float interactionDistance = 3f;
    public LayerMask interactableLayer;

    [Header("UI")]
    public CrosshairUI crosshairUI;
    public Text messageText;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private IInteractable currentInteractable;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Update()
    {
        if (Time.timeScale == 0f) return;
        if (GameStateManager.Instance != null && !GameStateManager.Instance.Is(GameState.Gameplay))
        {
            ClearFocus();
            return;
        }

        CheckForInteractable();

        if (Input.GetKeyDown(KeyCode.E) && currentInteractable != null)
        {
            if (currentInteractable is Object uo && uo == null)
            {
                ClearFocus();
                return;
            }

            string prevMsg = messageText != null ? messageText.text : null;
            currentInteractable.Interact(gameObject);

            if (currentInteractable is Object uoAfter && uoAfter == null)
            {
                ClearFocus();
            }
            else if (messageText != null && messageText.text == prevMsg)
            {
                messageText.text = currentInteractable.GetInteractMessage();
            }
        }
    }

    void OnDisable()
    {
        ClearFocus();
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    void CheckForInteractable()
    {
        if (playerCamera == null) return;

        if (currentInteractable is Object destroyedObj && destroyedObj == null)
            ClearFocus();

        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance, interactableLayer, QueryTriggerInteraction.Collide))
        {
            IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();

            if (interactable != null && !IsBlockedByObstacle(ray, hit))
            {
                if (currentInteractable != interactable)
                {
                    currentInteractable = interactable;
                    if (crosshairUI != null) crosshairUI.SetInteract();

                    if (messageText != null)
                        messageText.text = interactable.GetInteractMessage();
                }
                return;
            }
        }

        ClearFocus();
    }

    bool IsBlockedByObstacle(Ray ray, RaycastHit targetHit)
    {
        float checkDistance = targetHit.distance - 0.05f;
        if (checkDistance <= 0f) return false;

        int obstacleMask = ~(LayerMask.GetMask("Player", "Ignore Raycast") | interactableLayer.value);
        if (Physics.Raycast(ray, out RaycastHit obstacleHit, checkDistance, obstacleMask, QueryTriggerInteraction.Ignore))
            return obstacleHit.transform.root != targetHit.transform.root;

        return false;
    }

    void ClearFocus()
    {
        if (currentInteractable == null) return;

        currentInteractable = null;
        if (crosshairUI != null) crosshairUI.SetNormal();

        if (messageText != null)
            messageText.text = "";
    }
}
