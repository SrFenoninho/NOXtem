using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SimpleWalkCutscene : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Auto Start")]
    [Tooltip("Enable to start the walk automatically when the scene opens")]
    [UnityEngine.Serialization.FormerlySerializedAs("iniciarLogoNoStart")]
    public bool startOnLoad = true;

    [Header("Main Objects")]
    [Tooltip("Drag your Player object here (the one with the CharacterController and FPMove)")]
    [UnityEngine.Serialization.FormerlySerializedAs("jogador")]
    public GameObject player;

    [Tooltip("The secret object to reveal when the player stops")]
    [UnityEngine.Serialization.FormerlySerializedAs("objetoARevelar")]
    public GameObject objectToReveal;

    [Header("Control Lock (Optional)")]
    [Tooltip("Drag other scripts here to disable them (e.g. Inventory). FPMove/TPMove are detected automatically")]
    [UnityEngine.Serialization.FormerlySerializedAs("outrosScriptsParaDesligar")]
    public MonoBehaviour[] otherScriptsToDisable;

    [Header("Walk Settings")]
    [Tooltip("How many seconds the player walks automatically")]
    [UnityEngine.Serialization.FormerlySerializedAs("tempoDeCaminhada")]
    public float walkDuration = 5f;
    [Tooltip("Automatic step speed")]
    [UnityEngine.Serialization.FormerlySerializedAs("velocidade")]
    public float walkSpeed = 3f;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private bool hasPlayed = false;
    private bool cutsceneActive = false;
    private CharacterController controller;
    private MonoBehaviour fpMoveScript;
    private MonoBehaviour tpMoveScript;
    private readonly List<MonoBehaviour> disabledScripts = new List<MonoBehaviour>();





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p;
        }

        if (player != null)
        {
            controller = player.GetComponent<CharacterController>();
            fpMoveScript = player.GetComponent<FPMove>();
            tpMoveScript = player.GetComponent<TPMove>();
        }

        if (objectToReveal != null)
            objectToReveal.SetActive(false);

        if (startOnLoad)
            StartCutscene();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!hasPlayed && (other.gameObject == player || other.CompareTag("Player")))
            StartCutscene();
    }

    private void OnDisable()
    {
        RestoreControls();
    }

    private void OnDestroy()
    {
        RestoreControls();
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void StartCutscene()
    {
        if (!hasPlayed)
            StartCoroutine(CutsceneSequence());
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    IEnumerator CutsceneSequence()
    {
        hasPlayed = true;

        if (player == null) yield break;

        cutsceneActive = true;
        GameStateManager.Instance?.PushState(GameState.Cutscene);

        disabledScripts.Clear();
        DisableIfActive(fpMoveScript);
        DisableIfActive(tpMoveScript);

        if (otherScriptsToDisable != null)
        {
            foreach (var script in otherScriptsToDisable)
                DisableIfActive(script);
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        float timer = 0f;
        while (timer < walkDuration)
        {
            timer += Time.deltaTime;

            if (controller != null && controller.enabled)
            {
                Vector3 dir = Camera.main != null ? Camera.main.transform.forward : player.transform.forward;
                dir.y = 0f;
                if (dir.sqrMagnitude > 0.0001f) dir.Normalize();

                Vector3 movement = dir * walkSpeed;
                movement.y = controller.isGrounded ? -2f : -9.8f * 3f;

                controller.Move(movement * Time.deltaTime);
            }

            yield return null;
        }

        if (objectToReveal != null)
            objectToReveal.SetActive(true);

        RestoreControls();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;
    }

    private void DisableIfActive(MonoBehaviour script)
    {
        if (script != null && script.enabled)
        {
            script.enabled = false;
            disabledScripts.Add(script);
        }
    }

    private void RestoreControls()
    {
        if (!cutsceneActive) return;

        cutsceneActive = false;

        foreach (var script in disabledScripts)
        {
            if (script != null) script.enabled = true;
        }
        disabledScripts.Clear();

        GameStateManager.Instance?.PopState();
    }
}
