using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Tetrahedron : MonoBehaviour
{
    void Start()
    {
        Vector3[] vertices = new Vector3[]
        {
            new Vector3(0f, 0f, 0f), 
            new Vector3(1f, 1f, 0f), 
            new Vector3(1f, 0f, 1f), 
            new Vector3(0f, 1f, 1f), 
        };

        int[] triangles = new int[]
        {
            1, 3, 2,  
            0, 1, 2,  
            0, 2, 3,  
            0, 3, 1,  
        };

       
        Mesh mesh = new Mesh();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        GetComponent<MeshFilter>().mesh = mesh;
        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
        if (meshRenderer.sharedMaterial == null)
            meshRenderer.sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
    }
}
