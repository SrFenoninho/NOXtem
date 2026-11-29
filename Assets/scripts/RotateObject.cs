using UnityEngine;

public class RotateObject : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Rotation Settings")]

    public Vector3 rotationSpeed = new Vector3(0, 0, 0);

    [Header("Particle System Settings")]
    public bool useParticles = true;
    public Vector3 particleOffset = new Vector3(0f, 0f, -0.5f);
    public Color particleColor = Color.white;
    public Texture particleTexture;
    [Range(5, 50f)]
    public int emissionRate = 10;
    [Range(0.1f, 2f)]
    public float particleSize = 0.3f;
    public float particleLifetime = 3f;
    public float particleRotationSpeed = 0.5f;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private ParticleSystem particles;
    private Material particleMaterial;
    private Renderer meshRenderer;
    private bool effectsStopped = false;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        meshRenderer = GetComponentInChildren<Renderer>();
        if (useParticles)
            CreateParticleSystem();
    }

    void Update()
    {
        if (!effectsStopped && meshRenderer != null && !meshRenderer.enabled)
            StopEffects();

        if (!effectsStopped)
            transform.Rotate(rotationSpeed * Time.deltaTime);
    }

    void OnDestroy()
    {
        if (particleMaterial != null)
        {
            Destroy(particleMaterial);
            particleMaterial = null;
        }
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void StopEffects()
    {
        effectsStopped = true;
        if (particles != null)
            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    void CreateParticleSystem()
    {
        GameObject particleObj = new GameObject("Particles");
        particleObj.transform.SetParent(transform);

        Renderer rend = GetComponentInChildren<Renderer>();
        if (rend != null)
            particleObj.transform.position = rend.bounds.center;
        else
            particleObj.transform.localPosition = Vector3.zero;

        particleObj.transform.Translate(particleOffset, Space.Self);

        particles = particleObj.AddComponent<ParticleSystem>();

        var main = particles.main;
        main.startColor = particleColor;
        main.startSize = particleSize;
        main.startSpeed = 0f;
        main.startLifetime = particleLifetime;
        main.maxParticles = 1;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = particles.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, 1, 1, 0, particleLifetime) });

        var shape = particles.shape;
        shape.enabled = false;

        var rotOverLifetime = particles.rotationOverLifetime;
        rotOverLifetime.enabled = true;
        rotOverLifetime.z = new ParticleSystem.MinMaxCurve(particleRotationSpeed);

        var sizeOverLifetime = particles.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        AnimationCurve sizeCurve = new AnimationCurve();
        sizeCurve.AddKey(0f, 0.01f);
        sizeCurve.AddKey(0.15f, 1f);
        sizeCurve.AddKey(0.85f, 1f);
        sizeCurve.AddKey(1f, 0.01f);
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, sizeCurve);

        var colorOverLifetime = particles.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(particleColor, 0f),
                new GradientColorKey(particleColor, 1f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(0f, 0f),
                new GradientAlphaKey(1f, 0.15f),
                new GradientAlphaKey(1f, 0.85f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(gradient);

        var renderer = particles.GetComponent<ParticleSystemRenderer>();
        Shader particleShader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (particleShader == null) particleShader = Shader.Find("Sprites/Default");

        if (particleShader != null)
        {
            particleMaterial = new Material(particleShader);
            if (particleMaterial.HasProperty("_Surface"))
            {
                particleMaterial.SetFloat("_Surface", 1f);
                particleMaterial.SetFloat("_Blend", 0f);
                particleMaterial.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
                particleMaterial.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                particleMaterial.SetFloat("_ZWrite", 0f);
                particleMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                particleMaterial.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            }

            if (particleTexture != null)
            {
                if (particleMaterial.HasProperty("_BaseMap")) particleMaterial.SetTexture("_BaseMap", particleTexture);
                else particleMaterial.mainTexture = particleTexture;
            }

            if (particleMaterial.HasProperty("_BaseColor"))
                particleMaterial.SetColor("_BaseColor", particleColor);
            else if (particleMaterial.HasProperty("_TintColor"))
                particleMaterial.SetColor("_TintColor", particleColor);
            else if (particleMaterial.HasProperty("_Color"))
                particleMaterial.color = particleColor;

            renderer.material = particleMaterial;
        }

        renderer.renderMode = ParticleSystemRenderMode.Billboard;

        particles.Play();
    }
}
