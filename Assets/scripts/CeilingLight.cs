using System.Collections;
using UnityEngine;

public class CeilingLight : MonoBehaviour
{



    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Ceiling Light Configuration")]
    public bool startPowered = false;
    public float targetIntensity = 3.0f;
    public float targetRange = 10.0f;

    public Color lightColor = new Color(1.0f, 0.95f, 0.8f);

    [Header("Power-On Flicker Effect")]
    public bool flickerOnPowerUp = true;
    public AudioClip powerUpFlickerSound;

    [Header("PSX Retro Flare")]
    public bool addPSXFlare = true;




    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private Light lampLight;
    private MeshRenderer meshRenderer;
    private MaterialPropertyBlock propBlock;
    private Coroutine flickerCoroutine;
    private bool isPowered = false;

    private static readonly int EmissionColorProperty = Shader.PropertyToID("_EmissionColor");





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Awake()
    {
        lampLight = GetComponent<Light>();
        if (lampLight == null) lampLight = GetComponentInChildren<Light>();

        meshRenderer = GetComponent<MeshRenderer>();
        if (meshRenderer == null) meshRenderer = GetComponentInChildren<MeshRenderer>();

        propBlock = new MaterialPropertyBlock();

        if (addPSXFlare && lampLight != null && lampLight.GetComponent<PSXLightFlare>() == null)
            lampLight.gameObject.AddComponent<PSXLightFlare>();
    }

    void Start()
    {
        if (lampLight != null)
        {
            lampLight.color = lightColor;
            lampLight.range = targetRange;
        }

        if (startPowered || (DarknessManager.Instance != null && !DarknessManager.Instance.IsDark()))
            TurnOnImmediate();
        else
            TurnOffImmediate();
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void TurnOn()
    {
        if (isPowered) return;
        isPowered = true;

        StopFlicker();

        if (flickerOnPowerUp)
            flickerCoroutine = StartCoroutine(FlickerRoutine());
        else
            TurnOnImmediate();
    }

    public void TurnOff()
    {
        isPowered = false;
        StopFlicker();
        TurnOffImmediate();
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    void StopFlicker()
    {
        if (flickerCoroutine != null)
        {
            StopCoroutine(flickerCoroutine);
            flickerCoroutine = null;
        }
    }

    void TurnOnImmediate()
    {
        isPowered = true;
        if (lampLight != null)
        {
            lampLight.enabled = true;
            lampLight.intensity = targetIntensity;
            lampLight.range = targetRange;
        }

        SetMaterialEmission(true);
    }

    void TurnOffImmediate()
    {
        isPowered = false;
        if (lampLight != null)
        {
            lampLight.enabled = false;
            lampLight.intensity = 0f;
        }

        SetMaterialEmission(false);
    }

    IEnumerator FlickerRoutine()
    {
        if (lampLight == null)
        {
            flickerCoroutine = null;
            yield break;
        }

        lampLight.enabled = true;
        AudioSource audio = GetComponent<AudioSource>();

        if (audio != null && powerUpFlickerSound != null)
            audio.PlayOneShot(powerUpFlickerSound);

        for (int i = 0; i < 3; i++)
        {
            lampLight.intensity = targetIntensity * 0.3f;
            SetMaterialEmission(true);
            yield return new WaitForSeconds(Random.Range(0.05f, 0.12f));

            lampLight.intensity = 0.05f;
            SetMaterialEmission(false);
            yield return new WaitForSeconds(Random.Range(0.05f, 0.15f));
        }

        flickerCoroutine = null;
        TurnOnImmediate();
    }

    void SetMaterialEmission(bool active)
    {
        if (meshRenderer != null)
        {
            meshRenderer.GetPropertyBlock(propBlock);
            if (active)
                propBlock.SetColor(EmissionColorProperty, new Color(lightColor.r * 2f, lightColor.g * 2f, lightColor.b * 2f, 1f));
            else
                propBlock.SetColor(EmissionColorProperty, Color.black);

            meshRenderer.SetPropertyBlock(propBlock);
        }
    }
}
