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
    public GameState State = GameState.WaitingForGame;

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
    [HideInInspector] public NetworkVariable<int> activePlayers;
    [HideInInspector] public NetworkVariable<int> networkCountDown;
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
            Debug.Log(players[i].ClientId);
        }
        activePlayers.Value = players.Count;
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
            player.transform.position = spawnPosition;
        }
        State = GameState.Game;
        StartCoroutine(CountDownRoutine());
    }
    private void PlayerEleminated(NetworkObject player)
    {
        if (activePlayers.Value > 0)
            activePlayers.Value--;
        player.transform.position = lobbySpawnPoint.position;
        NotifyEleminatedPlayerRpc(RpcTarget.Single(player.OwnerClientId, RpcTargetUse.Temp));
        //StartCoroutine(ShowEleminationTextRoutine());
        if (activePlayers.Value == 1)
        {
            State = GameState.End;
            StartCoroutine(GameEndRoutine());
        }
        else if (activePlayers.Value == 0)
        {

        }
    }
    [Rpc(SendTo.SpecifiedInParams)]
    private void NotifyEleminatedPlayerRpc(RpcParams rpcParams)
    {
        UIManager.Instance.gameUI.ShowEleminationTextRoutine();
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
    private IEnumerator GameEndRoutine()
    {
        eleminatedText?.gameObject.SetActive(true);
        eleminatedText?.SetText("=== YOU WIN ===");
        yield return new WaitForSeconds(5);
        eleminatedText?.gameObject.SetActive(false);
        State = GameState.WaitingForGame;
        ResetMap();
    }
}