using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class LoadingManager : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Screen Style (Customise Here)")]
    [Tooltip("Background texture for the loading screen")]
    [UnityEngine.Serialization.FormerlySerializedAs("texturaDoFundo")]
    public Texture backgroundTexture;

    [Tooltip("TextMeshPro font asset to use")]
    [UnityEngine.Serialization.FormerlySerializedAs("fonteDoTexto")]
    public TMP_FontAsset textFont;

    [Tooltip("Colour of the progress bar fill")]
    [UnityEngine.Serialization.FormerlySerializedAs("corDaBarra")]
    public Color barColour = Color.red;

    [Tooltip("Colour of the progress bar background")]
    [UnityEngine.Serialization.FormerlySerializedAs("corFundoDaBarra")]
    public Color barBgColour = Color.black;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    public static LoadingManager Instance;

    private bool isLoading = false;
    private GameObject activeLoadingCanvas;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void OnDestroy()
    {
        if (activeLoadingCanvas != null)
        {
            Destroy(activeLoadingCanvas);
            activeLoadingCanvas = null;
        }

        if (Instance == this)
            Instance = null;
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public static void Carregar(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) return;

        Time.timeScale = 1f;

        if (Instance != null) Instance.LoadScene(sceneName);
        else if (Application.CanStreamedLevelBeLoaded(sceneName)) SceneManager.LoadScene(sceneName);
    }

    public static void Carregar(int sceneIndex)
    {
        if (sceneIndex < 0 || sceneIndex >= SceneManager.sceneCountInBuildSettings) return;

        Time.timeScale = 1f;

        if (Instance != null) Instance.LoadScene(sceneIndex);
        else SceneManager.LoadScene(sceneIndex);
    }

    public void LoadScene(string sceneName)
    {
        if (isLoading || string.IsNullOrEmpty(sceneName)) return;
        StartCoroutine(LoadingRoutine(sceneName, -1));
    }

    public void LoadScene(int sceneIndex)
    {
        if (isLoading || sceneIndex < 0 || sceneIndex >= SceneManager.sceneCountInBuildSettings) return;
        StartCoroutine(LoadingRoutine(null, sceneIndex));
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    private IEnumerator LoadingRoutine(string sceneName, int sceneIndex)
    {
        isLoading = true;
        Time.timeScale = 1f;

        GameObject canvasObj = new GameObject("Canvas_De_Loading_Automatico");
        activeLoadingCanvas = canvasObj;
        DontDestroyOnLoad(canvasObj);

        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        canvasObj.AddComponent<GraphicRaycaster>();

        GameObject bgObj = new GameObject("Fundo");
        bgObj.transform.SetParent(canvasObj.transform, false);
        RawImage bgImage = bgObj.AddComponent<RawImage>();
        bgImage.raycastTarget = true;

        bgImage.rectTransform.anchorMin = Vector2.zero;
        bgImage.rectTransform.anchorMax = Vector2.one;
        bgImage.rectTransform.offsetMin = Vector2.zero;
        bgImage.rectTransform.offsetMax = Vector2.zero;

        if (backgroundTexture != null)
            bgImage.texture = backgroundTexture;
        else
            bgImage.color = Color.black;

        GameObject textObj = new GameObject("TextoLoading");
        textObj.transform.SetParent(canvasObj.transform, false);
        TextMeshProUGUI textUI = textObj.AddComponent<TextMeshProUGUI>();
        textUI.text = "LOADING...";
        textUI.alignment = TextAlignmentOptions.Center;
        textUI.fontSize = 70;
        textUI.color = Color.white;
        if (textFont != null) textUI.font = textFont;

        textUI.rectTransform.anchorMin = new Vector2(0.5f, 0f);
        textUI.rectTransform.anchorMax = new Vector2(0.5f, 0f);
        textUI.rectTransform.anchoredPosition = new Vector2(0, 200);
        textUI.rectTransform.sizeDelta = new Vector2(600, 100);

        GameObject barBgObj = new GameObject("FundoDaBarra");
        barBgObj.transform.SetParent(canvasObj.transform, false);
        Image barBgUI = barBgObj.AddComponent<Image>();
        barBgUI.color = barBgColour;
        barBgUI.rectTransform.anchorMin = new Vector2(0.5f, 0f);
        barBgUI.rectTransform.anchorMax = new Vector2(0.5f, 0f);
        barBgUI.rectTransform.anchoredPosition = new Vector2(0, 100);
        barBgUI.rectTransform.sizeDelta = new Vector2(800, 30);

        GameObject barFillObj = new GameObject("BarraDeProgresso");
        barFillObj.transform.SetParent(barBgObj.transform, false);
        Image barFillUI = barFillObj.AddComponent<Image>();
        barFillUI.color = barColour;

        barFillUI.rectTransform.anchorMin = Vector2.zero;
        barFillUI.rectTransform.anchorMax = new Vector2(0f, 1f);
        barFillUI.rectTransform.offsetMin = Vector2.zero;
        barFillUI.rectTransform.offsetMax = Vector2.zero;

        yield return null;

        AsyncOperation op = null;

        try
        {
            op = !string.IsNullOrEmpty(sceneName)
                ? SceneManager.LoadSceneAsync(sceneName)
                : SceneManager.LoadSceneAsync(sceneIndex);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to load scene: {e.Message}");
        }

        if (op == null)
        {
            textUI.text = "ERROR: SCENE NOT FOUND!";
            textUI.color = Color.red;
            yield return new WaitForSecondsRealtime(3f);
            Destroy(canvasObj);
            activeLoadingCanvas = null;
            isLoading = false;
            yield break;
        }

        op.allowSceneActivation = false;

        while (!op.isDone)
        {
            float progress = Mathf.Clamp01(op.progress / 0.9f);
            barFillUI.rectTransform.anchorMax = new Vector2(progress, 1f);

            if (op.progress >= 0.9f)
                op.allowSceneActivation = true;

            yield return null;
        }

        Destroy(canvasObj);
        activeLoadingCanvas = null;
        isLoading = false;
    }
}
