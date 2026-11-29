using UnityEngine;

public class LeverSystem : MonoBehaviour
{





    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Levers")]
    [Tooltip("Drag the scene Lever objects here")]
    public Lever[] levers;

    [Header("Room Lights")]
    [Tooltip("Unity lights that turn on when all levers are activated")]
    public Light[] roomLights;

    [Header("Audio")]
    public AudioClip powerOnSound;

    [Header("UI")]
    public UnityEngine.UI.Text messageText;

    [Header("Update Objective (When All Completed)")]
    public bool updateObjectiveOnRestore = false;
    [TextArea] public string nextObjectiveText = "Power restored, move forward.";





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    public static LeverSystem Instance { get; private set; }

    private AudioSource audioSource;
    private int leversActivated = 0;
    private bool powerRestored = false;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        SetRoomLights(false, includeCeilingLights: true);
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void OnLeverActivated()
    {
        if (powerRestored || levers == null || levers.Length == 0) return;

        leversActivated++;

        int remaining = levers.Length - leversActivated;

        if (messageText != null)
        {
            CancelInvoke(nameof(ClearMessage));
            messageText.text = remaining > 0
                ? $"Generators activated: {leversActivated}/{levers.Length}"
                : "";
            if (remaining > 0)
                Invoke(nameof(ClearMessage), 3f);
        }

        if (leversActivated >= levers.Length)
            RestorePower();
    }

    public bool IsPowerRestored() => powerRestored;





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    void RestorePower()
    {
        powerRestored = true;

        if (powerOnSound != null && audioSource != null)
            audioSource.PlayOneShot(powerOnSound);

        bool hasDarknessManager = DarknessManager.Instance != null;
        SetRoomLights(true, includeCeilingLights: !hasDarknessManager);

        if (hasDarknessManager)
            DarknessManager.Instance.OnPowerRestored();

        if (messageText != null)
        {
            CancelInvoke(nameof(ClearMessage));
            messageText.text = "Power restored!";
            Invoke(nameof(ClearMessage), 4f);
        }

        if (updateObjectiveOnRestore && !string.IsNullOrEmpty(nextObjectiveText))
            ObjectiveManager.Instance?.ShowObjective(nextObjectiveText);
    }

    void SetRoomLights(bool on, bool includeCeilingLights)
    {
        if (roomLights != null)
        {
            foreach (Light l in roomLights)
                if (l != null) l.enabled = on;
        }

        if (!includeCeilingLights) return;

        CeilingLight[] ceilingLights = Object.FindObjectsByType<CeilingLight>(FindObjectsSortMode.None);
        foreach (CeilingLight cLight in ceilingLights)
        {
            if (cLight == null) continue;
            if (on) cLight.TurnOn();
            else if (!cLight.startPowered) cLight.TurnOff();
        }
    }

    void ClearMessage()
    {
        if (messageText != null)
            messageText.text = "";
    }
}
