using UnityEngine;
using UnityEngine.Serialization;

public class RotateObject : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Rotation Settings")]
    public Vector3 rotationSpeed = new Vector3(0, 0, 0);

    [Header("Glow Settings")]
    [FormerlySerializedAs("useParticles")]
    public bool enableGlow = true;
    [Tooltip("Optional EmersiveTextures reference. If empty, uses the one on this GameObject (or adds one at runtime).")]
    public EmersiveTextures emersiveTextures;
    [Range(0f, 20f)]
    public float emissionIntensity = 2f;
    public float pulseSpeed = 3f;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private Renderer meshRenderer;
    private bool effectsStopped = false;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        meshRenderer = GetComponentInChildren<Renderer>();
        if (enableGlow)
            EnableGlow();
        else
            DisableGlow();
    }

    void Update()
    {
        if (!effectsStopped && meshRenderer != null && !meshRenderer.enabled)
            StopEffects();

        if (!effectsStopped)
            transform.Rotate(rotationSpeed * Time.deltaTime);
    }

    void OnValidate()
    {
        if (!Application.isPlaying || effectsStopped) return;

        if (enableGlow)
            EnableGlow();
        else
            DisableGlow();
    }

    void OnDisable()
    {
        if (emersiveTextures != null && enableGlow)
            emersiveTextures.enabled = false;
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void StopEffects()
    {
        effectsStopped = true;
        DisableGlow();
    }

    public void EnableGlow()
    {
        if (effectsStopped) return;

        emersiveTextures = GlowEmitter.EnableEmersive(gameObject, emersiveTextures, emissionIntensity, pulseSpeed);
    }

    public void DisableGlow()
    {
        emersiveTextures = GlowEmitter.DisableEmersive(gameObject, emersiveTextures);
    }
}
