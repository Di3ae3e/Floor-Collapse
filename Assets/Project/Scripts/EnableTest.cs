using UnityEngine;
using Unity.Netcode;
using UnityEditor;
public class EnableTest : NetworkBehaviour
{
    [ContextMenu("Do Something")]
    [Rpc(SendTo.Everyone)]
    private void ButtonRpc()
    {
        var players = NetworkManager.Singleton.ConnectedClients;

        players[1].PlayerObject.gameObject.SetActive(false);
    }
}
