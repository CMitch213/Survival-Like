using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
public class PlateauTerrainGenerator : MonoBehaviour
{
    [Header("Terrain Size")]
    public int resolution = 150;
    public float terrainSize = 200f;

    [Header("Plateaus")]
    public int plateauCount = 25;
    public float minHeight = 0f;
    public float maxHeight = 25f;

    [Header("Slopes")]
    public float slopeWidth = 15f;

    [Header("Randomization")]
    public int seed = 0;

    private struct Plateau
    {
        public Vector2 position;
        public float height;
    }

    [ContextMenu("Generate Terrain")]
    public void GenerateTerrain()
    {
        System.Random rng = seed == 0
            ? new System.Random()
            : new System.Random(seed);

        // Create random plateau locations
        Plateau[] plateaus = new Plateau[plateauCount];

        for (int i = 0; i < plateauCount; i++)
        {
            plateaus[i].position = new Vector2(
                (float)rng.NextDouble() * terrainSize,
                (float)rng.NextDouble() * terrainSize
            );

            plateaus[i].height = Mathf.Lerp(
                minHeight,
                maxHeight,
                (float)rng.NextDouble()
            );
        }

        // Create mesh vertices
        int vertsPerSide = resolution + 1;

        Vector3[] vertices = new Vector3[
            vertsPerSide * vertsPerSide
        ];

        Vector2[] uvs = new Vector2[vertices.Length];

        for (int z = 0; z < vertsPerSide; z++)
        {
            for (int x = 0; x < vertsPerSide; x++)
            {
                float worldX = (float)x / resolution * terrainSize;
                float worldZ = (float)z / resolution * terrainSize;

                float height = GetHeight(
                    worldX, worldZ, plateaus
                );

                int index = z * vertsPerSide + x;

                vertices[index] = new Vector3(
                    worldX,
                    height,
                    worldZ
                );

                uvs[index] = new Vector2(
                    (float)x / resolution,
                    (float)z / resolution
                );
            }
        }

        // Create triangles
        int[] triangles = new int[resolution * resolution * 6];

        int t = 0;

        for (int z = 0; z < resolution; z++)
        {
            for (int x = 0; x < resolution; x++)
            {
                int a = z * vertsPerSide + x;
                int b = a + 1;
                int c = a + vertsPerSide;
                int d = c + 1;

                triangles[t++] = a;
                triangles[t++] = c;
                triangles[t++] = b;

                triangles[t++] = b;
                triangles[t++] = c;
                triangles[t++] = d;
            }
        }

        // Build mesh
        Mesh mesh = new Mesh();
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uvs;

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().sharedMesh = mesh;

        MeshCollider collider = GetComponent<MeshCollider>();
        collider.sharedMesh = null;
        collider.sharedMesh = mesh;
    }

    float GetHeight(float x, float z, Plateau[] plateaus)
    {
        float closestDistance = float.MaxValue;
        float secondDistance = float.MaxValue;

        float closestHeight = 0;
        float secondHeight = 0;

        Vector2 point = new Vector2(x, z);

        // Find the two closest plateaus
        foreach (Plateau p in plateaus)
        {
            float distance = Vector2.Distance(
                point, p.position
            );

            if (distance < closestDistance)
            {
                secondDistance = closestDistance;
                secondHeight = closestHeight;

                closestDistance = distance;
                closestHeight = p.height;
            }
            else if (distance < secondDistance)
            {
                secondDistance = distance;
                secondHeight = p.height;
            }
        }

        // Blend between plateau heights
        float difference = secondDistance - closestDistance;

        float blend = Mathf.SmoothStep(
            0.5f,
            1f,
            Mathf.Clamp01(difference / slopeWidth)
        );

        return Mathf.Lerp(
            secondHeight,
            closestHeight,
            blend
        );
    }

    void Start()
    {
        //Generates new terrain at start of each game
        GenerateTerrain();
    }
}
