using UnityEngine;
using Unity.Netcode;
using Unity.Services.Relay;
using Unity.Services.Core;
using System;
using Unity.Services.Authentication;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Relay.Models;
using System.Threading.Tasks;

public class RelayConnection : NetworkBehaviour
{
    [SerializeField] private int maxPlayer = 5;

    public event Action<string> GetJoinCode;

    private void Start()
    {
       _ = Initialization();
    }
    public async Task Initialization()
    {
        if (UnityServices.Instance.State == ServicesInitializationState.Uninitialized)
            await UnityServices.InitializeAsync();
    }
    public async Task HostStart()
    {
        if (AuthenticationService.Instance.IsSignedIn == false)
            await AuthenticationService.Instance.SignInAnonymouslyAsync();

        var allocation = await RelayService.Instance.CreateAllocationAsync(maxPlayer);

        string joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);
        GetJoinCode?.Invoke(joinCode);

        var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
        transport.SetRelayServerData(allocation.ToRelayServerData("dtls"));

        NetworkManager.Singleton.StartHost();
    }
    public async Task ClientStart(string joinCode)
    {
        if (AuthenticationService.Instance.IsSignedIn == false)
            await AuthenticationService.Instance.SignInAnonymouslyAsync();

        var allocation = await RelayService.Instance.JoinAllocationAsync(joinCode);

        var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
        transport.SetRelayServerData(allocation.ToRelayServerData("dtls"));

        NetworkManager.Singleton.StartClient();
    }
}
