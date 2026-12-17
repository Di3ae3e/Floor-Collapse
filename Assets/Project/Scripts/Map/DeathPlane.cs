using System;
using UnityEngine;
using Unity.Netcode;
public class DeathPlane : MonoBehaviour
{
    public event Action<NetworkObject> OnPlayerEleminated;
    public Camera spectatorCamera;

    private void OnTriggerEnter(Collider other)
    {
        if (!NetworkManager.Singleton.IsServer) return;
        if (other.CompareTag("Player"))
        {
            Debug.Log(other.name);
            if (other.TryGetComponent(out NetworkObject networkObj))
                DeathPlaneTriggeredRpc(networkObj);
        }
    }
    [Rpc(SendTo.Server)]
    private void DeathPlaneTriggeredRpc(NetworkObject networkObj)
    {
        OnPlayerEleminated?.Invoke(networkObj);
    }
}
