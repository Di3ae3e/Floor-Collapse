using StarterAssets;
using System.Collections;
using Unity.Netcode;
using UnityEngine;
using System.Collections.Generic;
using TMPro;
public class GameManager : NetworkBehaviour
{
    [SerializeField] private MapGenerator mapGenerator;
    [SerializeField] private float countDown = 3f;
    [SerializeField] private TMP_Text countDownText;
    [SerializeField] private Transform[] platforms;
    private List<ThirdPersonController> playerControllers = new List<ThirdPersonController>();

    public void StartGame()
    {
        var players = NetworkManager.Singleton.ConnectedClientsList;
        for (int i = 0; i < players.Count; i++)
        {
            if (platforms[i] == null) { Debug.LogWarning("Players more than platforms"); break; }
            Vector3 spawnPosition = platforms[i].position + new Vector3(0, 2, 0);

            var player = players[i].PlayerObject;
            player.transform.position = spawnPosition;
            if (player.TryGetComponent(out ThirdPersonController controller))
            {
                controller.CanMove = false;
                playerControllers.Add(controller);
            }
        }
        StartCoroutine(CountDownRoutine());
    }
    public void ResetMap()
    {

    }
    private IEnumerator CountDownRoutine()
    {
        for (int i = (int)countDown; i > 0; i--)
        {
            countDownText?.SetText(i.ToString());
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

        countDownText?.SetText("GO!");

        yield return new WaitForSeconds(1);
        countDownText?.gameObject.SetActive(false);
    }
}