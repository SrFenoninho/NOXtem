using UnityEngine;
using System.Collections;

public class SimpleWalkCutscene : MonoBehaviour
{



    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Auto Start")]



    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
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
    public MonoBehaviour[] otherScriptsToDisable;

    [Header("Walk Settings")]
    [Tooltip("How many seconds the player walks automatically")]
    [UnityEngine.Serialization.FormerlySerializedAs("tempoDeCaminhada")]
    public float walkDuration = 5f;
    [Tooltip("Automatic step speed")]
    [UnityEngine.Serialization.FormerlySerializedAs("velocidade")]
    public float walkSpeed = 3f;


    private bool hasPlayed = false;
    private CharacterController controller;

    private MonoBehaviour fpMoveScript;
    private MonoBehaviour tpMoveScript;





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

            fpMoveScript = player.GetComponent("FPMove") as MonoBehaviour;
            tpMoveScript = player.GetComponent("TPMove") as MonoBehaviour;
        }

        if (objectToReveal != null)
            objectToReveal.SetActive(false);

        if (startOnLoad)
            StartCutscene();
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == player && !hasPlayed)
            StartCutscene();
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

        if (fpMoveScript != null) fpMoveScript.enabled = false;
        if (tpMoveScript != null) tpMoveScript.enabled = false;

        foreach (var script in otherScriptsToDisable)
        {
            if (script != null) script.enabled = false;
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
                dir.y = 0;
                dir.Normalize();

                Vector3 movement = dir * walkSpeed;

                if (!controller.isGrounded)
                    movement.y = -9.8f * 3f;

                controller.Move(movement * Time.deltaTime);
            }

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            yield return null;
        }

        if (objectToReveal != null)
            objectToReveal.SetActive(true);

        if (fpMoveScript != null) fpMoveScript.enabled = true;
        if (tpMoveScript != null) tpMoveScript.enabled = true;

        foreach (var script in otherScriptsToDisable)
        {
            if (script != null) script.enabled = true;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;
    }
}
