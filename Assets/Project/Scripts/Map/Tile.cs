using UnityEngine;
using Unity.Netcode;
using System.Collections;
public class Tile : NetworkBehaviour
{
    [Tooltip("Time until tile collapses after being stepped on")]
    [SerializeField] private float timeUntilCollapse = 1.5f;
    [SerializeField] private GameObject tileCollapseVFX;
    private void OnCollisionEnter(Collision collision) => TileCollapseRpc();
    [Rpc(SendTo.Everyone)]
    private void TileCollapseRpc() => StartCoroutine(CollapseRoutine());
    private IEnumerator CollapseRoutine()
    {
        yield return new WaitForSeconds(timeUntilCollapse);
        gameObject.SetActive(false);

        GameObject spawnedTileCollapseVFX = Instantiate(tileCollapseVFX);
        spawnedTileCollapseVFX.transform.position = transform.position;
    }
}
