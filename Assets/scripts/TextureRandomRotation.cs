using UnityEngine;
using System.Collections.Generic;

public class TextureRandomRotation : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Random Offset")]
    public float offsetRange = 0.3f;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private Mesh runtimeMesh;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        MeshFilter mf = GetComponent<MeshFilter>();
        if (mf == null || mf.sharedMesh == null || !mf.sharedMesh.isReadable) return;

        runtimeMesh = Instantiate(mf.sharedMesh);
        mf.sharedMesh = runtimeMesh;

        int[] tris = runtimeMesh.triangles;
        Vector2[] uvs = runtimeMesh.uv;

        if (uvs.Length != runtimeMesh.vertexCount)
            uvs = new Vector2[runtimeMesh.vertexCount];

        bool[] visited = new bool[runtimeMesh.vertexCount];
        HashSet<int> verts = new HashSet<int>();
        List<int> vertList = new List<int>(6);

        for (int i = 0; i < tris.Length; i += 6)
        {
            if (i + 5 >= tris.Length) break;

            verts.Clear();
            vertList.Clear();

            for (int t = 0; t < 6; t++)
            {
                int idx = tris[i + t];
                if (!visited[idx] && verts.Add(idx))
                    vertList.Add(idx);
            }

            if (vertList.Count == 0) continue;

            float angle = Random.Range(0, 4) * 90f * Mathf.Deg2Rad;
            float cos = Mathf.Cos(angle);
            float sin = Mathf.Sin(angle);

            float ox = Random.Range(-offsetRange, offsetRange);
            float oy = Random.Range(-offsetRange, offsetRange);

            Vector2 center = Vector2.zero;
            for (int k = 0; k < vertList.Count; k++)
                center += uvs[vertList[k]];
            center /= vertList.Count;

            for (int k = 0; k < vertList.Count; k++)
            {
                int v = vertList[k];
                uvs[v] = RotateUV(uvs[v], center, cos, sin, ox, oy);
                visited[v] = true;
            }
        }

        runtimeMesh.uv = uvs;
        runtimeMesh.UploadMeshData(false);
    }

    void OnDestroy()
    {
        if (runtimeMesh != null)
        {
            Destroy(runtimeMesh);
            runtimeMesh = null;
        }
    }




    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    Vector2 RotateUV(Vector2 uv, Vector2 center, float cos, float sin, float ox, float oy)
    {
        float u = uv.x - center.x;
        float v = uv.y - center.y;
        return new Vector2(cos * u - sin * v + center.x + ox,
                           sin * u + cos * v + center.y + oy);
    }
}
