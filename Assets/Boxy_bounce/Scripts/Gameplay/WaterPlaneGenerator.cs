using System.Collections.Generic;
using UnityEngine;

public class WaterPlaneGenerator : MonoBehaviour {

    [SerializeField] private float xSize = 40f;
    [SerializeField] private float zSize = 25f;
    [SerializeField] private int gridSize = 16;

    [SerializeField] private float streng = 2f;
    [SerializeField] private float scale = 5;

    private MeshFilter meshFilter = null;
    private MeshFilter mf = null;

    private float xOffset;
    private float yOffset;
    private void Start()
    {
        meshFilter = GetComponent<MeshFilter>();
        meshFilter.mesh = GenerateMesh();
        mf = GetComponent<MeshFilter>();
    }

    private void Update()
    {
        MakeNoise();
        xOffset += Time.deltaTime;
        yOffset += Time.deltaTime;
    }

    private Mesh GenerateMesh()
    {
        Mesh mesh = new Mesh();

        List<Vector3> verticles = new List<Vector3>();
        List<Vector3> normals = new List<Vector3>();
        List<Vector2> uvs = new List<Vector2>();

        for(int x = 0; x < gridSize + 1; x++)
        {
            for (int y = 0; y < gridSize + 1; y++)
            {
                verticles.Add(new Vector3(-xSize * 0.5f + xSize * (x / (float)gridSize), 0, -zSize * 0.5f + zSize * (y / (float)gridSize)));
                normals.Add(Vector3.up);
                uvs.Add(new Vector2(x / (float)gridSize, y / (float)gridSize));
            }
        }

        List<int> triangles = new List<int>();
        int vertCount = gridSize + 1;
        for(int i = 0; i < vertCount * vertCount - vertCount; i++)
        {
            if ((i + 1) % vertCount == 0)
            {
                continue;
            }
            triangles.AddRange(new List<int> { i + 1 + vertCount, i + vertCount, i, i, i + 1, i + vertCount + 1 });
        }

        mesh.SetVertices(verticles);
        mesh.SetNormals(normals);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(triangles, 0);
        return mesh;
    }

    private void MakeNoise()
    {
        Vector3[] verticles = mf.mesh.vertices;
        for(int i = 0; i < verticles.Length; i++)
        {
            verticles[i].y = CalculateHeight(verticles[i].x, verticles[i].z) * streng;
        }

        mf.mesh.vertices = verticles;
    }

    private float CalculateHeight(float x, float y)
    {
        float xCord = x * scale + xOffset;
        float yCord = y * scale + yOffset;
        return Mathf.PerlinNoise(xCord, yCord);
    }
}
