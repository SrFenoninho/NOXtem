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





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private bool isGameActive = false;
    private GlowEmitter terminalGlow;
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

        if (enableGlow && terminalGlow != null)
            terminalGlow.EnableGlow();
    }

    public void OnGameComplete()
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

        terminalGlow = GetComponent<GlowEmitter>();
        if (terminalGlow == null)
        {
            terminalGlow = gameObject.AddComponent<GlowEmitter>();
            terminalGlow.glowColor = Color.white;
        }

        terminalGlow.EnableGlow();
    }

    void OpenMinigame()
    {
        isGameActive = true;

        if (activeFpMove != null)
        {
            activeFpMove.inputBlocked = true;
            activeFpMove.cameraBlocked = true;
        }

        if (terminalGlow != null && enableGlow)
            terminalGlow.DisableGlow();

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
