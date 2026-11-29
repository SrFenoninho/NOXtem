using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StoryTriggerOnPickup : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Monitoring object")]

    public GameObject watchObject;

    [Header("Look At")]
    public Transform lookTarget;
    public float lookSpeed = 3f;

    [Header("Audio")]
    public AudioClip voiceLine;

    [Header("Subtitles")]
    public TMP_Text subtitleText;
    public GameObject subtitlePanel;
    public SubtitleLine[] subtitles;

    [Header("References")]
    public FPMove playerMovement;
    public float slowMultiplier = 0f;
    public float lookDuration = 4f;
    public bool triggerInDarkZone = false;
    public bool frozen = false;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private float origSpeed;
    private float origSprintSpeed;
    private bool triggered = false;
    private bool hadWatchObject = false;
    private bool sequenceActive = false;
    private bool inputModified = false;
    private bool speedModified = false;
    private bool cameraModified = false;
    private Keys watchedKey;
    private TMP_Text activeSubtitleText;
    private Image activeSubtitleBgImage;
    private GameObject autoCreatedRootCanvas;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        hadWatchObject = watchObject != null;
        if (!hadWatchObject)
        {
            enabled = false;
            return;
        }

        watchedKey = watchObject.GetComponentInChildren<Keys>();
    }

    void Update()
    {
        if (triggered || !hadWatchObject) return;

        bool pickedUp = watchObject == null || !watchObject.activeInHierarchy || (watchedKey != null && watchedKey.IsPickedUp);
        if (pickedUp)
        {
            if (!triggerInDarkZone && DarknessManager.Instance != null &&
                (DarknessManager.Instance.IsDark() || DarknessManager.Instance.IsInDarkZone()))
                return;

            triggered = true;
            StartCoroutine(RunSequence());
        }
    }

    void OnDisable()
    {
        RestoreIfInterrupted();
    }

    void OnDestroy()
    {
        RestoreIfInterrupted();
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    void RestorePlayerState()
    {
        if (playerMovement != null)
        {
            if (inputModified)
            {
                playerMovement.inputBlocked = false;
                inputModified = false;
            }

            if (speedModified)
            {
                playerMovement.speed = origSpeed;
                playerMovement.sprintSpeed = origSprintSpeed;
                speedModified = false;
            }

            if (cameraModified)
            {
                playerMovement.cameraBlocked = false;
                playerMovement.SyncCameraRotation();
                cameraModified = false;
            }
        }
    }

    void RestoreIfInterrupted()
    {
        if (!sequenceActive) return;

        sequenceActive = false;
        RestorePlayerState();
        CleanupSubtitles();
    }

    IEnumerator RunSequence()
    {
        sequenceActive = true;

        if (playerMovement != null)
        {
            if (frozen)
            {
                playerMovement.inputBlocked = true;
                inputModified = true;
            }
            else if (slowMultiplier > 0f)
            {
                origSpeed = playerMovement.speed;
                origSprintSpeed = playerMovement.sprintSpeed;
                playerMovement.speed = origSpeed * slowMultiplier;
                playerMovement.sprintSpeed = origSprintSpeed * slowMultiplier;
                speedModified = true;
            }

            if (lookTarget != null)
            {
                playerMovement.cameraBlocked = true;
                cameraModified = true;
            }
        }

        AudioSource audio = GetComponent<AudioSource>();
        if (audio == null) audio = gameObject.AddComponent<AudioSource>();

        float voiceStartTime = Time.time;
        if (voiceLine != null)
            audio.PlayOneShot(voiceLine);

        Coroutine subCoroutine = StartCoroutine(PlaySubtitles());

        float elapsed = 0f;

        Transform playerT = playerMovement != null ? playerMovement.transform : null;
        Camera cam = playerMovement != null ? playerMovement.GetComponentInChildren<Camera>() : null;
        Transform camT = cam != null ? cam.transform : null;

        while (elapsed < lookDuration)
        {
            elapsed += Time.deltaTime;

            if (lookTarget != null && playerT != null)
            {
                Vector3 dir = lookTarget.position - playerT.position;
                dir.y = 0f;
                if (dir.sqrMagnitude > 0.001f)
                    playerT.rotation = Quaternion.Slerp(
                        playerT.rotation,
                        Quaternion.LookRotation(dir),
                        Time.deltaTime * lookSpeed);

                if (camT != null)
                {
                    Vector3 dirCam = lookTarget.position - camT.position;
                    if (dirCam.sqrMagnitude > 0.0001f)
                    {
                        float pitch = -Mathf.Asin(Mathf.Clamp(dirCam.normalized.y, -1f, 1f)) * Mathf.Rad2Deg;
                        camT.localRotation = Quaternion.Slerp(
                            camT.localRotation,
                            Quaternion.Euler(pitch, 0f, 0f),
                            Time.deltaTime * lookSpeed);
                    }
                }
            }

            yield return null;
        }

        RestorePlayerState();

        if (subCoroutine != null)
            yield return subCoroutine;

        if (voiceLine != null)
        {
            float remainingAudio = voiceLine.length - (Time.time - voiceStartTime);
            if (remainingAudio > 0f)
                yield return new WaitForSeconds(remainingAudio);
        }

        CleanupSubtitles();

        sequenceActive = false;
        enabled = false;
    }

    IEnumerator PlaySubtitles()
    {
        if (subtitles == null || subtitles.Length == 0) yield break;

        TMP_Text textComp = GetOrCreateSubtitleText();
        if (textComp == null) yield break;

        Image bgImage = activeSubtitleBgImage != null ? activeSubtitleBgImage : textComp.GetComponentInParent<Image>(true);

        foreach (var sub in subtitles)
        {
            if (sub == null || string.IsNullOrEmpty(sub.text)) continue;

            textComp.text = "";
            if (bgImage != null) bgImage.enabled = false;
            if (subtitlePanel != null) subtitlePanel.SetActive(false);

            if (sub.delayBefore > 0f)
                yield return new WaitForSeconds(sub.delayBefore);

            textComp.text = sub.text;

            if (bgImage != null)
                bgImage.enabled = true;

            if (subtitlePanel != null)
                subtitlePanel.SetActive(true);

            yield return new WaitForSeconds(sub.duration);

            textComp.text = "";
            if (bgImage != null) bgImage.enabled = false;
            if (subtitlePanel != null) subtitlePanel.SetActive(false);
        }

        CleanupSubtitles();
    }

    TMP_Text GetOrCreateSubtitleText()
    {
        if (subtitleText != null)
        {
            activeSubtitleText = subtitleText;
            activeSubtitleText.textWrappingMode = TextWrappingModes.Normal;

            Image parentBg = activeSubtitleText.GetComponentInParent<Image>(true);
            if (parentBg == null && activeSubtitleText.transform.parent != null)
            {
                GameObject customBgObj = new GameObject("SubtitleBackground_Auto", typeof(RectTransform), typeof(Image));
                customBgObj.transform.SetParent(activeSubtitleText.transform.parent, false);

                Image bgImg = customBgObj.GetComponent<Image>();
                bgImg.color = new Color(0f, 0f, 0f, 0.75f);
                bgImg.raycastTarget = false;
                activeSubtitleBgImage = bgImg;

                RectTransform customBgRt = customBgObj.GetComponent<RectTransform>();
                customBgRt.anchorMin = new Vector2(0.5f, 0.08f);
                customBgRt.anchorMax = new Vector2(0.5f, 0.08f);
                customBgRt.pivot = new Vector2(0.5f, 0.5f);

                ContentSizeFitter fitter = customBgObj.AddComponent<ContentSizeFitter>();
                fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

                HorizontalLayoutGroup layout = customBgObj.AddComponent<HorizontalLayoutGroup>();
                layout.padding = new RectOffset(30, 30, 12, 12);
                layout.childAlignment = TextAnchor.MiddleCenter;
                layout.childControlWidth = true;
                layout.childControlHeight = true;
                layout.childForceExpandWidth = false;
                layout.childForceExpandHeight = false;

                activeSubtitleText.transform.SetParent(customBgObj.transform, false);

                LayoutElement layoutElement = activeSubtitleText.gameObject.GetComponent<LayoutElement>();
                if (layoutElement == null) layoutElement = activeSubtitleText.gameObject.AddComponent<LayoutElement>();
                layoutElement.preferredWidth = 1400f;
            }
            else
            {
                activeSubtitleBgImage = parentBg;
            }
            return activeSubtitleText;
        }

        TMP_Text[] allTexts = FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (TMP_Text t in allTexts)
        {
            string lowerName = t.gameObject.name.ToLower();
            if (lowerName.Contains("subtitle") || lowerName.Contains("legenda"))
            {
                activeSubtitleText = t;
                activeSubtitleBgImage = t.GetComponentInParent<Image>(true);
                return activeSubtitleText;
            }
        }

        autoCreatedRootCanvas = new GameObject("SubtitleCanvas_Auto");
        Canvas canvas = autoCreatedRootCanvas.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 998;

        CanvasScaler scaler = autoCreatedRootCanvas.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        GameObject bgObj = new GameObject("SubtitleBackground");
        bgObj.transform.SetParent(autoCreatedRootCanvas.transform, false);
        Image bgImage = bgObj.AddComponent<Image>();
        bgImage.color = new Color(0f, 0f, 0f, 0.75f);
        bgImage.enabled = false;
        activeSubtitleBgImage = bgImage;

        RectTransform bgRt = bgImage.rectTransform;
        bgRt.anchorMin = new Vector2(0.5f, 0.08f);
        bgRt.anchorMax = new Vector2(0.5f, 0.08f);
        bgRt.pivot = new Vector2(0.5f, 0.5f);

        ContentSizeFitter autoFitter = bgObj.AddComponent<ContentSizeFitter>();
        autoFitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        autoFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        HorizontalLayoutGroup autoLayout = bgObj.AddComponent<HorizontalLayoutGroup>();
        autoLayout.padding = new RectOffset(30, 30, 12, 12);
        autoLayout.childAlignment = TextAnchor.MiddleCenter;
        autoLayout.childControlWidth = true;
        autoLayout.childControlHeight = true;
        autoLayout.childForceExpandWidth = false;
        autoLayout.childForceExpandHeight = false;

        GameObject textObj = new GameObject("SubtitleText");
        textObj.transform.SetParent(bgObj.transform, false);

        TMP_Text tmp = textObj.AddComponent<TextMeshProUGUI>();
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.fontSize = 28;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.color = Color.white;

        LayoutElement autoLayoutElement = textObj.AddComponent<LayoutElement>();
        autoLayoutElement.preferredWidth = 1400f;

        activeSubtitleText = tmp;
        return activeSubtitleText;
    }

    void CleanupSubtitles()
    {
        if (activeSubtitleText != null)
            activeSubtitleText.text = "";

        if (activeSubtitleBgImage != null)
            activeSubtitleBgImage.enabled = false;

        if (subtitlePanel != null)
            subtitlePanel.SetActive(false);

        if (autoCreatedRootCanvas != null)
        {
            Destroy(autoCreatedRootCanvas);
            autoCreatedRootCanvas = null;
            activeSubtitleText = null;
            activeSubtitleBgImage = null;
        }
    }
}
