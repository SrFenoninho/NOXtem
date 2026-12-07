using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GeneratorMinigame : MonoBehaviour, IInteractable
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Minigame UI")]
    public GameObject minigameUI;
    public Image radialImage;

    [Tooltip("Drag the crosshair here to hide it during the minigame")]
    public RawImage crosshairUI;

    [Header("Mechanics")]
    [UnityEngine.Serialization.FormerlySerializedAs("puxoesNecessarios")]
    public int pullsRequired = 3;
    [UnityEngine.Serialization.FormerlySerializedAs("velocidadeInicial")]
    public float initialSpeed = 0.5f;
    [UnityEngine.Serialization.FormerlySerializedAs("winZonaInicio")]
    public float winZoneStart = 0.8f;
    [UnityEngine.Serialization.FormerlySerializedAs("winZonaFim")]
    public float winZoneEnd = 0.95f;

    [Header("Result (Gate)")]
    [UnityEngine.Serialization.FormerlySerializedAs("portaoParaSubir")]
    public Transform gateToRaise;
    [UnityEngine.Serialization.FormerlySerializedAs("alturaSubida")]
    public float raiseHeight = 4f;
    [UnityEngine.Serialization.FormerlySerializedAs("tempoDeSubida")]
    public float raiseTime = 4f;

    [Header("Audio")]
    public AudioSource audioSource;
    [UnityEngine.Serialization.FormerlySerializedAs("somPuxarAcerto")]
    public AudioClip pullSuccessSound;
    [UnityEngine.Serialization.FormerlySerializedAs("somPuxarErro")]
    public AudioClip pullFailSound;
    [UnityEngine.Serialization.FormerlySerializedAs("somMotorLigado")]
    public AudioClip engineOnSound;

    [Header("Glow Settings")]
    [Tooltip("Optional EmersiveTextures reference. If empty, uses the one on this GameObject if present.")]
    public EmersiveTextures emersiveTextures;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private bool isPlaying = false;
    private bool isSolved = false;
    private bool hadGlowBeforeMinigame = false;
    private float wheelProgress = 0f;
    private int pullsDone = 0;
    private float currentSpeed;
    private float wheelDirection = 1f;
    private FPMove activeFpMove;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    private void Start()
    {
        if (minigameUI != null)
            minigameUI.SetActive(false);
    }

    private void Update()
    {
        if (!isPlaying) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CancelMinigame();
            return;
        }

        wheelProgress += Time.unscaledDeltaTime * currentSpeed * wheelDirection;

        if (wheelProgress >= 1.0f)
        {
            wheelProgress = 1.0f;
            wheelDirection = -1f;
        }
        else if (wheelProgress <= 0f)
        {
            wheelProgress = 0f;
            wheelDirection = 1f;
        }

        if (radialImage != null)
            radialImage.fillAmount = wheelProgress;

        if (Input.GetMouseButtonDown(0))
        {
            if (wheelProgress >= winZoneStart && wheelProgress <= winZoneEnd)
                RegisterSuccess();
            else
                RegisterFail();
        }
    }

    private void OnDisable()
    {
        if (isPlaying)
            CancelMinigame();
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void Interact(GameObject interactor)
    {
        if (isSolved || isPlaying) return;
        if (minigameUI == null || radialImage == null) return;

        activeFpMove = interactor != null ? interactor.GetComponentInParent<FPMove>() : null;
        if (activeFpMove == null)
            activeFpMove = FindFirstObjectByType<FPMove>();

        if (activeFpMove != null)
        {
            activeFpMove.inputBlocked = true;
            activeFpMove.cameraBlocked = true;
        }

        GameStateManager.Instance?.PushState(GameState.Minigame);
        minigameUI.SetActive(true);

        if (crosshairUI != null)
            crosshairUI.enabled = false;

        pullsDone = 0;
        wheelProgress = 0f;
        wheelDirection = 1f;
        currentSpeed = initialSpeed;
        radialImage.fillAmount = 0f;

        EmersiveTextures activeEmersive = emersiveTextures != null ? emersiveTextures : GetComponent<EmersiveTextures>();
        hadGlowBeforeMinigame = activeEmersive != null && activeEmersive.enabled;
        if (hadGlowBeforeMinigame)
            emersiveTextures = GlowEmitter.DisableEmersive(gameObject, activeEmersive);

        Time.timeScale = 0f;
        isPlaying = true;
    }

    public string GetInteractMessage() => isSolved ? "Generator On" : "Start Generator";




    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    private void RegisterSuccess()
    {
        pullsDone++;
        wheelProgress = 0f;
        wheelDirection = 1f;
        currentSpeed += 0.2f;

        if (audioSource != null && pullSuccessSound != null)
            audioSource.PlayOneShot(pullSuccessSound);

        if (pullsDone >= pullsRequired)
            WinMinigame();
    }

    private void RegisterFail()
    {
        wheelProgress = 0f;
        wheelDirection = 1f;

        if (audioSource != null && pullFailSound != null)
            audioSource.PlayOneShot(pullFailSound);
    }

    private void CancelMinigame()
    {
        if (!isPlaying) return;

        isPlaying = false;

        if (minigameUI != null)
            minigameUI.SetActive(false);

        if (crosshairUI != null)
            crosshairUI.enabled = true;

        if (activeFpMove != null)
        {
            activeFpMove.inputBlocked = false;
            activeFpMove.cameraBlocked = false;
            activeFpMove = null;
        }

        Time.timeScale = 1f;
        GameStateManager.Instance?.PopState();

        if (hadGlowBeforeMinigame)
        {
            emersiveTextures = GlowEmitter.EnableEmersive(gameObject, emersiveTextures);
            hadGlowBeforeMinigame = false;
        }
    }

    private void WinMinigame()
    {
        isPlaying = false;
        isSolved = true;
        hadGlowBeforeMinigame = false;

        emersiveTextures = GlowEmitter.DisableEmersive(gameObject, emersiveTextures);

        if (minigameUI != null)
            minigameUI.SetActive(false);

        if (crosshairUI != null)
            crosshairUI.enabled = true;

        if (activeFpMove != null)
        {
            activeFpMove.inputBlocked = false;
            activeFpMove.cameraBlocked = false;
            activeFpMove = null;
        }

        Time.timeScale = 1f;
        GameStateManager.Instance?.PopState();

        if (audioSource != null && engineOnSound != null)
            audioSource.PlayOneShot(engineOnSound);

        if (gateToRaise != null)
            StartCoroutine(RaiseGateRoutine());
    }

    private IEnumerator RaiseGateRoutine()
    {
        Vector3 startPos = gateToRaise.position;
        Vector3 targetPos = startPos + new Vector3(0, raiseHeight, 0);

        if (raiseTime <= 0f)
        {
            gateToRaise.position = targetPos;
            yield break;
        }

        float elapsed = 0f;

        while (elapsed < raiseTime)
        {
            elapsed += Time.deltaTime;
            gateToRaise.position = Vector3.Lerp(startPos, targetPos, elapsed / raiseTime);
            yield return null;
        }

        gateToRaise.position = targetPos;
    }
}
