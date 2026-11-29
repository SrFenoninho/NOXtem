using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class GameMenuManager : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("References")]
    public FPMove fPMove;
    public string mainMenuSceneName = "MainMenu";

    [Header("Player Frames - Per Health Level")]
    public Texture2D[] playerFrames_HP100;
    public Texture2D[] playerFrames_HP75;
    public Texture2D[] playerFrames_HP50;
    public Texture2D[] playerFrames_HP25;
    public Texture2D[] playerFrames_HP10;
    public Texture2D[] playerFrames_HP5;
    public float playerFPS = 8f;

    public Texture2D[] williamFrames;
    public float williamFPS = 6f;

    [Header("Item Icons")]
    public KeyIconEntry[] keyImages;

    [Header("Inventory Audio")]
    public AudioClip inventoryMusic;
    public float inventoryMusicVolume = 0.5f;

    [Header("Settings Defaults")]
    [Range(10f, 300f)] public float defaultSensitivity = 100f;
    [Range(0f, 1f)] public float defaultVolume = 1f;

    [Header("Colours - Background")]
    [UnityEngine.Serialization.FormerlySerializedAs("corFundoEscuro")]
    public Color darkBg = new Color(0f, 0f, 0f, 0.88f);
    [UnityEngine.Serialization.FormerlySerializedAs("corJanela")]
    public Color windowBg = new Color(0.08f, 0.08f, 0.08f, 1f);
    [UnityEngine.Serialization.FormerlySerializedAs("corBarraTabs")]
    public Color tabBarBg = new Color(0.05f, 0.05f, 0.05f, 1f);
    [UnityEngine.Serialization.FormerlySerializedAs("corTabAtiva")]
    public Color tabActive = new Color(0.2f, 0.2f, 0.2f, 1f);
    [UnityEngine.Serialization.FormerlySerializedAs("corTabInativa")]
    public Color tabInactive = new Color(0.1f, 0.1f, 0.1f, 1f);
    [UnityEngine.Serialization.FormerlySerializedAs("corZonaGrelha")]
    public Color gridZoneBg = new Color(0.06f, 0.06f, 0.06f, 1f);
    [UnityEngine.Serialization.FormerlySerializedAs("corSlot")]
    public Color slotBg = new Color(0.15f, 0.15f, 0.15f, 1f);
    [UnityEngine.Serialization.FormerlySerializedAs("corImagemVazia")]
    public Color emptyImageBg = new Color(0.12f, 0.12f, 0.12f, 1f);

    [Header("Colours - Buttons")]
    [UnityEngine.Serialization.FormerlySerializedAs("corBotaoSair")]
    public Color quitButton = new Color(0.6f, 0.1f, 0.1f, 1f);
    [UnityEngine.Serialization.FormerlySerializedAs("corBotaoVoltar")]
    public Color backButton = new Color(0.15f, 0.15f, 0.15f, 1f);
    [UnityEngine.Serialization.FormerlySerializedAs("corBotaoQualidade")]
    public Color qualityButton = new Color(0.2f, 0.2f, 0.2f, 1f);

    [Header("Colours - Slider")]
    [UnityEngine.Serialization.FormerlySerializedAs("corSliderBg")]
    public Color sliderBg = new Color(0.3f, 0.3f, 0.3f, 1f);
    [UnityEngine.Serialization.FormerlySerializedAs("corSliderFill")]
    public Color sliderFill = new Color(0.2f, 0.6f, 1f, 1f);

    [Header("Colours - Text")]
    [UnityEngine.Serialization.FormerlySerializedAs("corTextoNormal")]
    public Color textNormal = Color.white;
    [UnityEngine.Serialization.FormerlySerializedAs("corTextoLabels")]
    public Color textLabels = new Color(0.3f, 1f, 0.3f);
    [UnityEngine.Serialization.FormerlySerializedAs("corTextoVazio")]
    public Color textEmpty = new Color(0.5f, 0.5f, 0.5f);

    [Header("Colours - Item Type (Fallback)")]
    [UnityEngine.Serialization.FormerlySerializedAs("corItemChave")]
    public Color itemKey = new Color(1f, 0.85f, 0.3f);
    [UnityEngine.Serialization.FormerlySerializedAs("corItemNota")]
    public Color itemNote = new Color(0.9f, 0.9f, 0.9f);
    [UnityEngine.Serialization.FormerlySerializedAs("corItemFerramenta")]
    public Color itemTool = new Color(0.5f, 0.8f, 1f);
    [UnityEngine.Serialization.FormerlySerializedAs("corItemDesconhecido")]
    public Color itemUnknown = new Color(0.5f, 0.5f, 0.5f);

    [Header("Sizes - Window (0 to 1)")]
    [UnityEngine.Serialization.FormerlySerializedAs("janelaMargem")]
    public Vector2 windowMargin = Vector2.zero;

    [Header("Sizes - Inventory Slots")]
    [UnityEngine.Serialization.FormerlySerializedAs("slotTamanho")]
    public float slotSize = 90f;
    [UnityEngine.Serialization.FormerlySerializedAs("slotEspaco")]
    public float slotSpacing = 8f;
    public int slotsPorLinha = 5;

    [Header("Sizes - Text")]
    [UnityEngine.Serialization.FormerlySerializedAs("fonteTabs")]
    public int fontSizeTabs = 14;
    [UnityEngine.Serialization.FormerlySerializedAs("fonteLabels")]
    public int fontSizeLabels = 14;
    [UnityEngine.Serialization.FormerlySerializedAs("fonteDef")]
    public int fontSizeDefault = 16;
    [UnityEngine.Serialization.FormerlySerializedAs("fonteBotoes")]
    public int fontSizeButtons = 14;
    [UnityEngine.Serialization.FormerlySerializedAs("fonteSlotsNome")]
    public int fontSizeSlotName = 10;
    [UnityEngine.Serialization.FormerlySerializedAs("fonteVazio")]
    public int fontSizeEmpty = 18;
    [UnityEngine.Serialization.FormerlySerializedAs("fonteSairTitulo")]
    public int fontSizeQuitTitle = 20;

    [Header("Visual Customisation")]
    public TMP_FontAsset customFont;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private GameObject menuRoot;
    private GameObject tabInventario, tabDefinicoes, tabControlos, tabSair;
    private Button btnInventario, btnDefinicoes, btnControlosTab, btnSairTab;

    private List<GameObject> slots = new List<GameObject>();
    private Transform slotsRoot;

    private float currentSensitivity;
    private float currentVolume;
    private int currentTextureQuality;

    private bool isOpen = false;
    private bool settingsDirty = false;
    private bool orbitCamWasEnabled = false;

    private TPMove tpMove;
    private OrbitCam orbitCam;
    private PlayerHealth cachedPlayerHealth;

    private RawImage playerRawImage;
    private RawImage williamRawImage;
    private float playerAnimTimer = 0f;
    private float williamAnimTimer = 0f;
    private int playerFrameIndex = 0;
    private int williamFrameIndex = 0;

    private Texture2D[] currentPlayerFrameArray;
    private Texture2D[] previousPlayerFrameArray;

    private AudioSource inventoryAudioSource;
    private List<AudioSource> pausedSources = new List<AudioSource>();
    private List<MusicManager> pausedMusicManagers = new List<MusicManager>();





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        currentSensitivity = PlayerPrefs.GetFloat("Sensitivity", defaultSensitivity);
        currentVolume = PlayerPrefs.GetFloat("Volume", defaultVolume);
        currentTextureQuality = PlayerPrefs.GetInt("TextureQuality", QualitySettings.globalTextureMipmapLimit);

        tpMove = FindFirstObjectByType<TPMove>();
        orbitCam = FindFirstObjectByType<OrbitCam>();
        cachedPlayerHealth = FindFirstObjectByType<PlayerHealth>();

        AudioListener.volume = currentVolume;
        QualitySettings.globalTextureMipmapLimit = currentTextureQuality;
        if (fPMove != null) fPMove.mouseSensitivity = currentSensitivity;
        if (orbitCam != null) orbitCam.sensitivity = currentSensitivity;

        inventoryAudioSource = gameObject.AddComponent<AudioSource>();
        inventoryAudioSource.loop = true;
        inventoryAudioSource.volume = inventoryMusicVolume;

        InventoryManager.Instance?.AddItem(
            new InventoryItem("lighter", "Lighter", "tool", "A worn-out lighter. The only source of light."));

        BuildMenu();
        menuRoot.SetActive(false);

        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnInventoryChanged += RefreshInventory;
    }

    void OnDestroy()
    {
        if (settingsDirty)
        {
            PlayerPrefs.Save();
            settingsDirty = false;
        }

        if (isOpen)
        {
            isOpen = false;
            if (inventoryAudioSource != null) inventoryAudioSource.Stop();
            ResumeAllAudio();
            Time.timeScale = 1f;
            SetGameplayInputBlocked(false);
            GameStateManager.Instance?.PopState(GameState.Inventory);
        }

        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnInventoryChanged -= RefreshInventory;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            ToggleMenu();

        if (!isOpen) return;

        if (playerRawImage != null)
        {
            currentPlayerFrameArray = GetCurrentPlayerFrameArray();

            if (currentPlayerFrameArray != previousPlayerFrameArray)
            {
                playerFrameIndex = 0;
                previousPlayerFrameArray = currentPlayerFrameArray;
                playerAnimTimer = 0f;

                if (currentPlayerFrameArray != null && currentPlayerFrameArray.Length > 0 && currentPlayerFrameArray[0] != null)
                    playerRawImage.texture = currentPlayerFrameArray[0];
            }

            if (playerFPS > 0f && currentPlayerFrameArray != null && currentPlayerFrameArray.Length > 0)
            {
                playerAnimTimer += Time.unscaledDeltaTime;
                if (playerAnimTimer >= 1f / playerFPS)
                {
                    playerAnimTimer = 0f;
                    playerFrameIndex = (playerFrameIndex + 1) % currentPlayerFrameArray.Length;
                    if (currentPlayerFrameArray[playerFrameIndex] != null)
                        playerRawImage.texture = currentPlayerFrameArray[playerFrameIndex];
                }
            }
        }

        if (williamFPS > 0f && williamRawImage != null && williamFrames != null && williamFrames.Length > 1)
        {
            williamAnimTimer += Time.unscaledDeltaTime;
            if (williamAnimTimer >= 1f / williamFPS)
            {
                williamAnimTimer = 0f;
                williamFrameIndex = (williamFrameIndex + 1) % williamFrames.Length;
                if (williamFrames[williamFrameIndex] != null)
                    williamRawImage.texture = williamFrames[williamFrameIndex];
            }
        }
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    void ToggleMenu()
    {
        if (!isOpen)
        {
            if (GameStateManager.Instance != null && !GameStateManager.Instance.CanOpenInventory())
                return;

            OpenMenu();
        }
        else
        {
            if (GameStateManager.Instance != null && !GameStateManager.Instance.Is(GameState.Inventory))
                return;

            CloseMenu();
        }
    }

    void OpenMenu()
    {
        isOpen = true;
        menuRoot.SetActive(true);

        Time.timeScale = 0f;

        PauseAllAudio();

        if (inventoryMusic != null)
        {
            inventoryAudioSource.clip = inventoryMusic;
            inventoryAudioSource.Play();
        }

        SetGameplayInputBlocked(true);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        GameStateManager.Instance?.PushState(GameState.Inventory);
        ShowTab("inventario");
    }

    void CloseMenu()
    {
        isOpen = false;
        menuRoot.SetActive(false);

        if (settingsDirty)
        {
            PlayerPrefs.Save();
            settingsDirty = false;
        }

        inventoryAudioSource.Stop();

        ResumeAllAudio();

        Time.timeScale = 1f;

        SetGameplayInputBlocked(false);
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        GameStateManager.Instance?.PopState(GameState.Inventory);
    }

    void SetGameplayInputBlocked(bool blocked)
    {
        if (fPMove != null)
        {
            fPMove.inputBlocked = blocked;
            fPMove.cameraBlocked = blocked;
        }

        if (tpMove != null)
            tpMove.inputBlocked = blocked;

        if (orbitCam != null)
        {
            if (blocked)
            {
                orbitCamWasEnabled = orbitCam.enabled;
                orbitCam.enabled = false;
            }
            else if (orbitCamWasEnabled)
            {
                orbitCam.enabled = true;
            }
        }
    }

    void PauseAllAudio()
    {
        pausedSources.Clear();
        pausedMusicManagers.Clear();

        HashSet<AudioSource> musicSources = new HashSet<AudioSource>();
        foreach (MusicManager mm in FindObjectsByType<MusicManager>(FindObjectsSortMode.None))
        {
            mm.PauseMusic();
            pausedMusicManagers.Add(mm);
            foreach (AudioSource mSrc in mm.GetComponents<AudioSource>())
                musicSources.Add(mSrc);
        }

        foreach (AudioSource src in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
        {
            if (src == inventoryAudioSource || musicSources.Contains(src)) continue;
            if (src.isPlaying)
            {
                src.Pause();
                pausedSources.Add(src);
            }
        }
    }

    void ResumeAllAudio()
    {
        foreach (MusicManager mm in pausedMusicManagers)
        {
            if (mm != null)
                mm.ResumeMusic();
        }
        pausedMusicManagers.Clear();

        foreach (AudioSource src in pausedSources)
        {
            if (src != null)
                src.UnPause();
        }
        pausedSources.Clear();
    }

    Texture2D[] GetCurrentPlayerFrameArray()
    {
        if (cachedPlayerHealth == null)
            cachedPlayerHealth = FindFirstObjectByType<PlayerHealth>();

        if (cachedPlayerHealth == null || cachedPlayerHealth.maxHealth <= 0f)
            return playerFrames_HP100;

        float healthPercent = (cachedPlayerHealth.currentHealth / cachedPlayerHealth.maxHealth) * 100f;

        if (healthPercent > 75f)
            return playerFrames_HP100;
        else if (healthPercent > 50f)
            return playerFrames_HP75;
        else if (healthPercent > 25f)
            return playerFrames_HP50;
        else if (healthPercent > 10f)
            return playerFrames_HP25;
        else if (healthPercent > 5f)
            return playerFrames_HP10;
        else
            return playerFrames_HP5;
    }

    void BuildMenu()
    {
        Canvas parentCanvas = GetComponentInParent<Canvas>();
        Transform menuParent;

        if (parentCanvas != null)
        {
            menuParent = parentCanvas.transform;
        }
        else
        {
            if (GetComponent<Canvas>() == null)
            {
                gameObject.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
                gameObject.AddComponent<CanvasScaler>();
                gameObject.AddComponent<GraphicRaycaster>();
            }

            Canvas canvas = GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            CanvasScaler scaler = GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            menuParent = transform;
        }

        menuRoot = CreatePanel(menuParent, "MenuRoot",
            Vector2.zero, Vector2.one, darkBg);

        Vector2 minJ = windowMargin;
        Vector2 maxJ = Vector2.one - windowMargin;
        GameObject window = CreatePanel(menuRoot.transform, "Window",
            minJ, maxJ, windowBg);

        BuildTopBar(window.transform);
        BuildTabInventario(window.transform);
        BuildTabDefinicoes(window.transform);
        BuildTabControlos(window.transform);
        BuildTabSair(window.transform);
    }

    void BuildTopBar(Transform parent)
    {
        GameObject bar = CreatePanel(parent, "TopBar",
            new Vector2(0f, 0.9f), Vector2.one, tabBarBg);

        btnInventario = CreateTabButton(bar.transform, "Inventory",
            new Vector2(0f, 0f), new Vector2(0.25f, 1f),
            () => ShowTab("inventario"));

        btnDefinicoes = CreateTabButton(bar.transform, "Settings",
            new Vector2(0.25f, 0f), new Vector2(0.5f, 1f),
            () => ShowTab("definicoes"));

        btnControlosTab = CreateTabButton(bar.transform, "Controls",
            new Vector2(0.5f, 0f), new Vector2(0.75f, 1f),
            () => ShowTab("controlos"));

        btnSairTab = CreateTabButton(bar.transform, "Save and Quit",
            new Vector2(0.75f, 0f), new Vector2(1f, 1f),
            () => ShowTab("sair"));
    }

    void BuildTabInventario(Transform parent)
    {
        tabInventario = CreatePanel(parent, "TabInventario",
            Vector2.zero, new Vector2(1f, 0.9f), Color.clear);

        GameObject gridZone = CreatePanel(tabInventario.transform, "GridZone",
            Vector2.zero, new Vector2(0.58f, 1f), gridZoneBg);

        GameObject slotsRootObj = new GameObject("SlotsRoot", typeof(RectTransform));
        slotsRootObj.transform.SetParent(gridZone.transform, false);
        RectTransform srt = slotsRootObj.GetComponent<RectTransform>();
        srt.anchorMin = new Vector2(0.03f, 0.03f);
        srt.anchorMax = new Vector2(0.97f, 0.97f);
        srt.offsetMin = srt.offsetMax = Vector2.zero;

        slotsRoot = slotsRootObj.transform;

        GameObject rightTop = CreatePanel(tabInventario.transform, "",
            new Vector2(0.6f, 0.5f), Vector2.one, Color.clear);

        CreateLabel(rightTop.transform, "",
            new Vector2(0f, 0.88f), new Vector2(1f, 1f), fontSizeLabels, textLabels);
        playerRawImage = CreateRawImageBox(rightTop.transform,
            playerFrames_HP100 != null && playerFrames_HP100.Length > 0 ? playerFrames_HP100[0] : null,
            new Vector2(0.1f, 0.05f), new Vector2(0.9f, 0.85f));

        GameObject rightBot = CreatePanel(tabInventario.transform, "",
            new Vector2(0.6f, 0f), new Vector2(1f, 0.5f), Color.clear);

        CreateLabel(rightBot.transform, "",
            new Vector2(0f, 0.88f), new Vector2(1f, 1f), fontSizeLabels, textLabels);
        williamRawImage = CreateRawImageBox(rightBot.transform,
            williamFrames != null && williamFrames.Length > 0 ? williamFrames[0] : null,
            new Vector2(0.1f, 0.05f), new Vector2(0.9f, 0.85f));

        RefreshInventory();
    }

    void BuildTabDefinicoes(Transform parent)
    {
        tabDefinicoes = CreatePanel(parent, "TabDefinicoes",
            Vector2.zero, new Vector2(1f, 0.9f), Color.clear);

        float rowH = 0.1f;

        TextMeshProUGUI sensLabel = CreateLabel(tabDefinicoes.transform, $"Mouse Sensitivity: {Mathf.RoundToInt(currentSensitivity)}%",
            new Vector2(0.05f, 0.75f), new Vector2(0.45f, 0.75f + rowH), fontSizeDefault);
        Slider sliderSens = CreateSlider(tabDefinicoes.transform,
            new Vector2(0.45f, 0.75f), new Vector2(0.9f, 0.75f + rowH),
            10f, 500f, currentSensitivity);
        sliderSens.onValueChanged.AddListener(v =>
        {
            currentSensitivity = v;
            if (sensLabel != null) sensLabel.text = $"Mouse Sensitivity: {Mathf.RoundToInt(v)}%";
            if (fPMove != null) fPMove.mouseSensitivity = v;
            if (orbitCam != null) orbitCam.sensitivity = v;
            PlayerPrefs.SetFloat("Sensitivity", v);
            settingsDirty = true;
        });

        TextMeshProUGUI volLabel = CreateLabel(tabDefinicoes.transform, $"Volume: {Mathf.RoundToInt(currentVolume * 100f)}%",
            new Vector2(0.05f, 0.6f), new Vector2(0.45f, 0.6f + rowH), fontSizeDefault);
        Slider sliderVol = CreateSlider(tabDefinicoes.transform,
            new Vector2(0.45f, 0.6f), new Vector2(0.9f, 0.6f + rowH),
            0f, 1f, currentVolume);
        sliderVol.onValueChanged.AddListener(v =>
        {
            currentVolume = v;
            if (volLabel != null) volLabel.text = $"Volume: {Mathf.RoundToInt(v * 100f)}%";
            AudioListener.volume = v;
            PlayerPrefs.SetFloat("Volume", v);
            settingsDirty = true;
        });

        CreateLabel(tabDefinicoes.transform, "Texture Quality",
            new Vector2(0.05f, 0.45f), new Vector2(0.45f, 0.45f + rowH), fontSizeDefault);
        string[] qLabels = { "High", "Medium", "Low" };
        int[] qLevels = { 0, 2, 4 };
        for (int i = 0; i < 3; i++)
        {
            int q = qLevels[i];
            float bx = 0.45f + i * 0.15f;
            Button btn = CreateButton(tabDefinicoes.transform, qLabels[i],
                new Vector2(bx, 0.46f), new Vector2(bx + 0.13f, 0.54f),
                qualityButton);
            btn.onClick.AddListener(() =>
            {
                currentTextureQuality = q;
                QualitySettings.globalTextureMipmapLimit = q;
                PlayerPrefs.SetInt("TextureQuality", q);
                PlayerPrefs.Save();
                settingsDirty = false;
            });
        }
    }

    void BuildTabControlos(Transform parent)
    {
        tabControlos = CreatePanel(parent, "TabControlos",
            Vector2.zero, new Vector2(1f, 0.9f), Color.clear);

        GameObject col1 = CreatePanel(tabControlos.transform, "Col1", new Vector2(0.04f, 0.1f), new Vector2(0.48f, 0.9f), Color.clear);
        CreateLabel(col1.transform, "1st Person (Exploration & Horror)", new Vector2(0f, 0.88f), new Vector2(1f, 0.98f), fontSizeLabels, textLabels);
        string fpText = "W, A, S, D  -  Move\n" +
                        "Left Shift  -  Sprint\n" +
                        "Left Ctrl  -  Crouch\n" +
                        "E  -  Interact\n" +
                        "F  -  Lighter\n" +
                        "TAB  -  Objectives\n" +
                        "ESC  -  Inventory / Pause Menu";
        CreateLabel(col1.transform, fpText, new Vector2(0.05f, 0.05f), new Vector2(0.95f, 0.85f), fontSizeDefault, textNormal);

        GameObject col2 = CreatePanel(tabControlos.transform, "Col2", new Vector2(0.52f, 0.1f), new Vector2(0.96f, 0.9f), Color.clear);
        CreateLabel(col2.transform, "3rd Person (Combat & Boss)", new Vector2(0f, 0.88f), new Vector2(1f, 0.98f), fontSizeLabels, textLabels);
        string tpText = "W, A, S, D  -  Move\n" +
                        "Space  -  Jump\n" +
                        "Left Shift  -  Sprint\n" +
                        "Left Click  -  Light Attack Combo\n" +
                        "Right Click  -  Heavy Attack\n" +
                        "Q  -  Block / Defense\n" +
                        "TAB  -  Objectives\n" +
                        "ESC  -  Inventory / Pause Menu";
        CreateLabel(col2.transform, tpText, new Vector2(0.05f, 0.05f), new Vector2(0.95f, 0.85f), fontSizeDefault, textNormal);
    }

    void BuildTabSair(Transform parent)
    {
        tabSair = CreatePanel(parent, "TabSair",
            Vector2.zero, new Vector2(1f, 0.9f), Color.clear);

        CreateLabel(tabSair.transform, "Are you sure you want to quit?",
            new Vector2(0.2f, 0.55f), new Vector2(0.8f, 0.7f), fontSizeQuitTitle);

        Button btnSairConfirm = CreateButton(tabSair.transform, "Save and Quit Game",
            new Vector2(0.3f, 0.38f), new Vector2(0.7f, 0.52f), quitButton);
        btnSairConfirm.onClick.AddListener(() =>
        {
            btnSairConfirm.interactable = false;
            isOpen = false;
            if (menuRoot != null) menuRoot.SetActive(false);
            if (inventoryAudioSource != null) inventoryAudioSource.Stop();

            SaveSystem.SaveProgress();

            PlayerPrefs.SetFloat("Sensitivity", currentSensitivity);
            PlayerPrefs.SetFloat("Volume", currentVolume);
            PlayerPrefs.SetInt("TextureQuality", currentTextureQuality);
            PlayerPrefs.Save();
            settingsDirty = false;

            GameStateManager.Instance?.PopState(GameState.Inventory);
            LoadingManager.Carregar(mainMenuSceneName);
        });

        Button btnVoltar = CreateButton(tabSair.transform, "Resume Game",
            new Vector2(0.3f, 0.22f), new Vector2(0.7f, 0.36f), backButton);
        btnVoltar.onClick.AddListener(CloseMenu);
    }

    void ShowTab(string tab)
    {
        tabInventario.SetActive(tab == "inventario");
        if (tab == "inventario") RefreshInventory();
        tabDefinicoes.SetActive(tab == "definicoes");
        if (tabControlos != null) tabControlos.SetActive(tab == "controlos");
        tabSair.SetActive(tab == "sair");

        btnInventario.GetComponent<Image>().color = tab == "inventario" ? tabActive : tabInactive;
        btnDefinicoes.GetComponent<Image>().color = tab == "definicoes" ? tabActive : tabInactive;
        if (btnControlosTab != null) btnControlosTab.GetComponent<Image>().color = tab == "controlos" ? tabActive : tabInactive;
        btnSairTab.GetComponent<Image>().color = tab == "sair" ? tabActive : tabInactive;
    }

    void RefreshInventory()
    {
        if (slotsRoot == null) return;

        foreach (GameObject s in slots) Destroy(s);
        slots.Clear();

        List<InventoryItem> items = InventoryManager.Instance?.GetAllItems();
        if (items == null || items.Count == 0)
        {
            GameObject msg = new GameObject("EmptyMsg", typeof(RectTransform), typeof(TextMeshProUGUI));
            msg.transform.SetParent(slotsRoot, false);
            RectTransform rt = msg.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            TextMeshProUGUI t = msg.GetComponent<TextMeshProUGUI>();
            t.text = "Inventory empty"; t.alignment = TMPro.TextAlignmentOptions.Center;
            t.fontSize = fontSizeEmpty; t.enableAutoSizing = false;
            t.color = textEmpty;
            if (customFont != null) t.font = customFont;
            slots.Add(msg);
            return;
        }

        int cols = Mathf.Max(1, slotsPorLinha);
        for (int i = 0; i < items.Count; i++)
        {
            InventoryItem item = items[i];
            int col = i % cols;
            int row = i / cols;

            GameObject slot = new GameObject("Slot_" + i, typeof(RectTransform), typeof(Image));
            slot.transform.SetParent(slotsRoot, false);
            RectTransform slotRT = slot.GetComponent<RectTransform>();
            slotRT.anchorMin = slotRT.anchorMax = new Vector2(0f, 1f);
            slotRT.pivot = new Vector2(0f, 1f);
            slotRT.sizeDelta = new Vector2(slotSize, slotSize);
            slotRT.anchoredPosition = new Vector2(
                col * (slotSize + slotSpacing),
               -row * (slotSize + slotSpacing));
            slot.GetComponent<Image>().color = slotBg;

            GameObject iconObj = new GameObject("Icon", typeof(RectTransform), typeof(RawImage));
            iconObj.transform.SetParent(slot.transform, false);
            RectTransform iconRT = iconObj.GetComponent<RectTransform>();
            iconRT.anchorMin = new Vector2(0.05f, 0.30f);
            iconRT.anchorMax = new Vector2(0.95f, 1f);
            iconRT.offsetMin = iconRT.offsetMax = Vector2.zero;
            RawImage iconImg = iconObj.GetComponent<RawImage>();
            Texture2D foundIcon = GetKeyImage(item.itemID);

            if (foundIcon != null)
            {
                iconImg.texture = foundIcon;
                iconImg.color = Color.white;
            }
            else
            {
                iconImg.color = GetTypeColor(item.itemType);
            }

            GameObject nameObj = new GameObject("Name", typeof(RectTransform), typeof(TextMeshProUGUI));
            nameObj.transform.SetParent(slot.transform, false);
            RectTransform nameRT = nameObj.GetComponent<RectTransform>();
            nameRT.anchorMin = new Vector2(0f, 0f);
            nameRT.anchorMax = new Vector2(1f, 0.28f);
            nameRT.offsetMin = nameRT.offsetMax = Vector2.zero;
            TextMeshProUGUI nameText = nameObj.GetComponent<TextMeshProUGUI>();
            nameText.text = item.itemName; nameText.alignment = TMPro.TextAlignmentOptions.Center;
            nameText.fontSize = fontSizeSlotName; nameText.enableAutoSizing = false;
            if (customFont != null) nameText.font = customFont;

            slots.Add(slot);
        }
    }

    GameObject CreatePanel(Transform parent, string name,
        Vector2 anchorMin, Vector2 anchorMax, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        go.GetComponent<Image>().color = color;
        return go;
    }

    Button CreateTabButton(Transform parent, string label,
        Vector2 anchorMin, Vector2 anchorMax,
        UnityEngine.Events.UnityAction action)
    {
        GameObject go = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        go.GetComponent<Image>().color = tabInactive;

        GameObject textObj = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        textObj.transform.SetParent(go.transform, false);
        RectTransform tRT = textObj.GetComponent<RectTransform>();
        tRT.anchorMin = Vector2.zero; tRT.anchorMax = Vector2.one;
        tRT.offsetMin = tRT.offsetMax = Vector2.zero;
        TextMeshProUGUI t = textObj.GetComponent<TextMeshProUGUI>();
        t.text = label; t.alignment = TMPro.TextAlignmentOptions.Center;
        t.fontSize = fontSizeTabs; t.enableAutoSizing = false;
        if (customFont != null) t.font = customFont;

        Button btn = go.GetComponent<Button>();
        btn.onClick.AddListener(action);
        return btn;
    }

    Button CreateButton(Transform parent, string label,
        Vector2 anchorMin, Vector2 anchorMax, Color color)
    {
        GameObject go = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        go.GetComponent<Image>().color = color;

        GameObject textObj = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        textObj.transform.SetParent(go.transform, false);
        RectTransform tRT = textObj.GetComponent<RectTransform>();
        tRT.anchorMin = Vector2.zero; tRT.anchorMax = Vector2.one;
        tRT.offsetMin = tRT.offsetMax = Vector2.zero;
        TextMeshProUGUI t = textObj.GetComponent<TextMeshProUGUI>();
        t.text = label; t.alignment = TMPro.TextAlignmentOptions.Center;
        t.fontSize = fontSizeButtons; t.enableAutoSizing = false;
        if (customFont != null) t.font = customFont;

        return go.GetComponent<Button>();
    }

    TextMeshProUGUI CreateLabel(Transform parent, string text,
        Vector2 anchorMin, Vector2 anchorMax,
        int fontSize = 14, Color? color = null)
    {
        GameObject go = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        TextMeshProUGUI t = go.GetComponent<TextMeshProUGUI>();
        t.text = text; t.alignment = TMPro.TextAlignmentOptions.Left;
        t.fontSize = fontSize; t.enableAutoSizing = false;
        t.color = color ?? textNormal;
        if (customFont != null) t.font = customFont;
        return t;
    }

    Slider CreateSlider(Transform parent,
        Vector2 anchorMin, Vector2 anchorMax,
        float min, float max, float value)
    {
        GameObject go = new GameObject("Slider", typeof(RectTransform), typeof(Slider));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
        rt.offsetMin = rt.offsetMax = Vector2.zero;

        GameObject bg = new GameObject("Background", typeof(RectTransform), typeof(Image));
        bg.transform.SetParent(go.transform, false);
        RectTransform bgRT = bg.GetComponent<RectTransform>();
        bgRT.anchorMin = new Vector2(0f, 0.25f); bgRT.anchorMax = new Vector2(1f, 0.75f);
        bgRT.offsetMin = bgRT.offsetMax = Vector2.zero;
        bg.GetComponent<Image>().color = sliderBg;

        GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
        fillArea.transform.SetParent(go.transform, false);
        RectTransform faRT = fillArea.GetComponent<RectTransform>();
        faRT.anchorMin = new Vector2(0f, 0.25f); faRT.anchorMax = new Vector2(1f, 0.75f);
        faRT.offsetMin = new Vector2(5f, 0f); faRT.offsetMax = new Vector2(-15f, 0f);

        GameObject fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
        fill.transform.SetParent(fillArea.transform, false);
        RectTransform fillRT = fill.GetComponent<RectTransform>();
        fillRT.anchorMin = Vector2.zero; fillRT.anchorMax = new Vector2(0f, 1f);
        fillRT.offsetMin = fillRT.offsetMax = Vector2.zero;
        fill.GetComponent<Image>().color = sliderFill;

        GameObject handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
        handleArea.transform.SetParent(go.transform, false);
        RectTransform haRT = handleArea.GetComponent<RectTransform>();
        haRT.anchorMin = Vector2.zero; haRT.anchorMax = Vector2.one;
        haRT.offsetMin = new Vector2(10f, 0f); haRT.offsetMax = new Vector2(-10f, 0f);

        GameObject handle = new GameObject("Handle", typeof(RectTransform), typeof(Image));
        handle.transform.SetParent(handleArea.transform, false);
        RectTransform handleRT = handle.GetComponent<RectTransform>();
        handleRT.sizeDelta = new Vector2(20f, 0f);
        handle.GetComponent<Image>().color = textNormal;

        Slider slider = go.GetComponent<Slider>();
        slider.fillRect = fillRT; slider.handleRect = handleRT;
        slider.targetGraphic = handle.GetComponent<Image>();
        slider.minValue = min; slider.maxValue = max; slider.value = value;
        slider.direction = Slider.Direction.LeftToRight;
        return slider;
    }

    RawImage CreateRawImageBox(Transform parent, Texture2D texture,
        Vector2 anchorMin, Vector2 anchorMax)
    {
        GameObject go = new GameObject("ImageBox", typeof(RectTransform), typeof(RawImage));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        AspectRatioFitter fitter = go.AddComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.HeightControlsWidth;
        fitter.aspectRatio = 1f;
        RawImage img = go.GetComponent<RawImage>();
        img.color = texture != null ? Color.white : emptyImageBg;
        if (texture != null) img.texture = texture;
        return img;
    }

    Texture2D GetKeyImage(string keyID)
    {
        if (keyImages == null) return null;

        foreach (var entry in keyImages)
            if (entry.keyID == keyID)
                return entry.keyImage;

        return null;
    }

    Color GetTypeColor(string type) => type switch
    {
        "key" => itemKey,
        "note" => itemNote,
        "tool" => itemTool,
        _ => itemUnknown
    };
}

public class InventoryTabRef : MonoBehaviour
{
    public Transform slotsRoot;
}

[System.Serializable]
public class KeyIconEntry
{
    public string keyID;
    public Texture2D keyImage;
}
