using UnityEngine;

public class GlowEmitter : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Glow Settings")]
    public bool enableGlow = false;
    [Tooltip("Optional EmersiveTextures reference. If empty, uses the one on this GameObject (or adds one at runtime).")]
    public EmersiveTextures emersiveTextures;
    [Range(0f, 20f)]
    public float emissionIntensity = 2f;
    public float pulseSpeed = 3f;

    [HideInInspector]
    public Color glowColor = Color.white;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        if (enableGlow)
            EnableGlow();
        else
            DisableGlow();
    }

    void OnValidate()
    {
        if (!Application.isPlaying) return;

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
    public void DisableGlow()
    {
        enableGlow = false;

        if (emersiveTextures == null)
        {
            RotateObject rotator = GetComponent<RotateObject>();
            if (rotator != null && rotator.enableGlow)
                return;
        }

        emersiveTextures = DisableEmersive(gameObject, emersiveTextures, false);
    }

    public void EnableGlow()
    {
        enableGlow = true;
        emersiveTextures = EnableEmersive(gameObject, emersiveTextures, emissionIntensity, pulseSpeed);
    }

    public void TriggerGlowEnd()
    {
        DisableGlow();
    }





    // ---------------------------------------------
    //  STATIC HELPERS (SHARED EMERSIVE GLOW)
    // ---------------------------------------------
    public static EmersiveTextures EnableEmersive(GameObject target, EmersiveTextures assigned = null, float? emissionIntensity = null, float? pulseSpeed = null)
    {
        if (target == null) return assigned;

        EmersiveTextures emersive = assigned != null ? assigned : target.GetComponent<EmersiveTextures>();
        bool createdAtRuntime = false;

        if (emersive == null)
        {
            emersive = target.AddComponent<EmersiveTextures>();
            emersive.enablePulse = true;
            createdAtRuntime = true;
        }

        if (emissionIntensity.HasValue)
            emersive.emissionIntensity = Mathf.Max(0f, emissionIntensity.Value);

        if (pulseSpeed.HasValue)
            emersive.pulseSpeed = pulseSpeed.Value;

        if (emersive.emissiveTexture == null)
            emersive.emissiveTexture = ResolveEmissiveTexture(target, emersive.applyToChildren);

        if (!emersive.enabled)
            emersive.enabled = true;
        else if (createdAtRuntime || emersive.emissiveTexture != null)
            emersive.Refresh();

        return emersive;
    }

    public static EmersiveTextures DisableEmersive(GameObject target, EmersiveTextures assigned = null, bool alsoDisableGlowEmitter = true)
    {
        if (target == null) return assigned;

        EmersiveTextures emersive = assigned != null ? assigned : target.GetComponent<EmersiveTextures>();
        if (emersive != null)
            emersive.enabled = false;

        if (alsoDisableGlowEmitter)
        {
            GlowEmitter legacyGlow = target.GetComponent<GlowEmitter>();
            if (legacyGlow != null)
            {
                legacyGlow.enableGlow = false;
                if (legacyGlow.emersiveTextures != null && legacyGlow.emersiveTextures != emersive)
                    legacyGlow.emersiveTextures.enabled = false;
            }
        }

        return emersive;
    }

    public static Texture2D ResolveEmissiveTexture(GameObject target, bool includeChildren)
    {
        if (target == null) return Texture2D.whiteTexture;

        Renderer[] renderers = includeChildren
            ? target.GetComponentsInChildren<Renderer>(true)
            : target.GetComponents<Renderer>();

        for (int i = 0; i < renderers.Length; i++)
        {
            Renderer r = renderers[i];
            if (r == null) continue;
            if (!(r is MeshRenderer) && !(r is SkinnedMeshRenderer) && !(r is SpriteRenderer))
                continue;

            Material[] mats = r.sharedMaterials;
            if (mats == null) continue;

            for (int m = 0; m < mats.Length; m++)
            {
                Material mat = mats[m];
                if (mat == null) continue;

                Texture2D tex = null;
                if (mat.HasProperty("_MainTex"))
                    tex = mat.GetTexture("_MainTex") as Texture2D;
                if (tex == null && mat.HasProperty("_BaseMap"))
                    tex = mat.GetTexture("_BaseMap") as Texture2D;
                if (tex == null)
                    tex = mat.mainTexture as Texture2D;

                if (tex != null)
                    return tex;
            }
        }

        return Texture2D.whiteTexture;
    }
}
