using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class IntroManager : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Audio")]
    public AudioClip introAudio;

    [Header("Fade")]
    public Image fadeImage;
    public float fadeDuration = 4f;

    [Header("Timings")]
    public float moveUnlockTime = 6f;

    [Header("References")]
    public FPMove playerMovement;
    public Lighter lighter;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private AudioSource audioSource;
    private bool introActive = false;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

        if (fadeImage != null)
        {
            fadeImage.gameObject.SetActive(true);
            fadeImage.raycastTarget = false;
            SetAlpha(1f);
        }

        if (playerMovement != null) playerMovement.inputBlocked = true;
        if (lighter != null) lighter.inputBlocked = true;

        introActive = true;
        GameStateManager.Instance?.PushState(GameState.Cutscene);

        if (introAudio != null)
            audioSource.PlayOneShot(introAudio);

        StartCoroutine(IntroSequence());
    }

    void OnDestroy()
    {
        if (introActive)
        {
            introActive = false;
            if (playerMovement != null) playerMovement.inputBlocked = false;
            if (lighter != null) lighter.inputBlocked = false;
            GameStateManager.Instance?.PopState(GameState.Cutscene);
        }
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    IEnumerator IntroSequence()
    {
        StartCoroutine(FadeIn());

        yield return new WaitForSeconds(moveUnlockTime);

        introActive = false;
        if (playerMovement != null) playerMovement.inputBlocked = false;
        if (lighter != null) lighter.inputBlocked = false;
        if (lighter != null) lighter.ForceLight(true);

        GameStateManager.Instance?.PopState(GameState.Cutscene);
    }

    IEnumerator FadeIn()
    {
        if (fadeDuration > 0f)
        {
            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                SetAlpha(1f - Mathf.Clamp01(elapsed / fadeDuration));
                yield return null;
            }
        }
        SetAlpha(0f);
        if (fadeImage != null) fadeImage.gameObject.SetActive(false);
    }

    void SetAlpha(float a)
    {
        if (fadeImage == null) return;
        Color c = fadeImage.color;
        c.a = a;
        fadeImage.color = c;
    }
}
