using UnityEngine;
using System.Collections;

public class CutsceneDirector : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Actors")]
    public CutsceneActor[] elenco;

    [Header("Cameras")]
    public Camera camaraDoFilme;
    public Camera camaraDoJogador;

    [Header("Scene Settings")]
    public float tempoTotalDaCutscene = 15f;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private bool isPlaying = false;
    private Coroutine cutsceneRoutine;
    private FPMove fpMove;
    private TPMove tpMove;
    private AudioListener playerAudioListener;
    private AudioListener filmAudioListener;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    private void OnDisable()
    {
        if (isPlaying)
            TerminarCena();
    }

    private void OnDestroy()
    {
        if (isPlaying)
            TerminarCena();
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void DispararCena()
    {
        if (isPlaying) return;
        isPlaying = true;

        GameStateManager.Instance?.PushState(GameState.Cutscene);

        fpMove = FindFirstObjectByType<FPMove>();
        tpMove = FindFirstObjectByType<TPMove>();
        if (fpMove != null) { fpMove.inputBlocked = true; fpMove.cameraBlocked = true; }
        if (tpMove != null) tpMove.inputBlocked = true;

        if (camaraDoJogador != null)
        {
            camaraDoJogador.enabled = false;
            playerAudioListener = camaraDoJogador.GetComponent<AudioListener>();
        }

        if (camaraDoFilme != null)
        {
            camaraDoFilme.gameObject.SetActive(true);
            camaraDoFilme.enabled = true;
            filmAudioListener = camaraDoFilme.GetComponent<AudioListener>();
            if (filmAudioListener != null && playerAudioListener != null)
                playerAudioListener.enabled = false;
        }

        if (elenco != null)
        {
            foreach (CutsceneActor ator in elenco)
            {
                if (ator != null)
                    ator.IniciarAcao();
            }
        }

        cutsceneRoutine = StartCoroutine(CutsceneTimerRoutine());
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    private IEnumerator CutsceneTimerRoutine()
    {
        if (tempoTotalDaCutscene > 0f)
            yield return new WaitForSeconds(tempoTotalDaCutscene);

        cutsceneRoutine = null;
        TerminarCena();
    }

    private void TerminarCena()
    {
        if (!isPlaying) return;
        isPlaying = false;

        if (cutsceneRoutine != null)
        {
            StopCoroutine(cutsceneRoutine);
            cutsceneRoutine = null;
        }

        if (camaraDoFilme != null) camaraDoFilme.gameObject.SetActive(false);
        if (playerAudioListener != null) playerAudioListener.enabled = true;
        if (camaraDoJogador != null) camaraDoJogador.enabled = true;

        if (fpMove != null) { fpMove.inputBlocked = false; fpMove.cameraBlocked = false; }
        if (tpMove != null) tpMove.inputBlocked = false;

        GameStateManager.Instance?.PopState(GameState.Cutscene);
    }
}
