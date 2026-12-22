
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class RingFrontMesh : MonoBehaviour
{
    public float outerX = 2.25f;
    public float outerY = 0.65f;
    public float innerX = 2.0f;
    public float innerY = 0.475f;
    public int segments = 100;

    void Start()
    {
        CreateMesh();
    }

    void CreateMesh()
    {
        Mesh mesh = new Mesh();

        Vector3[] vertices = new Vector3[(segments + 1) * 2];
        int[] triangles = new int[segments * 6];

        for (int i = 0; i <= segments; i++)
        {
            float angle = Mathf.Lerp(0f, Mathf.PI, i / (float)segments);

            float x = Mathf.Cos(angle);
            float y = Mathf.Sin(angle);

            vertices[i * 2] =
                new Vector3(x * outerX, y * outerY, 0f);

            vertices[i * 2 + 1] =
                new Vector3(x * innerX, y * innerY, 0f);
        }

        for (int i = 0; i < segments; i++)
        {
            int index = i * 6;
            int vertex = i * 2;

            triangles[index] = vertex;
            triangles[index + 1] = vertex + 2;
            triangles[index + 2] = vertex + 1;

            triangles[index + 3] = vertex + 1;
            triangles[index + 4] = vertex + 2;
            triangles[index + 5] = vertex + 3;
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        GetComponent<MeshFilter>().mesh = mesh;
        GetComponent<MeshFilter>().mesh = mesh;

        GetComponent<MeshRenderer>().sortingOrder = -5;
    }
}

