using UnityEngine;
using System.Collections;

public class EnemyCountKill : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Object To Raise")]
    public Transform targetObject;
    public float riseHeight = 10f;
    public float riseSpeed = 1f;

    [Header("Gate Cutscene")]
    public Camera cutsceneView;
    public float cutsceneDuration = 4f;
    public AudioClip gateMoveSound;

    [Header("Dialogue")]
    public AudioClip dialogueClip;
    public float slowMultiplier = 0.5f;

    [Header("Teleporter")]
    public Collider teleporterToActivate;

    [Header("References")]
    public TransformationManager transformationManager;
    public MusicManager musicManager;
    public TPMove tpMove;
    public OrbitCam orbitCam;
    public Camera tpCamera;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private bool enemiesExisted = false;
    private bool triggered = false;
    private bool sequenceActive = false;
    private bool speedModified = false;
    private float savedSpeed;
    private float savedSprintSpeed;
    private AudioSource audioSource;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        if (cutsceneView != null)
            cutsceneView.enabled = false;

        if (teleporterToActivate != null)
            teleporterToActivate.enabled = false;
    }

    void Update()
    {
        if (triggered) return;

        int count = EnemyCombatManager.EnemyCount;

        if (!enemiesExisted && count > 0)
            enemiesExisted = true;

        if (enemiesExisted && count <= 0)
        {
            triggered = true;
            StartCoroutine(RewardSequence());
        }
    }

    void OnDisable()
    {
        RestoreStateIfInterrupted();
    }

    void OnDestroy()
    {
        RestoreStateIfInterrupted();
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    void RestoreStateIfInterrupted()
    {
        if (!sequenceActive) return;

        sequenceActive = false;

        if (tpMove != null)
        {
            tpMove.inputBlocked = false;
            if (speedModified)
            {
                tpMove.speed = savedSpeed;
                tpMove.sprintSpeed = savedSprintSpeed;
                speedModified = false;
            }
        }

        if (orbitCam != null) orbitCam.enabled = true;
        if (transformationManager != null) transformationManager.transformationBlocked = false;
        GameStateManager.Instance?.PopState(GameState.Cutscene);
    }

    IEnumerator RewardSequence()
    {
        sequenceActive = true;
        GameStateManager.Instance?.PushState(GameState.Cutscene);

        if (transformationManager != null && !transformationManager.IsTPForm())
            transformationManager.ForceTransformToTP();

        if (transformationManager != null)
            transformationManager.transformationBlocked = true;

        if (tpMove != null)
            tpMove.inputBlocked = true;

        if (orbitCam != null)
            orbitCam.enabled = false;

        if (tpCamera != null && cutsceneView != null)
        {
            tpCamera.transform.position = cutsceneView.transform.position;
            tpCamera.transform.rotation = cutsceneView.transform.rotation;
        }

        if (musicManager != null)
            musicManager.StopMusic();

        if (targetObject != null)
        {
            if (gateMoveSound != null)
                audioSource.PlayOneShot(gateMoveSound);

            Vector3 startPos = targetObject.position;
            Vector3 endPos = startPos + Vector3.up * riseHeight;
            float elapsed = 0f;

            while (elapsed < cutsceneDuration)
            {
                elapsed += Time.deltaTime;
                targetObject.position = Vector3.MoveTowards(targetObject.position, endPos, riseSpeed * Time.deltaTime);
                yield return null;
            }
            targetObject.position = endPos;
        }
        else
        {
            yield return new WaitForSeconds(cutsceneDuration);
        }

        if (tpCamera != null && orbitCam != null && orbitCam.target != null)
        {
            float returnDuration = 1.5f;
            float t = 0f;
            Vector3 fromPos = tpCamera.transform.position;
            Quaternion fromRot = tpCamera.transform.rotation;

            while (t < returnDuration)
            {
                if (orbitCam.target == null) break;

                t += Time.deltaTime;
                float progress = Mathf.Clamp01(t / returnDuration);
                progress = progress * progress * (3f - 2f * progress);

                Vector3 orbitTarget = orbitCam.target.position + orbitCam.targetOffset;
                Quaternion orbitRot = Quaternion.Euler(20f, orbitCam.target.eulerAngles.y, 0f);
                Vector3 orbitPos = orbitTarget - orbitRot * Vector3.forward * orbitCam.distance;

                tpCamera.transform.position = Vector3.Lerp(fromPos, orbitPos, progress);
                Vector3 lookDir = orbitTarget - tpCamera.transform.position;
                if (lookDir.sqrMagnitude > 0.0001f)
                    tpCamera.transform.rotation = Quaternion.Slerp(fromRot, Quaternion.LookRotation(lookDir), progress);

                yield return null;
            }

            orbitCam.enabled = true;
        }
        else if (orbitCam != null)
        {
            orbitCam.enabled = true;
        }

        if (tpMove != null)
        {
            tpMove.inputBlocked = false;
            savedSpeed = tpMove.speed;
            savedSprintSpeed = tpMove.sprintSpeed;
            speedModified = true;
            tpMove.speed = savedSpeed * slowMultiplier;
            tpMove.sprintSpeed = savedSprintSpeed * slowMultiplier;
        }

        if (dialogueClip != null)
        {
            audioSource.PlayOneShot(dialogueClip);
            yield return new WaitForSeconds(dialogueClip.length);
        }

        RestoreStateIfInterrupted();

        if (teleporterToActivate != null)
            teleporterToActivate.enabled = true;
    }
}
