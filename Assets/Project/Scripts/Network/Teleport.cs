using Unity.Netcode;
using UnityEngine;

public class Teleport : NetworkBehaviour
{
    public override void OnNetworkSpawn()
    {
        NetworkManager.Singleton.OnConnectionEvent += TeleportPlayer;
    }
    public override void OnNetworkDespawn()
    {
        NetworkManager.Singleton.OnConnectionEvent -= TeleportPlayer;
    }
    private void TeleportPlayer(NetworkManager manager, ConnectionEventData data)
    {
        if (data.EventType != ConnectionEvent.ClientConnected) return;

        if (manager.ConnectedClients.TryGetValue(data.ClientId, out NetworkClient connectedPlayer))
        {
            Vector3 pos = GameObject.FindWithTag("SpawnPoint").transform.position;
            if (connectedPlayer.PlayerObject.TryGetComponent(out PlayerTeleport teleport))
            {
                teleport.TeleportPlayerToRpc(pos);
            }
        }
    }
}
