using UnityEngine;
using System.Collections;

public class MusicManager : MonoBehaviour
{





    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    public AudioClip[] tracks;
    public float volume = 0.5f;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private AudioSource audioSource;
    private int currentTrack = 0;
    private bool isStopped = false;
    private int pauseCount = 0;
    private int savedTimeSamples = 0;
    private Coroutine fadeCoroutine;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Awake()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.volume = volume;
    }

    void Start()
    {
        PlayCurrentTrack();
    }

    void Update()
    {
        if (isStopped || pauseCount > 0 || Time.timeScale == 0f) return;
        if (audioSource == null || tracks == null || tracks.Length == 0) return;

        if (!audioSource.isPlaying)
            NextTrack();
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void PauseMusic()
    {
        if (pauseCount == 0 && audioSource != null && audioSource.isPlaying)
        {
            savedTimeSamples = audioSource.timeSamples;
            audioSource.Pause();
        }
        pauseCount++;
    }

    public void ResumeMusic()
    {
        if (pauseCount <= 0) return;
        pauseCount--;

        if (pauseCount > 0 || isStopped || audioSource == null || audioSource.clip == null) return;

        if (audioSource.clip.samples > 0)
            audioSource.timeSamples = Mathf.Clamp(savedTimeSamples, 0, audioSource.clip.samples - 1);

        audioSource.UnPause();
    }

    public void StopMusic()
    {
        isStopped = true;
        if (audioSource == null) return;

        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeOut());
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    void PlayCurrentTrack()
    {
        if (audioSource == null || tracks == null || tracks.Length == 0) return;

        AudioClip clip = tracks[currentTrack];
        if (clip == null)
        {
            bool anyValid = false;
            for (int i = 0; i < tracks.Length; i++)
            {
                if (tracks[i] != null)
                {
                    currentTrack = i;
                    clip = tracks[i];
                    anyValid = true;
                    break;
                }
            }
            if (!anyValid) return;
        }

        audioSource.clip = clip;
        audioSource.loop = tracks.Length == 1;
        audioSource.volume = volume;
        audioSource.Play();
    }

    void NextTrack()
    {
        if (tracks == null || tracks.Length == 0) return;

        for (int i = 0; i < tracks.Length; i++)
        {
            currentTrack = (currentTrack + 1) % tracks.Length;
            if (tracks[currentTrack] != null)
            {
                PlayCurrentTrack();
                return;
            }
        }
    }

    IEnumerator FadeOut()
    {
        float startVolume = audioSource.volume;
        while (audioSource.volume > 0f)
        {
            audioSource.volume = Mathf.Max(0f, audioSource.volume - startVolume * Time.unscaledDeltaTime * 2f);
            yield return null;
        }
        audioSource.Stop();
        audioSource.volume = volume;
        fadeCoroutine = null;
    }
}
