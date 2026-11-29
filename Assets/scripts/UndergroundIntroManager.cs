using System.Collections;
using TMPro;
using UnityEngine;

public class UndergroundIntroManager : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Player & Camera")]
    public FPMove playerMovement;
    public Transform playerCamera;

    [Header("Audio")]
    public AudioClip firstAudio;
    public AudioClip secondAudio;
    public AudioClip punchAudio;

    [Header("Elevator Doors")]
    public Transform door1;
    public Transform door2;
    public Vector3 doorMoveDirection = Vector3.right;
    public float jammedDistance = 0.5f;
    public float openDuration = 1f;

    [Header("Punch Settings")]
    public float punchForce = 1500f;

    [Header("UI")]
    public TMP_Text messageText;

    [Header("Timings")]
    public float shakeDuration = 4f;
    public float shakeMagnitude = 0.05f;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private AudioSource audioSource;
    private bool waitingForPunch = false;
    private bool cutsceneActive = false;
    private Vector3 cameraOriginalLocalPos;

    private Vector3 door1StartPos;
    private Vector3 door2StartPos;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

        if (playerCamera != null)
            cameraOriginalLocalPos = playerCamera.localPosition;

        if (door1 != null)
        {
            door1StartPos = door1.localPosition;
            Rigidbody rb1 = door1.GetComponent<Rigidbody>();
            if (rb1 != null) rb1.isKinematic = true;
        }

        if (door2 != null)
        {
            door2StartPos = door2.localPosition;
            Rigidbody rb2 = door2.GetComponent<Rigidbody>();
            if (rb2 != null) rb2.isKinematic = true;
        }

        if (messageText != null) messageText.text = "";

        StartCutscene();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        if (waitingForPunch && Input.GetMouseButtonDown(0))
            PerformPunch();
    }

    void OnDestroy()
    {
        if (cutsceneActive)
        {
            cutsceneActive = false;
            if (playerCamera != null) playerCamera.localPosition = cameraOriginalLocalPos;
            if (playerMovement != null) playerMovement.inputBlocked = false;
            GameStateManager.Instance?.PopState(GameState.Cutscene);
        }
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    void StartCutscene()
    {
        cutsceneActive = true;
        if (playerMovement != null) playerMovement.inputBlocked = true;

        GameStateManager.Instance?.PushState(GameState.Cutscene);

        StartCoroutine(IntroSequenceRoutine());
    }

    IEnumerator IntroSequenceRoutine()
    {
        if (firstAudio != null)
        {
            audioSource.clip = firstAudio;
            audioSource.loop = false;
            audioSource.Play();

            while (audioSource.isPlaying)
            {
                ApplyCameraShake();
                yield return null;
            }
        }
        else if (shakeDuration > 0f)
        {
            float elapsed = 0f;
            while (elapsed < shakeDuration)
            {
                elapsed += Time.deltaTime;
                ApplyCameraShake();
                yield return null;
            }
        }

        if (playerCamera != null)
            playerCamera.localPosition = cameraOriginalLocalPos;

        audioSource.Stop();
        float audioDuration = 0f;
        if (secondAudio != null)
        {
            audioSource.PlayOneShot(secondAudio);
            audioDuration = secondAudio.length;
        }

        yield return OpenDoorsJammedRoutine();

        if (audioDuration > openDuration)
            yield return new WaitForSeconds(audioDuration - openDuration);

        if (messageText != null)
            messageText.text = "Left Click to force the door open";

        waitingForPunch = true;
    }

    void ApplyCameraShake()
    {
        if (playerCamera == null) return;
        float x = Random.Range(-1f, 1f) * shakeMagnitude;
        float y = Random.Range(-1f, 1f) * shakeMagnitude;
        playerCamera.localPosition = new Vector3(
            cameraOriginalLocalPos.x + x,
            cameraOriginalLocalPos.y + y,
            cameraOriginalLocalPos.z);
    }

    IEnumerator OpenDoorsJammedRoutine()
    {
        Vector3 moveDirNorm = doorMoveDirection.normalized;
        Vector3 door1TargetPos = door1StartPos + (moveDirNorm * jammedDistance);
        Vector3 door2TargetPos = door2StartPos + (moveDirNorm * jammedDistance);

        if (openDuration > 0f)
        {
            float elapsed = 0f;
            while (elapsed < openDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / openDuration);
                float smoothStep = Mathf.SmoothStep(0f, 1f, t);

                if (door1 != null)
                    door1.localPosition = Vector3.Lerp(door1StartPos, door1TargetPos, smoothStep);

                if (door2 != null)
                    door2.localPosition = Vector3.Lerp(door2StartPos, door2TargetPos, smoothStep);

                yield return null;
            }
        }

        if (door1 != null) door1.localPosition = door1TargetPos;
        if (door2 != null) door2.localPosition = door2TargetPos;
    }

    void PerformPunch()
    {
        waitingForPunch = false;
        cutsceneActive = false;

        if (punchAudio != null)
            audioSource.PlayOneShot(punchAudio);

        if (messageText != null)
            messageText.text = "";

        BlowDoorAway(door1);
        if (door1 != null)
            Destroy(door1.gameObject, 15f);

        if (playerMovement != null) playerMovement.inputBlocked = false;
        GameStateManager.Instance?.PopState(GameState.Cutscene);
    }

    void BlowDoorAway(Transform doorTransform)
    {
        if (doorTransform == null) return;

        Rigidbody rb = doorTransform.GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = doorTransform.gameObject.AddComponent<Rigidbody>();
        }

        rb.isKinematic = false;

        Vector3 forceDirection = (playerCamera != null) ? playerCamera.forward : Vector3.forward;
        forceDirection.y += 0.5f;

        rb.AddForce(forceDirection.normalized * punchForce, ForceMode.Impulse);
        rb.AddTorque(new Vector3(Random.Range(-50f, 50f), Random.Range(-50f, 50f), Random.Range(-50f, 50f)), ForceMode.Impulse);
    }
}
