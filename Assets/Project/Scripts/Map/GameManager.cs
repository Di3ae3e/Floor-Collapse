using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using UnityEngine;
public class GameManager : NetworkBehaviour
{
    public static GameManager Instance { get; private set; }
    public enum GameState
    {
        WaitingForGame,
        Game,
        End
    }
    [HideInInspector] public GameState State = GameState.WaitingForGame;

    [SerializeField] private MapGenerator mapGenerator;
    [SerializeField] private DeathPlane deathPlane;
    [SerializeField] private int countDown = 3;
    [SerializeField] private Transform lobbySpawnPoint;
    [SerializeField] private Transform[] platforms;
    private List<ThirdPersonController> playerControllers = new List<ThirdPersonController>();
    private List<ulong> activeClientsIds;
    [HideInInspector] public NetworkVariable<int> activePlayers = new NetworkVariable<int>(0);
    [HideInInspector] public NetworkVariable<int> networkCountDown = new NetworkVariable<int>(0);
    private void OnEnable()
    {
        deathPlane.OnPlayerEleminated += PlayerEleminated;
    }
    private void OnDisable()
    {
        deathPlane.OnPlayerEleminated -= PlayerEleminated;
    }

    private void Awake()
    {
        if (Instance != null) { Destroy(Instance); return; }
        Instance = this;

    }
    public void StartGame()
    {
        if (!IsServer) return;
        if (State != GameState.WaitingForGame) return;
        var players = NetworkManager.Singleton.ConnectedClientsList;
        activeClientsIds = new List<ulong>(NetworkManager.Singleton.ConnectedClientsIds);

        foreach (var p in activeClientsIds)
            Debug.Log(p.ToString());

        for (int i = 0; i < players.Count; i++)
        {
            if (platforms[i] == null) { Debug.LogWarning("Players more than platforms"); break; }
            Vector3 spawnPosition = platforms[i].position + new Vector3(0, 2, 0);

            var player = players[i].PlayerObject;
            if (player.TryGetComponent(out ThirdPersonController controller))
            {
                controller.CanMove.Value = false;
                playerControllers.Add(controller);
            }
            if (player.TryGetComponent(out PlayerTeleport playerTeleport))
            {
                playerTeleport.TeleportPlayerToRpc(spawnPosition);
            }
        }
        State = GameState.Game;
        StartCoroutine(CountDownRoutine());
    }
    private void PlayerEleminated(NetworkObject player)
    {
        if (!IsServer) return;
        if (activeClientsIds == null) return;                         
        if (!activeClientsIds.Remove(player.OwnerClientId)) return;

        if (activeClientsIds.Count > 0)
            activeClientsIds.Remove(player.OwnerClientId);

        Debug.Log($"Eleminated Player ID: {player.OwnerClientId}");
        foreach (var p in activeClientsIds)
            Debug.Log(p.ToString());

        if (player.TryGetComponent(out PlayerTeleport playerTeleport))
        {
            playerTeleport.TeleportPlayerToRpc(lobbySpawnPoint.position);
        }
        else
        {
            Debug.LogWarning($"Couldn't teleport {player}; he doesn't have a PlayerTeleport script");
        }
        NotifyEleminatedPlayerRpc(RpcTarget.Single(player.OwnerClientId, RpcTargetUse.Temp));

        if (activeClientsIds.Count == 1)
        {
            State = GameState.End;
            if (NetworkManager.Singleton.ConnectedClients.TryGetValue(activeClientsIds[0], out NetworkClient winner))
            {
                StartCoroutine(GameEndRoutine(winner.PlayerObject));
            }
        }
        else if (activePlayers.Value == 0)
        {
            //in case if all players were out 
            //not gonna do something here
        }
    }
    [Rpc(SendTo.SpecifiedInParams)]
    private void NotifyEleminatedPlayerRpc(RpcParams rpcParams)
    {
        UIManager.Instance.gameUI.ShowEleminationText();
    }
    [Rpc(SendTo.SpecifiedInParams)]
    private void NotifyWinnerPlayerRpc(RpcParams rpcParams)
    {
        UIManager.Instance.gameUI.ShowWinText();

    }
    [ContextMenu("ResetMap")]
    [Rpc(SendTo.Everyone)]
    public void ResetMapRpc()
    {
        foreach (var platform in platforms)
        {
            if (platform.TryGetComponent(out Tile tile))
            {
                tile.ResetTileRpc();
            }
        }
        mapGenerator.ResetAllTiles();
    }
    private IEnumerator CountDownRoutine()
    {
        networkCountDown.Value = countDown;
        for (int i = countDown; i > 0; i--)
        {
            networkCountDown.Value = i;
            yield return new WaitForSeconds(1);
        }

        foreach (var controller in playerControllers)
        {
            controller.CanMove.Value = true;
        }

        foreach (var p in platforms)
        {
            if (p.TryGetComponent(out Tile tile))
                tile.TileCollapseRpc();
        }
    }

    private IEnumerator GameEndRoutine(NetworkObject? winnerPlayer)
    {

        NotifyWinnerPlayerRpc(RpcTarget.Single(winnerPlayer.OwnerClientId, RpcTargetUse.Temp));
        yield return new WaitForSeconds(3);
        if (winnerPlayer != null)
        {
            if (winnerPlayer.TryGetComponent(out PlayerTeleport teleport))
                teleport.TeleportPlayerToRpc(lobbySpawnPoint.position);
        }
        State = GameState.WaitingForGame;
        ResetMapRpc();
    }

}