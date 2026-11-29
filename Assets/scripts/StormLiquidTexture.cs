using UnityEngine;

public class StormLiquidTexture : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Main Movement")]
    public Vector2 scrollSpeed = new Vector2(0f, 0.5f);

    [Header("Spiral Effect")]
    public float rotationSpeed = 30f;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private MeshFilter mf;
    private Mesh runtimeMesh;
    private Vector2[] originalUVs;
    private Vector2[] workingUVs;
    private Vector2 currentScroll = Vector2.zero;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        mf = GetComponent<MeshFilter>();
        if (mf == null || mf.sharedMesh == null || !mf.sharedMesh.isReadable) return;

        runtimeMesh = Instantiate(mf.sharedMesh);
        mf.sharedMesh = runtimeMesh;
        originalUVs = runtimeMesh.uv;

        if (originalUVs != null && originalUVs.Length > 0)
            workingUVs = new Vector2[originalUVs.Length];
    }

    void Update()
    {
        if (runtimeMesh == null || originalUVs == null || workingUVs == null) return;

        currentScroll += scrollSpeed * Time.deltaTime;
        currentScroll.x %= 1f;
        currentScroll.y %= 1f;

        float currentAngle = Time.time * rotationSpeed;
        float rad = currentAngle * Mathf.Deg2Rad;
        float s = Mathf.Sin(rad);
        float c = Mathf.Cos(rad);

        for (int i = 0; i < workingUVs.Length; i++)
        {
            Vector2 uv = originalUVs[i] - new Vector2(0.5f, 0.5f);

            float rx = uv.x * c - uv.y * s;
            float ry = uv.x * s + uv.y * c;

            workingUVs[i] = new Vector2(rx + 0.5f + currentScroll.x, ry + 0.5f + currentScroll.y);
        }

        runtimeMesh.uv = workingUVs;
    }

    void OnDestroy()
    {
        if (runtimeMesh != null)
        {
            Destroy(runtimeMesh);
            runtimeMesh = null;
        }
    }
}
