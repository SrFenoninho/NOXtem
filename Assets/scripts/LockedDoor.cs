using UnityEngine;
using UnityEngine.UI;

public class LockedDoor : MonoBehaviour
{





    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    public Text messageText;
    public string requiredKeyID = "Door";
    public bool isLocked = true;

    [Header("Audio")]
    public AudioClip lockedSound;
    public AudioClip unlockedSound;

    [Header("Glow Settings")]
    public bool enableGlowWhenKeyAvailable = true;
    [Tooltip("Optional EmersiveTextures reference. If empty, uses the one on this GameObject (or adds one at runtime).")]
    public EmersiveTextures emersiveTextures;
    [Range(0f, 20f)]
    public float emissionIntensity = 2f;
    public float pulseSpeed = 3f;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private Rigidbody rb;
    private bool hasPlayedUnlockedSound = false;
    private bool hasGlowedThisRun = false;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = isLocked;
        hasPlayedUnlockedSound = !isLocked;

        InitializeGlow();
    }

    void OnValidate()
    {
        if (!Application.isPlaying) return;
        if (hasGlowedThisRun && isLocked && enableGlowWhenKeyAvailable && emersiveTextures != null && emersiveTextures.enabled)
            emersiveTextures = GlowEmitter.EnableEmersive(gameObject, emersiveTextures, emissionIntensity, pulseSpeed);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (isLocked)
        {
            PlayerKeys playerKeys = other.GetComponentInParent<PlayerKeys>();
            if (playerKeys != null && playerKeys.HasKey(requiredKeyID))
            {
                isLocked = false;
                if (rb != null) rb.isKinematic = false;

                if (enableGlowWhenKeyAvailable)
                    emersiveTextures = GlowEmitter.DisableEmersive(gameObject, emersiveTextures);

                if (messageText != null)
                {
                    CancelInvoke(nameof(ClearMessage));
                    messageText.text = "A door is unlocked";
                    Invoke(nameof(ClearMessage), 2f);
                }

                if (!hasPlayedUnlockedSound && unlockedSound != null)
                {
                    AudioSource.PlayClipAtPoint(unlockedSound, transform.position);
                    hasPlayedUnlockedSound = true;
                }
            }
            else
            {
                if (messageText != null)
                {
                    CancelInvoke(nameof(ClearMessage));
                    messageText.text = $"You need a {requiredKeyID} key";
                    Invoke(nameof(ClearMessage), 2f);
                }

                if (lockedSound != null)
                    AudioSource.PlayClipAtPoint(lockedSound, transform.position);
            }
        }
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void OnKeyPickedUp(string keyName)
    {
        if (!isLocked) return;

        if (keyName == requiredKeyID && enableGlowWhenKeyAvailable && !hasGlowedThisRun)
        {
            emersiveTextures = GlowEmitter.EnableEmersive(gameObject, emersiveTextures, emissionIntensity, pulseSpeed);
            hasGlowedThisRun = true;
        }
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    void InitializeGlow()
    {
        if (!enableGlowWhenKeyAvailable) return;

        emersiveTextures = GlowEmitter.DisableEmersive(gameObject, emersiveTextures);
    }

    void ClearMessage()
    {
        if (messageText != null) messageText.text = "";
    }
}
