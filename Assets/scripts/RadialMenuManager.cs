using UnityEngine;
using UnityEngine.UI;

public class RadialMenuManager : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("UI")]

    public GameObject radialMenuUI;

    [Header("UI Buttons")]
    public Button button1;
    public Button button2;
    public Button button3;
    public Button button4;

    [Header("Audio")]
    public AudioClip[] voiceLines;
    public AudioClip[] optionAudios;

    [Header("Menu State")]
    public bool isMenuOpen = false;
    public string currentContext = "default";

    [Header("Current Options")]
    public string option1 = "Option 1";
    public string option2 = "Option 2";
    public string option3 = "Option 3";
    public string option4 = "Option 4";





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private AudioSource audioSource;
    private FPMove fpMove;
    private bool isVoicelinePlaying = false;
    private bool isOptionAudioPlaying = false;
    private int pendingOption = -1;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        fpMove = FindFirstObjectByType<FPMove>();

        if (button1 != null) button1.onClick.AddListener(ClickOption1);
        if (button2 != null) button2.onClick.AddListener(ClickOption2);
        if (button3 != null) button3.onClick.AddListener(ClickOption3);
        if (button4 != null) button4.onClick.AddListener(ClickOption4);

        if (radialMenuUI != null)
            radialMenuUI.SetActive(false);

        UpdateButtonLabels();
    }

    void Update()
    {
        if (isVoicelinePlaying && !audioSource.isPlaying)
        {
            isVoicelinePlaying = false;
            ShowRadialUI();
        }

        if (isOptionAudioPlaying && !audioSource.isPlaying)
        {
            isOptionAudioPlaying = false;
            int optionToRun = pendingOption;
            pendingOption = -1;

            if (optionToRun > 0)
                ExecuteOption(optionToRun);

            FullCloseMenu();
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            bool canOpen = GameStateManager.Instance == null || GameStateManager.Instance.CanOpenRadialMenu();
            if (!isMenuOpen && canOpen)
            {
                OpenMenu();
            }
            else if (isMenuOpen && !isVoicelinePlaying)
            {
                if (isOptionAudioPlaying)
                {
                    audioSource.Stop();
                    isOptionAudioPlaying = false;
                    pendingOption = -1;
                }
                FullCloseMenu();
            }
        }

        if (isMenuOpen && !isVoicelinePlaying && !isOptionAudioPlaying && radialMenuUI != null && radialMenuUI.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1)) SelectOption(1);
            else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2)) SelectOption(2);
            else if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3)) SelectOption(3);
            else if (Input.GetKeyDown(KeyCode.Alpha4) || Input.GetKeyDown(KeyCode.Keypad4)) SelectOption(4);
        }
    }

    void OnDestroy()
    {
        if (isMenuOpen)
            FullCloseMenu();
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void ClickOption1() { SelectOption(1); }
    public void ClickOption2() { SelectOption(2); }
    public void ClickOption3() { SelectOption(3); }
    public void ClickOption4() { SelectOption(4); }

    public void SetContext(string newContext, string opt1, string opt2, string opt3, string opt4)
    {
        currentContext = newContext;
        option1 = opt1;
        option2 = opt2;
        option3 = opt3;
        option4 = opt4;
        UpdateButtonLabels();
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    void UpdateButtonLabels()
    {
        SetButtonLabel(button1, option1);
        SetButtonLabel(button2, option2);
        SetButtonLabel(button3, option3);
        SetButtonLabel(button4, option4);
    }

    void SetButtonLabel(Button btn, string label)
    {
        if (btn == null) return;
        Text txt = btn.GetComponentInChildren<Text>();
        if (txt != null) txt.text = label;
    }

    void ShowRadialUI()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        if (radialMenuUI != null) radialMenuUI.SetActive(true);
        Time.timeScale = 0f;
    }

    void OpenMenu()
    {
        if (radialMenuUI == null) return;

        GameStateManager.Instance?.PushState(GameState.RadialMenu);
        isMenuOpen = true;
        pendingOption = -1;
        radialMenuUI.SetActive(false);

        if (fpMove != null)
        {
            fpMove.inputBlocked = true;
            fpMove.cameraBlocked = true;
        }

        if (voiceLines != null && voiceLines.Length > 0)
        {
            AudioClip randomVoice = voiceLines[Random.Range(0, voiceLines.Length)];
            if (randomVoice != null)
            {
                audioSource.PlayOneShot(randomVoice);
                isVoicelinePlaying = true;
            }
            else
            {
                ShowRadialUI();
            }
        }
        else
        {
            ShowRadialUI();
        }
        audioSource.pitch = 1f;
    }

    void FullCloseMenu()
    {
        if (!isMenuOpen) return;

        isMenuOpen = false;
        isVoicelinePlaying = false;
        isOptionAudioPlaying = false;
        pendingOption = -1;

        if (radialMenuUI != null) radialMenuUI.SetActive(false);

        if (fpMove != null)
        {
            fpMove.inputBlocked = false;
            fpMove.cameraBlocked = false;
        }

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        Time.timeScale = 1f;
        GameStateManager.Instance?.PopState(GameState.RadialMenu);
    }

    void SelectOption(int optionNumber)
    {
        if (optionNumber < 1) return;

        if (radialMenuUI != null) radialMenuUI.SetActive(false);
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        if (optionAudios != null && optionAudios.Length >= optionNumber && optionAudios[optionNumber - 1] != null)
        {
            pendingOption = optionNumber;
            audioSource.PlayOneShot(optionAudios[optionNumber - 1]);
            isOptionAudioPlaying = true;
        }
        else
        {
            ExecuteOption(optionNumber);
            FullCloseMenu();
        }
    }

    void ExecuteOption(int optionNumber)
    {
        switch (currentContext)
        {
            case "default": HandleDefaultOption(optionNumber); break;
            case "door": HandleDoorOption(optionNumber); break;
            case "terminal": HandleTerminalOption(optionNumber); break;
        }
    }

    void HandleDefaultOption(int option)
    {
    }

    void HandleDoorOption(int option)
    {
    }

    void HandleTerminalOption(int option)
    {
    }
}
