using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public enum PanelTransition
{
    None,
    SmoothFade,
    LeftToRight,
    RightToLeft,
    TopToBottom,
    BottomToTop
}

[System.Serializable]
public class HQPanel
{



    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    [Tooltip("Image/sprite to display")]




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    public Sprite sprite;

    [Tooltip("Time in seconds this image stays on screen before advancing automatically (set 0 for click-only)")]
    public float displayTime = 3f;

    [Tooltip("Transition animation for this panel")]
    public PanelTransition transition = PanelTransition.LeftToRight;

    [Tooltip("Transition speed in seconds")]
    public float transitionSpeed = 1f;
}

public class HQCutscene : MonoBehaviour
{
    [Header("Auto Start")]
    [Tooltip("If enabled, the cutscene starts immediately when the scene loads")]
    public bool startOnLoad = true;

    [Header("Visual Settings")]
    [Tooltip("Main panel image where the new sprite appears (Image Type must be Filled)")]
    public Image panelImage;

    [Tooltip("A second Image placed behind panelImage to show the previous panel during transition")]
    public Image backgroundImage;

    [Tooltip("List of all panels")]
    public HQPanel[] panels;

    [Header("Next Scene")]
    [Tooltip("Exact scene name (e.g. Floor1)")]
    public string nextSceneName;


    private int currentIndex = 0;
    private bool cutsceneActive = false;
    private bool inAnimation = false;
    private float readTimer = 0f;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        if (panelImage != null) panelImage.type = Image.Type.Filled;
        if (backgroundImage != null) backgroundImage.type = Image.Type.Simple;

        if (startOnLoad) StartCutscene();
    }

    void Update()
    {
        if (!cutsceneActive || inAnimation) return;

        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            AdvancePanel();
        }
        else if (panels[currentIndex].displayTime > 0)
        {
            readTimer += Time.deltaTime;
            if (readTimer >= panels[currentIndex].displayTime)
                AdvancePanel();
        }
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void StartCutscene()
    {
        if (panels == null || panels.Length == 0) return;

        currentIndex = 0;
        panelImage.gameObject.SetActive(true);
        if (backgroundImage != null) backgroundImage.gameObject.SetActive(true);

        cutsceneActive = true;

        StartCoroutine(AnimatePanel(panels[currentIndex]));
    }




    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    void AdvancePanel()
    {
        currentIndex++;
        readTimer = 0f;

        if (currentIndex < panels.Length)
            StartCoroutine(AnimatePanel(panels[currentIndex]));
        else
            FinishCutscene();
    }

    IEnumerator AnimatePanel(HQPanel panel)
    {
        inAnimation = true;

        if (backgroundImage != null)
        {
            backgroundImage.sprite = (currentIndex == 0) ? null : panels[currentIndex - 1].sprite;
            backgroundImage.color = new Color(1f, 1f, 1f, 1f);
        }

        panelImage.sprite = panel.sprite;
        panelImage.color = new Color(1f, 1f, 1f, 1f);

        ConfigureImageDirection(panel.transition);

        if (panel.transition == PanelTransition.None || panel.transitionSpeed <= 0)
        {
            panelImage.fillAmount = 1f;
        }
        else if (panel.transition == PanelTransition.SmoothFade)
        {
            panelImage.fillAmount = 1f;

            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / panel.transitionSpeed;
                panelImage.color = new Color(1f, 1f, 1f, Mathf.Clamp01(t));
                yield return null;
            }
        }
        else
        {
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / panel.transitionSpeed;
                panelImage.fillAmount = Mathf.Clamp01(t);
                yield return null;
            }
        }

        panelImage.color = new Color(1f, 1f, 1f, 1f);
        panelImage.fillAmount = 1f;
        inAnimation = false;
    }

    void ConfigureImageDirection(PanelTransition dir)
    {
        switch (dir)
        {
            case PanelTransition.LeftToRight:
                panelImage.fillMethod = Image.FillMethod.Horizontal;
                panelImage.fillOrigin = (int)Image.OriginHorizontal.Left;
                break;
            case PanelTransition.RightToLeft:
                panelImage.fillMethod = Image.FillMethod.Horizontal;
                panelImage.fillOrigin = (int)Image.OriginHorizontal.Right;
                break;
            case PanelTransition.TopToBottom:
                panelImage.fillMethod = Image.FillMethod.Vertical;
                panelImage.fillOrigin = (int)Image.OriginVertical.Top;
                break;
            case PanelTransition.BottomToTop:
                panelImage.fillMethod = Image.FillMethod.Vertical;
                panelImage.fillOrigin = (int)Image.OriginVertical.Bottom;
                break;
        }

        if (dir != PanelTransition.None && dir != PanelTransition.SmoothFade)
            panelImage.fillAmount = 0f;
    }

    void FinishCutscene()
    {
        cutsceneActive = false;

        if (!string.IsNullOrEmpty(nextSceneName))
            LoadingManager.Carregar(nextSceneName);
        else
        {
            panelImage.gameObject.SetActive(false);
            if (backgroundImage != null) backgroundImage.gameObject.SetActive(false);
        }
    }
}
