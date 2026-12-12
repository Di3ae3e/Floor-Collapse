using UnityEngine;
using UnityEditor;
public class MapGenerator : MonoBehaviour
{
    [SerializeField] private GameObject tilePrefab;
    [Range(1,10)]
    [SerializeField] private int layersCount = 1;

    [Tooltip("Map will be generate in square shape; n * n tiles")]
    [Range(5,20)]
    [SerializeField] private int n = 10;
    [SerializeField] private float distanceBetweenLayers = 5f;
    [SerializeField] private bool isGenerated = false;

    private void Start()
    {
        if (!isGenerated)
            Generate();
    }
    private void Generate()
    {
        float offset = tilePrefab.transform.lossyScale.x;
        for (int layer = 0; layer < layersCount; layer++)
        {
            for (int x = 0; x < n; x++)
            {
                for (int z = 0; z < n; z++)
                {
                    Vector3 spawnPositionLocal = new Vector3(x * offset, -layer * distanceBetweenLayers, z * offset);
                    GameObject spawnedTile = Instantiate(tilePrefab, transform);

                    spawnedTile.transform.localPosition = spawnPositionLocal;
                }
            }
        }
        isGenerated = true;
    }
}
