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





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private Rigidbody rb;
    private bool hasPlayedUnlockedSound = false;
    private GlowEmitter doorGlow;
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

                if (doorGlow != null && enableGlowWhenKeyAvailable)
                    doorGlow.DisableGlow();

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

        if (keyName == requiredKeyID && doorGlow != null && enableGlowWhenKeyAvailable && !hasGlowedThisRun)
        {
            doorGlow.EnableGlow();
            hasGlowedThisRun = true;
        }
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    void InitializeGlow()
    {
        if (!enableGlowWhenKeyAvailable) return;

        doorGlow = GetComponent<GlowEmitter>();
        if (doorGlow == null)
        {
            doorGlow = gameObject.AddComponent<GlowEmitter>();
            doorGlow.glowColor = Color.white;
        }

        doorGlow.DisableGlow();
    }

    void ClearMessage()
    {
        if (messageText != null) messageText.text = "";
    }
}
