using StarterAssets;
using System.Collections;
using Unity.Netcode;
using UnityEngine;
using System.Collections.Generic;
using TMPro;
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
    //[SerializeField] private 
    [SerializeField] private int countDown = 3;
    [SerializeField] private TMP_Text countDownText;
    [SerializeField] private TMP_Text eleminatedText;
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


        for (int i = 0; i < players.Count; i++)
        {
            if (platforms[i] == null) { Debug.LogWarning("Players more than platforms"); break; }
            Vector3 spawnPosition = platforms[i].position + new Vector3(0, 2, 0);

            var player = players[i].PlayerObject;
            if (player.TryGetComponent(out ThirdPersonController controller))
            {
                controller.CanMove = false;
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
        if (activeClientsIds.Count > 0)
            activeClientsIds.Remove(player.OwnerClientId);
        //if (activePlayers.Value > 0)
        //    activePlayers.Value--;
        //player.transform.position = lobbySpawnPoint.position;
        if (player.TryGetComponent(out PlayerTeleport playerTeleport))
        {
            playerTeleport.TeleportPlayerToRpc(lobbySpawnPoint.position);
        }
        NotifyEleminatedPlayerRpc(RpcTarget.Single(player.OwnerClientId, RpcTargetUse.Temp));
        //StartCoroutine(ShowEleminationTextRoutine());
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
        }
    }
    [Rpc(SendTo.SpecifiedInParams)]
    private void NotifyEleminatedPlayerRpc(RpcParams rpcParams)
    {
        UIManager.Instance.gameUI.ShowEleminationTextRoutine();
    }
    [Rpc(SendTo.SpecifiedInParams)]
    private void NotifyWinnerPlayerRpc(RpcParams rpcParams)
    {
        UIManager.Instance.gameUI.ShowWinTextRoutine();

    }
    public void ResetMap()
    {
        mapGenerator.ResetAllTiles();
    }
    private IEnumerator CountDownRoutine()
    {
        networkCountDown.Value = countDown;
        for (int i = countDown; i > 0; i--)
        {
            //countDownText?.SetText(i.ToString());
            Debug.Log($"count down: {i}");
            networkCountDown.Value = i;
            yield return new WaitForSeconds(1);
        }

        foreach (var controller in playerControllers)
        {
            controller.CanMove = true;
        }

        foreach (var p in platforms)
        {
            if (p.TryGetComponent(out Tile tile))
                tile.TileCollapseRpc();
        }

        //countDownText?.SetText("GO!");

        //yield return new WaitForSeconds(1);
        //countDownText?.gameObject.SetActive(false);
    }
    //private IEnumerator ShowEleminationTextRoutine()
    //{
    //    eleminatedText?.gameObject.SetActive(true);
    //    eleminatedText?.SetText("=== YOU LOSE ===");
    //    yield return new WaitForSeconds(3);
    //    eleminatedText?.gameObject.SetActive(false);
    //}
    private IEnumerator GameEndRoutine(NetworkObject? winnerPlayer)
    {
        //eleminatedText?.gameObject.SetActive(true);
        //eleminatedText?.SetText("=== YOU WIN ===");
        NotifyWinnerPlayerRpc(RpcTarget.Single(winnerPlayer.OwnerClientId, RpcTargetUse.Temp));
        yield return new WaitForSeconds(5);
        if (winnerPlayer != null)
        {
            if (winnerPlayer.TryGetComponent(out PlayerTeleport teleport))
                teleport.TeleportPlayerToRpc(lobbySpawnPoint.position);
        }
        //eleminatedText?.gameObject.SetActive(false);
        State = GameState.WaitingForGame;
        ResetMap();
    }

}