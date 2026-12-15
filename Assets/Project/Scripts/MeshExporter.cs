using UnityEditor;
using UnityEngine;

[ExecuteAlways]
public class MeshExporter : MonoBehaviour
{
    private void Start()
    {
        CreateMesh(gameObject.GetComponent<MeshFilter>().sharedMesh);
    }
    private void CreateMesh(Mesh mesh)
    {
        AssetDatabase.CreateAsset(mesh, "Assets/InvertedSphere.asset");
    }
}
