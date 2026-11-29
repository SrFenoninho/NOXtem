using UnityEngine;
using TMPro;
using System.Collections;

public class ObjectiveManager : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Initial Objective")]
    [TextArea] public string initialObjective = "Objective: Turn on the generators.";
    public float initialDelay = 10f;

    [Header("Notification Panel (bottom corner)")]
    public GameObject notificationPanel;
    public TMP_Text notificationText;

    [Header("Full Panel (center screen - TAB)")]
    public GameObject fullPanel;
    public TMP_Text fullText;

    [Header("Duration")]
    public float notificationDuration = 5f;
    public float fadeDuration = 0.5f;

    [Header("Audio")]
    public AudioClip objectiveSound;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    public static ObjectiveManager Instance { get; private set; }

    private string currentObjective = "";
    private bool fullPanelOpen = false;
    private Coroutine notificationCoroutine;
    private Coroutine initialObjectiveCoroutine;
    private AudioSource audioSource;
    private CanvasGroup notificationCanvasGroup;

    private TPMove tpMove;
    private FPMove fpMove;
    private OrbitCam orbitCam;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        if (notificationPanel != null)
        {
            notificationCanvasGroup = notificationPanel.GetComponent<CanvasGroup>();
            if (notificationCanvasGroup == null)
                notificationCanvasGroup = notificationPanel.AddComponent<CanvasGroup>();
        }
    }

    void Start()
    {
        tpMove = FindAnyObjectByType<TPMove>();
        fpMove = FindAnyObjectByType<FPMove>();
        orbitCam = FindAnyObjectByType<OrbitCam>();

        if (notificationPanel != null && notificationCoroutine == null)
            notificationPanel.SetActive(false);

        if (fullPanel != null)
            fullPanel.SetActive(false);

        if (!string.IsNullOrEmpty(initialObjective))
            initialObjectiveCoroutine = StartCoroutine(ShowInitialObjective());
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (fullPanelOpen)
            {
                if (GameStateManager.Instance == null || GameStateManager.Instance.Is(GameState.Paused))
                    CloseFullPanel();
            }
            else
            {
                if (GameStateManager.Instance != null && !GameStateManager.Instance.Is(GameState.Gameplay))
                    return;

                OpenFullPanel();
            }
        }
    }

    void OnDestroy()
    {
        if (fullPanelOpen)
            CloseFullPanel();

        if (Instance == this)
            Instance = null;
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void ShowObjective(string text)
    {
        if (string.IsNullOrEmpty(text)) return;

        if (initialObjectiveCoroutine != null)
        {
            StopCoroutine(initialObjectiveCoroutine);
            initialObjectiveCoroutine = null;
        }

        currentObjective = text;

        if (fullText != null)
            fullText.text = currentObjective;

        if (objectiveSound != null && audioSource != null)
            audioSource.PlayOneShot(objectiveSound);

        ShowNotification(currentObjective, notificationDuration);
    }

    public void ShowHint(string text, float duration = -1f)
    {
        if (string.IsNullOrEmpty(text)) return;

        float displayDuration = duration > 0f ? duration : notificationDuration;
        ShowNotification(text, displayDuration);
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    IEnumerator ShowInitialObjective()
    {
        yield return new WaitForSeconds(initialDelay);
        initialObjectiveCoroutine = null;

        if (string.IsNullOrEmpty(currentObjective))
            ShowObjective(initialObjective);
    }

    void ShowNotification(string message, float duration)
    {
        if (notificationPanel == null || notificationText == null) return;

        if (notificationCoroutine != null)
            StopCoroutine(notificationCoroutine);

        notificationCoroutine = StartCoroutine(NotificationRoutine(message, duration));
    }

    IEnumerator NotificationRoutine(string message, float duration)
    {
        notificationText.text = message;
        notificationPanel.SetActive(true);

        yield return FadeCanvasGroup(notificationCanvasGroup, 0f, 1f, fadeDuration);

        yield return new WaitForSeconds(duration);

        yield return FadeCanvasGroup(notificationCanvasGroup, 1f, 0f, fadeDuration);

        notificationPanel.SetActive(false);
        notificationCoroutine = null;
    }

    IEnumerator FadeCanvasGroup(CanvasGroup cg, float from, float to, float duration)
    {
        if (cg == null) yield break;

        if (duration <= 0f)
        {
            cg.alpha = to;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            cg.alpha = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }
        cg.alpha = to;
    }

    void OpenFullPanel()
    {
        if (fullPanel == null) return;
        if (string.IsNullOrEmpty(currentObjective)) return;

        fullPanelOpen = true;
        if (fullText != null)
            fullText.text = currentObjective;
        fullPanel.SetActive(true);

        GameStateManager.Instance?.PushState(GameState.Paused);

        if (notificationCoroutine != null)
        {
            StopCoroutine(notificationCoroutine);
            notificationCoroutine = null;
        }
        if (notificationPanel != null)
            notificationPanel.SetActive(false);

        SetMovementBlocked(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void CloseFullPanel()
    {
        if (!fullPanelOpen) return;

        fullPanelOpen = false;
        if (fullPanel != null)
            fullPanel.SetActive(false);

        SetMovementBlocked(false);
        GameStateManager.Instance?.PopState(GameState.Paused);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void SetMovementBlocked(bool blocked)
    {
        if (tpMove != null) tpMove.inputBlocked = blocked;
        if (fpMove != null)
        {
            fpMove.inputBlocked = blocked;
            fpMove.cameraBlocked = blocked;
        }
        if (orbitCam != null) orbitCam.enabled = !blocked;
    }
}
