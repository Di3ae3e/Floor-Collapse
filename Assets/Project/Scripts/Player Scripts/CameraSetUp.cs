using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;

public class CameraSetUp : NetworkBehaviour
{
    [SerializeField] private CinemachineCamera playerFollowCamera;
    [SerializeField] private GameObject cinemachineCamera;
    [SerializeField] private Transform playerCameraRoot;
    public override void OnNetworkSpawn()
    {
        if(IsOwner)
            playerFollowCamera.Target.TrackingTarget = playerCameraRoot;
        if (!IsOwner)
        {
            cinemachineCamera.SetActive(false);
            playerFollowCamera.gameObject.SetActive(false);
        }
    }
}
