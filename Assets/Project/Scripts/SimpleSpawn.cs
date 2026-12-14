using UnityEngine;
using Unity.Netcode;
using System.Collections;
public class SimpleSpawn : NetworkBehaviour
{
    private Vector3 pos = Vector3.zero;
    public GameObject spawnObject;
    public override void OnNetworkSpawn()
    {
        if(!IsServer) { return; }
        StartCoroutine(SpawnRoutine());

    }
    private IEnumerator SpawnRoutine()
    {
        GameObject spawn = Instantiate(spawnObject, pos, Quaternion.identity);
        spawn.GetComponent<NetworkObject>().Spawn();
        pos += new Vector3(1, 0, 0);

        yield return new WaitForSeconds(1);
        StartCoroutine(SpawnRoutine());
    }
}
