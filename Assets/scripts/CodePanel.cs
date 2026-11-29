using UnityEngine;
using TMPro;

public class CodePanel : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [System.Serializable]
    public struct CodeButton
    {
        public string digitValue;
        public Collider buttonCollider;
    }

    [Header("Door Settings")]
    public SimpleLockedDoor doorToUnlock;
    public string correctCode = "1234";

    [Header("Visuals & UI")]
    public TMP_Text displayText;
    public Renderer panelRenderer;
    public Texture2D unlockedTexture;

    [Header("Emissive Visuals")]
    public EmersiveTextures emersiveTextures;
    public Color lockedEmissiveColor = Color.red;
    public Color unlockedEmissiveColor = Color.green;

    [Header("Interaction")]
    public float interactDistance = 3f;

    [Header("Buttons Setup")]
    public CodeButton[] buttons;

    [Header("Audio")]
    public AudioClip beepSound;
    public AudioClip errorSound;
    public AudioClip successSound;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private AudioSource audioSource;
    private Material runtimePanelMaterial;

    private string currentInput = "";
    private bool isUnlocked = false;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

        if (emersiveTextures == null)
            emersiveTextures = GetComponent<EmersiveTextures>();
        if (emersiveTextures == null && panelRenderer != null)
            emersiveTextures = panelRenderer.GetComponent<EmersiveTextures>();
        if (emersiveTextures == null)
            emersiveTextures = GetComponentInChildren<EmersiveTextures>();

        if (emersiveTextures != null)
            emersiveTextures.SetTintColor(lockedEmissiveColor);

        UpdateDisplay();
    }

    void Update()
    {
        if (isUnlocked || Time.timeScale == 0f) return;
        if (GameStateManager.Instance != null && !GameStateManager.Instance.Is(GameState.Gameplay)) return;

        if (Input.GetMouseButtonDown(0))
        {
            Camera cam = Camera.main;
            if (cam == null || buttons == null) return;

            Ray ray = Cursor.lockState == CursorLockMode.None
                ? cam.ScreenPointToRay(Input.mousePosition)
                : new Ray(cam.transform.position, cam.transform.forward);

            int mask = ~LayerMask.GetMask("Player", "Ignore Raycast");
            RaycastHit[] hits = Physics.RaycastAll(ray, interactDistance, mask, QueryTriggerInteraction.Collide);

            string closestDigit = null;
            float closestButtonDist = float.MaxValue;
            float closestBlockerDist = float.MaxValue;

            foreach (RaycastHit hit in hits)
            {
                bool isButton = false;
                foreach (CodeButton btn in buttons)
                {
                    if (hit.collider == btn.buttonCollider)
                    {
                        isButton = true;
                        if (hit.distance < closestButtonDist)
                        {
                            closestButtonDist = hit.distance;
                            closestDigit = btn.digitValue;
                        }
                        break;
                    }
                }

                if (!isButton && !hit.collider.isTrigger && hit.distance < closestBlockerDist)
                    closestBlockerDist = hit.distance;
            }

            if (closestDigit != null && closestButtonDist <= closestBlockerDist)
                OnButtonPressed(closestDigit);
        }
    }

    void OnDestroy()
    {
        if (runtimePanelMaterial != null)
        {
            Destroy(runtimePanelMaterial);
            runtimePanelMaterial = null;
        }
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    int CodeLength => string.IsNullOrEmpty(correctCode) ? 4 : correctCode.Length;

    void OnButtonPressed(string digit)
    {
        CancelInvoke(nameof(UpdateDisplay));

        if (beepSound != null) audioSource.PlayOneShot(beepSound);

        int targetLen = CodeLength;
        if (currentInput.Length < targetLen)
        {
            currentInput += digit;
            UpdateDisplay();
        }

        if (currentInput.Length >= targetLen)
        {
            if (currentInput == correctCode)
            {
                UnlockPanel();
            }
            else
            {
                if (errorSound != null) audioSource.PlayOneShot(errorSound);
                currentInput = "";
                Invoke(nameof(UpdateDisplay), 0.5f);
            }
        }
    }

    void UpdateDisplay()
    {
        if (isUnlocked || displayText == null) return;

        int targetLen = CodeLength;
        displayText.text = string.IsNullOrEmpty(currentInput)
            ? new string('0', targetLen)
            : currentInput.PadRight(targetLen, '0');
    }

    void UnlockPanel()
    {
        CancelInvoke(nameof(UpdateDisplay));
        isUnlocked = true;

        if (successSound != null) audioSource.PlayOneShot(successSound);

        if (displayText != null)
            displayText.text = "OPEN";

        if (doorToUnlock != null)
            doorToUnlock.Unlock();

        if (panelRenderer != null && unlockedTexture != null)
        {
            runtimePanelMaterial = panelRenderer.material;
            runtimePanelMaterial.mainTexture = unlockedTexture;
        }

        if (emersiveTextures != null)
            emersiveTextures.SetTintColor(unlockedEmissiveColor);
    }
}
