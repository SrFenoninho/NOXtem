using UnityEngine;
using System.Collections;

public class BossVFX : MonoBehaviour
{



    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Area Effect Particle System")]
    public Color aoeParticleColor = Color.gray;
    public Texture aoeParticleTexture;
    [Range(0.5f, 5f)]
    public float aoeParticleSize = 2.0f;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private ParticleSystem aoeParticles;
    private Material runtimeMaterial;
    private float jumpAttackRadius = 6f;
    private Coroutine shakeRoutine;
    private Camera shakingCam;
    private Vector3 shakeOriginalPos;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    private void OnDestroy()
    {
        StopCameraShake();

        if (runtimeMaterial != null)
        {
            Destroy(runtimeMaterial);
            runtimeMaterial = null;
        }
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void Initialize(BossController controller)
    {
        BossCombat combat = GetComponent<BossCombat>();
        if (combat != null) jumpAttackRadius = combat.jumpAttackRadius;

        CreateAoeParticleSystem();
        if (aoeParticles != null)
            aoeParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    public void PlayAoeParticles()
    {
        if (aoeParticles != null) aoeParticles.Play();
    }

    public void TriggerCameraShake(float duration, float magnitude)
    {
        StopCameraShake();
        shakeRoutine = StartCoroutine(ShakeCamera(duration, magnitude));
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    private void StopCameraShake()
    {
        if (shakeRoutine != null)
        {
            StopCoroutine(shakeRoutine);
            shakeRoutine = null;
        }

        if (shakingCam != null)
        {
            if (shakingCam.GetComponent<OrbitCam>() == null)
                shakingCam.transform.localPosition = shakeOriginalPos;
            shakingCam = null;
        }
    }

    private IEnumerator ShakeCamera(float duration, float magnitude)
    {
        Camera mainCam = Camera.main;
        if (mainCam == null) yield break;

        bool isOrbitCam = mainCam.GetComponent<OrbitCam>() != null;
        shakingCam = mainCam;
        shakeOriginalPos = mainCam.transform.localPosition;
        float elapsed = 0.0f;

        while (elapsed < duration)
        {
            if (mainCam == null) yield break;

            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            if (isOrbitCam)
                mainCam.transform.position += mainCam.transform.right * x + mainCam.transform.up * y;
            else
                mainCam.transform.localPosition = new Vector3(shakeOriginalPos.x + x, shakeOriginalPos.y + y, shakeOriginalPos.z);

            elapsed += Time.deltaTime;
            yield return null;
        }

        if (mainCam != null && !isOrbitCam)
            mainCam.transform.localPosition = shakeOriginalPos;

        shakingCam = null;
        shakeRoutine = null;
    }

    private void CreateAoeParticleSystem()
    {
        GameObject particleObj = new GameObject("AoeParticles");
        particleObj.transform.SetParent(transform);
        particleObj.transform.localPosition = new Vector3(0, 0.5f, 0);

        aoeParticles = particleObj.AddComponent<ParticleSystem>();

        var main = aoeParticles.main;
        main.startColor = aoeParticleColor;
        main.startSize = aoeParticleSize;
        main.startSpeed = 15f;
        main.startLifetime = 1.5f;
        main.maxParticles = 80;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.playOnAwake = false;
        main.loop = false;

        var emission = aoeParticles.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, 40, 80, 1, 0.01f) });

        var shape = aoeParticles.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Hemisphere;
        shape.radius = jumpAttackRadius * 0.8f;

        var sizeOverLifetime = aoeParticles.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        AnimationCurve sizeCurve = new AnimationCurve();
        sizeCurve.AddKey(0f, 0.01f);
        sizeCurve.AddKey(0.15f, 1f);
        sizeCurve.AddKey(0.85f, 1f);
        sizeCurve.AddKey(1f, 0.01f);
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, sizeCurve);

        var colorOverLifetime = aoeParticles.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(aoeParticleColor, 0f),
                new GradientColorKey(aoeParticleColor, 1f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(0f, 0f),
                new GradientAlphaKey(1f, 0.15f),
                new GradientAlphaKey(1f, 0.8f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(gradient);

        var renderer = aoeParticles.GetComponent<ParticleSystemRenderer>();
        Shader particleShader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (particleShader == null) particleShader = Shader.Find("Sprites/Default");

        if (particleShader != null)
        {
            runtimeMaterial = new Material(particleShader);
            if (runtimeMaterial.HasProperty("_Surface"))
            {
                runtimeMaterial.SetFloat("_Surface", 1f);
                runtimeMaterial.SetFloat("_Blend", 0f);
                runtimeMaterial.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
                runtimeMaterial.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                runtimeMaterial.SetFloat("_ZWrite", 0f);
                runtimeMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                runtimeMaterial.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            }

            if (aoeParticleTexture != null)
            {
                if (runtimeMaterial.HasProperty("_BaseMap")) runtimeMaterial.SetTexture("_BaseMap", aoeParticleTexture);
                else runtimeMaterial.mainTexture = aoeParticleTexture;
            }

            if (runtimeMaterial.HasProperty("_BaseColor"))
                runtimeMaterial.SetColor("_BaseColor", aoeParticleColor);
            else if (runtimeMaterial.HasProperty("_TintColor"))
                runtimeMaterial.SetColor("_TintColor", aoeParticleColor);
            else if (runtimeMaterial.HasProperty("_Color"))
                runtimeMaterial.color = aoeParticleColor;

            renderer.material = runtimeMaterial;
        }

        renderer.renderMode = ParticleSystemRenderMode.Billboard;
    }
}
