using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteAlways]
public class EmersiveTextures : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Emissive Texture")]
    [Tooltip("Texture matching the object UVs. Non-transparent pixels glow in their own color.")]
    public Texture2D emissiveTexture;

    [Tooltip("Tint multiplied with the emissive texture (leave white to keep original texture colors).")]
    public Color tintColor = Color.white;

    [Range(0f, 20f)]
    public float emissionIntensity = 2f;

    [Header("Scope")]
    public bool applyToChildren = true;

    [Header("Optional Pulse")]
    public bool enablePulse = false;
    public float pulseSpeed = 3f;
    [Range(0f, 1f)]
    [Tooltip("Lowest brightness relative to Emission Intensity (0 = dims all the way off, 1 = stays at normal brightness).")]
    public float pulseMinScale = 0f;
    [Range(1f, 10f)]
    [Tooltip("Peak brightness multiplier relative to Emission Intensity.")]
    public float pulseMaxScale = 3f;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private Renderer[] targetRenderers;
    private MaterialPropertyBlock propBlock;
    private Texture2D premultipliedFallbackTex;
    private Texture2D cachedSourceTex;

    private static readonly int EmissionMapId = Shader.PropertyToID("_EmissionMap");
    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
    private static readonly int EmissionPowerId = Shader.PropertyToID("_EmissionPower");





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void OnEnable()
    {
        CacheRenderers();
        ApplyEmission(emissionIntensity);

#if UNITY_EDITOR
        EditorApplication.update -= EditorPulseUpdate;
        EditorApplication.update += EditorPulseUpdate;
#endif
    }

    void OnValidate()
    {
        if (!isActiveAndEnabled) return;

        CacheRenderers();
        ApplyEmission(emissionIntensity);
    }

    void Update()
    {
        if (!Application.isPlaying) return;
        if (!enablePulse || emissiveTexture == null) return;

        ApplyPulse(Time.time);
    }

    void OnDisable()
    {
#if UNITY_EDITOR
        EditorApplication.update -= EditorPulseUpdate;
#endif
        ClearEmission();
    }

    void OnDestroy()
    {
#if UNITY_EDITOR
        EditorApplication.update -= EditorPulseUpdate;
#endif
        ReleaseFallbackTexture();
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void Refresh()
    {
        CacheRenderers();
        ApplyEmission(emissionIntensity);
    }

    public void SetIntensity(float intensity)
    {
        emissionIntensity = Mathf.Max(0f, intensity);
        ApplyEmission(emissionIntensity);
    }

    public void SetTintColor(Color color)
    {
        tintColor = color;
        ApplyEmission(emissionIntensity);
    }

    public void SetEmissiveTexture(Texture2D texture)
    {
        emissiveTexture = texture;
        ApplyEmission(emissionIntensity);
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
#if UNITY_EDITOR
    void EditorPulseUpdate()
    {
        if (this == null)
        {
            EditorApplication.update -= EditorPulseUpdate;
            return;
        }
        if (Application.isPlaying || !enablePulse || emissiveTexture == null || !isActiveAndEnabled) return;

        ApplyPulse((float)EditorApplication.timeSinceStartup);
        SceneView.RepaintAll();
    }
#endif

    void ApplyPulse(float time)
    {
        float t = (Mathf.Sin(time * pulseSpeed) + 1f) * 0.5f;
        float wave = t * t * t;
        float minIntensity = emissionIntensity * pulseMinScale;
        float maxIntensity = emissionIntensity * pulseMaxScale;
        ApplyEmission(Mathf.Lerp(minIntensity, maxIntensity, wave));
    }

    void CacheRenderers()
    {
        if (propBlock == null)
            propBlock = new MaterialPropertyBlock();

        targetRenderers = applyToChildren
            ? GetComponentsInChildren<Renderer>(true)
            : GetComponents<Renderer>();
    }

    void ApplyEmission(float intensity)
    {
        if (targetRenderers == null || targetRenderers.Length == 0)
            CacheRenderers();
        if (targetRenderers == null || targetRenderers.Length == 0) return;

        if (emissiveTexture == null)
        {
            ClearEmission();
            return;
        }

        float clampedIntensity = Mathf.Max(0f, intensity);

        for (int i = 0; i < targetRenderers.Length; i++)
        {
            Renderer r = targetRenderers[i];
            if (r == null) continue;

            Material sharedMat = r.sharedMaterial;
            bool isPS1Shader = sharedMat != null && sharedMat.HasProperty(EmissionPowerId);

            r.GetPropertyBlock(propBlock);

            if (isPS1Shader)
            {
                propBlock.SetTexture(EmissionMapId, emissiveTexture);
                propBlock.SetColor(EmissionColorId, tintColor);
                propBlock.SetFloat(EmissionPowerId, clampedIntensity);
            }
            else
            {
                Texture texToUse = GetPremultipliedTexture(emissiveTexture);
                if (Application.isPlaying && sharedMat != null && !sharedMat.IsKeywordEnabled("_EMISSION"))
                {
                    Material mat = r.material;
                    if (mat != null)
                        mat.EnableKeyword("_EMISSION");
                }
                propBlock.SetTexture(EmissionMapId, texToUse != null ? texToUse : emissiveTexture);
                propBlock.SetColor(EmissionColorId, tintColor * clampedIntensity);
            }

            r.SetPropertyBlock(propBlock);
        }
    }

    void ClearEmission()
    {
        if (targetRenderers == null) return;

        for (int i = 0; i < targetRenderers.Length; i++)
        {
            Renderer r = targetRenderers[i];
            if (r == null) continue;

            r.SetPropertyBlock(null);
        }
    }

    Texture2D GetPremultipliedTexture(Texture2D source)
    {
        if (source == null) return null;
        if (cachedSourceTex == source && premultipliedFallbackTex != null)
            return premultipliedFallbackTex;

        ReleaseFallbackTexture();
        cachedSourceTex = source;

        RenderTexture rt = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        RenderTexture prev = RenderTexture.active;
        Graphics.Blit(source, rt);
        RenderTexture.active = rt;

        Texture2D copy = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false);
        copy.filterMode = source.filterMode;
        copy.wrapMode = source.wrapMode;
        copy.ReadPixels(new Rect(0, 0, source.width, source.height), 0, 0);

        Color32[] pixels = copy.GetPixels32();
        for (int i = 0; i < pixels.Length; i++)
        {
            float a = pixels[i].a / 255f;
            pixels[i].r = (byte)(pixels[i].r * a);
            pixels[i].g = (byte)(pixels[i].g * a);
            pixels[i].b = (byte)(pixels[i].b * a);
            pixels[i].a = 255;
        }

        copy.SetPixels32(pixels);
        copy.Apply(false, true);

        RenderTexture.active = prev;
        RenderTexture.ReleaseTemporary(rt);

        premultipliedFallbackTex = copy;
        return premultipliedFallbackTex;
    }

    void ReleaseFallbackTexture()
    {
        if (premultipliedFallbackTex != null)
        {
            Texture2D toDestroy = premultipliedFallbackTex;
            premultipliedFallbackTex = null;

            if (Application.isPlaying)
            {
                Destroy(toDestroy);
            }
            else
            {
#if UNITY_EDITOR
                EditorApplication.delayCall += () =>
                {
                    if (toDestroy != null) DestroyImmediate(toDestroy);
                };
#else
                DestroyImmediate(toDestroy);
#endif
            }
        }
        cachedSourceTex = null;
    }
}
