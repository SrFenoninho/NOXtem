using UnityEngine;

[RequireComponent(typeof(Light))]
public class PSXLightFlare : MonoBehaviour
{
    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Flare Settings")]
    public float flareSize = 1.2f;
    public float maxDistance = 25f;
    public LayerMask obstacleLayers = ~0; // Layers that block the light (walls, doors, etc.)
    public Texture2D customFlareTexture; // Optional: drag in a custom image

    [Header("Fade & Occlusion")]
    public float fadeSpeed = 8f;
    public bool enableOcclusion = true;

    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private Light targetLight;
    private GameObject flareQuad;
    private MeshRenderer flareRenderer;
    private MaterialPropertyBlock propBlock;
    private static Texture2D defaultProceduralTexture;
    private static readonly int MainTexProp = Shader.PropertyToID("_MainTex");
    private static readonly int ColorProp   = Shader.PropertyToID("_Color");

    private float currentAlpha = 0f;
    private float targetAlpha  = 1f;

    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    private void Awake()
    {
        targetLight = GetComponent<Light>();
        propBlock   = new MaterialPropertyBlock();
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
    }

    private void LateUpdate()
    {
        if (targetLight == null || Camera.main == null || flareQuad == null) return;

        // Hide the flare if the light is off or at zero intensity.
        if (!targetLight.enabled || targetLight.intensity <= 0.01f)
        {
            targetAlpha = 0f;
            UpdateFlareVisuals();
            return;
        }

        Transform camT = Camera.main.transform;
        float dist = Vector3.Distance(transform.position, camT.position);

        // Disable if too far from the camera.
        if (dist > maxDistance)
        {
            targetAlpha = 0f;
            UpdateFlareVisuals();
            return;
        }

        // 1. Check if the camera is looking towards the light (field of view check).
        Vector3 dirToLight = (transform.position - camT.position).normalized;
        float lookDot = Vector3.Dot(camT.forward, dirToLight);

        if (lookDot < 0.4f) // Light off-screen or behind the camera.
        {
            targetAlpha = 0f;
            UpdateFlareVisuals();
            return;
        }

        float lookAlpha = Mathf.Clamp01((lookDot - 0.4f) / 0.6f);

        // 2. Billboard orientation: always face the camera.
        flareQuad.transform.position = transform.position;
        flareQuad.transform.rotation = Quaternion.LookRotation(camT.forward);

        // 3. Scale based on size and a slight growth with distance.
        float scaleFactor = flareSize * (1f + dist * 0.05f);
        flareQuad.transform.localScale = new Vector3(scaleFactor, scaleFactor, 1f);

        // 4. Occlusion check (raycast from light to camera).
        if (enableOcclusion)
        {
            Vector3 dirToCam = (camT.position - transform.position).normalized;
            if (Physics.Raycast(transform.position, dirToCam, out RaycastHit hit, dist, obstacleLayers))
            {
                bool visible = (hit.transform == camT || hit.transform.root == camT.root);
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
        currentAlpha = Mathf.MoveTowards(currentAlpha, targetAlpha, Time.deltaTime * fadeSpeed);

        if (currentAlpha <= 0.001f)
        {
            if (flareRenderer.enabled) flareRenderer.enabled = false;
            return;
        }

        if (!flareRenderer.enabled) flareRenderer.enabled = true;

        flareRenderer.GetPropertyBlock(propBlock);

        // Flare colour follows the light's colour and intensity.
        Color col = targetLight.color;
        float intensityRatio = Mathf.Clamp01(targetLight.intensity / 3.0f);
        col.a = currentAlpha * intensityRatio;

        propBlock.SetColor(ColorProp, col);
        flareRenderer.SetPropertyBlock(propBlock);
    }

    private void CreateFlareQuad()
    {
        flareQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        flareQuad.name = "PSX_Flare_Billboard";
        flareQuad.transform.SetParent(transform, false);

        // Remove the collider so it doesn't interfere with physics.
        Collider c = flareQuad.GetComponent<Collider>();
        if (c != null) DestroyImmediate(c);

        flareRenderer = flareQuad.GetComponent<MeshRenderer>();

        // Additive shader so the glow adds light without producing a dark circle.
        Shader addShader = Shader.Find("Mobile/Particles/Additive") 
                       ?? Shader.Find("Particles/Additive") 
                       ?? Shader.Find("Legacy Shaders/Particles/Additive")
                       ?? Shader.Find("Sprites/Default");

        Material mat = new Material(addShader);
        flareRenderer.sharedMaterial = mat;

        // If no custom texture, generate the PSX pixelated cross texture in code.
        Texture2D tex = (customFlareTexture != null) ? customFlareTexture : GetProceduralPSXTexture();
        flareRenderer.GetPropertyBlock(propBlock);
        propBlock.SetTexture(MainTexProp, tex);
        flareRenderer.SetPropertyBlock(propBlock);
    }

    private Texture2D GetProceduralPSXTexture()
    {
        if (defaultProceduralTexture != null) return defaultProceduralTexture;

        // 64x64 pixelated texture with retro star/cross and soft halo.
        int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode   = TextureWrapMode.Clamp;

        Color[] pixels = new Color[size * size];
        float center = (size - 1) / 2f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x - center) / center;
                float dy = (y - center) / center;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);

                // Soft radial halo at the centre.
                float halo = Mathf.Exp(-dist * 3.8f);

                // Horizontal and vertical retro cross rays.
                float rayH = Mathf.Exp(-Mathf.Abs(dx) * 14f) * Mathf.Exp(-Mathf.Abs(dy) * 2.2f);
                float rayV = Mathf.Exp(-Mathf.Abs(dy) * 14f) * Mathf.Exp(-Mathf.Abs(dx) * 2.2f);

                // Peak brightness of rays + centre.
                float val = Mathf.Max(halo, Mathf.Max(rayH, rayV));

                // Retro quantisation to 8 levels for the PS1 pixelated look.
                val = Mathf.Floor(val * 8f) / 8f;
                val = Mathf.Clamp01(val);

                // In Additive mode, black pixels (0,0,0) are transparent.
                pixels[y * size + x] = new Color(val, val * 0.95f, val * 0.82f, val);
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();

        defaultProceduralTexture = tex;
        return defaultProceduralTexture;
    }
}
