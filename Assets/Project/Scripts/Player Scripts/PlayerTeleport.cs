using UnityEngine;
using Unity.Netcode;
public class PlayerTeleport : NetworkBehaviour
{
    [Rpc(SendTo.Owner)]
    public void TeleportPlayerToRpc(Vector3 newPosition)
    {
        transform.position = newPosition;
    }
}
