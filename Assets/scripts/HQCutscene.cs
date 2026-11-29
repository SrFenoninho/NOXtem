using UnityEngine;
using UnityEngine.UI;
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
    [Tooltip("Image/sprite to display")]
    public Sprite sprite;

    [Tooltip("Time in seconds this image stays on screen before advancing automatically (set 0 for click-only)")]
    [UnityEngine.Serialization.FormerlySerializedAs("tempoDeEspera")]
    public float displayTime = 3f;

    [Tooltip("Transition animation for this panel")]
    [UnityEngine.Serialization.FormerlySerializedAs("tipoAnimacao")]
    public PanelTransition transition = PanelTransition.LeftToRight;

    [Tooltip("Transition speed in seconds")]
    [UnityEngine.Serialization.FormerlySerializedAs("velocidadeAnimacao")]
    public float transitionSpeed = 1f;
}

public class HQCutscene : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Auto Start")]
    [Tooltip("If enabled, the cutscene starts immediately when the scene loads")]
    [UnityEngine.Serialization.FormerlySerializedAs("arrancaSozinhoAoIniciar")]
    public bool startOnLoad = true;

    [Header("Visual Settings")]
    [Tooltip("Main panel image where the new sprite appears (Image Type must be Filled)")]
    [UnityEngine.Serialization.FormerlySerializedAs("imagemDaHQ")]
    public Image panelImage;

    [Tooltip("A second Image placed behind panelImage to show the previous panel during transition")]
    [UnityEngine.Serialization.FormerlySerializedAs("imagemFundo")]
    public Image backgroundImage;

    [Tooltip("List of all panels")]
    [UnityEngine.Serialization.FormerlySerializedAs("paineisHQ")]
    public HQPanel[] panels;

    [Header("Next Scene")]
    [Tooltip("Exact scene name (e.g. Floor1)")]
    [UnityEngine.Serialization.FormerlySerializedAs("nomeDaProximaCena")]
    public string nextSceneName;




    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private int currentIndex = 0;
    private bool cutsceneActive = false;
    private bool inAnimation = false;
    private float readTimer = 0f;
    private Coroutine animateCoroutine;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        Time.timeScale = 1f;

        if (panelImage != null) panelImage.type = Image.Type.Filled;
        if (backgroundImage != null) backgroundImage.type = Image.Type.Simple;

        if (startOnLoad) StartCutscene();
    }

    void Update()
    {
        if (!cutsceneActive || inAnimation) return;
        if (panels == null || currentIndex < 0 || currentIndex >= panels.Length) return;

        HQPanel currentPanel = panels[currentIndex];
        if (currentPanel == null)
        {
            AdvancePanel();
            return;
        }

        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            AdvancePanel();
        }
        else if (currentPanel.displayTime > 0f)
        {
            readTimer += Time.unscaledDeltaTime;
            if (readTimer >= currentPanel.displayTime)
                AdvancePanel();
        }
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void StartCutscene()
    {
        if (panelImage == null || panels == null || panels.Length == 0) return;

        if (animateCoroutine != null)
        {
            StopCoroutine(animateCoroutine);
            animateCoroutine = null;
        }

        Time.timeScale = 1f;
        currentIndex = 0;
        readTimer = 0f;
        inAnimation = false;

        panelImage.gameObject.SetActive(true);
        if (backgroundImage != null) backgroundImage.gameObject.SetActive(true);

        cutsceneActive = true;

        animateCoroutine = StartCoroutine(AnimatePanel(panels[currentIndex]));
    }




    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    void AdvancePanel()
    {
        currentIndex++;
        readTimer = 0f;

        if (currentIndex < panels.Length)
        {
            if (animateCoroutine != null) StopCoroutine(animateCoroutine);
            animateCoroutine = StartCoroutine(AnimatePanel(panels[currentIndex]));
        }
        else
        {
            FinishCutscene();
        }
    }

    IEnumerator AnimatePanel(HQPanel panel)
    {
        if (panel == null || panelImage == null)
        {
            inAnimation = false;
            yield break;
        }

        inAnimation = true;

        if (backgroundImage != null)
        {
            bool hasPrev = currentIndex > 0 && panels[currentIndex - 1] != null;
            backgroundImage.sprite = hasPrev ? panels[currentIndex - 1].sprite : null;
            backgroundImage.color = hasPrev ? Color.white : Color.black;
        }

        panelImage.sprite = panel.sprite;
        panelImage.color = panel.transition == PanelTransition.SmoothFade
            ? new Color(1f, 1f, 1f, 0f)
            : Color.white;

        ConfigureImageDirection(panel.transition);

        if (panel.transition == PanelTransition.None || panel.transitionSpeed <= 0f)
        {
            panelImage.fillAmount = 1f;
        }
        else if (panel.transition == PanelTransition.SmoothFade)
        {
            panelImage.fillAmount = 1f;

            float t = 0f;
            while (t < 1f)
            {
                t += Time.unscaledDeltaTime / panel.transitionSpeed;
                panelImage.color = new Color(1f, 1f, 1f, Mathf.Clamp01(t));
                yield return null;
            }
        }
        else
        {
            float t = 0f;
            while (t < 1f)
            {
                t += Time.unscaledDeltaTime / panel.transitionSpeed;
                panelImage.fillAmount = Mathf.Clamp01(t);
                yield return null;
            }
        }

        panelImage.color = Color.white;
        panelImage.fillAmount = 1f;
        inAnimation = false;
        animateCoroutine = null;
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
        {
            LoadingManager.Carregar(nextSceneName);
        }
        else
        {
            if (panelImage != null) panelImage.gameObject.SetActive(false);
            if (backgroundImage != null) backgroundImage.gameObject.SetActive(false);
        }
    }
}
