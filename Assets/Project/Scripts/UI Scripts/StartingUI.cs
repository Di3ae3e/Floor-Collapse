using System;
using System.Collections;
using System.Threading.Tasks;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class StartingUI : NetworkBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject buttonsPanel;
    [SerializeField] private GameObject hostStartPanel;
    [SerializeField] private GameObject clientStartPanel;
    [SerializeField] private GameObject errorPanel;

    [Header("Buttons")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button hostButton;
    [SerializeField] private Button clientButton;
    [SerializeField] private Button disconnectButton;

    [Header("Text related")]
    [SerializeField] private TMP_InputField codeInputField;
    [SerializeField] private TMP_Text joinCodeText;
    [SerializeField] private TMP_Text errorMessageText;
    [SerializeField] private TMP_Text playersCountText;

    [Header("Other")]
    [SerializeField]
    [Tooltip("Duration in seconds")]
    private float errorPanelDuration;

    [SerializeField] private RelayConnection connection;
    [SerializeField] private GameManager gameManager;

    private void OnEnable()
    {
        connection.GetJoinCode += DisplayJoinCode;

        StartCoroutine(WaitForNetworkManager());
    }
    private void OnDisable()
    {
        connection.GetJoinCode -= DisplayJoinCode;
        NetworkManager.Singleton.OnConnectionEvent -= PlayerConnection;
        
    }
    private void Start()
    {
        //startButton.onClick.AddListener(OnStartGameButtonClick);
        hostButton.onClick.AddListener(OnHostButtonClick);
        clientButton.onClick.AddListener(OnClientButtonClick);
        disconnectButton.onClick.AddListener(OnDisconnectButtonClick);

        if (connection == null)
            connection = GameObject.FindAnyObjectByType<RelayConnection>();
    }
    private void OnStartGameButtonClick()
    {
        //ProjectSceneManager.Instance.LoadNewScene("Game Scene");
        gameManager.StartGame();
    }
    private void OnHostButtonClick() => _ = HostButton();
    public void OnClientButtonClick() => _ = ClientButton();
    private void OnDisconnectButtonClick()
    {
        connection.DisconnectClientRpc();
    }
    private void DisplayJoinCode(string joinCode)
    {
        joinCodeText.SetText(joinCode);
    }
    private void PlayerConnection(NetworkManager manager, ConnectionEventData connectionData)
    {
        if (playersCountText == null) return;
        playersCountText.SetText($"Player online: {manager.ConnectedClientsList.Count}");

        if (connectionData.EventType == ConnectionEvent.ClientDisconnected)
        {
            UIManager.Instance.Close();
            buttonsPanel.SetActive(true);
            if (!string.IsNullOrEmpty(joinCodeText.text))
            {
                joinCodeText.text = string.Empty;
            }

        }
    }
    private async Task HostButton()
    {
        try
        {
            hostStartPanel?.SetActive(true);
            await connection.HostStart();
            buttonsPanel.SetActive(false);
        }
        catch (Exception exc)
        {
            StartCoroutine(ShowErrorPanel(exc.Message));
            buttonsPanel.SetActive(true);
        }
        finally
        {
            hostStartPanel?.SetActive(false);
        }
    }
    private async Task ClientButton()
    {
        try
        {
            clientStartPanel.SetActive(true);
            await connection.ClientStart(codeInputField.text);
            buttonsPanel.SetActive(false);
        }
        catch (Exception exc)
        {
            StartCoroutine(ShowErrorPanel(exc.Message));
            buttonsPanel.SetActive(true);
        }
        finally
        {
            clientStartPanel.SetActive(false);
        }
    }
    private IEnumerator ShowErrorPanel(string errorMessage)
    {
        errorPanel.SetActive(true);
        errorMessageText.SetText(errorMessage);
        yield return new WaitForSeconds(errorPanelDuration);
        errorPanel.SetActive(false);
    }
    private IEnumerator WaitForNetworkManager()
    {
        yield return new WaitUntil(() => NetworkManager.Singleton != null);
        NetworkManager.Singleton.OnConnectionEvent += PlayerConnection;
    }
}
