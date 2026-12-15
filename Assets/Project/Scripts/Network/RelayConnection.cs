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
    [Tooltip("When you change it, you also need to change platforms in game scene")]
    [SerializeField] private int maxPlayer = 5;
    [SerializeField] private bool isLocal = false;
    public event Action<string> GetJoinCode;
    private void Start()
    {
        _ = Initialization();
    }
    public async Task Initialization()
    {
        if (isLocal) return;

        try
        {
            if (UnityServices.Instance.State == ServicesInitializationState.Uninitialized)
                await UnityServices.InitializeAsync();
        }
        catch(ServicesInitializationException initExc)
        {
            Debug.Log(initExc);
            return;
        }
    }
    public async Task HostStart()
    {
        if(isLocal) { NetworkManager.Singleton.StartHost(); return; }

        try
        {
            if (AuthenticationService.Instance.IsSignedIn == false)
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }
        catch (AuthenticationException authExc)
        {
            Debug.Log(authExc);
            return;
        }

        var allocation = await RelayService.Instance.CreateAllocationAsync(maxPlayer);

        string joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);
        GetJoinCode?.Invoke(joinCode);

        var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
        transport.SetRelayServerData(allocation.ToRelayServerData("dtls"));

        NetworkManager.Singleton.StartHost();
    }
    public async Task ClientStart(string joinCode)
    {
        if(isLocal) { NetworkManager.Singleton.StartClient(); return; }

        try
        {
            if (AuthenticationService.Instance.IsSignedIn == false)
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }
        catch (AuthenticationException authExc)
        {
            Debug.Log(authExc);
            return;
        }

        var allocation = await RelayService.Instance.JoinAllocationAsync(joinCode);

        var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
        transport.SetRelayServerData(allocation.ToRelayServerData("dtls"));

        NetworkManager.Singleton.StartClient();
    }
    [Rpc(SendTo.Server)]
    public void DisconnectClientRpc()
    {
        if (IsHost && IsServer)
            NetworkManager.Singleton.Shutdown();
        ulong localClientId = NetworkManager.Singleton.LocalClientId;
        NetworkManager.Singleton.DisconnectClient(localClientId);
    }
}