using UnityEngine;
using Unity.Netcode;
using System.Collections;
public class Tile : NetworkBehaviour
{
    private Vector3 originalPosition;

    [Tooltip("Time until tile collapses after being stepped on")]
    [SerializeField] private float timeUntilCollapse = 1.5f;
    [SerializeField] private GameObject tileCollapseVFX;
    private bool isTriggered = false;
    private void Start()
    {
        originalPosition = transform.localPosition;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            TileCollapseRpc();
    }
    [Rpc(SendTo.Everyone)]
    public void TileCollapseRpc()
    {
        if (isTriggered) return;
        StartCoroutine(CollapseRoutine());
        StartCoroutine(TileShake(0.1f));
        isTriggered = true;
    }
    [Rpc(SendTo.Everyone)]
    public void ResetTileRpc()
    {
        StopAllCoroutines();
        gameObject.SetActive(true);
        isTriggered = false;
    }
    private IEnumerator CollapseRoutine()
    {
        yield return new WaitForSeconds(timeUntilCollapse);

        GameObject spawnedTileCollapseVFX = Instantiate(
            tileCollapseVFX,
            transform.position,
            Quaternion.identity
            );
        gameObject.SetActive(false);
        yield return new WaitForSeconds(timeUntilCollapse);
    }
    private IEnumerator TileShake(float magnitude)
    {
        float shakeDuration = timeUntilCollapse;
        float elapsed = 0.0f;

        while (elapsed < shakeDuration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float z = Random.Range(-1f, 1f) * magnitude;

            transform.localPosition = originalPosition + new Vector3(x, 0, z);

            elapsed += Time.deltaTime;

            yield return null;
        }

        transform.localPosition = originalPosition;
    }
}