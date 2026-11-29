using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(Light))]
public class PSXLightFlare : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Flare Settings")]
    public float flareSize = 1.2f;
    public float maxDistance = 25f;
    public LayerMask obstacleLayers = ~0;
    public Texture2D customFlareTexture;

    [Header("Fade & Occlusion")]
    public float fadeSpeed = 8f;
    public bool enableOcclusion = true;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private Light targetLight;
    private GameObject flareQuad;
    private MeshRenderer flareRenderer;
    private Material flareMaterial;
    private MaterialPropertyBlock propBlock;
    private static Texture2D defaultProceduralTexture;

    private int texPropId;
    private int colorPropId;

    private float currentAlpha = 0f;
    private float targetAlpha = 1f;
    private float lastIntensityRatio = 1f;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    private void Awake()
    {
        targetLight = GetComponent<Light>();
        propBlock = new MaterialPropertyBlock();
        CreateFlareQuad();
    }

    private void OnEnable()
    {
        if (flareQuad != null) flareQuad.SetActive(true);
    }

    private void OnDisable()
    {
        if (flareQuad != null) flareQuad.SetActive(false);
    }

    private void OnDestroy()
    {
        if (flareQuad != null) Destroy(flareQuad);
        if (flareMaterial != null) Destroy(flareMaterial);
    }

    private void LateUpdate()
    {
        if (targetLight == null || Camera.main == null || flareQuad == null) return;

        if (!targetLight.enabled || targetLight.intensity <= 0.01f)
        {
            targetAlpha = 0f;
            UpdateFlareVisuals();
            return;
        }

        lastIntensityRatio = Mathf.Clamp01(targetLight.intensity / 3.0f);

        Transform camT = Camera.main.transform;
        float dist = Vector3.Distance(transform.position, camT.position);

        if (dist > maxDistance)
        {
            targetAlpha = 0f;
            UpdateFlareVisuals();
            return;
        }

        Vector3 dirToLight = (transform.position - camT.position).normalized;
        float lookDot = Vector3.Dot(camT.forward, dirToLight);

        if (lookDot < 0.4f)
        {
            targetAlpha = 0f;
            UpdateFlareVisuals();
            return;
        }

        float lookAlpha = Mathf.Clamp01((lookDot - 0.4f) / 0.6f);

        flareQuad.transform.position = transform.position;
        flareQuad.transform.rotation = Quaternion.LookRotation(camT.forward);

        float scaleFactor = flareSize * (1f + dist * 0.05f);
        flareQuad.transform.localScale = new Vector3(scaleFactor, scaleFactor, 1f);

        if (enableOcclusion)
        {
            Vector3 dirToCam = (camT.position - transform.position).normalized;
            if (Physics.Raycast(transform.position, dirToCam, out RaycastHit hit, dist, obstacleLayers, QueryTriggerInteraction.Ignore))
            {
                bool visible = hit.transform == camT || hit.transform.root == camT.root || hit.transform.root == transform.root;
                targetAlpha = visible ? lookAlpha : 0f;
            }
            else
            {
                targetAlpha = lookAlpha;
            }
        }
        else
        {
            targetAlpha = lookAlpha;
        }

        UpdateFlareVisuals();
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    private void UpdateFlareVisuals()
    {
        if (flareRenderer == null) return;

        currentAlpha = Mathf.MoveTowards(currentAlpha, targetAlpha, Time.deltaTime * fadeSpeed);

        if (currentAlpha <= 0.001f)
        {
            if (flareRenderer.enabled) flareRenderer.enabled = false;
            return;
        }

        if (!flareRenderer.enabled) flareRenderer.enabled = true;

        flareRenderer.GetPropertyBlock(propBlock);

        Color col = targetLight.color;
        col.a = currentAlpha * lastIntensityRatio;

        propBlock.SetColor(colorPropId, col);
        flareRenderer.SetPropertyBlock(propBlock);
    }

    private void CreateFlareQuad()
    {
        flareQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        flareQuad.name = "PSX_Flare_Billboard";
        flareQuad.transform.position = transform.position;

        Collider c = flareQuad.GetComponent<Collider>();
        if (c != null)
        {
            c.enabled = false;
            Destroy(c);
        }

        flareRenderer = flareQuad.GetComponent<MeshRenderer>();
        flareRenderer.shadowCastingMode = ShadowCastingMode.Off;
        flareRenderer.receiveShadows = false;

        Shader addShader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (addShader == null) addShader = Shader.Find("Sprites/Default");

        if (addShader == null) return;

        flareMaterial = new Material(addShader);
        if (flareMaterial.HasProperty("_Surface"))
        {
            flareMaterial.SetFloat("_Surface", 1f);
            flareMaterial.SetFloat("_Blend", 2f);
            flareMaterial.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            flareMaterial.SetFloat("_DstBlend", (float)BlendMode.One);
            flareMaterial.SetFloat("_ZWrite", 0f);
            flareMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            flareMaterial.EnableKeyword("_BLENDMODE_ADD");
            flareMaterial.renderQueue = (int)RenderQueue.Transparent;
        }

        texPropId = flareMaterial.HasProperty("_BaseMap")
            ? Shader.PropertyToID("_BaseMap")
            : Shader.PropertyToID("_MainTex");

        if (flareMaterial.HasProperty("_BaseColor"))
            colorPropId = Shader.PropertyToID("_BaseColor");
        else if (flareMaterial.HasProperty("_TintColor"))
            colorPropId = Shader.PropertyToID("_TintColor");
        else
            colorPropId = Shader.PropertyToID("_Color");

        flareRenderer.sharedMaterial = flareMaterial;

        Texture2D tex = customFlareTexture != null ? customFlareTexture : GetProceduralPSXTexture();
        flareRenderer.GetPropertyBlock(propBlock);
        propBlock.SetTexture(texPropId, tex);
        flareRenderer.SetPropertyBlock(propBlock);
    }

    private Texture2D GetProceduralPSXTexture()
    {
        if (defaultProceduralTexture != null) return defaultProceduralTexture;

        int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;

        Color[] pixels = new Color[size * size];
        float center = (size - 1) / 2f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x - center) / center;
                float dy = (y - center) / center;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);

                float halo = Mathf.Exp(-dist * 3.8f);
                float rayH = Mathf.Exp(-Mathf.Abs(dx) * 14f) * Mathf.Exp(-Mathf.Abs(dy) * 2.2f);
                float rayV = Mathf.Exp(-Mathf.Abs(dy) * 14f) * Mathf.Exp(-Mathf.Abs(dx) * 2.2f);

                float val = Mathf.Max(halo, Mathf.Max(rayH, rayV));
                val = Mathf.Floor(val * 8f) / 8f;
                val = Mathf.Clamp01(val);

                pixels[y * size + x] = new Color(val, val * 0.95f, val * 0.82f, val);
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();

        defaultProceduralTexture = tex;
        return defaultProceduralTexture;
    }
}
