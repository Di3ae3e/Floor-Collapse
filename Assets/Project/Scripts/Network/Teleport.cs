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
        if (data.EventType == ConnectionEvent.ClientConnected)
        {
            if (manager.ConnectedClients.TryGetValue(data.ClientId, out NetworkClient connectedPlayer))
            {
                Vector3 pos = GameObject.FindWithTag("SpawnPoint").transform.position;
                connectedPlayer.PlayerObject.transform.position = pos;
            }
        }
    }
}
