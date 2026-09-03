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
    [UnityEngine.Serialization.FormerlySerializedAs("Instancia")]
    public static LoadingManager Instance;

    [Header("Screen Style (Customise Here)")]



    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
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


    private bool isLoading = false;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public static void Carregar(string sceneName)
    {
        if (Instance != null) Instance.LoadScene(sceneName);
        else SceneManager.LoadScene(sceneName);
    }

    public static void Carregar(int sceneIndex)
    {
        if (Instance != null) Instance.LoadScene(sceneIndex);
        else SceneManager.LoadScene(sceneIndex);
    }

    public void LoadScene(string sceneName)
    {
        if (isLoading) return;
        StartCoroutine(LoadingRoutine(sceneName, -1));
    }

    public void LoadScene(int sceneIndex)
    {
        if (isLoading) return;
        StartCoroutine(LoadingRoutine(null, sceneIndex));
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    private IEnumerator LoadingRoutine(string sceneName, int sceneIndex)
    {
        isLoading = true;

        GameObject canvasObj = new GameObject("Canvas_De_Loading_Automatico");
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

        barFillUI.type = Image.Type.Filled;
        barFillUI.fillMethod = Image.FillMethod.Horizontal;
        barFillUI.fillOrigin = (int)Image.OriginHorizontal.Left;
        barFillUI.fillAmount = 0f;

        barFillUI.rectTransform.anchorMin = Vector2.zero;
        barFillUI.rectTransform.anchorMax = Vector2.one;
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
        }

        if (op == null)
        {
            textUI.text = "ERROR: SCENE NOT FOUND!";
            textUI.color = Color.red;
            yield return new WaitForSeconds(3f);
            Destroy(canvasObj);
            isLoading = false;
            yield break;
        }

        op.allowSceneActivation = false;

        while (!op.isDone)
        {
            float progress = Mathf.Clamp01(op.progress / 0.9f);
            barFillUI.fillAmount = progress;

            if (op.progress >= 0.9f)
                op.allowSceneActivation = true;

            yield return null;
        }

        Destroy(canvasObj);
        isLoading = false;
    }
}
