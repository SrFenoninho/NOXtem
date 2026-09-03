using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// NoShadows — Disables shadow casting and/or receiving on any object (including children).
/// Add this script to any object in the Inspector to remove its shadows.
/// </summary>
public class NoShadows : MonoBehaviour
{
    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Shadow Settings")]
    [Tooltip("Prevents the object from casting shadows onto the ground/walls")]
    public bool disableCastShadows = true;

    [Tooltip("Prevents the object from receiving shadows from other objects")]
    public bool disableReceiveShadows = false;

    [Tooltip("Apply to all child objects in the hierarchy as well")]
    public bool applyToChildren = true;

    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    private void Awake()
    {
        ApplyShadowSettings();
    }

    private void Start()
    {
        ApplyShadowSettings();
    }

    private void OnEnable()
    {
        ApplyShadowSettings();
    }

    private void OnValidate()
    {
        ApplyShadowSettings();
    }

    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void ApplyShadowSettings()
    {
        if (applyToChildren)
        {
            Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
            foreach (Renderer r in renderers)
            {
                UpdateRenderer(r);
            }
        }
        else
        {
            Renderer r = GetComponent<Renderer>();
            if (r != null) UpdateRenderer(r);
        }
    }

    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    private void UpdateRenderer(Renderer r)
    {
        if (r == null) return;

        if (disableCastShadows)
        {
            r.shadowCastingMode = ShadowCastingMode.Off;
        }

        if (disableReceiveShadows)
        {
            r.receiveShadows = false;
        }
    }
}
