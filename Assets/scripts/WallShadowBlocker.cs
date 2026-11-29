using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

#if UNITY_EDITOR
using UnityEditor;
#endif

public static class WallShadowBlocker
{




    // ---------------------------------------------
    //  CONSTANTS
    // ---------------------------------------------
    private const string WallLayerName = "Wall Layers";





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private static bool registered = false;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        if (registered)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            registered = false;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Register()
    {
        if (registered) return;

        SceneManager.sceneLoaded += OnSceneLoaded;
        registered = true;
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public static int ApplyToActiveScene()
    {
        int wallLayer = LayerMask.NameToLayer(WallLayerName);
        if (wallLayer < 0) return 0;

        int updated = 0;
        Renderer[] renderers = Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (Renderer r in renderers)
        {
            if (r == null || r.gameObject.layer != wallLayer) continue;

            NoShadows noShadows = r.GetComponentInParent<NoShadows>();
            if (noShadows != null && noShadows.enabled && noShadows.disableCastShadows &&
                (noShadows.gameObject == r.gameObject || noShadows.applyToChildren))
                continue;

            if (r.shadowCastingMode != ShadowCastingMode.TwoSided)
            {
#if UNITY_EDITOR
                if (!Application.isPlaying)
                    Undo.RecordObject(r, "Set Wall Two-Sided Shadows");
#endif
                r.shadowCastingMode = ShadowCastingMode.TwoSided;
#if UNITY_EDITOR
                if (!Application.isPlaying)
                    EditorUtility.SetDirty(r);
#endif
                updated++;
            }
        }

        return updated;
    }

#if UNITY_EDITOR
    [MenuItem("Tools/NOXtem/Apply Two-Sided Shadows To Wall Layers")]
    static void ApplyInEditorMenu()
    {
        int count = ApplyToActiveScene();
        Debug.Log($"[WallShadowBlocker] Updated {count} renderer(s) on '{WallLayerName}' to TwoSided shadows.");
    }
#endif





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyToActiveScene();
    }
}
