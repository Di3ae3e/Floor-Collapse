using UnityEngine;
using Unity.Netcode;
public class PlayerTeleport : NetworkBehaviour
{
    [Rpc(SendTo.Owner)]
    public void TeleportPlayerToRpc(Vector3 newPosition)
    {
        if (gameObject.TryGetComponent(out CharacterController characterController))
        {
            characterController.enabled = false;
            transform.position = newPosition;
            characterController.enabled = true;
        }
    }
}
