using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[ExecuteAlways]
public class PSXPixelateEffect : MonoBehaviour
{



    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Retro PSX Resolution")]
    [Tooltip("Screen resolution scale (0.2 = 240p giant pixels, 0.4 = 480p, 1.0 = full HD)")]
    [Range(0.1f, 1f)]
    public float pixelScale = 0.3f;

    [Header("Enable")]
    public bool enablePixelation = true;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private UniversalRenderPipelineAsset modifiedAsset;
    private float originalRenderScale = 1f;
    private UpscalingFilterSelection originalUpscalingFilter = UpscalingFilterSelection.Auto;
    private bool hasSavedOriginal = false;
    private float lastAppliedScale = -1f;
    private bool lastAppliedEnabled = false;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void OnEnable()
    {
        ApplyPixelation(force: true);
    }

    void OnDisable()
    {
        RestoreModifiedAsset();
    }

    void OnValidate()
    {
        if (isActiveAndEnabled)
            ApplyPixelation(force: true);
    }

    void Update()
    {
        UniversalRenderPipelineAsset activeAsset = GetActiveURPAsset();
        if (activeAsset != modifiedAsset || lastAppliedEnabled != enablePixelation || !Mathf.Approximately(lastAppliedScale, pixelScale))
            ApplyPixelation(force: false);
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    UniversalRenderPipelineAsset GetActiveURPAsset()
    {
        RenderPipelineAsset rp = QualitySettings.renderPipeline != null
            ? QualitySettings.renderPipeline
            : GraphicsSettings.defaultRenderPipeline;
        return rp as UniversalRenderPipelineAsset;
    }

    void ApplyPixelation(bool force)
    {
        UniversalRenderPipelineAsset urpAsset = GetActiveURPAsset();

        if (urpAsset != modifiedAsset)
        {
            RestoreModifiedAsset();

            if (urpAsset != null)
            {
                modifiedAsset = urpAsset;
                originalRenderScale = urpAsset.renderScale;
                originalUpscalingFilter = urpAsset.upscalingFilter;
                hasSavedOriginal = true;
            }
        }

        if (modifiedAsset == null) return;

        float clampedScale = Mathf.Clamp(pixelScale, 0.1f, 1f);
        if (!force && lastAppliedEnabled == enablePixelation && Mathf.Approximately(lastAppliedScale, clampedScale))
            return;

        if (enablePixelation)
        {
            modifiedAsset.renderScale = clampedScale;
            modifiedAsset.upscalingFilter = UpscalingFilterSelection.Point;
        }
        else if (hasSavedOriginal)
        {
            modifiedAsset.renderScale = originalRenderScale;
            modifiedAsset.upscalingFilter = originalUpscalingFilter;
        }

        lastAppliedEnabled = enablePixelation;
        lastAppliedScale = clampedScale;
    }

    void RestoreModifiedAsset()
    {
        if (modifiedAsset != null && hasSavedOriginal)
        {
            modifiedAsset.renderScale = originalRenderScale;
            modifiedAsset.upscalingFilter = originalUpscalingFilter;
        }

        modifiedAsset = null;
        hasSavedOriginal = false;
        lastAppliedScale = -1f;
    }
}
