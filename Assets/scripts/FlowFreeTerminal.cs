using UnityEngine;
using TMPro;

public class FlowFreeTerminal : MonoBehaviour, IInteractable
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("UI References")]

    public TextMeshProUGUI messageText;
    public GameObject flowFreeUI;

    [Header("Settings")]
    public string sceneToLoadOnComplete = "NextLevel";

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
    private bool isGameActive = false;
    private FPMove activeFpMove;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        InitializeGlow();
    }

    void OnDisable()
    {
        if (isGameActive)
            ForceClose();
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public string GetInteractMessage()
    {
        if (isGameActive) return "Game in progress...";
        return "Press E to access terminal";
    }

    public void Interact(GameObject player)
    {
        if (isGameActive) return;

        activeFpMove = player != null ? player.GetComponentInParent<FPMove>() : null;
        if (activeFpMove == null)
            activeFpMove = FindFirstObjectByType<FPMove>();

        OpenMinigame();
    }

    public void ForceClose()
    {
        if (!isGameActive) return;

        isGameActive = false;

        if (flowFreeUI != null)
            flowFreeUI.SetActive(false);

        if (activeFpMove != null)
        {
            activeFpMove.inputBlocked = false;
            activeFpMove.cameraBlocked = false;
            activeFpMove = null;
        }

        Time.timeScale = 1f;
        GameStateManager.Instance?.PopState(GameState.Minigame);

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        if (enableGlow)
            emersiveTextures = GlowEmitter.EnableEmersive(gameObject, emersiveTextures);
    }

    public void OnGameComplete()
    {
        if (!isGameActive) return;

        isGameActive = false;
        emersiveTextures = GlowEmitter.DisableEmersive(gameObject, emersiveTextures);

        if (flowFreeUI != null)
            flowFreeUI.SetActive(false);

        if (activeFpMove != null)
        {
            activeFpMove.inputBlocked = false;
            activeFpMove.cameraBlocked = false;
            activeFpMove = null;
        }

        Time.timeScale = 1f;
        GameStateManager.Instance?.PopState(GameState.Minigame);

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        if (updateObjectiveOnInteract && !string.IsNullOrEmpty(nextObjectiveText))
            ObjectiveManager.Instance?.ShowObjective(nextObjectiveText);

        if (!string.IsNullOrEmpty(sceneToLoadOnComplete))
            LoadingManager.Carregar(sceneToLoadOnComplete);
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    void InitializeGlow()
    {
        if (!enableGlow) return;

        emersiveTextures = GlowEmitter.EnableEmersive(gameObject, emersiveTextures);
    }

    void OpenMinigame()
    {
        isGameActive = true;

        if (activeFpMove != null)
        {
            activeFpMove.inputBlocked = true;
            activeFpMove.cameraBlocked = true;
        }

        emersiveTextures = GlowEmitter.DisableEmersive(gameObject, emersiveTextures);

        if (flowFreeUI != null)
            flowFreeUI.SetActive(true);

        Time.timeScale = 0f;
        GameStateManager.Instance?.PushState(GameState.Minigame);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (messageText != null)
            messageText.text = "";
    }
}
