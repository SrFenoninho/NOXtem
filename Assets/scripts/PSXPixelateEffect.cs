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



    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    [Tooltip("Screen resolution scale (0.2 = 240p giant pixels, 0.4 = 480p, 1.0 = full HD)")]
    [Range(0.1f, 1f)]
    public float pixelScale = 0.3f;

    [Header("Enable")]
    public bool enablePixelation = true;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void OnEnable()
    {
        ApplyPixelation();
    }

    void OnDisable()
    {
        ResetPixelation();
    }

    void Update()
    {
        ApplyPixelation();
    }




    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    void ApplyPixelation()
    {
        var urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        if (urpAsset != null)
        {
            if (enablePixelation)
            {
                urpAsset.renderScale = Mathf.Clamp(pixelScale, 0.1f, 1f);
                urpAsset.upscalingFilter = UpscalingFilterSelection.Point;
            }
            else
            {
                urpAsset.renderScale = 1f;
            }
        }
    }

    void ResetPixelation()
    {
        var urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        if (urpAsset != null)
        {
            urpAsset.renderScale = 1f;
        }
    }
}
