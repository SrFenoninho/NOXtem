using UnityEngine;

public class DarknessManager : MonoBehaviour
{





    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Darkness Settings")]
    public Color darknessColor = new Color(0.02f, 0.02f, 0.02f);
    public float ambientLight = 0f;

    [Header("Dark State Values")]
    public float darkRadius = 0.5f;
    public float darkSoftness = 0.5f;

    [Header("Light State Values")]
    public float lightRadius = 15f;
    public float lightSoftness = 5f;
    public float lightAmbient = 1f;

    [Header("Transition")]
    public float transitionSpeed = 1.5f;
    public bool startWithDarkness = true;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    public static DarknessManager Instance { get; private set; }

    private bool powerRestored = false;
    private int darkZoneCount = 0;

    private float currentRadius;
    private float currentSoftness;
    private float currentAmbient;

    private Lighter lighter;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            enabled = false;
            Destroy(gameObject);
            return;
        }

        powerRestored = !startWithDarkness;
    }

    void Start()
    {
        lighter = Object.FindFirstObjectByType<Lighter>();

        if (startWithDarkness)
        {
            currentRadius = darkRadius;
            currentSoftness = darkSoftness;
            currentAmbient = ambientLight;
        }
        else
        {
            currentRadius = lightRadius;
            currentSoftness = lightSoftness;
            currentAmbient = lightAmbient;
        }

        ApplyToShader();
    }

    void Update()
    {
        if (!powerRestored || darkZoneCount > 0)
        {
            if (lighter != null)
            {
                currentRadius = lighter.GetCurrentRadius();
                currentSoftness = lighter.GetCurrentSoftness();
            }
            else
            {
                currentRadius = darkRadius;
                currentSoftness = darkSoftness;
            }

            currentAmbient = ambientLight;
        }
        else
        {
            currentRadius = Mathf.Lerp(currentRadius, lightRadius, Time.deltaTime * transitionSpeed);
            currentSoftness = Mathf.Lerp(currentSoftness, lightSoftness, Time.deltaTime * transitionSpeed);
            currentAmbient = Mathf.Lerp(currentAmbient, lightAmbient, Time.deltaTime * transitionSpeed);
        }

        ApplyToShader();
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void OnPowerRestored()
    {
        powerRestored = true;

        CeilingLight[] ceilingLights = Object.FindObjectsByType<CeilingLight>(FindObjectsSortMode.None);
        foreach (CeilingLight light in ceilingLights)
        {
            if (light != null) light.TurnOn();
        }
    }

    public void SetInDarkZone(bool state)
    {
        if (state) darkZoneCount++;
        else darkZoneCount = Mathf.Max(0, darkZoneCount - 1);
    }

    public bool IsDark() => !powerRestored;

    public bool IsInDarkZone() => darkZoneCount > 0;





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    void ApplyToShader()
    {
        Shader.SetGlobalColor("_DarknessColor", darknessColor);
        Shader.SetGlobalFloat("_DarknessRadius", currentRadius);
        Shader.SetGlobalFloat("_DarknessSoftness", currentSoftness);
        Shader.SetGlobalFloat("_AmbientLight", currentAmbient);
    }
}
