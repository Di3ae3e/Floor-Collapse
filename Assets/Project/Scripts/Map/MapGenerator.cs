using UnityEngine;
using UnityEditor;
using Unity.Netcode;
using System.Collections.Generic;
public class MapGenerator : NetworkBehaviour
{
    [SerializeField] private GameObject tilePrefab;
    [Range(1,10)]
    [SerializeField] private int layersCount = 1;

    [Tooltip("Map will be generate in square shape; n * n tiles")]
    [Range(5,20)]
    [SerializeField] private int n = 10;
    [SerializeField] private float distanceBetweenLayers = 5f;
    private List<Tile> tiles = new List<Tile>();

    public override void OnNetworkSpawn()
    {
        GenerateRpc();
    }

    private void GenerateRpc()
    {
        if (!IsServer) return;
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

                    tiles.Add(spawnedTile.GetComponent<Tile>());
                    
                    //NOTE TO MYSELF: MODIFY OBJECTS POSITION/ROTATION/SCALE BEFORE NETWORK SPAWN
                    if (spawnedTile.TryGetComponent(out NetworkObject tileNetworkObject))
                        tileNetworkObject.Spawn();
                    else
                        Debug.LogWarning("Couldn't find network object on tile");
                }
            }
        }
    }
    public void ResetAllTiles()
    {
        foreach (var tile in tiles)
        {
            tile.ResetTileRpc();
        }
    }
}
